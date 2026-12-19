using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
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

	/// <summary>Rendered width of an item in DIPs; 0 when unreadable.</summary>
	private static double GetItemWidth(object item)
	{
		if (item is FrameworkElement element)
		{
			if (double.IsFinite(element.ActualWidth) && element.ActualWidth > 0)
			{
				return element.ActualWidth;
			}
			if (double.IsFinite(element.DesiredSize.Width) && element.DesiredSize.Width > 0)
			{
				return element.DesiredSize.Width;
			}
			if (double.IsFinite(element.Width) && element.Width > 0)
			{
				return element.Width;
			}
		}
		return 0.0;
	}

	/// <summary>
	/// Insertion point for a new top-level region: the caller's explicit at (worksheet DIPs) verbatim,
	/// otherwise the default left-column append point below the existing regions.  An explicit at that
	/// falls inside an existing region is rejected (validateAt false skips the check, for internal stacking).
	/// </summary>
	private static Point ChooseInsertionPoint(object viewModel, Point? at, bool validateAt = true)
	{
		if (at.HasValue && validateAt)
		{
			ValidateFreePoint(viewModel, at.Value, null, "at");
		}
		return at ?? NextInsertionPoint(viewModel);
	}

	/// <summary>
	/// Throws when point lies inside the bounds [x, x+width) x [y, y+height) of an existing top-level
	/// region (excludeItem is skipped; regions with an unreadable location or size are ignored).
	/// </summary>
	private static void ValidateFreePoint(object viewModel, Point point, object excludeItem, string targetWord)
	{
		if (!SafeGet(viewModel, "WorksheetItems", out object itemsObj) || itemsObj is not IEnumerable items)
		{
			return;
		}
		int index = -1;
		foreach (object item in items)
		{
			index++;
			if (item == null || ReferenceEquals(item, excludeItem))
			{
				continue;
			}
			if (!TryGetItemLocation(viewModel, item, out Point location))
			{
				continue;
			}
			double width = GetItemWidth(item);
			double height = GetItemHeight(item);
			if (!(width > 0 && height > 0))
			{
				continue;
			}
			if (point.X >= location.X && point.X < location.X + width && point.Y >= location.Y && point.Y < location.Y + height)
			{
				throw new McpToolException(
					targetWord + " position (" + FormatCoord(point.X) + ", " + FormatCoord(point.Y) + ") overlaps region " + index +
					" (" + RegionSnippet(item) + ")",
					new JsonObject
					{
						["hint"] = "pick a free position (see mathcad_list_regions at/size/layout) or omit at to append below"
					});
			}
		}
	}

	private static string FormatCoord(double value)
	{
		return value.ToString("0.##", CultureInfo.InvariantCulture);
	}

	/// <summary>Short (~30 chars) description of a region for error messages: rendered content, else type name.</summary>
	private static string RegionSnippet(object item)
	{
		string text = null;
		try
		{
			text = RegionContent(item);
		}
		catch (Exception)
		{
		}
		text = (text ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text.Length == 0)
		{
			string typeName = item?.GetType().Name ?? "region";
			text = typeName.EndsWith("Control", StringComparison.Ordinal) && typeName.Length > 7
				? typeName.Substring(0, typeName.Length - 7)
				: typeName;
		}
		return text.Length > 30 ? text.Substring(0, 27) + "..." : text;
	}

	/// <summary>Locations of the current top-level items (unreadable locations are skipped), for ReportShifts.</summary>
	private static List<(object item, Point location)> SnapshotLocations(object viewModel)
	{
		List<(object item, Point location)> snapshot = new List<(object item, Point location)>();
		try
		{
			if (SafeGet(viewModel, "WorksheetItems", out object itemsObj) && itemsObj is IEnumerable items)
			{
				foreach (object item in items)
				{
					if (item != null && TryGetItemLocation(viewModel, item, out Point location))
					{
						snapshot.Add((item, location));
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return snapshot;
	}

	/// <summary>
	/// Adds shifted [{index, from, to}] + a warning to result for snapshot items (still on the sheet)
	/// whose location moved by more than 0.5 DIP.  Nothing is added when no region moved.
	/// </summary>
	private static void ReportShifts(object viewModel, List<(object item, Point location)> before, JsonObject result)
	{
		if (before == null || before.Count == 0 || result == null)
		{
			return;
		}
		try
		{
			JsonArray shifted = new JsonArray();
			foreach ((object item, Point from) in before)
			{
				int current = IndexOfItem(viewModel, item);
				if (current < 0 || !TryGetItemLocation(viewModel, item, out Point to))
				{
					continue;
				}
				if (Math.Abs(to.X - from.X) <= 0.5 && Math.Abs(to.Y - from.Y) <= 0.5)
				{
					continue;
				}
				shifted.Add(new JsonObject
				{
					["index"] = current,
					["from"] = new JsonObject
					{
						["x"] = from.X,
						["y"] = from.Y
					},
					["to"] = new JsonObject
					{
						["x"] = to.X,
						["y"] = to.Y
					}
				});
			}
			if (shifted.Count == 0)
			{
				return;
			}
			int count = shifted.Count;
			result["shifted"] = shifted;
			AppendWarnings(result, new JsonArray(JsonValue.Create("inserting shifted " + count + " existing region(s); see shifted")));
		}
		catch (Exception)
		{
		}
	}

	/// <summary>Reads an item's worksheet location; false when Mathcad cannot report it.</summary>
	private static bool TryGetItemLocation(object viewModel, object item, out Point location)
	{
		location = default;
		if (item == null)
		{
			return false;
		}
		try
		{
			object raw = McpReflect.Invoke(viewModel, "GetWorksheetSectionItemLocation", item);
			if (raw is Point p && double.IsFinite(p.X) && double.IsFinite(p.Y))
			{
				location = p;
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	/// <summary>Mutable placement cursor for stacking several inserts at one explicit X (solve_block with at).</summary>
	private sealed class PlacementCursor
	{
		public Point Next;

		public PlacementCursor(Point start)
		{
			Next = start;
		}
	}

	/// <summary>
	/// Moves the cursor one grid step below item (at the cursor's X).  Items that are no longer on
	/// the worksheet (rolled back / removed) leave the cursor unchanged.
	/// </summary>
	private static void AdvanceCursor(LiveContext ctx, PlacementCursor cursor, object item)
	{
		if (cursor == null || item == null || IndexOfItem(ctx.ViewModel, item) < 0)
		{
			return;
		}
		double gridStep = Math.Max(GetGridStep(ctx.ViewModel), 12.0);
		double height = GetItemHeight(item);
		double top = TryGetItemLocation(ctx.ViewModel, item, out Point location) ? location.Y : cursor.Next.Y;
		cursor.Next = new Point(cursor.Next.X, Math.Max(cursor.Next.Y, top + height + gridStep));
	}

	private static object InsertMathRegion(LiveContext ctx, string sexpr, string scalingSexpr, Point? at = null, bool validateAt = true)
	{
		EnsureContentActive(ctx.ViewModel);
		Point point = ChooseInsertionPoint(ctx.ViewModel, at, validateAt);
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

	public static JsonObject Define(object realWs, string name, string expression, string units, Point? at = null)
	{
		string sexpr = MathExpr.ToDefinitionSExpression(name, expression, units);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			object item = InsertMathRegion(ctx, sexpr, null, at);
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
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	public static JsonObject Evaluate(object realWs, string expression, string units, Point? at = null)
	{
		string sexpr = MathExpr.ToEvaluationSExpression(expression, units);
		string unitSexpr = MathExpr.UnitsSExpression(units);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			JsonObject result = EvaluateCore(ctx, expression, sexpr, unitSexpr, at);
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	private static JsonObject EvaluateCore(LiveContext ctx, string expression, string sexpr, string unitSexpr, Point? at = null)
	{
		return EvaluateCore(ctx, expression, sexpr, unitSexpr, out object _, at);
	}

	private static JsonObject EvaluateCore(LiveContext ctx, string expression, string sexpr, string unitSexpr, out object item, Point? at = null,
		bool validateAt = true)
	{
		item = InsertMathRegion(ctx, sexpr, unitSexpr, at, validateAt);
		JsonObject recalcFailure = RecalculateOrRollBack(ctx, item);
		if (recalcFailure != null)
		{
			return recalcFailure;
		}
		int index = IndexOfItem(ctx.ViewModel, item);
		JsonObject result = new JsonObject
		{
			["region"] = index
		};
		AddEquationResult(result, item, requireValue: true, includeUnitsAlways: true);
		FinishEvaluation(ctx, result, item, expression, null, null);
		return result;
	}

	// ------------------------------------------------------------------ failed evaluations: hint + rollback

	private static readonly HashSet<string> BuiltinNames = new HashSet<string>(StringComparer.Ordinal)
	{
		"pi", "π", "e", "i", "j", "g", "∞", "inf", "ORIGIN", "TOL", "CTOL", "PRNCOLWIDTH", "PRNPRECISION",
		"sin", "cos", "tan", "cot", "sec", "csc", "asin", "acos", "atan", "atan2", "acot", "asec", "acsc",
		"sinh", "cosh", "tanh", "coth", "sech", "csch", "asinh", "acosh", "atanh", "acoth",
		"exp", "ln", "log", "sqrt", "abs", "floor", "ceil", "round", "trunc", "mod", "sign", "signum",
		"max", "min", "mean", "median", "stdev", "Stdev", "var", "Var", "length", "rows", "cols", "last",
		"Re", "Im", "arg", "csgn", "if", "root", "polyroots", "find", "minerr", "maximize", "minimize",
		"identity", "augment", "stack", "submatrix", "transpose", "linspace", "logspace", "sum", "norm",
		"m", "cm", "mm", "km", "s", "min", "hr", "kg", "gm", "N", "kN", "Pa", "kPa", "MPa", "J", "W", "kW",
		"A", "V", "K", "Hz", "deg", "rad", "L", "ft", "in", "yd", "mi", "lb", "lbf", "psi", "atm", "bar"
	};

	private static bool HasError(JsonObject result)
	{
		return result.TryGetPropertyValue("error", out JsonNode errNode) && errNode != null && !string.IsNullOrEmpty(errNode.ToString());
	}

	/// <summary>
	/// Sets ok from the error state; on failure adds an undefined-identifier hint and
	/// removes the failed region so no error region is left on the worksheet.
	/// </summary>
	private static void FinishEvaluation(LiveContext ctx, JsonObject result, object item, string hintExpression, IEnumerable<string> localNames, string derivativeVariable)
	{
		bool hasError = HasError(result);
		result["ok"] = !hasError;
		if (!hasError)
		{
			return;
		}
		AddUndefinedHint(ctx, result, hintExpression, localNames, derivativeVariable);
		RollBackRegion(ctx, result, item);
	}

	/// <summary>Same as FinishEvaluation for results whose ok flag is already set (symbolic regions).</summary>
	private static void FinishSymbolic(LiveContext ctx, JsonObject result, object item, string hintExpression, IEnumerable<string> localNames)
	{
		bool ok = result.TryGetPropertyValue("ok", out JsonNode okNode) && okNode is JsonValue okValue && okValue.TryGetValue<bool>(out bool okFlag) && okFlag;
		if (ok && !HasError(result))
		{
			return;
		}
		result["ok"] = false;
		AddUndefinedHint(ctx, result, hintExpression, localNames, null);
		RollBackRegion(ctx, result, item);
	}

	private static void RollBackRegion(LiveContext ctx, JsonObject result, object item)
	{
		if (item == null)
		{
			return;
		}
		DeleteTopLevelItem(ctx, item);
		if (IndexOfItem(ctx.ViewModel, item) < 0)
		{
			result["region"] = -1;
			result["rolledBack"] = true;
		}
		else
		{
			result["rolledBack"] = false;
		}
	}

	/// <summary>
	/// Recalculates after an evaluation region was inserted.  On failure (e.g. timeout) the
	/// region is rolled back and a structured ok:false payload is returned instead of throwing;
	/// returns null when the recalculation succeeded.
	/// </summary>
	private static JsonObject RecalculateOrRollBack(LiveContext ctx, object item)
	{
		try
		{
			RecalculateAndWait(ctx);
			return null;
		}
		catch (McpToolException ex)
		{
			JsonObject failure = FailurePayload(ex.Message);
			failure["region"] = IndexOfItem(ctx.ViewModel, item);
			RollBackRegion(ctx, failure, item);
			return failure;
		}
	}

	/// <summary>
	/// Structured failure payload for the evaluation tools when no region was left on the
	/// worksheet: {ok:false, error, value:null, units:"", region:-1, rolledBack:false}.
	/// </summary>
	internal static JsonObject FailurePayload(string error)
	{
		return new JsonObject
		{
			["ok"] = false,
			["error"] = string.IsNullOrEmpty(error) ? "evaluation failed" : error,
			["value"] = null,
			["units"] = "",
			["region"] = -1,
			["rolledBack"] = false
		};
	}

	private static void AddUndefinedHint(LiveContext ctx, JsonObject result, string expression, IEnumerable<string> localNames, string derivativeVariable)
	{
		try
		{
			string error = result.TryGetPropertyValue("error", out JsonNode errNode) && errNode != null ? errNode.ToString() : "";
			if (error.IndexOf("undefined", StringComparison.OrdinalIgnoreCase) < 0 &&
				error.IndexOf("not defined", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return;
			}
			CollectWorksheetDefinitions(ctx, out HashSet<string> variables, out HashSet<string> functions);
			HashSet<string> local = new HashSet<string>(localNames ?? Enumerable.Empty<string>(), StringComparer.Ordinal);
			List<string> candidates = new List<string>();
			foreach (string name in MathExpr.ExtractIdentifiers(expression))
			{
				if (variables.Contains(name) || functions.Contains(name) || BuiltinNames.Contains(name) || local.Contains(name))
				{
					continue;
				}
				candidates.Add(name);
			}
			string variable = (derivativeVariable ?? "").Trim();
			if (variable.Length > 0 && !variables.Contains(variable) && !candidates.Contains(variable))
			{
				candidates.Add(variable);
			}
			List<string> parts = new List<string>();
			if (candidates.Count > 0)
			{
				parts.Add("undefined identifier: " + string.Join(", ", candidates));
			}
			if (variable.Length > 0)
			{
				parts.Add("the differentiation variable " + variable + " must already be defined on the worksheet (e.g. mathcad_define " + variable + " := 1 first)");
			}
			if (parts.Count > 0)
			{
				result["hint"] = string.Join("; ", parts);
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// Top-level worksheet definitions: plain variable definitions (:= / @GLOBAL_DEF with an
	/// identifier or (@LABEL VARIABLE name) LHS) and function definitions (@FUNCTION name ...).
	/// </summary>
	private static void CollectWorksheetDefinitions(LiveContext ctx, out HashSet<string> variables, out HashSet<string> functions)
	{
		variables = new HashSet<string>(StringComparer.Ordinal);
		functions = new HashSet<string>(StringComparer.Ordinal);
		if (!SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) || itemsObj is not IEnumerable items)
		{
			return;
		}
		foreach (object item in items)
		{
			if (item == null || !SafeGet(item, "EquationSExpression", out object sexprObj))
			{
				continue;
			}
			string sexpr = Convert.ToString(sexprObj) ?? "";
			string name = MathExpr.DefinitionName(sexpr, out bool isFunction);
			if (string.IsNullOrEmpty(name))
			{
				continue;
			}
			if (isFunction)
			{
				functions.Add(name);
			}
			else
			{
				variables.Add(name);
			}
		}
	}

	/// <summary>
	/// Unknowns of solve blocks that are in error (same detection as MarkStaleBindings in
	/// list_regions: status "error" + solver identifiers after the solver function).
	/// </summary>
	private static HashSet<string> StaleSolveUnknowns(LiveContext ctx)
	{
		HashSet<string> unknowns = new HashSet<string>(StringComparer.Ordinal);
		if (!SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) || itemsObj is not IEnumerable items)
		{
			return unknowns;
		}
		int index = 0;
		foreach (object item in items)
		{
			try
			{
				if (item != null && item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal))
				{
					JsonObject region = new JsonObject
					{
						["index"] = index
					};
					DescribeSolveBlock(region, item, ctx);
					string solverText = region["status"]?.ToString() == "error" ? region["solver"]?.ToString() ?? "" : "";
					if (solverText.Length > 0)
					{
						unknowns.UnionWith(MathExpr.ExtractIdentifiers(solverText).Skip(1));
					}
				}
			}
			catch (Exception)
			{
			}
			index++;
		}
		return unknowns;
	}

	/// <summary>
	/// Current (post-delete) 0-based indices of solve-block regions whose solver unknowns (identifiers after
	/// the solver function, same parsing as StaleSolveUnknowns) include name, regardless of block status.
	/// Empty when name still has a top-level variable definition (it is then not unbound).
	/// </summary>
	private static List<int> SolveBlocksWithUnknown(LiveContext ctx, string name)
	{
		List<int> indices = new List<int>();
		if (string.IsNullOrEmpty(name) || !SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) || itemsObj is not IEnumerable items)
		{
			return indices;
		}
		try
		{
			CollectWorksheetDefinitions(ctx, out HashSet<string> variables, out HashSet<string> _);
			if (variables.Contains(name))
			{
				return indices;
			}
		}
		catch (Exception)
		{
		}
		int index = 0;
		foreach (object item in items)
		{
			try
			{
				if (item != null && item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal))
				{
					JsonObject region = new JsonObject
					{
						["index"] = index
					};
					DescribeSolveBlock(region, item, ctx);
					string solverText = region["solver"]?.ToString() ?? "";
					if (solverText.Length > 0 && MathExpr.ExtractIdentifiers(solverText).Skip(1).Contains(name, StringComparer.Ordinal))
					{
						indices.Add(index);
					}
				}
			}
			catch (Exception)
			{
			}
			index++;
		}
		return indices;
	}

	/// <summary>
	/// Hint for a delete_region name miss: the worksheet's defined names (sorted, capped); variables
	/// that are unknowns of a solve block in error are annotated " (stale)" as in list_regions.
	/// </summary>
	private static string DefinedNamesHint(LiveContext ctx)
	{
		const int maxNames = 20;
		try
		{
			CollectWorksheetDefinitions(ctx, out HashSet<string> variables, out HashSet<string> functions);
			List<string> names = variables.Union(functions).OrderBy(n => n, StringComparer.Ordinal).ToList();
			if (names.Count > 0)
			{
				HashSet<string> stale = new HashSet<string>(StringComparer.Ordinal);
				try
				{
					stale = StaleSolveUnknowns(ctx);
				}
				catch (Exception)
				{
				}
				string list = string.Join(", ", names.Take(maxNames)
					.Select(n => variables.Contains(n) && stale.Contains(n) ? n + " (stale)" : n));
				return "defined names on this worksheet: " + list + (names.Count > maxNames ? ", ..." : "");
			}
		}
		catch (Exception)
		{
		}
		return "the worksheet has no definitions; see mathcad_list_regions";
	}

	// ------------------------------------------------------------------ mathcad_insert_text

	public static JsonObject InsertText(object realWs, string text, string style, Point? at = null)
	{
		string mode = string.IsNullOrWhiteSpace(style) ? "textbox" : style.Trim().ToLowerInvariant();
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			bool isBlock = mode == "block" || mode == "paragraph";
			if (!isBlock && mode != "textbox" && mode != "text")
			{
				throw new McpToolException("style must be textbox, block or paragraph");
			}
			if (isBlock && at.HasValue)
			{
				throw new McpToolException("style block/paragraph is a full-width flow region and does not accept at; omit at or use style textbox");
			}
			EnsureContentActive(ctx.ViewModel);
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			Point point = ChooseInsertionPoint(ctx.ViewModel, at);
			McpReflect.SetProperty(ctx.ViewModel, "InsertionPoint", point);
			object item;
			try
			{
				item = isBlock
					? McpReflect.Invoke(ctx.ViewModel, "CreateTextBlockControl", text ?? "")
					: McpReflect.Invoke(ctx.ViewModel, "CreateTextboxControl", text ?? "");
			}
			catch (Exception ex) when (ex is not McpToolException)
			{
				throw new McpToolException("Mathcad could not create the text region at (" + FormatCoord(point.X) + ", " + FormatCoord(point.Y) +
					"); the position may overlap another region");
			}
			if (item == null)
			{
				throw new McpToolException("Mathcad did not create a text region");
			}
			int index = IndexOfItem(ctx.ViewModel, item);
			JsonObject result = new JsonObject
			{
				["ok"] = true,
				["region"] = index,
				["style"] = mode,
				["text"] = text ?? ""
			};
			if (TryGetItemLocation(ctx.ViewModel, item, out Point actual))
			{
				result["at"] = new JsonObject
				{
					["x"] = actual.X,
					["y"] = actual.Y
				};
			}
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	// ------------------------------------------------------------------ mathcad_delete_region

	public static JsonObject DeleteRegion(object realWs, int? index, string name = null, string content = null)
	{
		ValidateRegionSelector(index, name, content, out string nameKey, out string contentKey);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			List<object> items = TopLevelItems(ctx);
			int before = items.Count;
			object target = ResolveTopLevelRegion(ctx, items, index, nameKey, contentKey, out int targetIndex);
			if (target == null)
			{
				throw new McpToolException("region " + targetIndex + " cannot be deleted");
			}
			string deletedDefinition = DefinitionNameOf(target);
			DeleteTopLevelItem(ctx, target);
			int after = 0;
			if (SafeGet(ctx.ViewModel, "WorksheetItems", out object afterObj) && afterObj is IEnumerable afterItems)
			{
				after = afterItems.Cast<object>().Count();
			}
			if (after >= before || IndexOfItem(ctx.ViewModel, target) >= 0)
			{
				throw new McpToolException("Mathcad did not delete region " + targetIndex);
			}
			// Recalculate first so the reference warning below reflects post-deletion error states.
			try
			{
				RecalculateAndWait(ctx);
			}
			catch (McpToolException)
			{
			}
			JsonObject deleteResult = new JsonObject
			{
				["ok"] = true,
				["deleted"] = targetIndex,
				["count"] = after
			};
			if (!string.IsNullOrEmpty(deletedDefinition))
			{
				List<int> referencing = RegionsReferencingName(ctx, deletedDefinition);
				if (referencing.Count > 0)
				{
					deleteResult["warnings"] = new JsonArray(JsonValue.Create(
						"deleted definition '" + deletedDefinition + "' (was region " + targetIndex + "); still referenced by region(s) " +
						string.Join(", ", referencing) + " (indices after this deletion)"));
				}
				// A solve block that still lists the deleted name as an unknown is now orphaned from its binding.
				List<int> orphanBlocks = SolveBlocksWithUnknown(ctx, deletedDefinition);
				if (orphanBlocks.Count > 0)
				{
					if (deleteResult["warnings"] is not JsonArray warnings)
					{
						warnings = new JsonArray();
						deleteResult["warnings"] = warnings;
					}
					foreach (int blockIndex in orphanBlocks)
					{
						warnings.Add(JsonValue.Create("solve block region " + blockIndex + " still exists; " + deletedDefinition +
							" is now unbound (delete it with mathcad_delete_region index " + blockIndex + ")"));
					}
				}
			}
			return deleteResult;
		});
	}

	/// <summary>
	/// Shared index/name/content selector validation (delete_region, move_region): at most one selector;
	/// name/content must be non-empty after trimming.  Outputs the trimmed keys (null when absent).
	/// </summary>
	private static void ValidateRegionSelector(int? index, string name, string content, out string nameKey, out string contentKey)
	{
		int selectors = (index.HasValue ? 1 : 0) + (name != null ? 1 : 0) + (content != null ? 1 : 0);
		if (selectors > 1)
		{
			throw new McpToolException("pass only one of index, name or content");
		}
		nameKey = name?.Trim();
		contentKey = content?.Trim();
		if (nameKey != null && nameKey.Length == 0)
		{
			throw new McpToolException("name must be a non-empty string");
		}
		if (contentKey != null && contentKey.Length == 0)
		{
			throw new McpToolException("content must be a non-empty string");
		}
	}

	/// <summary>Snapshot of the worksheet's top-level items (empty when unreadable).</summary>
	private static List<object> TopLevelItems(LiveContext ctx)
	{
		List<object> items = new List<object>();
		if (SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) && itemsObj is IEnumerable enumerable)
		{
			items.AddRange(enumerable.Cast<object>());
		}
		return items;
	}

	/// <summary>
	/// Resolves the top-level region selected by name / content / index, or the active item when no
	/// selector is given.  Zero or multiple matches throw structured McpToolExceptions (hint, candidates).
	/// The returned item may be null when the WorksheetItems entry itself is null.
	/// </summary>
	private static object ResolveTopLevelRegion(LiveContext ctx, List<object> items, int? index, string nameKey, string contentKey, out int targetIndex)
	{
		int before = items.Count;
		object target;
		if (nameKey != null || contentKey != null)
		{
			bool byName = nameKey != null;
			string key = byName ? nameKey : contentKey;
			List<int> matches = new List<int>();
			for (int i = 0; i < items.Count; i++)
			{
				if (byName ? RegionDefinesName(items[i], key) : string.Equals(RegionContent(items[i])?.Trim(), key, StringComparison.Ordinal))
				{
					matches.Add(i);
				}
			}
			string label = byName ? "name" : "content";
			if (matches.Count == 0)
			{
				string hint = byName
					? DefinedNamesHint(ctx)
					: "content must equal the trimmed exact content shown by mathcad_list_regions (reopened sheets may re-canonicalize, e.g. 1.8E-05 -> 1.8 * 10 ^ -5)";
				throw new McpToolException("no region matches " + label + " '" + key + "'", new JsonObject
				{
					["hint"] = hint
				});
			}
			if (matches.Count > 1)
			{
				matches.Sort();
				JsonArray candidates = new JsonArray();
				foreach (int m in matches)
				{
					candidates.Add(m);
				}
				throw new McpToolException(label + " '" + key + "' is ambiguous: regions " + string.Join(", ", matches) + " match", new JsonObject
				{
					["hint"] = "use index instead (matching region indices: " + string.Join(", ", matches) + ")",
					["candidates"] = candidates
				});
			}
			targetIndex = matches[0];
			target = items[targetIndex];
		}
		else if (index.HasValue)
		{
			targetIndex = index.Value;
			if (targetIndex < 0 || targetIndex >= before)
			{
				throw new McpToolException(before == 0
					? "worksheet has no regions"
					: "index " + targetIndex + " is out of range (0.." + (before - 1) + ")", new JsonObject
				{
					["hint"] = "use mathcad_list_regions to see the current region indices"
				});
			}
			target = items[targetIndex];
		}
		else
		{
			object active = null;
			if (SafeGet(ctx.ViewModel, "ActiveItem", out object vmActive) && vmActive != null)
			{
				active = vmActive;
			}
			else if (SafeGet(ctx.ViewModel, "ActiveSection", out object section) && section != null &&
				SafeGet(section, "ActiveItem", out object sectionActive) && sectionActive != null)
			{
				active = sectionActive;
			}
			if (active == null)
			{
				throw new McpToolException("no active region; pass index, name or content (see mathcad_list_regions)");
			}
			targetIndex = items.FindIndex(o => ReferenceEquals(o, active));
			if (targetIndex < 0)
			{
				throw new McpToolException("the active item is not a top-level region; pass index (see mathcad_list_regions)");
			}
			target = active;
		}
		return target;
	}

	// ------------------------------------------------------------------ mathcad_move_region

	/// <summary>
	/// Moves one top-level region (selected like DeleteRegion) to at (absolute top-left, worksheet DIPs)
	/// or by (relative offset in DIPs).  Exactly one of at / by must be given.
	/// </summary>
	public static JsonObject MoveRegion(object realWs, int? index, string name, string content, Point? at, Vector? by)
	{
		ValidateRegionSelector(index, name, content, out string nameKey, out string contentKey);
		if (at.HasValue == by.HasValue)
		{
			throw new McpToolException("pass exactly one of at:{x,y} or by:{dx,dy}");
		}
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			EnsureContentActive(ctx.ViewModel);
			List<object> items = TopLevelItems(ctx);
			object target = ResolveTopLevelRegion(ctx, items, index, nameKey, contentKey, out int targetIndex);
			if (target == null)
			{
				throw new McpToolException("region " + targetIndex + " cannot be moved");
			}
			if (!TryGetItemLocation(ctx.ViewModel, target, out Point origin))
			{
				throw new McpToolException("cannot read the location of region " + targetIndex);
			}
			Point point = at ?? new Point(origin.X + by.Value.X, origin.Y + by.Value.Y);
			if (!double.IsFinite(point.X) || !double.IsFinite(point.Y) || point.X < 0 || point.Y < 0)
			{
				throw new McpToolException("resulting position must be >= 0");
			}
			ValidateFreePoint(ctx.ViewModel, point, target, "target");
			McpReflect.Invoke(ctx.ViewModel, "MoveItem", target, point);
			string calcWarning = null;
			try
			{
				RecalculateAndWait(ctx);
			}
			catch (McpToolException ex)
			{
				calcWarning = ex.Message;
			}
			Point final = TryGetItemLocation(ctx.ViewModel, target, out Point readFinal) ? readFinal : point;
			int finalIndex = IndexOfItem(ctx.ViewModel, target);
			JsonObject result = new JsonObject
			{
				["ok"] = true,
				["index"] = finalIndex >= 0 ? finalIndex : targetIndex,
				["from"] = new JsonObject
				{
					["x"] = origin.X,
					["y"] = origin.Y
				},
				["at"] = new JsonObject
				{
					["x"] = final.X,
					["y"] = final.Y
				}
			};
			string error = "";
			try
			{
				error = ReadError(target) ?? "";
			}
			catch (Exception)
			{
			}
			if (error.Length > 0)
			{
				result["status"] = "error";
				result["error"] = error;
			}
			if (calcWarning != null)
			{
				result["warnings"] = new JsonArray(JsonValue.Create(calcWarning));
			}
			return result;
		});
	}

	/// <summary>Name defined by a top-level math definition region (variable or function name); null otherwise.</summary>
	private static string DefinitionNameOf(object item)
	{
		if (item == null || item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal) ||
			!SafeGet(item, "EquationSExpression", out object sexprObj))
		{
			return null;
		}
		try
		{
			return MathExpr.DefinitionName(Convert.ToString(sexprObj) ?? "", out bool _);
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// Current (post-delete) 0-based indices of top-level regions whose s-expression uses name as a
	/// standalone identifier.  Math regions and solve-block children are scanned; text is not.
	/// A region that redefines name only counts when name also appears beyond its own LHS.
	/// Call after recalculation: only regions now in an error state (math region error / solve
	/// block status error) are returned, so names that still resolve (built-in units such as C) are not.
	/// </summary>
	private static List<int> RegionsReferencingName(LiveContext ctx, string name)
	{
		List<int> indices = new List<int>();
		if (!SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) || itemsObj is not IEnumerable items)
		{
			return indices;
		}
		Regex pattern = new Regex("(?<![\\w'.])" + Regex.Escape(name) + "(?![\\w'.])", RegexOptions.CultureInvariant);
		int index = 0;
		foreach (object item in items)
		{
			try
			{
				if (item != null && item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal))
				{
					if (SafeGet(item, "WhiteboardItems", out object childObj) && childObj is IEnumerable children &&
						children.Cast<object>().Any(child => child != null && pattern.IsMatch(ReadBack(child) ?? "")))
					{
						JsonObject state = new JsonObject();
						DescribeSolveBlock(state, item, null);
						if (state["status"]?.ToString() == "error")
						{
							indices.Add(index);
						}
					}
				}
				else if (SafeGet(item, "EquationSExpression", out object sexprObj))
				{
					string sexpr = Convert.ToString(sexprObj) ?? "";
					int uses = pattern.Matches(sexpr).Count;
					if (string.Equals(MathExpr.DefinitionName(sexpr, out bool _), name, StringComparison.Ordinal))
					{
						uses--;
					}
					if (uses > 0)
					{
						JsonObject state = new JsonObject();
						AddEquationResult(state, item, requireValue: false);
						if (HasError(state))
						{
							indices.Add(index);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			index++;
		}
		return indices;
	}

	/// <summary>
	/// True for a math definition region whose defined variable (DefinedVariableName) or
	/// rendered LHS (text before :=, e.g. f(x)) equals name.
	/// </summary>
	private static bool RegionDefinesName(object item, string name)
	{
		if (item == null || item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal) ||
			!McpReflect.TryGetProperty(item, "EquationSExpression", out object sexprObj))
		{
			return false;
		}
		string sexpr = Convert.ToString(sexprObj) ?? "";
		string head = SExprHead(sexpr);
		if (head != ":=" && head != "@GLOBAL_DEF")
		{
			return false;
		}
		if (string.Equals(MathExpr.DefinedVariableName(sexpr), name, StringComparison.Ordinal))
		{
			return true;
		}
		string rendered = MathExpr.RenderSExpr(sexpr);
		int assign = rendered.IndexOf(":=", StringComparison.Ordinal);
		return assign > 0 && string.Equals(rendered.Substring(0, assign).Trim(), name, StringComparison.Ordinal);
	}

	/// <summary>Rendered region content exactly as mathcad_list_regions reports it; null when it has none.</summary>
	private static string RegionContent(object item)
	{
		if (item == null || item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal))
		{
			return null;
		}
		if (McpReflect.TryGetProperty(item, "EquationSExpression", out object sexprObj))
		{
			return MathExpr.RenderSExpr(Convert.ToString(sexprObj) ?? "");
		}
		if (McpReflect.TryGetProperty(item, "Document", out _) || McpReflect.TryGetProperty(item, "TextRange", out _))
		{
			return ReadText(item);
		}
		return null;
	}

	// ------------------------------------------------------------------ mathcad_list_regions

	public static JsonObject ListRegions(object realWs)
	{
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			JsonArray regions = new JsonArray();
			// Top-level variable definitions (name -> rendered RHS + numeric value when it is a plain
			// number), used to report solve-block binding provenance after the scan.
			Dictionary<string, List<(double? value, string text)>> definitions = new Dictionary<string, List<(double? value, string text)>>(StringComparer.Ordinal);
			List<JsonObject> solveBlocks = new List<JsonObject>();
			// Top-level variable definition regions by defined name, used to flag values bound by a broken solve block.
			List<(string name, JsonObject region)> definitionRegions = new List<(string name, JsonObject region)>();
			// Every math region with its defined name (null for evaluations) and the text whose identifiers
			// it references, used to propagate stale markers downstream of a broken solve block.
			List<(JsonObject region, string definedName, string refText)> mathRegions = new List<(JsonObject region, string definedName, string refText)>();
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
					else if (item.GetType().Name.Contains("SolveBlock", StringComparison.Ordinal))
					{
						DescribeSolveBlock(region, item, ctx);
						solveBlocks.Add(region);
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
									// Same numeric rule as mathcad_symbolic: a finite number becomes a JSON number.
									string trimmedSym = symText.Trim();
									if (trimmedSym.Length >= 2 && trimmedSym[0] == '(' && trimmedSym[trimmedSym.Length - 1] == ')')
									{
										trimmedSym = trimmedSym.Substring(1, trimmedSym.Length - 2).Trim();
									}
									if (double.TryParse(trimmedSym, NumberStyles.Float, CultureInfo.InvariantCulture, out double symNumeric) && double.IsFinite(symNumeric))
									{
										region["value"] = SnapNearInteger(symNumeric);
									}
									else
									{
										region["value"] = symText;
									}
								}
							}
						}
						// A region with an error keeps any cached value, but status tells consumers not to trust it.
						region["status"] = HasError(region) ? "error" : "ok";
						if (head == ":=" || head == "@GLOBAL_DEF")
						{
							RecordDefinition(definitions, sexpr, region);
							try
							{
								string definedName = MathExpr.DefinedVariableName(sexpr);
								if (!string.IsNullOrEmpty(definedName))
								{
									definitionRegions.Add((definedName, region));
								}
							}
							catch (Exception)
							{
							}
						}
						try
						{
							string rendered = region["content"]?.ToString() ?? "";
							string regionDefines = null;
							string refText = rendered;
							if (head == ":=" || head == "@GLOBAL_DEF")
							{
								// A definition references only its right-hand side (H := ... must not reference H itself).
								regionDefines = MathExpr.DefinitionName(sexpr, out _);
								int assign = rendered.IndexOf(":=", StringComparison.Ordinal);
								refText = assign >= 0 ? rendered.Substring(assign + 2) : "";
							}
							mathRegions.Add((region, regionDefines, refText));
						}
						catch (Exception)
						{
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
					string regionType = region["type"]?.ToString() ?? "";
					if ((regionType == "math" || regionType == "text" || regionType == "solveBlock") &&
						TryGetItemLocation(ctx.ViewModel, item, out Point regionLocation))
					{
						region["at"] = new JsonObject
						{
							["x"] = regionLocation.X,
							["y"] = regionLocation.Y
						};
					}
					if (item != null)
					{
						region["size"] = new JsonObject
						{
							["width"] = GetItemWidth(item),
							["height"] = GetItemHeight(item)
						};
					}
					regions.Add(region);
					index++;
				}
			}
			// Stale definition name -> index of the broken solve block it ultimately came from.
			Dictionary<string, string> staleNames = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (JsonObject solveRegion in solveBlocks)
			{
				AddSolveProvenance(solveRegion, definitions);
				MarkStaleBindings(solveRegion, definitionRegions, staleNames);
			}
			PropagateStale(mathRegions, staleNames);
			JsonObject listResult = new JsonObject
			{
				["count"] = regions.Count,
				["regions"] = regions
			};
			JsonObject layoutInfo = DescribeLayout(ctx.ViewModel);
			if (layoutInfo != null)
			{
				listResult["layout"] = layoutInfo;
			}
			return listResult;
		});
	}

	/// <summary>
	/// Page geometry from viewModel.PageLayout (worksheet DIPs): pageBodyWidth / pageBodyHeight /
	/// gridCellSize {width,height}.  Unreadable fields are omitted; null when nothing is readable.
	/// </summary>
	private static JsonObject DescribeLayout(object viewModel)
	{
		try
		{
			if (!SafeGet(viewModel, "PageLayout", out object layout) || layout == null)
			{
				return null;
			}
			JsonObject info = new JsonObject();
			if (SafeGet(layout, "PageBodyWidth", out object widthObj) && TryToFiniteDouble(widthObj, out double bodyWidth))
			{
				info["pageBodyWidth"] = bodyWidth;
			}
			if (SafeGet(layout, "PageBodyHeight", out object heightObj) && TryToFiniteDouble(heightObj, out double bodyHeight))
			{
				info["pageBodyHeight"] = bodyHeight;
			}
			if (SafeGet(layout, "GridCellSize", out object gridObj) && gridObj is Size grid &&
				double.IsFinite(grid.Width) && double.IsFinite(grid.Height))
			{
				info["gridCellSize"] = new JsonObject
				{
					["width"] = grid.Width,
					["height"] = grid.Height
				};
			}
			return info.Count > 0 ? info : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static bool TryToFiniteDouble(object value, out double result)
	{
		result = 0;
		try
		{
			if (value == null)
			{
				return false;
			}
			result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			return double.IsFinite(result);
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <summary>
	/// Unpacks a SolveBlockControl (public GuessValues / Constraints / Solver, falling back to
	/// WhiteboardItems classified by s-expression head).  Never throws; unreadable fields are omitted.
	/// With ctx, a block in error also gets hint "undefined identifier: Ka" for guess / constraint /
	/// solver identifiers that have no worksheet definition and are not built-in.
	/// </summary>
	private static void DescribeSolveBlock(JsonObject region, object sb, LiveContext ctx)
	{
		region["type"] = "solveBlock";
		// Expressions (and the block's own guess names) used for the undefined-identifier hint.
		List<string> hintExpressions = new List<string>();
		HashSet<string> localNames = new HashSet<string>(StringComparer.Ordinal);
		try
		{
			List<object> guessItems = null;
			List<object> constraintItems = null;
			object solverItem = null;
			if (SafeGet(sb, "GuessValues", out object guessObj) && guessObj is IEnumerable guessEnum)
			{
				guessItems = guessEnum.Cast<object>().Where(o => o != null).ToList();
			}
			if (SafeGet(sb, "Constraints", out object constraintObj) && constraintObj is IEnumerable constraintEnum)
			{
				constraintItems = constraintEnum.Cast<object>().Where(o => o != null).ToList();
			}
			if (SafeGet(sb, "Solver", out object solverObj))
			{
				solverItem = solverObj;
			}
			if ((guessItems == null || constraintItems == null || solverItem == null) &&
				SafeGet(sb, "WhiteboardItems", out object childObj) && childObj is IEnumerable children)
			{
				List<object> fallbackGuesses = new List<object>();
				List<object> fallbackConstraints = new List<object>();
				object fallbackSolver = null;
				foreach (object child in children)
				{
					if (child == null)
					{
						continue;
					}
					string head = SExprHead(ReadBack(child));
					if (head == ":=" || head == "@GLOBAL_DEF")
					{
						fallbackGuesses.Add(child);
					}
					else if (head == "=")
					{
						fallbackSolver = child;
					}
					else if (head.Length > 0)
					{
						fallbackConstraints.Add(child);
					}
				}
				guessItems ??= fallbackGuesses;
				constraintItems ??= fallbackConstraints;
				solverItem ??= fallbackSolver;
			}

			if (guessItems != null)
			{
				JsonArray guesses = new JsonArray();
				foreach (object guess in guessItems)
				{
					string guessSexpr = ReadBack(guess);
					try
					{
						hintExpressions.Add(MathExpr.RenderSExpr(guessSexpr));
						string guessName = MathExpr.DefinedVariableName(guessSexpr);
						if (!string.IsNullOrEmpty(guessName))
						{
							localNames.Add(guessName);
						}
					}
					catch (Exception)
					{
					}
					JsonNode entry = DescribeGuess(guessSexpr);
					if (entry != null)
					{
						guesses.Add((JsonNode)entry);
					}
				}
				region["guesses"] = guesses;
			}
			if (constraintItems != null)
			{
				JsonArray constraints = new JsonArray();
				foreach (object constraint in constraintItems)
				{
					string text = MathExpr.RenderSExpr(ReadBack(constraint)).Trim();
					if (text.Length > 0)
					{
						constraints.Add(JsonValue.Create(text));
						hintExpressions.Add(text);
					}
				}
				region["constraints"] = constraints;
			}
			if (solverItem != null)
			{
				string solverText = MathExpr.RenderSExpr(ReadBack(solverItem)).Trim();
				if (solverText.EndsWith("=", StringComparison.Ordinal))
				{
					solverText = solverText.Substring(0, solverText.Length - 1).TrimEnd();
				}
				if (solverText.Length > 0)
				{
					region["solver"] = solverText;
					hintExpressions.Add(solverText);
				}
				JsonObject solved = new JsonObject();
				AddEquationResult(solved, solverItem, requireValue: false);
				if (solved.TryGetPropertyValue("error", out JsonNode solveErr) && solveErr != null && solveErr.ToString().Length > 0)
				{
					region["error"] = solveErr.ToString();
				}
				if (solved.TryGetPropertyValue("value", out JsonNode solvedValue) && solvedValue != null)
				{
					List<double> flat = new List<double>();
					FlattenNumbers(solvedValue, flat);
					// find(H, A): the first identifier is the solver function, the rest are the unknowns.
					List<string> unknowns = MathExpr.ExtractIdentifiers(solverText).Skip(1).ToList();
					if (unknowns.Count > 0 && flat.Count >= unknowns.Count)
					{
						JsonObject values = new JsonObject();
						for (int i = 0; i < unknowns.Count; i++)
						{
							values[unknowns[i]] = JsonValue.Create(flat[i]);
						}
						region["values"] = values;
					}
				}
			}
			if (!HasError(region))
			{
				// The solver often has no error text of its own when a constraint/guess is broken
				// (e.g. it references a deleted variable): look at the block and its children too.
				string blockError = SolveBlockChildError(sb, guessItems, constraintItems);
				if (blockError.Length > 0)
				{
					region["error"] = blockError;
				}
				else if (!region.ContainsKey("values"))
				{
					region["error"] = solverItem == null
						? "solve block has no solver (find) expression"
						: "solve block produced no values";
				}
			}
		}
		catch (Exception ex)
		{
			if (!HasError(region))
			{
				region["error"] = "could not read solve block: " + ex.Message;
			}
		}
		region["status"] = HasError(region) ? "error" : "ok";
		if (ctx != null && HasError(region))
		{
			AddSolveBlockUndefinedHint(ctx, region, hintExpressions, localNames);
		}
	}

	/// <summary>
	/// Adds hint "undefined identifier: Ka, Kb" to a solve block in error when its guess / constraint /
	/// solver expressions use identifiers with no top-level definition that are not built-in or
	/// guess names of the block (same filtering as the evaluate hints).  Omitted when none; never throws.
	/// </summary>
	private static void AddSolveBlockUndefinedHint(LiveContext ctx, JsonObject region, List<string> expressions, HashSet<string> localNames)
	{
		try
		{
			CollectWorksheetDefinitions(ctx, out HashSet<string> variables, out HashSet<string> functions);
			List<string> missing = new List<string>();
			foreach (string expression in expressions)
			{
				foreach (string name in MathExpr.ExtractIdentifiers(expression ?? ""))
				{
					if (variables.Contains(name) || functions.Contains(name) || BuiltinNames.Contains(name) ||
						localNames.Contains(name) || missing.Contains(name))
					{
						continue;
					}
					missing.Add(name);
				}
			}
			if (missing.Count > 0)
			{
				region["hint"] = "undefined identifier: " + string.Join(", ", missing);
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>First error reported by the solve block itself, a guess or a constraint; "" when none.</summary>
	private static string SolveBlockChildError(object sb, List<object> guessItems, List<object> constraintItems)
	{
		string own = ReadError(sb);
		if (own.Length > 0)
		{
			return own;
		}
		foreach ((string label, List<object> list) in new[] { ("guess", guessItems), ("constraint", constraintItems) })
		{
			if (list == null)
			{
				continue;
			}
			foreach (object child in list)
			{
				string error = ReadError(child);
				if (error.Length > 0)
				{
					string text = MathExpr.RenderSExpr(ReadBack(child)).Trim();
					return text.Length > 0 ? label + " '" + text + "': " + error : label + ": " + error;
				}
			}
		}
		return "";
	}

	/// <summary>Records a top-level variable definition (functions are ignored) for solve-block provenance.</summary>
	private static void RecordDefinition(Dictionary<string, List<(double? value, string text)>> definitions, string sexpr, JsonObject region)
	{
		try
		{
			string name = MathExpr.DefinitionName(sexpr, out bool isFunction);
			if (string.IsNullOrEmpty(name) || isFunction)
			{
				return;
			}
			string rendered = region["content"]?.ToString() ?? MathExpr.RenderSExpr(sexpr);
			int assign = rendered.IndexOf(":=", StringComparison.Ordinal);
			string text = assign >= 0 ? rendered.Substring(assign + 2).Trim() : rendered.Trim();
			double? value = null;
			if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double numeric) && double.IsFinite(numeric))
			{
				value = numeric;
			}
			else if (region["value"] is JsonValue regionValue && regionValue.TryGetValue<double>(out double evaluated) && double.IsFinite(evaluated))
			{
				value = evaluated;
			}
			if (!definitions.TryGetValue(name, out List<(double? value, string text)> list))
			{
				list = new List<(double? value, string text)>();
				definitions[name] = list;
			}
			list.Add((value, text));
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// Adds bound / skippedBindings {name: reason} / unbound (and warnings) to a solved solve-block region by
	/// comparing each solved unknown with the worksheet's top-level definition of the same name
	/// (relative tolerance 1e-9).  bound and unbound are always present (possibly empty arrays);
	/// blocks with an error get empty bound/unbound only (their values are not trusted).
	/// </summary>
	private static void AddSolveProvenance(JsonObject region, Dictionary<string, List<(double? value, string text)>> definitions)
	{
		if (HasError(region) || region["values"] is not JsonObject values || values.Count == 0)
		{
			region["bound"] = new JsonArray();
			region["unbound"] = new JsonArray();
			return;
		}
		JsonArray bound = new JsonArray();
		// name -> reason, same shape as mathcad_solve_block's skippedBindings
		JsonObject skipped = new JsonObject();
		JsonArray unbound = new JsonArray();
		JsonArray warnings = new JsonArray();
		foreach (KeyValuePair<string, JsonNode> kv in values)
		{
			if (kv.Value is not JsonValue solvedNode || !solvedNode.TryGetValue<double>(out double solved))
			{
				continue;
			}
			if (!definitions.TryGetValue(kv.Key, out List<(double? value, string text)> defs) || defs.Count == 0)
			{
				unbound.Add(JsonValue.Create(kv.Key));
				continue;
			}
			if (defs.Any(d => d.value.HasValue && NearlyEqual(d.value.Value, solved)))
			{
				bound.Add(JsonValue.Create(kv.Key));
				continue;
			}
			skipped[kv.Key] = "already defined";
			string defined = defs[defs.Count - 1].text;
			warnings.Add(JsonValue.Create("solve block solved " + kv.Key + " = " + solved.ToString("R", CultureInfo.InvariantCulture) +
				" but the worksheet defines " + kv.Key + " := " + (defined.Length > 0 ? defined : "?") + " (not bound)"));
		}
		region["bound"] = bound;
		if (skipped.Count > 0)
		{
			region["skippedBindings"] = skipped;
		}
		region["unbound"] = unbound;
		if (warnings.Count > 0)
		{
			region["warnings"] = warnings;
		}
	}

	/// <summary>
	/// For a solve block in error, marks top-level definitions of its unknowns (find(H, A) -> H, A)
	/// with stale/stale_reason/trusted:false: the block no longer solves, so whether their value matches it is unknown.
	/// </summary>
	private static void MarkStaleBindings(JsonObject solveRegion, List<(string name, JsonObject region)> definitionRegions,
		Dictionary<string, string> staleNames)
	{
		try
		{
			if (solveRegion["status"]?.ToString() != "error" || definitionRegions.Count == 0)
			{
				return;
			}
			string solverText = solveRegion["solver"]?.ToString() ?? "";
			if (solverText.Length == 0)
			{
				return;
			}
			// Same extraction as values: the first identifier is the solver function, the rest are the unknowns.
			HashSet<string> unknowns = new HashSet<string>(MathExpr.ExtractIdentifiers(solverText).Skip(1), StringComparer.Ordinal);
			if (unknowns.Count == 0)
			{
				return;
			}
			string blockIndex = solveRegion["index"]?.ToString() ?? "?";
			foreach ((string name, JsonObject region) in definitionRegions)
			{
				if (unknowns.Contains(name))
				{
					region["stale"] = true;
					region["stale_reason"] = "worksheet definition " + name + " is an unknown of solve block region " + blockIndex +
						", which is in error; its value may be stale";
					region["trusted"] = false;
					staleNames.TryAdd(name, blockIndex);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// Marks math regions downstream of stale definitions (e.g. -log(H) after H went stale) with
	/// stale/stale_reason/trusted:false, matching whole identifiers via MathExpr.ExtractIdentifiers.  Transitive:
	/// a definition that becomes stale (B := 2*H) also marks its own users.  status and any cached
	/// value are left untouched.
	/// </summary>
	private static void PropagateStale(List<(JsonObject region, string definedName, string refText)> mathRegions,
		Dictionary<string, string> staleNames)
	{
		try
		{
			if (staleNames.Count == 0 || mathRegions.Count == 0)
			{
				return;
			}
			List<List<string>> referenced = mathRegions.Select(m => MathExpr.ExtractIdentifiers(m.refText)).ToList();
			bool changed = true;
			while (changed)
			{
				changed = false;
				for (int i = 0; i < mathRegions.Count; i++)
				{
					(JsonObject region, string definedName, _) = mathRegions[i];
					if (region.ContainsKey("stale"))
					{
						continue;
					}
					string staleRef = referenced[i].FirstOrDefault(staleNames.ContainsKey);
					if (staleRef == null)
					{
						continue;
					}
					string blockIndex = staleNames[staleRef];
					region["stale"] = true;
					region["stale_reason"] = "references stale definition " + staleRef + " (solve block region " + blockIndex + " is in error)";
					region["trusted"] = false;
					if (!string.IsNullOrEmpty(definedName) && staleNames.TryAdd(definedName, blockIndex))
					{
						changed = true;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool NearlyEqual(double a, double b)
	{
		if (a == b)
		{
			return true;
		}
		return Math.Abs(a - b) <= 1e-9 * Math.Max(Math.Abs(a), Math.Abs(b));
	}

	private static JsonNode DescribeGuess(string sexpr)
	{
		string rendered = MathExpr.RenderSExpr(sexpr).Trim();
		string name = MathExpr.DefinedVariableName(sexpr);
		int assign = rendered.IndexOf(":=", StringComparison.Ordinal);
		if (string.IsNullOrEmpty(name) || assign < 0)
		{
			return rendered.Length > 0 ? JsonValue.Create(rendered) : null;
		}
		string valueText = rendered.Substring(assign + 2).Trim();
		JsonObject entry = new JsonObject
		{
			["name"] = name
		};
		if (double.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out double numeric) && double.IsFinite(numeric))
		{
			entry["value"] = numeric;
		}
		else
		{
			entry["value"] = valueText;
		}
		return entry;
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
				bool hasError = HasError(result);
				result["ok"] = !hasError;
				if (hasError)
				{
					// The scratch worksheet is discarded, so there is nothing to roll back; still hint.
					AddUndefinedHint(ctx, result, expression, null, null);
				}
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

	// ------------------------------------------------------------------ mathcad_print_preview

	/// <summary>How long PrintPreview waits for the print job to finish writing PDF + PNG pages.</summary>
	public const int PrintPreviewWaitMs = 60000;

	/// <summary>
	/// Exports the worksheet through Mathcad's own PDF export (SaveAsPdf_ForApiOnly, which under Wine
	/// goes through the XpsPrint hook) while a PNG page capture is armed, so the result is exactly the
	/// printed layout: &lt;base&gt;.pdf plus &lt;base&gt;-N.png per page.  <paramref name="baseWin"/> is a
	/// Windows path without extension (null: Z:\tmp\mathcad-preview-&lt;worksheet name&gt;);
	/// <paramref name="pages"/> (1-based, null = all) limits which PNGs are kept and returned.
	/// </summary>
	public static JsonObject PrintPreview(object realWs, string baseWin, string requestedBase, ISet<int> pages)
	{
		if (string.IsNullOrEmpty(baseWin))
		{
			string directory = System.IO.Directory.Exists("Z:\\tmp")
				? "Z:\\tmp"
				: System.IO.Path.GetTempPath().TrimEnd('\\', '/');
			baseWin = directory + "\\mathcad-preview-" + SanitizePreviewName(WorksheetNameOf(realWs));
		}
		string pdfPath = baseWin + ".pdf";

		string failure = null;
		bool saved = false;
		global::Ptc.Wine.XpsPreviewCapture.Result capture;
		try
		{
			failure = OnUi(() =>
			{
				LiveContext ctx = ResolveLive(realWs);
				try
				{
					if (System.IO.File.Exists(pdfPath))
					{
						System.IO.File.Delete(pdfPath);
					}
				}
				catch (Exception)
				{
				}
				global::Ptc.Wine.XpsPreviewCapture.Begin(baseWin);
				try
				{
					object result = McpReflect.Invoke(ctx.Document, "SaveAsPdf_ForApiOnly", pdfPath);
					if (result is bool ok && !ok)
					{
						return "SaveAsPdf_ForApiOnly returned false";
					}
				}
				catch (Exception ex)
				{
					Exception inner = ex is TargetInvocationException tie && tie.InnerException != null ? tie.InnerException : ex;
					return inner is McpToolException ? inner.Message : inner.GetType().Name + ": " + inner.Message;
				}
				return null;
			});
			saved = failure == null;
		}
		finally
		{
			// The export may return before the print job has converted the XPS; wait (off the UI
			// thread) for the capture to complete, but not after a failed export.
			if (saved)
			{
				global::Ptc.Wine.XpsPreviewCapture.WaitForCompletion(PrintPreviewWaitMs);
			}
			capture = global::Ptc.Wine.XpsPreviewCapture.End();
		}

		if (failure != null)
		{
			throw new McpToolException("print preview failed: " + failure);
		}
		if (!System.IO.File.Exists(pdfPath))
		{
			throw new McpToolException("print preview failed: no pdf was written to " + pdfPath +
				(capture != null && !string.IsNullOrEmpty(capture.Error) ? " (" + capture.Error + ")" : ""));
		}
		if (capture == null || !capture.Claimed)
		{
			throw new McpToolException("print preview failed: the PDF export did not go through the XpsPrint hook, so no page images were captured");
		}
		if (!capture.Completed)
		{
			throw new McpToolException("print preview failed: timed out after " + (PrintPreviewWaitMs / 1000) + "s waiting for the page images");
		}
		if (capture.Images.Count == 0)
		{
			throw new McpToolException("print preview failed: " + (string.IsNullOrEmpty(capture.Error) ? "no pages were rendered" : capture.Error));
		}

		JsonArray images = new JsonArray();
		JsonArray warnings = new JsonArray();
		string prefix = baseWin + "-";
		for (int i = 0; i < capture.Images.Count; i++)
		{
			(string path, int width, int height) = capture.Images[i];
			int page = i + 1;
			if (path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && path.EndsWith(".png", StringComparison.OrdinalIgnoreCase) &&
				int.TryParse(path.Substring(prefix.Length, path.Length - prefix.Length - 4), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
			{
				page = parsed;
			}
			if (pages != null && !pages.Contains(page))
			{
				try
				{
					System.IO.File.Delete(path);
				}
				catch (Exception)
				{
				}
				continue;
			}
			images.Add(new JsonObject
			{
				["page"] = page,
				["path"] = path,
				["width"] = width,
				["height"] = height
			});
		}
		if (pages != null)
		{
			foreach (int requested in pages.OrderBy(p => p))
			{
				if (requested < 1 || requested > capture.PageCount)
				{
					warnings.Add(JsonValue.Create("page " + requested + " is not in the printout (pageCount " + capture.PageCount + ")"));
				}
			}
		}
		if (!string.IsNullOrEmpty(capture.Error))
		{
			warnings.Add(JsonValue.Create(capture.Error));
		}

		JsonObject payload = new JsonObject
		{
			["ok"] = true,
			["pdf"] = pdfPath,
			["images"] = images,
			["pageCount"] = capture.PageCount,
			["dpi"] = capture.Dpi > 0 ? capture.Dpi : global::Ptc.Wine.XpsPdfPatch.ConfiguredDpi
		};
		if (!string.IsNullOrEmpty(requestedBase))
		{
			payload["requestedBase"] = requestedBase;
		}
		if (warnings.Count > 0)
		{
			payload["warnings"] = warnings;
		}
		return payload;
	}

	private static string WorksheetNameOf(object realWs)
	{
		try
		{
			return McpReflect.GetProperty(realWs, "Name")?.ToString() ?? "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	/// <summary>Worksheet name without extension, reduced to letters, digits, _ and -.</summary>
	private static string SanitizePreviewName(string name)
	{
		name = name ?? "";
		int dot = name.LastIndexOf('.');
		if (dot > 0)
		{
			name = name.Substring(0, dot);
		}
		StringBuilder sb = new StringBuilder(name.Length);
		foreach (char c in name)
		{
			if (char.IsAsciiLetterOrDigit(c) || c == '_' || c == '-')
			{
				sb.Append(c);
			}
			else if (sb.Length > 0 && sb[sb.Length - 1] != '_')
			{
				sb.Append('_');
			}
		}
		string result = sb.ToString().Trim('_');
		return result.Length > 0 ? result : "worksheet";
	}

	// ------------------------------------------------------------------ mathcad_define_matrix / mathcad_define_range

	public static JsonObject DefineMatrix(object realWs, string name, double[][] values, Point? at = null)
	{
		string sexpr = MathExpr.ToMatrixDefinitionSExpression(name, values);
		int rows = values.Length;
		int cols = values.Length > 0 ? values[0].Length : 0;
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			object item = InsertMathRegion(ctx, sexpr, null, at);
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
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	public static JsonObject DefineRange(object realWs, string name, string start, string end, string step, Point? at = null)
	{
		string sexpr = MathExpr.ToRangeDefinitionSExpression(name, start, end, step);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			object item = InsertMathRegion(ctx, sexpr, null, at);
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
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	// ------------------------------------------------------------------ calculus / summation / limit / symbolic

	/// <summary>Runs a top-level insertion and adds shifted / warnings for pre-existing regions it moved.</summary>
	private static JsonObject WithShiftReport(LiveContext ctx, Func<JsonObject> insert)
	{
		List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
		JsonObject result = insert();
		ReportShifts(ctx.ViewModel, before, result);
		return result;
	}

	private static JsonObject InsertEvaluationRegion(LiveContext ctx, string sexpr, bool includeContent = false,
		string hintExpression = null, IEnumerable<string> localNames = null, string derivativeVariable = null, Point? at = null)
	{
		object item = InsertMathRegion(ctx, sexpr, null, at);
		JsonObject recalcFailure = RecalculateOrRollBack(ctx, item);
		if (recalcFailure != null)
		{
			return recalcFailure;
		}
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
		FinishEvaluation(ctx, result, item, hintExpression, localNames, derivativeVariable);
		return result;
	}

	public static JsonObject InsertDerivative(object realWs, string expression, string variable, int order, Point? at = null)
	{
		string sexpr = MathExpr.ToDerivativeEvaluationSExpression(expression, variable, order);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return WithShiftReport(ctx, () => InsertEvaluationRegion(ctx, sexpr, hintExpression: expression, derivativeVariable: variable, at: at));
		});
	}

	public static JsonObject InsertIntegral(object realWs, string expression, string variable, string lower, string upper, Point? at = null)
	{
		string sexpr = MathExpr.ToIntegralEvaluationSExpression(expression, variable, lower, upper);
		bool indefinite = string.IsNullOrWhiteSpace(lower) && string.IsNullOrWhiteSpace(upper);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			string[] local = { (variable ?? "").Trim() };
			string hintText = JoinHintExpressions(expression, lower, upper);
			return WithShiftReport(ctx, () => indefinite
				? InsertSymbolicRegion(ctx, sexpr, hintText, local, at)
				: InsertEvaluationRegion(ctx, sexpr, hintExpression: hintText, localNames: local, at: at));
		});
	}

	public static JsonObject InsertSum(object realWs, string expression, string variable, string lower, string upper, bool product, Point? at = null)
	{
		string sexpr = MathExpr.ToSumEvaluationSExpression(expression, variable, lower, upper, product);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return WithShiftReport(ctx, () => InsertEvaluationRegion(ctx, sexpr, hintExpression: JoinHintExpressions(expression, lower, upper),
				localNames: new[] { (variable ?? "").Trim() }, at: at));
		});
	}

	/// <summary>Concatenates the user-supplied expression parts so identifiers in bounds are hinted too.</summary>
	private static string JoinHintExpressions(params string[] parts)
	{
		return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => "(" + p + ")"));
	}

	private static JsonObject InsertSymbolicRegion(LiveContext ctx, string sexpr, string hintExpression = null, IEnumerable<string> localNames = null,
		Point? at = null)
	{
		object item = InsertMathRegion(ctx, sexpr, null, at);
		JsonObject recalcFailure = RecalculateOrRollBack(ctx, item);
		if (recalcFailure != null)
		{
			return recalcFailure;
		}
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
		FinishSymbolic(ctx, result, item, hintExpression, localNames);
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
			result["value"] = SnapNearInteger(numeric);
		}
		else
		{
			result["value"] = resultText;
		}
		result["units"] = "";
		result["ok"] = true;
	}

	public static JsonObject InsertLimit(object realWs, string expression, string variable, string approach, string side, Point? at = null)
	{
		string sexpr = MathExpr.ToLimitEvaluationSExpression(expression, variable, approach, side);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return WithShiftReport(ctx, () => InsertSymbolicRegion(ctx, sexpr, JoinHintExpressions(expression, approach), new[] { (variable ?? "").Trim() }, at));
		});
	}

	public static JsonObject Symbolic(object realWs, string expression, IList<string> keywords, Point? at = null)
	{
		string sexpr = MathExpr.ToSymbolicEvaluationSExpression(expression, keywords);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			JsonObject result = InsertSymbolicRegion(ctx, sexpr, expression, null, at);
			AddSubstitutedNames(ctx, result, expression);
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	/// <summary>
	/// On a successful symbolic result, lists the expression's identifiers that are assigned
	/// variables on the worksheet (Mathcad substitutes their values): substituted [names] + note.
	/// Both fields are omitted when no defined name is referenced.
	/// </summary>
	private static void AddSubstitutedNames(LiveContext ctx, JsonObject result, string expression)
	{
		try
		{
			if (result == null || !result.TryGetPropertyValue("ok", out JsonNode okNode) ||
				okNode is not JsonValue okValue || !okValue.TryGetValue(out bool ok) || !ok)
			{
				return;
			}
			CollectWorksheetDefinitions(ctx, out HashSet<string> variables, out _);
			List<string> substituted = MathExpr.ExtractIdentifiers(expression)
				.Where(variables.Contains)
				.Distinct(StringComparer.Ordinal)
				.ToList();
			if (substituted.Count == 0)
			{
				return;
			}
			result["substituted"] = new JsonArray(substituted.Select(n => (JsonNode)JsonValue.Create(n)).ToArray());
			result["note"] = "defined name(s) substituted from the sheet: " + string.Join(", ", substituted);
		}
		catch (Exception)
		{
		}
	}

	// ------------------------------------------------------------------ mathcad_insert_raw

	public static JsonObject InsertRaw(object realWs, string sexpr, Point? at = null)
	{
		string trimmed = MathExpr.ValidateRawSExpression(sexpr);
		return OnUi(() =>
		{
			LiveContext ctx = ResolveLive(realWs);
			return WithShiftReport(ctx, () => InsertRawCore(ctx, trimmed, at));
		});
	}

	private static JsonObject InsertRawCore(LiveContext ctx, string trimmed, Point? at)
	{
		object item = InsertMathRegion(ctx, trimmed, null, at);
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
	}

	// ------------------------------------------------------------------ mathcad_solve_block

	public static JsonObject SolveBlock(object realWs, JsonObject guesses, JsonArray constraints, JsonArray find, bool bind = true, IList<string> post = null,
		string onConflict = "error", bool postInsert = true, Point? at = null)
	{
		string conflictMode = string.IsNullOrWhiteSpace(onConflict) ? "error" : onConflict.Trim().ToLowerInvariant();
		if (conflictMode != "error" && conflictMode != "skip")
		{
			throw new McpToolException("on_conflict must be \"error\" or \"skip\"");
		}
		List<string> guessSexprs = new List<string>();
		List<string> guessNames = new List<string>();
		// Finite positive numeric guesses, to warn when the solver lands on a negative root.
		Dictionary<string, double> positiveGuesses = new Dictionary<string, double>(StringComparer.Ordinal);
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
			guessNames.Add(name);
			if (TryNumericGuess(kv.Value, out double guessNumber) && double.IsFinite(guessNumber) && guessNumber > 0)
			{
				positiveGuesses[name] = guessNumber;
			}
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
			// Names already defined at top level would not be bound from this solve (post would
			// then see the stale definition): fail up front unless the caller opted into skip.
			CollectWorksheetDefinitions(ctx, out HashSet<string> existing, out HashSet<string> _);
			List<string> conflicts = guessNames.Concat(findVars).Distinct(StringComparer.Ordinal).Where(existing.Contains).ToList();
			if (conflicts.Count > 0 && conflictMode == "error" && bind)
			{
				// Nothing has been created yet; the client sees {ok:false, error, tool, conflicts:[...], hint}.
				JsonArray conflictArray = new JsonArray();
				foreach (string conflict in conflicts)
				{
					conflictArray.Add(JsonValue.Create(conflict));
				}
				throw new McpToolException("solve_block: variable(s) already defined on the worksheet: " + string.Join(", ", conflicts), new JsonObject
					{
						["conflicts"] = conflictArray,
						["hint"] = "pass on_conflict:\"skip\" to bind only the rest"
					});
			}
			EnsureContentActive(ctx.ViewModel);
			// Regions present before the block; shifts are reported only for these (not for regions this call creates).
			List<(object item, Point location)> before = SnapshotLocations(ctx.ViewModel);
			Point point = ChooseInsertionPoint(ctx.ViewModel, at);
			McpReflect.SetProperty(ctx.ViewModel, "InsertionPoint", point);
			object sb = McpReflect.Invoke(ctx.ViewModel, "CreateSolveBlockControl");
			if (sb == null)
			{
				throw new McpToolException("Mathcad did not create a solve block");
			}
			List<object> created = new List<object>();
			double gridStep = GetGridStep(ctx.ViewModel);
			JsonObject result;
			List<KeyValuePair<string, double>> solved = new List<KeyValuePair<string, double>>();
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
				result = new JsonObject();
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
						solved.Add(new KeyValuePair<string, double>(findVars[i], flat[i]));
					}
					result["values"] = values;
				}
				else if (findVars.Count == 1 && flat.Count == 1)
				{
					values[findVars[0]] = JsonValue.Create(flat[0]);
					solved.Add(new KeyValuePair<string, double>(findVars[0], flat[0]));
					result["values"] = values;
				}
				else
				{
					throw new McpToolException("solve block returned " + flat.Count + " values for " + findVars.Count + " unknowns");
				}
				// Stable shape: value is always a flat array of numbers in find order (values is the name map).
				JsonArray valueArray = new JsonArray();
				foreach (KeyValuePair<string, double> kv in solved)
				{
					valueArray.Add(JsonValue.Create(kv.Value));
				}
				result["value"] = valueArray;
				result["ok"] = true;
				result["region"] = IndexOfItem(ctx.ViewModel, sb);
				// Leave the solve block: with it active, CreateNewEquation would route into it.
				ClearActiveItem(ctx);
			}
			catch
			{
				RemoveChildItems(sb, created);
				DeleteTopLevelItem(ctx, sb);
				throw;
			}

			// The solve block itself succeeded; binding / post problems are reported per item.
			// With an explicit at, bindings and post evaluations stack directly below the block at the same X.
			PlacementCursor cursor = null;
			if (at.HasValue)
			{
				Point blockLocation = TryGetItemLocation(ctx.ViewModel, sb, out Point readLocation) ? readLocation : at.Value;
				cursor = new PlacementCursor(new Point(blockLocation.X, blockLocation.Y + GetItemHeight(sb) + Math.Max(gridStep, 12.0)));
			}
			JsonArray signWarnings = NegativeRootWarnings(solved, positiveGuesses);
			// Names actually bound (x := value inserted after the block); solved values stay in values/value.
			JsonArray bound = new JsonArray();
			result["bound"] = bound;
			// Find names with no top-level definition after the call (same shape as list_regions unbound); always present.
			JsonArray unbound = new JsonArray();
			if (!bind)
			{
				foreach (string name in findVars.Distinct(StringComparer.Ordinal).Where(n => !existing.Contains(n)))
				{
					unbound.Add(JsonValue.Create(name));
				}
				result["unbound"] = unbound;
				AppendWarnings(result, signWarnings);
				ReportShifts(ctx.ViewModel, before, result);
				return result;
			}
			JsonObject skipped = BindSolveResults(ctx, solved, bound, cursor);
			if (skipped.Count > 0)
			{
				result["skippedBindings"] = skipped;
			}
			HashSet<string> boundNames = new HashSet<string>(bound.Select(b => b?.ToString() ?? ""), StringComparer.Ordinal);
			HashSet<string> definedAfter = existing;
			try
			{
				CollectWorksheetDefinitions(ctx, out definedAfter, out HashSet<string> _);
			}
			catch (Exception)
			{
			}
			foreach (string name in findVars.Distinct(StringComparer.Ordinal))
			{
				if (!boundNames.Contains(name) && !skipped.ContainsKey(name) && !definedAfter.Contains(name))
				{
					unbound.Add(JsonValue.Create(name));
				}
			}
			result["unbound"] = unbound;
			if (post != null && post.Count > 0)
			{
				JsonArray warnings = new JsonArray();
				AddSkippedPostWarnings(warnings, post, skipped);
				int regionsBefore = CountTopLevelItems(ctx);
				JsonArray postResults = EvaluatePostExpressions(ctx, post, postInsert, cursor);
				AddUsedSkippedBindings(postResults, skipped);
				result["post"] = postResults;
				if (!postInsert)
				{
					int left = CountTopLevelItems(ctx) - regionsBefore;
					if (left != 0)
					{
						warnings.Add(JsonValue.Create("post_insert:false could not remove " + left + " temporary post region(s)"));
					}
				}
				if (warnings.Count > 0)
				{
					result["warnings"] = warnings;
				}
			}
			AppendWarnings(result, signWarnings);
			ReportShifts(ctx.ViewModel, before, result);
			return result;
		});
	}

	/// <summary>Numeric value of a guess given as a JSON number or a plain numeric string; false otherwise.</summary>
	private static bool TryNumericGuess(JsonNode node, out double value)
	{
		value = 0;
		if (node is not JsonValue jv)
		{
			return false;
		}
		if (jv.TryGetValue<double>(out value))
		{
			return true;
		}
		return jv.TryGetValue<string>(out string text) && text != null &&
			double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
	}

	/// <summary>
	/// Warnings for find variables whose guess was a finite positive number but whose solved value is negative.
	/// </summary>
	private static JsonArray NegativeRootWarnings(List<KeyValuePair<string, double>> solved, Dictionary<string, double> positiveGuesses)
	{
		JsonArray warnings = new JsonArray();
		foreach (KeyValuePair<string, double> kv in solved)
		{
			if (kv.Value < 0 && positiveGuesses.TryGetValue(kv.Key, out double guess))
			{
				warnings.Add(JsonValue.Create("solved " + kv.Key + " = " + kv.Value.ToString("R", CultureInfo.InvariantCulture) +
					" is negative (initial guess was " + guess.ToString("R", CultureInfo.InvariantCulture) +
					"); add a constraint such as " + kv.Key + " > 0 for a positive root"));
			}
		}
		return warnings;
	}

	/// <summary>Appends extra warnings to result.warnings, creating the array when missing and keeping existing entries.</summary>
	private static void AppendWarnings(JsonObject result, JsonArray extra)
	{
		if (extra == null || extra.Count == 0)
		{
			return;
		}
		if (result["warnings"] is not JsonArray warnings)
		{
			warnings = new JsonArray();
			result["warnings"] = warnings;
		}
		foreach (JsonNode node in extra.ToList())
		{
			extra.Remove(node);
			warnings.Add(node);
		}
	}

	/// <summary>
	/// Warns when a post expression references a find variable that was not bound from this
	/// solve (pre-existing definition, non-finite value or failed bind), so post would see
	/// the stale/undefined value rather than the solved one.
	/// </summary>
	private static void AddSkippedPostWarnings(JsonArray warnings, IList<string> post, JsonObject skipped)
	{
		if (skipped == null || skipped.Count == 0)
		{
			return;
		}
		foreach (string expression in post)
		{
			foreach (string name in MathExpr.ExtractIdentifiers(expression))
			{
				if (!skipped.TryGetPropertyValue(name, out JsonNode reasonNode))
				{
					continue;
				}
				string reason = reasonNode?.ToString() ?? "";
				string text = reason == "already defined"
					? "post expression '" + expression + "' uses '" + name + "', which was already defined and was not bound from this solve"
					: "post expression '" + expression + "' uses '" + name + "', which was not bound from this solve (" + reason + ")";
				warnings.Add(JsonValue.Create(text));
			}
		}
	}

	/// <summary>
	/// Adds usedSkippedBindings:[names] to each post item whose expression references a
	/// skippedBindings name (same rule as the top-level warnings).
	/// </summary>
	private static void AddUsedSkippedBindings(JsonArray postResults, JsonObject skipped)
	{
		if (postResults == null || skipped == null || skipped.Count == 0)
		{
			return;
		}
		foreach (JsonNode node in postResults)
		{
			if (node is not JsonObject entry)
			{
				continue;
			}
			string expression = entry["expression"]?.ToString() ?? "";
			JsonArray used = new JsonArray();
			foreach (string name in MathExpr.ExtractIdentifiers(expression))
			{
				if (skipped.ContainsKey(name))
				{
					used.Add(JsonValue.Create(name));
				}
			}
			if (used.Count > 0)
			{
				entry["usedSkippedBindings"] = used;
			}
		}
	}

	private static int CountTopLevelItems(LiveContext ctx)
	{
		if (SafeGet(ctx.ViewModel, "WorksheetItems", out object itemsObj) && itemsObj is IEnumerable items)
		{
			return items.Cast<object>().Count();
		}
		return 0;
	}

	/// <summary>
	/// Writes each solved find variable back onto the worksheet as name := value, after the
	/// solve block.  Names that already have a top-level variable definition are skipped.
	/// bound receives the names actually bound (array, same shape as list_regions solveBlock bound).
	/// </summary>
	private static JsonObject BindSolveResults(LiveContext ctx, List<KeyValuePair<string, double>> solved, JsonArray bound,
		PlacementCursor cursor = null)
	{
		JsonObject skipped = new JsonObject();
		CollectWorksheetDefinitions(ctx, out HashSet<string> defined, out HashSet<string> _);
		List<(string name, double value, object item)> inserted = new List<(string, double, object)>();
		foreach (KeyValuePair<string, double> kv in solved)
		{
			if (defined.Contains(kv.Key))
			{
				skipped[kv.Key] = "already defined";
				continue;
			}
			if (!double.IsFinite(kv.Value))
			{
				skipped[kv.Key] = "non-finite value";
				continue;
			}
			try
			{
				string valueText = kv.Value.ToString("R", CultureInfo.InvariantCulture);
				// Stacked cursor points below the block are internal placement: not subject to the at overlap check.
				object item = InsertMathRegion(ctx, MathExpr.ToDefinitionSExpression(kv.Key, valueText, null), null, cursor?.Next, validateAt: false);
				AdvanceCursor(ctx, cursor, item);
				inserted.Add((kv.Key, kv.Value, item));
				defined.Add(kv.Key);
			}
			catch (Exception ex)
			{
				skipped[kv.Key] = "bind failed: " + ex.Message;
			}
		}
		if (inserted.Count == 0)
		{
			return skipped;
		}
		try
		{
			RecalculateAndWait(ctx);
		}
		catch (McpToolException ex)
		{
			foreach ((string name, double value, object item) in inserted)
			{
				bound.Add(JsonValue.Create(name));
			}
			skipped["_recalculate"] = ex.Message;
			return skipped;
		}
		foreach ((string name, double value, object item) in inserted)
		{
			string error = ReadError(item);
			if (error.Length > 0)
			{
				DeleteTopLevelItem(ctx, item);
				skipped[name] = "bind failed: " + error;
				continue;
			}
			bound.Add(JsonValue.Create(name));
		}
		return skipped;
	}

	/// <summary>
	/// Evaluates each post expression on the worksheet like mathcad_evaluate.  Failures are
	/// reported inside the item (and the failed region is rolled back), never thrown.
	/// With keepRegions false (post_insert:false) each successful evaluation region is deleted
	/// again after its result is read, and the item reports region -1.
	/// </summary>
	private static JsonArray EvaluatePostExpressions(LiveContext ctx, IList<string> post, bool keepRegions = true,
		PlacementCursor cursor = null)
	{
		JsonArray items = new JsonArray();
		foreach (string expression in post)
		{
			JsonObject entry = new JsonObject
			{
				["expression"] = expression ?? ""
			};
			object evalItem = null;
			try
			{
				string sexpr = MathExpr.ToEvaluationSExpression(expression, null);
				JsonObject evaluated = EvaluateCore(ctx, expression, sexpr, "", out evalItem, cursor?.Next, validateAt: false);
				bool ok = !HasError(evaluated);
				entry["ok"] = ok;
				if (ok && evaluated.TryGetPropertyValue("value", out JsonNode valueNode) && valueNode != null)
				{
					entry["value"] = valueNode.DeepClone();
					entry["resultText"] = valueNode is JsonValue scalar && scalar.TryGetValue<double>(out double d)
						? d.ToString("R", CultureInfo.InvariantCulture)
						: valueNode is JsonValue text && text.TryGetValue<string>(out string s) ? s : valueNode.ToJsonString();
				}
				if (evaluated.TryGetPropertyValue("units", out JsonNode unitsNode) && unitsNode != null && unitsNode.ToString().Length > 0)
				{
					entry["units"] = unitsNode.ToString();
				}
				if (!ok)
				{
					entry["value"] = null;
					entry["error"] = evaluated["error"]?.ToString() ?? "evaluation failed";
					if (evaluated.TryGetPropertyValue("hint", out JsonNode hintNode) && hintNode != null)
					{
						entry["hint"] = hintNode.ToString();
					}
					entry["region"] = evaluated.TryGetPropertyValue("region", out JsonNode failedRegion) && failedRegion != null
						? failedRegion.DeepClone()
						: JsonValue.Create(-1);
					entry["rolledBack"] = evaluated.TryGetPropertyValue("rolledBack", out JsonNode rolledNode) && rolledNode != null
						? rolledNode.DeepClone()
						: JsonValue.Create(false);
				}
				else if (!keepRegions)
				{
					// Preview: the value has been read, drop the temporary evaluation region.
					DeleteTopLevelItem(ctx, evalItem);
					int stillAt = IndexOfItem(ctx.ViewModel, evalItem);
					entry["region"] = stillAt;
					entry["removed"] = stillAt < 0;
				}
				else if (evaluated.TryGetPropertyValue("region", out JsonNode regionNode) && regionNode != null)
				{
					entry["region"] = regionNode.DeepClone();
				}
			}
			catch (Exception ex)
			{
				entry["ok"] = false;
				entry["value"] = null;
				entry["error"] = ex.Message;
				entry["region"] = -1;
				entry["rolledBack"] = false;
			}
			// Only regions still on the sheet (not rolled back / removed previews) move the cursor.
			AdvanceCursor(ctx, cursor, evalItem);
			items.Add(entry);
		}
		return items;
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
			flat.Add(SnapNearInteger(d));
		}
	}

	/// <summary>
	/// Snaps floating-point fuzz on near-integer numeric results (12.000000000000014 -> 12):
	/// a finite v with |v - round(v)| &lt;= 1e-9 * max(1, |v|) becomes round(v); anything else
	/// (non-finite or outside tolerance) is returned unchanged. Applied to emitted JSON numbers
	/// only, never to resultText.
	/// </summary>
	internal static double SnapNearInteger(double v)
	{
		if (!double.IsFinite(v))
		{
			return v;
		}
		double rounded = Math.Round(v);
		if (Math.Abs(v - rounded) > 1e-9 * Math.Max(1, Math.Abs(v)))
		{
			return v;
		}
		return rounded == 0 ? 0.0 : rounded; // no "-0" in JSON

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
				value = double.IsFinite(d) ? JsonValue.Create(SnapNearInteger(d)) : JsonValue.Create(text);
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
			re = SnapNearInteger(re);
			im = SnapNearInteger(im);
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
