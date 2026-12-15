using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Threading;
using System.Xml.Linq;

namespace Ptc.Core.Mcp;

/// <summary>
/// Live-document authoring bridge.  Everything here runs on Mathcad's WPF
/// dispatcher against the open EngineeringDocument: regions are created with
/// the document's own WorksheetViewModel, recalculated by the real engine and
/// read back from the live equation controls.  Nothing touches the .mcdx
/// package on disk, so human and agent edits coexist in the same open sheet.
/// </summary>
internal static class McpLive
{
	private sealed class LiveContext
	{
		public object Document;

		public object WorksheetControl;

		public object ViewModel;
	}

	// ------------------------------------------------------------------ dispatcher

	private sealed class UiResult<T>
	{
		public T Value;

		public Exception Error;
	}

	public static T OnUi<T>(Func<T> action)
	{
		Dispatcher dispatcher = GetDispatcher();
		if (dispatcher == null || dispatcher.CheckAccess())
		{
			return action();
		}
		// Never let an exception escape the dispatcher callback: Mathcad treats an
		// exception thrown on its dispatcher thread as fatal and shows a blocking
		// crash dialog.  Capture it inside the callback and rethrow on the tool worker.
		Func<UiResult<T>> wrapped = () =>
		{
			UiResult<T> outcome = new UiResult<T>();
			try
			{
				outcome.Value = action();
			}
			catch (Exception ex)
			{
				outcome.Error = ex;
			}
			return outcome;
		};
		UiResult<T> result;
		try
		{
			result = (UiResult<T>)dispatcher.Invoke(DispatcherPriority.Normal, wrapped);
		}
		catch (TargetInvocationException ex) when (ex.InnerException != null)
		{
			ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
			throw;
		}
		if (result == null)
		{
			throw new McpToolException("Mathcad dispatcher returned no result");
		}
		if (result.Error != null)
		{
			ExceptionDispatchInfo.Capture(result.Error).Throw();
			throw result.Error;
		}
		return result.Value;
	}

	private static Dispatcher GetDispatcher()
	{
		Application app = Application.Current;
		if (app != null)
		{
			return app.Dispatcher;
		}
		try
		{
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				if (!string.Equals(assembly.GetName().Name, "MathcadPrime", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				Type managerType = assembly.GetType("Spirit.MathcadPrimeComServerManager", throwOnError: false);
				PropertyInfo instanceProp = managerType?.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
				object manager = instanceProp?.GetValue(null);
				PropertyInfo primeApp = manager?.GetType().GetProperty("PrimeApp", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
				if (primeApp?.GetValue(manager) is Application primeApplication)
				{
					return primeApplication.Dispatcher;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	// ------------------------------------------------------------------ document context

	private static LiveContext ResolveLive(object realWs)
	{
		object document = FindDocument(realWs);
		if (document == null)
		{
			throw new McpToolException("worksheet is not open in Mathcad");
		}
		object control = McpReflect.GetProperty(document, "Worksheet");
		if (control == null)
		{
			throw new McpToolException("worksheet control is not available");
		}
		object viewModel = null;
		if (control is FrameworkElement element)
		{
			viewModel = element.DataContext;
		}
		if (viewModel == null)
		{
			FieldInfo field = control.GetType().GetField("_viewModel", BindingFlags.Instance | BindingFlags.NonPublic);
			viewModel = field?.GetValue(control);
		}
		if (viewModel == null)
		{
			throw new McpToolException("worksheet view model is not available");
		}
		return new LiveContext
		{
			Document = document,
			WorksheetControl = control,
			ViewModel = viewModel
		};
	}

	private static object FindDocument(object realWs)
	{
		try
		{
			MethodInfo method = realWs.GetType().GetMethod("GetAssociatedEngineeringDocument", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				object document = method.Invoke(realWs, null);
				if (document != null)
				{
					return document;
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			string fullName = Convert.ToString(McpReflect.GetProperty(realWs, "FullName")) ?? "";
			string name = Convert.ToString(McpReflect.GetProperty(realWs, "Name")) ?? "";
			Assembly assembly = realWs.GetType().Assembly;
			Type managerType = assembly.GetType("Spirit.MathcadPrimeComServerManager", throwOnError: false);
			PropertyInfo instanceProp = managerType?.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
			object manager = instanceProp?.GetValue(null);
			object primeWindow = manager?.GetType().GetProperty("PrimeWindow", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(manager);
			if (primeWindow == null)
			{
				return null;
			}
			object openDocs = primeWindow.GetType().GetProperty("OpenDocumentsList", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(primeWindow);
			if (openDocs is not IEnumerable docs)
			{
				return null;
			}
			foreach (object doc in docs)
			{
				if (doc == null)
				{
					continue;
				}
				string filePath = Convert.ToString(doc.GetType().GetProperty("FilePath", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(doc)) ?? "";
				string docName = Convert.ToString(doc.GetType().GetProperty("DocumentName", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(doc)) ?? "";
				if (fullName.Length > 0 && string.Equals(filePath, fullName, StringComparison.OrdinalIgnoreCase))
				{
					return doc;
				}
				if (fullName.Length == 0 && name.Length > 0 && string.Equals(docName, name, StringComparison.OrdinalIgnoreCase))
				{
					return doc;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static void EnsureContentActive(object viewModel)
	{
		if (GetBool(viewModel, "IsContentActive", true))
		{
			return;
		}
		try
		{
			McpReflect.Invoke(viewModel, "ActivateContent");
		}
		catch (Exception)
		{
		}
	}

	private static Point NextInsertionPoint(object viewModel)
	{
		bool any = false;
		double maxBottom = double.NegativeInfinity;
		double minLeft = double.PositiveInfinity;
		if (SafeGet(viewModel, "WorksheetItems", out object itemsObj) && itemsObj is IEnumerable items)
		{
			foreach (object item in items)
			{
				if (item == null)
				{
					continue;
				}
				Point location;
				try
				{
					object raw = McpReflect.Invoke(viewModel, "GetWorksheetSectionItemLocation", item);
					if (raw is not Point p)
					{
						continue;
					}
					location = p;
				}
				catch (Exception)
				{
					continue;
				}
				any = true;
				double height = GetItemHeight(item);
				maxBottom = Math.Max(maxBottom, location.Y + height);
				minLeft = Math.Min(minLeft, location.X);
			}
		}
		double gridStep = 19.2;
		if (SafeGet(viewModel, "PageLayout", out object layout) && SafeGet(layout, "GridCellSize", out object gridObj) && gridObj is Size grid && grid.Height > 0)
		{
			gridStep = grid.Height;
		}
		if (!any)
		{
			Point current = default;
			try
			{
				if (SafeGet(viewModel, "InsertionPoint", out object curObj) && curObj is Point p)
				{
					current = p;
				}
			}
			catch (Exception)
			{
			}
			double x = double.IsFinite(current.X) && current.X >= 0 ? current.X : 19.2;
			double y = double.IsFinite(current.Y) && current.Y >= 0 ? current.Y : 0.0;
			return new Point(x, y);
		}
		double left = double.IsFinite(minLeft) ? minLeft : 19.2;
		double top = (double.IsFinite(maxBottom) ? maxBottom : 0.0) + Math.Max(gridStep, 12.0);
		return new Point(left, top);
	}

	private static double GetGridStep(object viewModel)
	{
		double gridStep = 19.2;
		if (SafeGet(viewModel, "PageLayout", out object layout) && SafeGet(layout, "GridCellSize", out object gridObj) && gridObj is Size grid && grid.Height > 0)
		{
			gridStep = grid.Height;
		}
		return gridStep;
	}

	private static Point NextContainerPoint(object container, double gridStep)
	{
		bool any = false;
		double maxBottom = double.NegativeInfinity;
		double minLeft = double.PositiveInfinity;
		if (SafeGet(container, "WhiteboardItems", out object itemsObj) && itemsObj is IEnumerable items)
		{
			foreach (object item in items)
			{
				if (item == null)
				{
					continue;
				}
				Point location;
				try
				{
					object raw = McpReflect.Invoke(container, "GetItemLocation", item);
					if (raw is not Point p)
					{
						continue;
					}
					location = p;
				}
				catch (Exception)
				{
					continue;
				}
				any = true;
				double height = GetItemHeight(item);
				maxBottom = Math.Max(maxBottom, location.Y + height);
				minLeft = Math.Min(minLeft, location.X);
			}
		}
		if (!any)
		{
			Point current = new Point(19.2, 19.2);
			try
			{
				if (SafeGet(container, "InsertionPoint", out object curObj) && curObj is Point p && double.IsFinite(p.X) && double.IsFinite(p.Y))
				{
					current = p;
				}
			}
			catch (Exception)
			{
			}
			double x = current.X >= 0 ? current.X : 19.2;
			double y = current.Y >= 0 ? current.Y : 19.2;
			return new Point(x, y);
		}
		double left = double.IsFinite(minLeft) ? minLeft : 19.2;
		double top = (double.IsFinite(maxBottom) ? maxBottom : 0.0) + Math.Max(gridStep, 12.0);
		return new Point(left, top);
	}

	private static double GetItemHeight(object item)
	{
		if (item is FrameworkElement element)
		{
			if (double.IsFinite(element.ActualHeight) && element.ActualHeight > 0)
			{
				return element.ActualHeight;
			}
			if (double.IsFinite(element.DesiredSize.Height) && element.DesiredSize.Height > 0)
			{
				return element.DesiredSize.Height;
			}
			if (double.IsFinite(element.Height) && element.Height > 0)
			{
				return element.Height;
			}
		}
		return 28.0;
	}

	private static object InsertMathRegion(LiveContext ctx, string sexpr, string scalingSexpr)
	{
		EnsureContentActive(ctx.ViewModel);
		Point point = NextInsertionPoint(ctx.ViewModel);
		McpReflect.SetProperty(ctx.ViewModel, "InsertionPoint", point);
		object item = McpReflect.Invoke(ctx.ViewModel, "CreateNewEquation", sexpr);
		if (item == null)
		{
			throw new McpToolException("Mathcad did not create a math region");
		}
		string readBack = "";
		try
		{
			readBack = Convert.ToString(McpReflect.GetProperty(item, "EquationSExpression")) ?? "";
		}
		catch (Exception)
		{
		}
		if (IsEmptyReadBack(readBack))
		{
			RemoveItem(ctx, item);
			throw new McpToolException("Mathcad rejected the generated expression");
		}
		if (!string.IsNullOrEmpty(scalingSexpr))
		{
			McpReflect.SetProperty(item, "ResultScalingSExpression", scalingSexpr);
		}
		try
		{
			McpReflect.Invoke(item, "Commit");
		}
		catch (Exception)
		{
		}
		return item;
	}

	private static void RemoveItem(LiveContext ctx, object item)
	{
		try
		{
			if (SafeGet(ctx.ViewModel, "ActiveItem", out object active) && ReferenceEquals(active, item))
			{
				McpReflect.Invoke(ctx.ViewModel, "DeleteActiveItem");
			}
		}
		catch (Exception)
		{
		}
	}

	private static void RecalculateAndWait(LiveContext ctx)
	{
		McpReflect.Invoke(ctx.Document, "Recalculate");
		try
		{
			McpReflect.Invoke(ctx.WorksheetControl, "WaitForCalculation", 10, (int)DispatcherPriority.Background);
		}
		catch (TimeoutException)
		{
			throw new McpToolException("calculation timed out");
		}
	}

	private static int IndexOfItem(object viewModel, object target)
	{
		if (SafeGet(viewModel, "WorksheetItems", out object itemsObj) && itemsObj is IEnumerable items)
		{
			int index = 0;
			foreach (object item in items)
			{
				if (ReferenceEquals(item, target))
				{
					return index;
				}
				index++;
			}
		}
		return -1;
	}

	// ------------------------------------------------------------------ mathcad_define / mathcad_evaluate

	public static JsonObject Define(object realWs, string name, string expression, string units)
	{
		string sexpr = MathExpr.ToDefinitionSExpression(name, expression, units);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			object item = InsertMathRegion(ctx, sexpr, null);
			RecalculateAndWait(ctx);
			int index = IndexOfItem(ctx.ViewModel, item);
			JsonObject result = new JsonObject
			{
				["ok"] = true,
				["name"] = name,
				["region"] = index
			};
			string error = ReadError(item);
			if (error.Length > 0)
			{
				result["error"] = error;
				result["ok"] = false;
			}
			return result;
		});
	}

	public static JsonObject Evaluate(object realWs, string expression, string units)
	{
		string sexpr = MathExpr.ToEvaluationSExpression(expression, units);
		string unitSexpr = MathExpr.UnitsSExpression(units);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			object item = InsertMathRegion(ctx, sexpr, unitSexpr);
			RecalculateAndWait(ctx);
			int index = IndexOfItem(ctx.ViewModel, item);
			JsonObject result = new JsonObject
			{
				["region"] = index
			};
			AddEquationResult(result, item, requireValue: true, includeUnitsAlways: true);
			if (!result.TryGetPropertyValue("error", out JsonNode errNode) || errNode == null || string.IsNullOrEmpty(errNode.ToString()))
			{
				result["ok"] = true;
			}
			else
			{
				result["ok"] = false;
			}
			return result;
		});
	}

	// ------------------------------------------------------------------ mathcad_insert_text

	public static JsonObject InsertText(object realWs, string text, string style)
	{
		string mode = string.IsNullOrWhiteSpace(style) ? "textbox" : style.Trim().ToLowerInvariant();
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			EnsureContentActive(ctx.ViewModel);
			Point point = NextInsertionPoint(ctx.ViewModel);
			McpReflect.SetProperty(ctx.ViewModel, "InsertionPoint", point);
			object item;
			if (mode == "block" || mode == "paragraph")
			{
				item = McpReflect.Invoke(ctx.ViewModel, "CreateTextBlockControl", text ?? "");
			}
			else if (mode == "textbox" || mode == "text")
			{
				item = McpReflect.Invoke(ctx.ViewModel, "CreateTextboxControl", text ?? "");
			}
			else
			{
				throw new McpToolException("style must be textbox, block or paragraph");
			}
			if (item == null)
			{
				throw new McpToolException("Mathcad did not create a text region");
			}
			int index = IndexOfItem(ctx.ViewModel, item);
			return new JsonObject
			{
				["ok"] = true,
				["region"] = index,
				["style"] = mode,
				["text"] = text ?? ""
			};
		});
	}

	// ------------------------------------------------------------------ mathcad_list_regions

	public static JsonObject ListRegions(object realWs)
	{
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			JsonArray regions = new JsonArray();
			if (SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) && itemsObj is IEnumerable items)
			{
				int index = 0;
				foreach (object item in items)
				{
					JsonObject region = new JsonObject
					{
						["index"] = index
					};
					if (item == null)
					{
						region["type"] = "unknown";
					}
					else if (McpReflect.TryGetProperty(item, "EquationSExpression", out object sexprObj))
					{
						region["type"] = "math";
						string sexpr = Convert.ToString(sexprObj) ?? "";
						region["content"] = MathExpr.RenderSExpr(sexpr);
						string head = SExprHead(sexpr);
						if (head == ":=" || head == "@GLOBAL_DEF")
						{
							region["kind"] = "definition";
						}
						else if (head == "=" || head == "@SYM_EVAL")
						{
							region["kind"] = "evaluation";
						}
						AddEquationResult(region, item, requireValue: false);
						if (head == "@SYM_EVAL")
						{
							string symText = MathExpr.ExtractSymbolicResult(sexpr);
							if (symText.Length > 0)
							{
								region["resultText"] = symText;
								if (!region.ContainsKey("value"))
								{
									region["value"] = symText;
								}
							}
						}
					}
					else if (McpReflect.TryGetProperty(item, "Document", out object docObj) || McpReflect.TryGetProperty(item, "TextRange", out _))
					{
						region["type"] = "text";
						string content = ReadText(item);
						region["content"] = content;
					}
					else
					{
						string typeName = item.GetType().Name;
						region["type"] = typeName.EndsWith("Control", StringComparison.Ordinal)
							? typeName.Substring(0, typeName.Length - 7)
							: typeName;
					}
					regions.Add(region);
					index++;
				}
			}
			return new JsonObject
			{
				["count"] = regions.Count,
				["regions"] = regions
			};
		});
	}

	private static string SExprHead(string sexpr)
	{
		if (string.IsNullOrWhiteSpace(sexpr))
		{
			return "";
		}
		string trimmed = sexpr.TrimStart();
		if (trimmed.Length > 0 && trimmed[0] == '(')
		{
			int start = 1;
			while (start < trimmed.Length && char.IsWhiteSpace(trimmed[start]))
			{
				start++;
			}
			int end = start;
			while (end < trimmed.Length && !char.IsWhiteSpace(trimmed[end]) && trimmed[end] != '(' && trimmed[end] != ')')
			{
				end++;
			}
			return trimmed.Substring(start, end - start);
		}
		return "";
	}

	private static string ReadText(object item)
	{
		try
		{
			if (SafeGet(item, "TextRange", out object range) && range != null && SafeGet(range, "Text", out object textObj))
			{
				return (Convert.ToString(textObj) ?? "").TrimEnd('\r', '\n');
			}
			if (SafeGet(item, "Document", out object document) && document is FlowDocument flow)
			{
				return new System.Windows.Documents.TextRange(flow.ContentStart, flow.ContentEnd).Text.TrimEnd('\r', '\n');
			}
		}
		catch (Exception)
		{
		}
		return "";
	}

	// ------------------------------------------------------------------ mathcad_evaluate_expression

	public static JsonObject EvaluateExpression(object app, string expression, JsonObject variables, string units)
	{
		string evalSexpr = MathExpr.ToEvaluationSExpression(expression, units);
		string unitSexpr = MathExpr.UnitsSExpression(units);
		List<string> definitions = new List<string>();
		if (variables != null)
		{
			foreach (KeyValuePair<string, JsonNode> kv in variables)
			{
				string name = kv.Key?.Trim() ?? "";
				if (!MathExpr.IsIdentifier(name))
				{
					throw new McpToolException("invalid variable name '" + name + "'");
				}
				string valueExpression = VariableExpression(kv.Value, name);
				definitions.Add(MathExpr.ToDefinitionSExpression(name, valueExpression, null));
			}
		}

		object ws = McpReflect.Invoke(app, "Open", "");
		if (ws == null)
		{
			throw new McpToolException("Open returned null for a scratch worksheet");
		}
		try
		{
			return OnUi(() =>
			{
				LiveContext ctx = ResolveLive(ws);
				foreach (string definition in definitions)
				{
					InsertMathRegion(ctx, definition, null);
				}
				object evalItem = InsertMathRegion(ctx, evalSexpr, unitSexpr);
				RecalculateAndWait(ctx);
				JsonObject result = new JsonObject();
				AddEquationResult(result, evalItem, requireValue: true, includeUnitsAlways: true);
				bool hasError = result.TryGetPropertyValue("error", out JsonNode errNode) && errNode != null && !string.IsNullOrEmpty(errNode.ToString());
				result["ok"] = !hasError;
				return result;
			});
		}
		finally
		{
			try
			{
				McpReflect.Invoke(ws, "Close", 2);
			}
			catch (Exception)
			{
			}
		}
	}

	private static string VariableExpression(JsonNode node, string name)
	{
		if (node is JsonValue value)
		{
			if (value.TryGetValue<double>(out double d))
			{
				if (!double.IsFinite(d))
				{
					throw new McpToolException("variable '" + name + "' must be finite");
				}
				return d.ToString("R", CultureInfo.InvariantCulture);
			}
			if (value.TryGetValue<long>(out long l))
			{
				return l.ToString(CultureInfo.InvariantCulture);
			}
			if (value.TryGetValue<int>(out int i))
			{
				return i.ToString(CultureInfo.InvariantCulture);
			}
			if (value.TryGetValue<bool>(out bool b))
			{
				return b ? "1" : "0";
			}
			if (value.TryGetValue<string>(out string s) && !string.IsNullOrWhiteSpace(s))
			{
				return s;
			}
		}
		throw new McpToolException("variable '" + name + "' must be a number or expression string");
	}

	// ------------------------------------------------------------------ mathcad_define_matrix / mathcad_define_range

	public static JsonObject DefineMatrix(object realWs, string name, double[][] values)
	{
		string sexpr = MathExpr.ToMatrixDefinitionSExpression(name, values);
		int rows = values.Length;
		int cols = values.Length > 0 ? values[0].Length : 0;
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			object item = InsertMathRegion(ctx, sexpr, null);
			RecalculateAndWait(ctx);
			int index = IndexOfItem(ctx.ViewModel, item);
			JsonObject result = new JsonObject
			{
				["ok"] = true,
				["name"] = name,
				["region"] = index,
				["rows"] = rows,
				["columns"] = cols
			};
			string error = ReadError(item);
			if (error.Length > 0)
			{
				result["error"] = error;
				result["ok"] = false;
			}
			return result;
		});
	}

	public static JsonObject DefineRange(object realWs, string name, string start, string end, string step)
	{
		string sexpr = MathExpr.ToRangeDefinitionSExpression(name, start, end, step);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			object item = InsertMathRegion(ctx, sexpr, null);
			RecalculateAndWait(ctx);
			int index = IndexOfItem(ctx.ViewModel, item);
			JsonObject result = new JsonObject
			{
				["ok"] = true,
				["name"] = name,
				["region"] = index
			};
			string error = ReadError(item);
			if (error.Length > 0)
			{
				result["error"] = error;
				result["ok"] = false;
			}
			return result;
		});
	}

	// ------------------------------------------------------------------ calculus / summation / limit / symbolic

	private static JsonObject InsertEvaluationRegion(LiveContext ctx, string sexpr, bool includeContent = false)
	{
		object item = InsertMathRegion(ctx, sexpr, null);
		RecalculateAndWait(ctx);
		int index = IndexOfItem(ctx.ViewModel, item);
		JsonObject result = new JsonObject
		{
			["region"] = index
		};
		AddEquationResult(result, item, requireValue: true, includeUnitsAlways: true);
		if (includeContent)
		{
			result["content"] = MathExpr.RenderSExpr(ReadBack(item));
		}
		bool hasError = result.TryGetPropertyValue("error", out JsonNode errNode) && errNode != null && !string.IsNullOrEmpty(errNode.ToString());
		result["ok"] = !hasError;
		return result;
	}

	public static JsonObject InsertDerivative(object realWs, string expression, string variable, int order)
	{
		string sexpr = MathExpr.ToDerivativeEvaluationSExpression(expression, variable, order);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return InsertEvaluationRegion(ctx, sexpr);
		});
	}

	public static JsonObject InsertIntegral(object realWs, string expression, string variable, string lower, string upper)
	{
		string sexpr = MathExpr.ToIntegralEvaluationSExpression(expression, variable, lower, upper);
		bool indefinite = string.IsNullOrWhiteSpace(lower) && string.IsNullOrWhiteSpace(upper);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return indefinite ? InsertSymbolicRegion(ctx, sexpr) : InsertEvaluationRegion(ctx, sexpr);
		});
	}

	public static JsonObject InsertSum(object realWs, string expression, string variable, string lower, string upper, bool product)
	{
		string sexpr = MathExpr.ToSumEvaluationSExpression(expression, variable, lower, upper, product);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return InsertEvaluationRegion(ctx, sexpr);
		});
	}

	private static JsonObject InsertSymbolicRegion(LiveContext ctx, string sexpr)
	{
		object item = InsertMathRegion(ctx, sexpr, null);
		RecalculateAndWait(ctx);
		int index = IndexOfItem(ctx.ViewModel, item);
		JsonObject result = new JsonObject
		{
			["region"] = index
		};
		string error = ReadError(item);
		string readBack = ReadBack(item);
		string content = MathExpr.RenderSExpr(readBack);
		if (content.Length > 0)
		{
			result["content"] = content;
		}
		FillSymbolicResult(result, readBack, error);
		return result;
	}

	private static void FillSymbolicResult(JsonObject result, string readBack, string error)
	{
		string resultText = MathExpr.ExtractSymbolicResult(readBack);
		if (error.Length > 0)
		{
			result["error"] = error;
			result["ok"] = false;
			result["value"] = null;
			result["units"] = "";
			return;
		}
		if (resultText.Length == 0)
		{
			result["error"] = "symbolic evaluation produced no result";
			result["ok"] = false;
			result["value"] = null;
			result["units"] = "";
			return;
		}
		result["resultText"] = resultText;
		string trimmedResult = resultText.Trim();
		if (trimmedResult.Length >= 2 && trimmedResult[0] == '(' && trimmedResult[trimmedResult.Length - 1] == ')')
		{
			trimmedResult = trimmedResult.Substring(1, trimmedResult.Length - 2).Trim();
		}
		if (double.TryParse(trimmedResult, NumberStyles.Float, CultureInfo.InvariantCulture, out double numeric) && double.IsFinite(numeric))
		{
			result["value"] = numeric;
		}
		else
		{
			result["value"] = resultText;
		}
		result["units"] = "";
		result["ok"] = true;
	}

	public static JsonObject InsertLimit(object realWs, string expression, string variable, string approach, string side)
	{
		string sexpr = MathExpr.ToLimitEvaluationSExpression(expression, variable, approach, side);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return InsertSymbolicRegion(ctx, sexpr);
		});
	}

	public static JsonObject Symbolic(object realWs, string expression, IList<string> keywords)
	{
		string sexpr = MathExpr.ToSymbolicEvaluationSExpression(expression, keywords);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return InsertSymbolicRegion(ctx, sexpr);
		});
	}

	// ------------------------------------------------------------------ mathcad_insert_raw

	public static JsonObject InsertRaw(object realWs, string sexpr)
	{
		string trimmed = MathExpr.ValidateRawSExpression(sexpr);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			object item = InsertMathRegion(ctx, trimmed, null);
			RecalculateAndWait(ctx);
			string readBack = ReadBack(item);
			string rawError = ReadError(item);
			bool introducedPlaceholder = !trimmed.Contains("@PLACEHOLDER", StringComparison.Ordinal) &&
				readBack.Contains("@PLACEHOLDER", StringComparison.Ordinal) &&
				!readBack.StartsWith("(@SYM_EVAL", StringComparison.Ordinal);
			if (rawError.Length > 0 || introducedPlaceholder)
			{
				RemoveItem(ctx, item);
				string reason = rawError.Length > 0 ? rawError : "incomplete or malformed s-expression";
				throw new McpToolException("Mathcad rejected the raw s-expression: " + reason);
			}
			int index = IndexOfItem(ctx.ViewModel, item);
			string head = SExprHead(readBack);
			bool isEvaluation = head == "=";
			JsonObject result = new JsonObject
			{
				["region"] = index,
				["sexpr"] = readBack,
				["content"] = MathExpr.RenderSExpr(readBack)
			};
			if (head == "@SYM_EVAL")
			{
				FillSymbolicResult(result, readBack, rawError);
				return result;
			}
			AddEquationResult(result, item, requireValue: isEvaluation, includeUnitsAlways: isEvaluation);
			bool hasError = result.TryGetPropertyValue("error", out JsonNode errNode) && errNode != null && !string.IsNullOrEmpty(errNode.ToString());
			result["ok"] = !hasError;
			return result;
		});
	}

	// ------------------------------------------------------------------ mathcad_solve_block

	public static JsonObject SolveBlock(object realWs, JsonObject guesses, JsonArray constraints, JsonArray find)
	{
		List<string> guessSexprs = new List<string>();
		if (guesses == null || guesses.Count == 0)
		{
			throw new McpToolException("guesses must be a non-empty object of variable to value");
		}
		foreach (KeyValuePair<string, JsonNode> kv in guesses)
		{
			string name = kv.Key?.Trim() ?? "";
			if (!MathExpr.IsIdentifier(name))
			{
				throw new McpToolException("invalid guess variable name '" + name + "'");
			}
			string valueExpression = VariableExpression(kv.Value, name);
			guessSexprs.Add(MathExpr.ToDefinitionSExpression(name, valueExpression, null));
		}
		if (constraints == null || constraints.Count == 0)
		{
			throw new McpToolException("constraints must be a non-empty array of relation strings");
		}
		List<string> constraintSexprs = new List<string>();
		for (int i = 0; i < constraints.Count; i++)
		{
			string text = constraints[i] is JsonValue cv && cv.TryGetValue<string>(out string cs) ? cs : null;
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new McpToolException($"constraints[{i}] must be a non-empty relation string");
			}
			constraintSexprs.Add(MathExpr.ToConstraintSExpression(text));
		}
		if (find == null || find.Count == 0)
		{
			throw new McpToolException("find must be a non-empty array of variable names");
		}
		List<string> findVars = new List<string>();
		for (int i = 0; i < find.Count; i++)
		{
			string name = find[i] is JsonValue fv && fv.TryGetValue<string>(out string fs) ? fs.Trim() : null;
			if (!MathExpr.IsIdentifier(name ?? ""))
			{
				throw new McpToolException($"find[{i}] must be a variable name");
			}
			findVars.Add(name);
		}
		string solverSexpr = MathExpr.ToSolverEvaluationSExpression("find", findVars);

		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			EnsureContentActive(ctx.ViewModel);
			Point point = NextInsertionPoint(ctx.ViewModel);
			McpReflect.SetProperty(ctx.ViewModel, "InsertionPoint", point);
			object sb = McpReflect.Invoke(ctx.ViewModel, "CreateSolveBlockControl");
			if (sb == null)
			{
				throw new McpToolException("Mathcad did not create a solve block");
			}
			List<object> created = new List<object>();
			double gridStep = GetGridStep(ctx.ViewModel);
			try
			{
				foreach (string guessSexpr in guessSexprs)
				{
					McpReflect.SetProperty(sb, "InsertionPoint", NextContainerPoint(sb, gridStep));
					created.Add(CreateChildEquation(ctx, sb, guessSexpr));
				}
				foreach (string constraintSexpr in constraintSexprs)
				{
					McpReflect.SetProperty(sb, "InsertionPoint", NextContainerPoint(sb, gridStep));
					created.Add(CreateChildEquation(ctx, sb, constraintSexpr));
				}
				McpReflect.SetProperty(sb, "InsertionPoint", NextContainerPoint(sb, gridStep));
				object solverItem = CreateChildEquation(ctx, sb, solverSexpr);
				created.Add(solverItem);
				McpReflect.Invoke(sb, "Commit");
				RecalculateAndWait(ctx);
				try
				{
					McpReflect.Invoke(sb, "UpdateLayout");
				}
				catch (Exception)
				{
				}
				JsonObject result = new JsonObject();
				AddEquationResult(result, solverItem, requireValue: true, includeUnitsAlways: false);
				string error = "";
				if (result.TryGetPropertyValue("error", out JsonNode errNode) && errNode != null)
				{
					error = errNode.ToString();
				}
				if (error.Length > 0)
				{
					throw new McpToolException("solve block failed: " + error);
				}
				JsonObject values = new JsonObject();
				List<double> flat = new List<double>();
				if (result.TryGetPropertyValue("value", out JsonNode valueNode) && valueNode != null)
				{
					FlattenNumbers(valueNode, flat);
					result["resultText"] = string.Join(", ", flat.Select(v => v.ToString("R", CultureInfo.InvariantCulture)));
				}
				if (flat.Count >= findVars.Count)
				{
					for (int i = 0; i < findVars.Count; i++)
					{
						values[findVars[i]] = JsonValue.Create(flat[i]);
					}
					result["values"] = values;
				}
				else if (findVars.Count == 1 && flat.Count == 1)
				{
					values[findVars[0]] = JsonValue.Create(flat[0]);
					result["values"] = values;
				}
				else
				{
					throw new McpToolException("solve block returned " + flat.Count + " values for " + findVars.Count + " unknowns");
				}
				result["ok"] = true;
				ClearActiveItem(ctx);
				return result;
			}
			catch
			{
				RemoveChildItems(sb, created);
				DeleteTopLevelItem(ctx, sb);
				throw;
			}
		});
	}

	private static object CreateChildEquation(LiveContext ctx, object sb, string sexpr)
	{
		// ActiveItem is the solve block, so WorksheetViewModel.CreateNewEquation routes here.
		object item = McpReflect.Invoke(ctx.ViewModel, "CreateNewEquation", sexpr);
		if (item == null)
		{
			throw new McpToolException("Mathcad did not create a solve block equation");
		}
		string readBack = ReadBack(item);
		if (IsEmptyReadBack(readBack))
		{
			try
			{
				McpReflect.Invoke(sb, "RemoveItem", item);
			}
			catch (Exception)
			{
			}
			throw new McpToolException("Mathcad rejected a solve block expression");
		}
		try
		{
			McpReflect.Invoke(item, "Commit");
		}
		catch (Exception)
		{
		}
		return item;
	}

	private static void RemoveChildItems(object sb, List<object> children)
	{
		foreach (object child in children)
		{
			try
			{
				McpReflect.Invoke(sb, "RemoveItem", child);
			}
			catch (Exception)
			{
			}
		}
	}

	private static void DeleteTopLevelItem(LiveContext ctx, object item)
	{
		try
		{
			if (SafeGet(ctx.ViewModel, "ActiveItem", out object active) && ReferenceEquals(active, item))
			{
				McpReflect.Invoke(ctx.ViewModel, "DeleteActiveItem");
			}
			else if (SafeGet(ctx.ViewModel, "ActiveSection", out object section) && section != null)
			{
				McpReflect.SetProperty(section, "ActiveItem", item);
				McpReflect.Invoke(ctx.ViewModel, "DeleteActiveItem");
			}
		}
		catch (Exception)
		{
		}
		ClearActiveItem(ctx);
	}

	private static void ClearActiveItem(LiveContext ctx)
	{
		try
		{
			if (SafeGet(ctx.ViewModel, "ActiveSection", out object section) && section != null)
			{
				McpReflect.SetProperty(section, "ActiveItem", null);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void FlattenNumbers(JsonNode node, List<double> flat)
	{
		if (node is JsonArray array)
		{
			foreach (JsonNode child in array)
			{
				FlattenNumbers(child, flat);
			}
			return;
		}
		if (node is JsonValue value && value.TryGetValue<double>(out double d))
		{
			flat.Add(d);
		}
	}

	// ------------------------------------------------------------------ result reading

	private static void AddEquationResult(JsonObject target, object item, bool requireValue, bool includeUnitsAlways = false)
	{
		string error = ReadError(item);
		string xml = ReadResultXml(item);
		bool hasValue = false;
		JsonNode valueNode = null;
		string units = "";
		ParseResultXml(xml, out hasValue, out valueNode, out units);
		if (units.Length == 0 && SafeGet(item, "ResultScalingSExpression", out object scalingObj) && scalingObj is string scaling && scaling.Length > 0)
		{
			string scalingText = MathExpr.RenderSExpr(scaling).Trim();
			if (scalingText.Length > 0 && !scalingText.StartsWith("@", StringComparison.Ordinal))
			{
				units = scalingText.Replace(" ", "");
			}
		}
		if (hasValue)
		{
			target["value"] = valueNode;
		}
		if (includeUnitsAlways || units.Length > 0)
		{
			target["units"] = units;
		}
		if (error.Length > 0)
		{
			target["error"] = error;
		}
		else if (requireValue && !hasValue)
		{
			target["error"] = "no result (evaluation region produced no value)";
		}
		if (requireValue && !hasValue)
		{
			target["value"] = null;
			if (!target.ContainsKey("units") || includeUnitsAlways)
			{
				target["units"] = units ?? "";
			}
		}
	}

	private static string ReadError(object item)
	{
		string code = "";
		string text = "";
		int count = 0;
		try
		{
			if (SafeGet(item, "ErrorCode", out object codeObj) && codeObj != null)
			{
				code = Convert.ToString(codeObj, CultureInfo.InvariantCulture) ?? "";
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (SafeGet(item, "ErrorCount", out object countObj) && countObj != null)
			{
				count = Convert.ToInt32(countObj, CultureInfo.InvariantCulture);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (SafeGet(item, "ErrorText", out object textObj) && textObj != null)
			{
				text = Convert.ToString(textObj, CultureInfo.InvariantCulture) ?? "";
			}
		}
		catch (Exception)
		{
		}
		text = text.Trim();
		code = code.Trim();
		if (text.Length > 0 && text != "null")
		{
			return text;
		}
		if (code.Length > 0)
		{
			return code;
		}
		if (count > 0)
		{
			return "calculation error";
		}
		return "";
	}

	private static string ReadResultXml(object item)
	{
		try
		{
			if (SafeGet(item, "EngineResult", out object engineResult) && engineResult != null &&
				SafeGet(engineResult, "ResultXml", out object xmlObj) && xmlObj is string xml)
			{
				return xml;
			}
		}
		catch (Exception)
		{
		}
		return "";
	}

	private static void ParseResultXml(string xml, out bool hasValue, out JsonNode valueNode, out string units)
	{
		hasValue = false;
		valueNode = null;
		units = "";
		if (string.IsNullOrWhiteSpace(xml))
		{
			return;
		}
		try
		{
			XElement root = XElement.Parse("<r xmlns:ml=\"http://schemas.mathsoft.com/math50\" xmlns:u=\"http://schemas.mathsoft.com/units10\">" + xml + "</r>");
			XElement value = root.Elements().FirstOrDefault();
			if (value == null)
			{
				return;
			}
			if (value.Name.LocalName == "unitedValue")
			{
				XElement inner = value.Elements().FirstOrDefault(e => e.Name.LocalName != "unitMonomial");
				if (inner == null)
				{
					return;
				}
				if (!TryReadResultValue(inner, out valueNode))
				{
					return;
				}
				hasValue = true;
				units = ReadUnits(value);
				return;
			}
			if (TryReadResultValue(value, out valueNode))
			{
				hasValue = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool TryReadResultValue(XElement element, out JsonNode value)
	{
		value = null;
		if (element == null)
		{
			return false;
		}
		string name = element.Name.LocalName;
		if (name == "symResult" || name == "result")
		{
			XElement inner = element.Elements().FirstOrDefault();
			return inner != null && TryReadResultValue(inner, out value);
		}
		if (name == "matrix" || name == "vector")
		{
			return TryReadMatrix(element, out value);
		}
		return TryReadScalar(element, out value);
	}

	private static bool TryReadMatrix(XElement element, out JsonNode value)
	{
		value = null;
		List<XElement> cells = element.Elements().Where(e => e.Name.LocalName != "display" && e.Name.LocalName != "unitMonomial").ToList();
		string name = element.Name.LocalName;
		int rows = ReadIntAttribute(element, "rows", 0);
		int cols = ReadIntAttribute(element, "cols", 0);
		if (name == "vector")
		{
			rows = 1;
			cols = ReadIntAttribute(element, "size", cells.Count);
		}
		if (rows <= 0)
		{
			rows = 1;
		}
		if (cols <= 0)
		{
			cols = cells.Count;
		}
		if (rows <= 0 || cols <= 0 || (long)rows * cols > MaxResultMatrixElements || cells.Count < rows * cols)
		{
			return false;
		}
		XElement[,] grid = new XElement[rows, cols];
		// worksheet math XML stores matrix elements column-major; the node reader swaps them back.
		for (int r = 0; r < rows; r++)
		{
			for (int c = 0; c < cols; c++)
			{
				grid[r, c] = cells[c * rows + r];
			}
		}
		JsonArray result = new JsonArray();
		for (int r = 0; r < rows; r++)
		{
			JsonArray row = new JsonArray();
			for (int c = 0; c < cols; c++)
			{
				if (!TryReadResultValue(grid[r, c], out JsonNode cell))
				{
					cell = null;
				}
				row.Add(cell);
			}
			result.Add(row);
		}
		value = result;
		return true;
	}

	private static int ReadIntAttribute(XElement element, string name, int fallback)
	{
		string raw = (string)element.Attribute(name);
		if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		return fallback;
	}

	private const int MaxResultMatrixElements = 100000;

	private static bool TryReadScalar(XElement element, out JsonNode value)
	{
		value = null;
		string text = element.Value?.Trim() ?? "";
		switch (element.Name.LocalName)
		{
		case "real":
		case "integer":
			if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
			{
				value = double.IsFinite(d) ? JsonValue.Create(d) : JsonValue.Create(text);
				return true;
			}
			return false;
		case "str":
		case "string":
			value = JsonValue.Create(text);
			return true;
		case "complex":
		{
			string reText = element.Elements().FirstOrDefault(e => e.Name.LocalName == "real")?.Value;
			string imText = element.Elements().FirstOrDefault(e => e.Name.LocalName == "imag")?.Value;
			double re = 0, im = 0;
			double.TryParse(reText, NumberStyles.Float, CultureInfo.InvariantCulture, out re);
			double.TryParse(imText, NumberStyles.Float, CultureInfo.InvariantCulture, out im);
			value = JsonValue.Create((im >= 0 ? re + "+" : re + "-") + Math.Abs(im).ToString("R", CultureInfo.InvariantCulture) + "i");
			return true;
		}
		case "placeholder":
			return false;
		default:
			if (text.Length > 0)
			{
				value = JsonValue.Create(text);
				return true;
			}
			return false;
		}
	}

	private static string ReadUnits(XElement unitedValue)
	{
		List<string> numerator = new List<string>();
		List<string> denominator = new List<string>();
		foreach (XElement reference in unitedValue.Descendants().Where(e => e.Name.LocalName == "unitReference"))
		{
			string name = (string)reference.Attribute("unit") ?? "";
			if (name.Length == 0)
			{
				continue;
			}
			int num = 1;
			int den = 1;
			int.TryParse((string)reference.Attribute("power-numerator") ?? "1", NumberStyles.Integer, CultureInfo.InvariantCulture, out num);
			int.TryParse((string)reference.Attribute("power-denominator") ?? "1", NumberStyles.Integer, CultureInfo.InvariantCulture, out den);
			if (den <= 0)
			{
				den = 1;
			}
			if (num == 0)
			{
				continue;
			}
			bool negative = num < 0;
			int absNum = Math.Abs(num);
			string power = "";
			if (absNum != den)
			{
				power = den == 1 ? "^" + absNum.ToString(CultureInfo.InvariantCulture)
					: "^(" + absNum.ToString(CultureInfo.InvariantCulture) + "/" + den.ToString(CultureInfo.InvariantCulture) + ")";
			}
			else if (absNum != 1)
			{
				power = "^" + absNum.ToString(CultureInfo.InvariantCulture);
			}
			List<string> target = negative ? denominator : numerator;
			target.Add(name + power);
		}
		if (numerator.Count == 0 && denominator.Count == 0)
		{
			return "";
		}
		string top = numerator.Count == 0 ? "1" : string.Join("*", numerator);
		if (denominator.Count == 0)
		{
			return top;
		}
		string bottom = denominator.Count == 1 ? denominator[0] : "(" + string.Join("*", denominator) + ")";
		return top + "/" + bottom;
	}

	// ------------------------------------------------------------------ helpers

	private static string ReadBack(object item)
	{
		try
		{
			return Convert.ToString(McpReflect.GetProperty(item, "EquationSExpression")) ?? "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	private static bool IsEmptyReadBack(string readBack)
	{
		string trimmed = (readBack ?? "").Trim();
		return trimmed.Length == 0 || trimmed == "@PLACEHOLDER" || trimmed == "(@PLACEHOLDER)";
	}

	private static bool SafeGet(object target, string name, out object value)
	{
		try
		{
			return McpReflect.TryGetProperty(target, name, out value);
		}
		catch (Exception)
		{
			value = null;
			return false;
		}
	}

	private static bool GetBool(object target, string name, bool fallback)
	{
		if (!SafeGet(target, name, out object value) || value == null)
		{
			return fallback;
		}
		try
		{
			return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			return fallback;
		}
	}
}
