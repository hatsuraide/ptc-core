using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace Ptc.Core.Mcp;

internal sealed class McpToolException : Exception
{
	public McpToolException(string message)
		: base(message)
	{
	}
}

/// <summary>
/// MCP tool catalog and handlers.  Names, arguments and JSON result shapes
/// match the standalone mathcad-mcp server for every automation method the
/// in-process real subject exposes.
/// </summary>
internal static class McpTools
{
	private const uint WM_CLOSE = 0x0010;

	private static readonly Dictionary<string, int> ReadonlyOptions = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
	{
		["FileLocationHistoryDisabled"] = 0,
		["OperationsWithEnabledStateGeneration"] = 1,
		["RequestToUpdateInputsEnabled"] = 2,
		["CaseInsensitiveAliasComparisonEnabled"] = 3
	};

	private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PostMessageW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(IntPtr hwnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern int GetWindowTextLengthW(IntPtr hwnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern int GetWindowTextW(IntPtr hwnd, System.Text.StringBuilder text, int maxCount);

	// ------------------------------------------------------------------ catalog

	private const string WorksheetIndexSchema =
		"""{"type":"integer","description":"0-based worksheet index (default 1 if omitted; see mathcad_list_worksheets)"}""";

	private const string WorksheetNameSchema =
		"""{"type":"string","description":"worksheet name or full path (case-insensitive alternative to index)"}""";

	private static string WsSchema(string extraProps = "", string required = "")
	{
		string props = "{\"index\":" + WorksheetIndexSchema + ",\"worksheet\":" + WorksheetNameSchema +
			(extraProps.Length > 0 ? "," + extraProps : "") + "}";
		string schema = "{\"type\":\"object\",\"properties\":" + props;
		if (required.Length > 0)
		{
			string[] names = required.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			schema += ",\"required\":[" + string.Join(",", names.Select(n => "\"" + n + "\"")) + "]";
		}
		return schema + "}";
	}

	private static readonly (string name, string description, string schema)[] ToolDefs =
	{
		("mathcad_status",
		 "Report whether Mathcad Prime is running and, if so, its version, open worksheet count, visibility and active worksheet.",
		 """{"type":"object","properties":{}}"""),
		("mathcad_open",
		 "Open a worksheet (.mcdx/.mctx) or create a new one when path is empty. Linux paths are mapped to Z:\\ automatically.",
		 """{"type":"object","properties":{"path":{"type":"string","description":"worksheet path; omit or empty for a new untitled worksheet"}}}"""),
		("mathcad_open_ex",
		 "Open a worksheet via OpenEx with WorksheetReadonlyOptions (FileLocationHistoryDisabled, OperationsWithEnabledStateGeneration, RequestToUpdateInputsEnabled, CaseInsensitiveAliasComparisonEnabled).",
		 """{"type":"object","properties":{"path":{"type":"string","description":"worksheet path; omit or empty for new"},"options":{"type":"object","description":"map of option name to bool/int value"}}}"""),
		("mathcad_list_worksheets",
		 "List open worksheets with index, name, title, full path, modified/read-only state, working directory, tab name, closing prompt, displayed path and calculation timeout where readable.",
		 """{"type":"object","properties":{}}"""),
		("mathcad_visible",
		 "Get or set Application.Visible (omit visible to read current state).",
		 """{"type":"object","properties":{"visible":{"type":"boolean","description":"true to show the Mathcad window, false to hide it"}}}"""),
		("mathcad_active_worksheet",
		 "Return info about Application.ActiveWorksheet, or a null active when none is active.",
		 """{"type":"object","properties":{}}"""),
		("mathcad_close_all",
		 "Close every open worksheet with the given save option (CloseAll).",
		 """{"type":"object","properties":{"save":{"type":"string","enum":["save","prompt","discard"]}}}"""),
		("mathcad_activate",
		 "Bring a worksheet to the front. Address by index or worksheet name/path.",
		 WsSchema()),
		("mathcad_close",
		 "Close a worksheet. save = save | prompt | discard (default discard).",
		 WsSchema("\"save\":{\"type\":\"string\",\"enum\":[\"save\",\"prompt\",\"discard\"]}")),
		("mathcad_save",
		 "Save a worksheet in place.",
		 WsSchema()),
		("mathcad_save_as",
		 "Save a worksheet under a new path (.mcdx or .mctx).",
		 WsSchema("\"path\":{\"type\":\"string\"}", "path")),
		("mathcad_recalculate",
		 "Recalculate the whole worksheet (Worksheet.Synchronize).",
		 WsSchema()),
		("mathcad_pause",
		 "Pause calculation of a worksheet.",
		 WsSchema()),
		("mathcad_resume",
		 "Resume calculation of a worksheet.",
		 WsSchema()),
		("mathcad_set_title",
		 "Set the worksheet title.",
		 WsSchema("\"title\":{\"type\":\"string\"}", "title")),
		("mathcad_set_calculation_timeout",
		 "Set Worksheet.DefaultCalculationTimeout (seconds) for default Get/SetValue operations.",
		 WsSchema("\"seconds\":{\"type\":\"integer\"}", "seconds")),
		("mathcad_inputs",
		 "List the input-control aliases defined in a worksheet.",
		 WsSchema()),
		("mathcad_outputs",
		 "List the output-control aliases defined in a worksheet.",
		 WsSchema()),
		("mathcad_set_value",
		 "Set a numeric value (and optional units) on an input control by alias. Needs an Input Control region in the worksheet.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"value\":{\"type\":\"number\"},\"units\":{\"type\":\"string\"}", "alias,value")),
		("mathcad_get_value",
		 "Read an output control by alias (OutputGetValue: real / string / matrix, units, error code).",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_get_value_as",
		 "Read an output control by alias converted to the requested units (OutputGetRealValueAs).",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"units\":{\"type\":\"string\"}", "alias,units")),
		("mathcad_get_input_value",
		 "Read an input control by alias (InputGetValue).",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_set_string",
		 "Set a string value on an input control by alias.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"value\":{\"type\":\"string\"}", "alias,value")),
		("mathcad_get_string",
		 "Read an output control string by alias.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_set_sexpr",
		 "Set an S-expression value on an input control by alias.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"expr\":{\"type\":\"string\"}", "alias,expr")),
		("mathcad_get_sexpr",
		 "Read an output control S-expression by alias.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_set_matrix",
		 "Set a numeric matrix (2D array of values) and optional units on an input control by alias. Needs an Input Control region.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"values\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"number\"}}},\"units\":{\"type\":\"string\"}", "alias,values")),
		("mathcad_get_matrix",
		 "Read an output control matrix by alias (OutputGetMatrixValue), returned as rows/columns/values JSON array of arrays.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_get_input_matrix",
		 "Read an input control matrix by alias (InputGetMatrixValue), returned as rows/columns/values JSON array of arrays.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_get_matrix_as",
		 "Read an output control matrix by alias converted to requested units (OutputGetMatrixValueAs).",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"units\":{\"type\":\"string\"}", "alias,units")),
		("mathcad_set_values",
		 "Batch-set several input controls by alias using ValuesSetter methods (real, string, sexpr or matrix) and SetValues(timeout_seconds); returns per-item return codes.",
		 WsSchema("\"items\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"alias\":{\"type\":\"string\"},\"type\":{\"type\":\"string\",\"enum\":[\"real\",\"string\",\"sexpr\",\"matrix\"]},\"value\":{},\"units\":{\"type\":\"string\"}},\"required\":[\"alias\",\"type\",\"value\"]}},\"timeout_seconds\":{\"type\":\"integer\",\"description\":\"seconds passed to SetValues; -1 waits indefinitely (default -1)\"}", "items")),
		("mathcad_quit",
		 "Close every open worksheet with the given save option, then shut Mathcad Prime down. Equivalent to mathcad_kill once the worksheets are dealt with.",
		 """{"type":"object","properties":{"save":{"type":"string","enum":["save","prompt","discard"]}}}""")
	};

	public static JsonArray ToolCatalog()
	{
		JsonArray catalog = new JsonArray();
		foreach ((string name, string description, string schema) in ToolDefs)
		{
			catalog.Add(new JsonObject
			{
				["name"] = name,
				["description"] = description,
				["inputSchema"] = JsonNode.Parse(schema)
			});
		}
		return catalog;
	}

	// ------------------------------------------------------------------ dispatch

	public static string Call(string name, JsonObject args)
	{
		switch (name)
		{
		case "mathcad_status":
			return Json(StatusSnapshot());
		case "mathcad_open":
			return Json(OpenWorksheet(StrArg(args, "path")));
		case "mathcad_open_ex":
			return Json(OpenWorksheetEx(args));
		case "mathcad_list_worksheets":
			return Json(ListWorksheets());
		case "mathcad_visible":
			return Json(SetVisible(args));
		case "mathcad_active_worksheet":
			return Json(ActiveWorksheetInfo());
		case "mathcad_close_all":
		{
			int saveOption = SaveOptionValue(StrArg(args, "save") ?? "discard");
			object app = App();
			int before = WorksheetCount(app);
			McpReflect.Invoke(app, "CloseAll", saveOption);
			int after = WorksheetCount(app);
			return Json(new JsonObject
			{
				["ok"] = true,
				["closed"] = before - after,
				["remaining"] = after
			});
		}
		case "mathcad_activate":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "Activate");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_close":
		{
			int save = SaveOptionValue(StrArg(args, "save") ?? "discard");
			(object ws, int index) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "Close", save);
			return Json(new JsonObject { ["ok"] = true, ["closed"] = index });
		}
		case "mathcad_save":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "Save");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_save_as":
		{
			(object ws, _) = ResolveWorksheet(args);
			string path = ToWinPath(StrArg(args, "path") ?? throw new McpToolException("path is required"));
			McpReflect.Invoke(ws, "SaveAs", path);
			return Json(new JsonObject { ["ok"] = true, ["path"] = path });
		}
		case "mathcad_recalculate":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "Synchronize");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_pause":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "PauseCalculation");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_resume":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "ResumeCalculation");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_set_title":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "SetTitle", StrArg(args, "title") ?? "");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_set_calculation_timeout":
		{
			(object ws, _) = ResolveWorksheet(args);
			int seconds = IntArgRequired(args, "seconds");
			McpReflect.SetProperty(ws, "DefaultCalculationTimeout", seconds);
			int current = GetInt(ws, "DefaultCalculationTimeout", 0);
			return Json(new JsonObject { ["ok"] = true, ["seconds"] = current });
		}
		case "mathcad_inputs":
			return Json(Aliases(WorksheetAt(args), inputs: true));
		case "mathcad_outputs":
			return Json(Aliases(WorksheetAt(args), inputs: false));
		case "mathcad_set_value":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			double value = DoubleArg(args, "value");
			string units = StrArg(args, "units") ?? "";
			int rc = Convert.ToInt32(McpReflect.Invoke(ws, "SetRealValue", alias, value, units));
			return Json(new JsonObject { ["ok"] = rc == 0, ["return_code"] = rc });
		}
		case "mathcad_get_value":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			object result = McpReflect.Invoke(ws, "OutputGetValue", alias);
			return Json(GetValueInfo(result));
		}
		case "mathcad_get_value_as":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			string units = RequiredStr(args, "units");
			object result = McpReflect.Invoke(ws, "OutputGetRealValueAs", alias, units);
			if (result == null)
			{
				return Json(new JsonObject { ["error"] = "no result (null)", ["units"] = units });
			}
			JsonObject info = new JsonObject { ["units"] = units };
			if (TryInt(result, "ErrorCode", out int errorCode))
			{
				info["error_code"] = errorCode;
			}
			if (TryDouble(result, "RealResult", out double real))
			{
				info["real"] = Number(real);
			}
			return Json(info);
		}
		case "mathcad_get_input_value":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			object result = McpReflect.Invoke(ws, "InputGetValue", alias);
			return Json(GetValueInfo(result));
		}
		case "mathcad_set_string":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			string value = StrArg(args, "value") ?? "";
			int rc = Convert.ToInt32(McpReflect.Invoke(ws, "SetStringValue", alias, value));
			return Json(new JsonObject { ["ok"] = rc == 0, ["return_code"] = rc });
		}
		case "mathcad_get_string":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			string value = Convert.ToString(McpReflect.Invoke(ws, "OutputGetStringValue", alias)) ?? "";
			return Json(new JsonObject { ["value"] = value });
		}
		case "mathcad_set_sexpr":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			string expr = StrArg(args, "expr") ?? "";
			int rc = Convert.ToInt32(McpReflect.Invoke(ws, "SetSExprValue", alias, expr));
			return Json(new JsonObject { ["ok"] = rc == 0, ["return_code"] = rc });
		}
		case "mathcad_get_sexpr":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			string value = Convert.ToString(McpReflect.Invoke(ws, "OutputGetSExprValue", alias)) ?? "";
			return Json(new JsonObject { ["value"] = value });
		}
		case "mathcad_set_matrix":
			return Json(SetMatrix(args));
		case "mathcad_get_matrix":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			object result = McpReflect.Invoke(ws, "OutputGetMatrixValue", alias);
			return Json(MatrixResultInfo(result));
		}
		case "mathcad_get_input_matrix":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			object result = McpReflect.Invoke(ws, "InputGetMatrixValue", alias);
			return Json(MatrixResultInfo(result));
		}
		case "mathcad_get_matrix_as":
		{
			object ws = WorksheetAt(args);
			string alias = RequiredStr(args, "alias");
			string units = RequiredStr(args, "units");
			object result = McpReflect.Invoke(ws, "OutputGetMatrixValueAs", alias, units);
			JsonObject info = MatrixResultInfo(result);
			info["units"] = units;
			return Json(info);
		}
		case "mathcad_set_values":
			return Json(SetValues(args));
		case "mathcad_quit":
			return Json(Quit(args));
		default:
			throw new McpToolException("unknown tool: " + name);
		}
	}

	// ------------------------------------------------------------------ application

	private static object App()
	{
		if (!McpHost.IsShellReady())
		{
			throw new McpToolException("Mathcad shell is not ready");
		}
		return McpHost.App();
	}

	private static int WorksheetCount(object app)
	{
		return GetInt(McpReflect.GetProperty(app, "Worksheets"), "Count", 0);
	}

	private static JsonObject StatusSnapshot()
	{
		object app = App();
		string version = "";
		TryInvokeString(app, "GetVersion", out version);
		int count = WorksheetCount(app);
		JsonObject snapshot = new JsonObject
		{
			["running"] = true,
			["pid"] = Environment.ProcessId,
			["version"] = version,
			["worksheets"] = count
		};
		if (TryGetBool(app, "Visible", out bool visible))
		{
			snapshot["visible"] = visible;
		}
		try
		{
			object active = null;
			if (McpReflect.TryGetProperty(app, "ActiveWorksheet", out active) && active != null)
			{
				int idx = IndexOfWorksheet(app, active, -1);
				snapshot["activeWorksheet"] = WorksheetInfo(active, idx);
			}
		}
		catch (Exception)
		{
		}
		return snapshot;
	}

	private static JsonObject OpenWorksheet(string path)
	{
		object app = App();
		string target = string.IsNullOrEmpty(path) ? "" : ToWinPath(path);
		object ws = McpReflect.Invoke(app, "Open", target);
		if (ws == null)
		{
			throw new McpToolException("Open returned null for " + (target.Length == 0 ? "<new>" : target));
		}
		int count = WorksheetCount(app);
		int index = IndexOfWorksheet(app, ws, count - 1);
		return WorksheetInfo(ws, index);
	}

	private static JsonObject OpenWorksheetEx(JsonObject args)
	{
		object app = App();
		string path = StrArg(args, "path") ?? "";
		string target = string.IsNullOrEmpty(path) ? "" : ToWinPath(path);
		object options = McpReflect.Invoke(app, "CreateWorksheetReadonlyOptions");
		if (options == null)
		{
			throw new McpToolException("CreateWorksheetReadonlyOptions returned null");
		}
		JsonObject optionResults = new JsonObject();
		if (args.TryGetPropertyValue("options", out JsonNode optionsNode) && optionsNode is JsonObject opts)
		{
			foreach (KeyValuePair<string, JsonNode> kv in opts)
			{
				int enumValue = ReadonlyOptionNumber(kv.Key);
				object value = ReadonlyOptionValue(kv.Key, kv.Value);
				int rc = Convert.ToInt32(McpReflect.Invoke(options, "SetOptionValue", enumValue, value));
				optionResults[kv.Key] = rc;
			}
		}
		object ws = McpReflect.Invoke(app, "OpenEx", target, options);
		if (ws == null)
		{
			throw new McpToolException("OpenEx returned null for " + (target.Length == 0 ? "<new>" : target));
		}
		int count = WorksheetCount(app);
		int index = IndexOfWorksheet(app, ws, count - 1);
		JsonObject info = WorksheetInfo(ws, index);
		if (optionResults.Count > 0)
		{
			info["optionResults"] = optionResults;
		}
		return info;
	}

	private static JsonObject SetVisible(JsonObject args)
	{
		object app = App();
		bool hasValue = args.TryGetPropertyValue("visible", out JsonNode node) && node != null;
		if (hasValue)
		{
			bool visible = BoolArg(args, "visible", true);
			McpReflect.SetProperty(app, "Visible", visible);
		}
		bool current = GetBool(app, "Visible", false);
		return new JsonObject
		{
			["ok"] = true,
			["visible"] = current,
			["changed"] = hasValue
		};
	}

	private static JsonObject ActiveWorksheetInfo()
	{
		object app = App();
		object active = null;
		try
		{
			McpReflect.TryGetProperty(app, "ActiveWorksheet", out active);
		}
		catch (Exception)
		{
			active = null;
		}
		if (active == null)
		{
			return new JsonObject { ["active"] = null };
		}
		int idx = IndexOfWorksheet(app, active, -1);
		JsonObject info = WorksheetInfo(active, idx);
		info["active"] = true;
		return info;
	}

	private static JsonObject Quit(JsonObject args)
	{
		int saveOption = SaveOptionValue(StrArg(args, "save") ?? "discard");
		object app = App();
		int closed = 0;
		int failed = 0;
		try
		{
			int remaining = WorksheetCount(app);
			int guard = remaining + 8;
			while (remaining > 0 && guard-- > 0)
			{
				object sheets = McpReflect.GetProperty(app, "Worksheets");
				int count = GetInt(sheets, "Count", 0);
				if (count <= 0)
				{
					break;
				}
				object ws = McpReflect.Invoke(sheets, "Item", count - 1);
				if (ws == null)
				{
					failed++;
					break;
				}
				McpReflect.Invoke(ws, "Close", saveOption);
				bool isOpen = true;
				for (int wait = 0; wait < 10; wait++)
				{
					try
					{
						if (McpReflect.Invoke(ws, "IsOpen") is bool open && !open)
						{
							isOpen = false;
							break;
						}
					}
					catch (Exception)
					{
					}
					Thread.Sleep(50);
				}
				if (isOpen)
				{
					failed++;
					break;
				}
				closed++;
				remaining = Math.Max(0, remaining - 1);
			}
		}
		catch (Exception)
		{
			failed++;
		}
		IntPtr hwnd = FindMainWindow();
		if (hwnd != IntPtr.Zero)
		{
			ThreadPool.QueueUserWorkItem(_ =>
			{
				Thread.Sleep(300);
				try
				{
					if (!PostMessageW(hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero))
					{
						CoreLogger.Write("mcp", "quit WM_CLOSE failed: error=" + Marshal.GetLastPInvokeError());
					}
				}
				catch (Exception ex)
				{
					CoreLogger.Write("mcp", "quit WM_CLOSE failed: " + ex.Message);
				}
				Thread.Sleep(3000);
				// The worksheet close loop has already honoured the save option.
				// If the shell's WM_CLOSE handler is stuck (e.g. a hidden prompt),
				// finish the quit rather than leaving a dead window behind.
				try
				{
					using System.Diagnostics.Process self = System.Diagnostics.Process.GetCurrentProcess();
					self.Kill();
				}
				catch (Exception)
				{
				}
			});
		}
		return new JsonObject
		{
			["ok"] = hwnd != IntPtr.Zero,
			["was_running"] = true,
			["closed"] = closed,
			["close_failures"] = failed,
			["graceful"] = hwnd != IntPtr.Zero,
			["forced_kill"] = false
		};
	}

	private static IntPtr FindMainWindow()
	{
		IntPtr found = IntPtr.Zero;
		uint pid = (uint)Environment.ProcessId;
		try
		{
			EnumWindows(delegate(IntPtr hwnd, IntPtr lParam)
			{
				GetWindowThreadProcessId(hwnd, out uint owner);
				if (owner != pid || !IsWindowVisible(hwnd))
				{
					return true;
				}
				int length = GetWindowTextLengthW(hwnd);
				if (length <= 0)
				{
					return true;
				}
				System.Text.StringBuilder text = new System.Text.StringBuilder(length + 1);
				GetWindowTextW(hwnd, text, text.Capacity);
				if (text.ToString().IndexOf("Mathcad", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return true;
				}
				found = hwnd;
				return false;
			}, IntPtr.Zero);
		}
		catch (Exception)
		{
			found = IntPtr.Zero;
		}
		if (found != IntPtr.Zero)
		{
			return found;
		}
		try
		{
			using System.Diagnostics.Process self = System.Diagnostics.Process.GetCurrentProcess();
			self.Refresh();
			return self.MainWindowHandle;
		}
		catch (Exception)
		{
			return IntPtr.Zero;
		}
	}

	// ------------------------------------------------------------------ worksheets

	private static JsonArray ListWorksheets()
	{
		object app = App();
		object sheets = McpReflect.GetProperty(app, "Worksheets");
		int count = GetInt(sheets, "Count", 0);
		JsonArray list = new JsonArray();
		for (int i = 0; i < count; i++)
		{
			object ws = McpReflect.Invoke(sheets, "Item", i);
			list.Add(WorksheetInfo(ws, i));
		}
		return list;
	}

	private static (object ws, int index) ResolveWorksheet(JsonObject args)
	{
		object app = App();
		object sheets = McpReflect.GetProperty(app, "Worksheets");
		int count = GetInt(sheets, "Count", 0);

		string byName = StrArg(args, "worksheet");
		if (!string.IsNullOrEmpty(byName))
		{
			string win = ToWinPath(byName);
			string rawBase = BaseName(byName);
			string rawStem = StripExtension(rawBase);
			List<string> names = new List<string>();
			for (int i = 0; i < count; i++)
			{
				object ws = McpReflect.Invoke(sheets, "Item", i);
				string name = GetString(ws, "Name", "");
				string full = GetString(ws, "FullName", "");
				names.Add(name.Length > 0 ? name : full);
				string fullBase = BaseName(full);
				string fullStem = StripExtension(fullBase);
				if (string.Equals(name, byName, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(full, byName, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(full, win, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(name, rawStem, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(fullStem, rawStem, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(fullBase, rawBase, StringComparison.OrdinalIgnoreCase))
				{
					return (ws, i);
				}
			}
			throw new McpToolException("no open worksheet matches '" + byName + "' (open: " + string.Join(", ", names) + ")");
		}

		int index = IntArg(args, "index", 1);
		if (index < 0 || index >= count)
		{
			throw new McpToolException($"worksheet index {index} out of range (0..{count - 1})");
		}
		object sheet = McpReflect.Invoke(sheets, "Item", index);
		if (sheet == null)
		{
			throw new McpToolException("worksheet at index " + index + " returned null");
		}
		return (sheet, index);
	}

	private static object WorksheetAt(JsonObject args) => ResolveWorksheet(args).ws;

	private static int IndexOfWorksheet(object app, object ws, int fallback)
	{
		string full = GetString(ws, "FullName", "");
		string name = GetString(ws, "Name", "");
		try
		{
			object sheets = McpReflect.GetProperty(app, "Worksheets");
			int count = GetInt(sheets, "Count", 0);
			for (int i = 0; i < count; i++)
			{
				try
				{
					object candidate = McpReflect.Invoke(sheets, "Item", i);
					if (candidate == null)
					{
						continue;
					}
					string cf = GetString(candidate, "FullName", "");
					string cn = GetString(candidate, "Name", "");
					if (full.Length > 0 && string.Equals(cf, full, StringComparison.OrdinalIgnoreCase))
					{
						return i;
					}
					if (full.Length == 0 && name.Length > 0 && string.Equals(cn, name, StringComparison.OrdinalIgnoreCase))
					{
						return i;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return fallback;
	}

	private static JsonObject WorksheetInfo(object ws, int index)
	{
		if (ws == null)
		{
			return new JsonObject
			{
				["index"] = index,
				["name"] = "",
				["title"] = "",
				["fullName"] = "",
				["modified"] = false,
				["readOnly"] = true
			};
		}
		string name = GetString(ws, "Name", "");
		string fullName = GetString(ws, "FullName", "");
		string title = "";
		try
		{
			TryInvokeString(ws, "GetTitle", out title);
		}
		catch (Exception)
		{
		}
		bool modified = GetBool(ws, "Modified", false);
		bool readOnly = GetBool(ws, "IsReadOnly", false);

		JsonObject info = new JsonObject
		{
			["index"] = index,
			["name"] = name,
			["title"] = title,
			["fullName"] = fullName,
			["modified"] = modified,
			["readOnly"] = readOnly
		};
		if (SafeGet(ws, "WorksheetWorkingDirectory", out object value))
		{
			info["workingDirectory"] = value as string;
		}
		if (SafeGet(ws, "WorksheetTabName", out value))
		{
			info["tabName"] = value as string;
		}
		if (SafeGet(ws, "WorksheetClosingPrompt", out value))
		{
			info["closingPrompt"] = value as string;
		}
		if (SafeGet(ws, "WorksheetDisplayedFilePath", out value))
		{
			info["displayedFilePath"] = value as string;
		}
		if (TryInt(ws, "DefaultCalculationTimeout", out int timeout))
		{
			info["calculationTimeout"] = timeout;
		}
		return info;
	}

	private static JsonObject Aliases(object ws, bool inputs)
	{
		object collection = McpReflect.GetProperty(ws, inputs ? "Inputs" : "Outputs");
		int count = GetInt(collection, "Count", 0);
		JsonArray names = new JsonArray();
		for (int i = 0; i < count; i++)
		{
			try
			{
				object alias = McpReflect.Invoke(collection, "GetAliasByIndex", i);
				names.Add(Convert.ToString(alias) ?? "");
			}
			catch (Exception)
			{
				names.Add("");
			}
		}
		return new JsonObject
		{
			["count"] = count,
			["aliases"] = names
		};
	}

	// ------------------------------------------------------------------ values

	private static JsonObject GetValueInfo(object result)
	{
		if (result == null)
		{
			return new JsonObject { ["error"] = "no result (null)" };
		}
		JsonObject info = new JsonObject();
		if (TryInt(result, "ErrorCode", out int errorCode))
		{
			info["error_code"] = errorCode;
		}
		if (TryInt(result, "ResultType", out int resultType))
		{
			info["result_type"] = resultType;
		}
		if (TryDouble(result, "RealResult", out double real))
		{
			info["real"] = Number(real);
		}
		if (SafeGet(result, "Units", out object units))
		{
			info["units"] = units as string ?? "";
		}
		if (SafeGet(result, "StringResult", out object stringResult))
		{
			string text = stringResult as string;
			if (!string.IsNullOrEmpty(text))
			{
				info["string"] = text;
			}
		}
		return info;
	}

	private static JsonObject SetMatrix(JsonObject args)
	{
		object ws = WorksheetAt(args);
		string alias = RequiredStr(args, "alias");
		if (!args.TryGetPropertyValue("values", out JsonNode valuesNode))
		{
			throw new McpToolException("values is required");
		}
		double[,] data = ParseMatrix2D(valuesNode, out int rows, out int cols);
		string units = StrArg(args, "units") ?? "";
		object matrix = McpReflect.Invoke(ws, "CreateMatrix", rows, cols);
		if (matrix == null)
		{
			throw new McpToolException("CreateMatrix returned null");
		}
		int elementErrors = 0;
		for (int r = 0; r < rows; r++)
		{
			for (int c = 0; c < cols; c++)
			{
				int erc;
				try
				{
					erc = Convert.ToInt32(McpReflect.Invoke(matrix, "SetMatrixElement", r, c, data[r, c]));
				}
				catch (Exception ex)
				{
					throw new McpToolException($"SetMatrixElement({r},{c}) failed: {ex.Message}");
				}
				if (erc != 0)
				{
					elementErrors++;
				}
			}
		}
		int rc;
		try
		{
			rc = Convert.ToInt32(McpReflect.Invoke(ws, "SetMatrixValue", alias, matrix, units));
		}
		catch (Exception ex)
		{
			throw new McpToolException("SetMatrixValue failed: " + ex.Message);
		}
		return new JsonObject
		{
			["ok"] = rc == 0 && elementErrors == 0,
			["return_code"] = rc,
			["rows"] = rows,
			["columns"] = cols,
			["units"] = units,
			["element_errors"] = elementErrors
		};
	}

	private static JsonObject MatrixResultInfo(object result)
	{
		if (result == null)
		{
			return new JsonObject { ["error"] = "no result (null)" };
		}
		JsonObject info = new JsonObject();
		if (TryInt(result, "ErrorCode", out int errorCode))
		{
			info["error_code"] = errorCode;
		}
		if (SafeGet(result, "Units", out object units) && units is string unitText && unitText.Length > 0)
		{
			info["units"] = unitText;
		}
		try
		{
			object matrix = null;
			SafeGet(result, "MatrixResult", out matrix);
			if (matrix == null)
			{
				info["matrix"] = null;
				return info;
			}
			int rows = (int)Math.Round(GetDouble(matrix, "Rows", 0));
			int cols = (int)Math.Round(GetDouble(matrix, "Columns", 0));
			if (rows <= 0 || cols <= 0)
			{
				info["matrix"] = null;
			}
			else if (rows > 10000 || cols > 10000 || (long)rows * cols > 10000000L)
			{
				info["matrix_error"] = $"matrix dimensions too large ({rows}x{cols})";
			}
			else
			{
				info["rows"] = rows;
				info["columns"] = cols;
				JsonArray values = new JsonArray();
				int elementErrors = 0;
				for (int r = 0; r < rows; r++)
				{
					JsonArray row = new JsonArray();
					for (int c = 0; c < cols; c++)
					{
						try
						{
							object[] elementArgs = new object[3] { r, c, 0.0 };
							int erc = Convert.ToInt32(McpReflect.Invoke(matrix, "GetMatrixElement", elementArgs));
							double v = Convert.ToDouble(elementArgs[2]);
							if (erc != 0)
							{
								elementErrors++;
								row.Add(null);
							}
							else
							{
								row.Add(Number(v));
							}
						}
						catch (Exception)
						{
							elementErrors++;
							row.Add(Number(double.NaN));
						}
					}
					values.Add(row);
				}
				info["values"] = values;
				if (elementErrors > 0)
				{
					info["element_errors"] = elementErrors;
				}
			}
		}
		catch (Exception ex)
		{
			info["matrix_error"] = ex.Message;
		}
		return info;
	}

	private static JsonObject SetValues(JsonObject args)
	{
		object ws = WorksheetAt(args);
		JsonArray itemsNode = args["items"] as JsonArray ?? throw new McpToolException("items must be an array");
		int timeout = IntArg(args, "timeout_seconds", -1);
		object setter = McpReflect.Invoke(ws, "CreateValuesSetter");
		if (setter == null)
		{
			throw new McpToolException("CreateValuesSetter returned null");
		}
		List<string> aliases = new List<string>();
		int itemIndex = 0;
		foreach (JsonNode itemNode in itemsNode)
		{
			if (itemNode is not JsonObject item)
			{
				throw new McpToolException($"items[{itemIndex}] must be an object");
			}
			string alias = RequiredStr(item, "alias");
			string type = (StrArg(item, "type") ?? "real").ToLowerInvariant();
			switch (type)
			{
			case "real":
			case "scalar":
			{
				double value = NodeDouble(item["value"], $"items[{itemIndex}].value");
				string units = StrArg(item, "units") ?? "";
				McpReflect.Invoke(setter, "AddScalarValue", alias, value, units);
				break;
			}
			case "string":
			{
				string value = StrArg(item, "value") ?? "";
				McpReflect.Invoke(setter, "AddStringValue", alias, value);
				break;
			}
			case "sexpr":
			case "s-expr":
			{
				string value = StrArg(item, "value") ?? StrArg(item, "expr") ?? "";
				McpReflect.Invoke(setter, "AddSExprValue", alias, value);
				break;
			}
			case "matrix":
			{
				if (item["value"] == null)
				{
					throw new McpToolException($"items[{itemIndex}].value is required");
				}
				double[,] data = ParseMatrix2D(item["value"], out int rows, out int cols);
				object[,] arr = new object[rows, cols];
				for (int r = 0; r < rows; r++)
				{
					for (int c = 0; c < cols; c++)
					{
						arr[r, c] = data[r, c];
					}
				}
				string units = StrArg(item, "units") ?? "";
				McpReflect.Invoke(setter, "AddMatrixValue", alias, arr, units);
				break;
			}
			default:
				throw new McpToolException($"items[{itemIndex}].type must be real, string, sexpr or matrix (got '{type}')");
			}
			aliases.Add(alias);
			itemIndex++;
		}

		object results = McpReflect.Invoke(setter, "SetValues", timeout);
		if (results == null)
		{
			return new JsonObject
			{
				["ok"] = false,
				["error"] = "SetValues returned null",
				["timeout_seconds"] = timeout,
				["results"] = new JsonArray()
			};
		}
		int count = Convert.ToInt32(McpReflect.GetProperty(results, "Count"));
		JsonArray resultArray = new JsonArray();
		bool allOk = count == aliases.Count;
		for (int i = 0; i < count; i++)
		{
			int rc = Convert.ToInt32(McpReflect.Invoke(results, "GetResultByIndex", i));
			string alias = i < aliases.Count ? aliases[i] : "";
			if (rc != 0)
			{
				allOk = false;
			}
			resultArray.Add(new JsonObject
			{
				["index"] = i,
				["alias"] = alias,
				["return_code"] = rc
			});
		}
		return new JsonObject
		{
			["ok"] = allOk,
			["count"] = count,
			["timeout_seconds"] = timeout,
			["results"] = resultArray
		};
	}

	// ------------------------------------------------------------------ helpers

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

	private static string GetString(object target, string name, string fallback)
	{
		return SafeGet(target, name, out object value) ? (value as string ?? fallback) : fallback;
	}

	private static bool GetBool(object target, string name, bool fallback)
	{
		return TryGetBool(target, name, out bool value) ? value : fallback;
	}

	private static bool TryGetBool(object target, string name, out bool value)
	{
		value = false;
		if (!SafeGet(target, name, out object raw) || raw == null)
		{
			return false;
		}
		try
		{
			value = Convert.ToBoolean(raw);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static int GetInt(object target, string name, int fallback)
	{
		return TryInt(target, name, out int value) ? value : fallback;
	}

	private static bool TryInt(object target, string name, out int value)
	{
		value = 0;
		if (!SafeGet(target, name, out object raw) || raw == null)
		{
			return false;
		}
		try
		{
			value = Convert.ToInt32(raw);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static double GetDouble(object target, string name, double fallback)
	{
		return TryDouble(target, name, out double value) ? value : fallback;
	}

	private static bool TryDouble(object target, string name, out double value)
	{
		value = 0.0;
		if (!SafeGet(target, name, out object raw) || raw == null)
		{
			return false;
		}
		try
		{
			value = Convert.ToDouble(raw);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool TryInvokeString(object target, string method, out string value)
	{
		value = "";
		try
		{
			value = Convert.ToString(McpReflect.Invoke(target, method)) ?? "";
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string BaseName(string path)
	{
		return path.Replace('\\', '/').TrimEnd('/').Split('/').LastOrDefault() ?? path;
	}

	private static string StripExtension(string name)
	{
		int dot = name.LastIndexOf('.');
		return dot > 0 ? name.Substring(0, dot) : name;
	}

	private static string ToWinPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return path;
		}
		if (path.Length >= 2 && path[1] == ':')
		{
			return path;
		}
		if (path.StartsWith('/'))
		{
			return "Z:" + path.Replace('/', '\\');
		}
		return path;
	}

	private static int SaveOptionValue(string save)
	{
		return save.ToLowerInvariant() switch
		{
			"save" or "savechanges" or "0" => 0,
			"prompt" or "prompttosave" or "1" => 1,
			"discard" or "discardchanges" or "2" => 2,
			_ => throw new McpToolException("save must be save, prompt or discard")
		};
	}

	private static int ReadonlyOptionNumber(string name)
	{
		string key = name.Replace("_", "").Replace("-", "").Replace(" ", "");
		foreach (KeyValuePair<string, int> kv in ReadonlyOptions)
		{
			if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase))
			{
				return kv.Value;
			}
		}
		throw new McpToolException("unknown OpenEx option '" + name + "' (valid: " + string.Join(", ", ReadonlyOptions.Keys) + ")");
	}

	private static object ReadonlyOptionValue(string optionName, JsonNode node)
	{
		bool isOperationsOption = string.Equals(
			optionName.Replace("_", "").Replace("-", "").Replace(" ", ""),
			"OperationsWithEnabledStateGeneration", StringComparison.OrdinalIgnoreCase);
		if (node == null)
		{
			return isOperationsOption ? 0 : "";
		}
		if (node is JsonValue v)
		{
			if (v.TryGetValue<bool>(out bool b))
			{
				return isOperationsOption ? (b ? 1 : 0) : b;
			}
			if (isOperationsOption && v.TryGetValue<string>(out string sv))
			{
				if (string.Equals(sv, "Save", StringComparison.OrdinalIgnoreCase))
				{
					return 1;
				}
				if (string.Equals(sv, "None", StringComparison.OrdinalIgnoreCase))
				{
					return 0;
				}
			}
			if (v.TryGetValue<int>(out int i))
			{
				return i;
			}
			if (v.TryGetValue<long>(out long l) && l >= int.MinValue && l <= int.MaxValue)
			{
				return (int)l;
			}
			if (v.TryGetValue<double>(out double d) && Math.Abs(d - Math.Round(d)) < 1e-9)
			{
				return (int)Math.Round(d);
			}
			if (v.TryGetValue<string>(out string s))
			{
				if (bool.TryParse(s, out bool bs))
				{
					return bs;
				}
				if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int si))
				{
					return si;
				}
				return s;
			}
		}
		return node.ToJsonString();
	}

	private static string StrArg(JsonObject args, string key)
	{
		if (!args.TryGetPropertyValue(key, out JsonNode node) || node == null)
		{
			return null;
		}
		if (node is JsonValue value && value.TryGetValue<string>(out string text))
		{
			return text;
		}
		return node.ToString();
	}

	private static string RequiredStr(JsonObject args, string key)
	{
		return StrArg(args, key) ?? throw new McpToolException(key + " is required");
	}

	private static int IntArg(JsonObject args, string key, int def)
	{
		if (!args.TryGetPropertyValue(key, out JsonNode node) || node == null)
		{
			return def;
		}
		return ParseIntNode(node, key);
	}

	private static int IntArgRequired(JsonObject args, string key)
	{
		if (!args.TryGetPropertyValue(key, out JsonNode node) || node == null)
		{
			throw new McpToolException(key + " is required");
		}
		return ParseIntNode(node, key);
	}

	private static int ParseIntNode(JsonNode node, string key)
	{
		if (node is JsonValue v)
		{
			if (v.TryGetValue<int>(out int i))
			{
				return i;
			}
			if (v.TryGetValue<long>(out long l) && l >= int.MinValue && l <= int.MaxValue)
			{
				return (int)l;
			}
			if (v.TryGetValue<double>(out double d) && d >= int.MinValue && d <= int.MaxValue)
			{
				return (int)Math.Round(d);
			}
		}
		if (int.TryParse(node.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
		{
			return parsed;
		}
		throw new McpToolException(key + " must be an integer");
	}

	private static double DoubleArg(JsonObject args, string key)
	{
		if (!args.TryGetPropertyValue(key, out JsonNode node) || node == null)
		{
			throw new McpToolException(key + " is required");
		}
		return NodeDouble(node, key);
	}

	private static double NodeDouble(JsonNode node, string what)
	{
		if (node == null)
		{
			throw new McpToolException(what + " is required");
		}
		if (node is JsonValue v)
		{
			if (v.TryGetValue<double>(out double d))
			{
				return d;
			}
			if (v.TryGetValue<long>(out long l))
			{
				return l;
			}
			if (v.TryGetValue<int>(out int i))
			{
				return i;
			}
			if (v.TryGetValue<string>(out string s) &&
				double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double ds))
			{
				return ds;
			}
		}
		if (double.TryParse(node.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
		{
			return parsed;
		}
		throw new McpToolException(what + " must be a number");
	}

	private static bool BoolArg(JsonObject args, string key, bool def)
	{
		if (!args.TryGetPropertyValue(key, out JsonNode node) || node == null)
		{
			return def;
		}
		if (node is JsonValue v)
		{
			if (v.TryGetValue<bool>(out bool b))
			{
				return b;
			}
			if (v.TryGetValue<string>(out string s))
			{
				if (bool.TryParse(s, out bool bs))
				{
					return bs;
				}
				if (s == "1")
				{
					return true;
				}
				if (s == "0")
				{
					return false;
				}
			}
			if (v.TryGetValue<int>(out int i))
			{
				return i != 0;
			}
		}
		if (bool.TryParse(node.ToString(), out bool parsed))
		{
			return parsed;
		}
		throw new McpToolException(key + " must be a boolean");
	}

	private static double[,] ParseMatrix2D(JsonNode valuesNode, out int rows, out int cols)
	{
		if (valuesNode is not JsonArray outer || outer.Count == 0)
		{
			throw new McpToolException("values must be a non-empty 2D array");
		}
		rows = outer.Count;
		cols = -1;
		List<double[]> parsedRows = new List<double[]>();
		for (int r = 0; r < rows; r++)
		{
			if (outer[r] is not JsonArray row || row.Count == 0)
			{
				throw new McpToolException($"values[{r}] must be a non-empty array");
			}
			if (cols < 0)
			{
				cols = row.Count;
			}
			else if (row.Count != cols)
			{
				throw new McpToolException("all matrix rows must have the same length");
			}
			double[] arr = new double[cols];
			for (int c = 0; c < cols; c++)
			{
				arr[c] = NodeDouble(row[c], $"values[{r}][{c}]");
			}
			parsedRows.Add(arr);
		}
		double[,] result = new double[rows, cols];
		for (int r = 0; r < rows; r++)
		{
			for (int c = 0; c < cols; c++)
			{
				result[r, c] = parsedRows[r][c];
			}
		}
		return result;
	}

	private static JsonNode Number(double value)
	{
		return double.IsFinite(value)
			? JsonValue.Create(value)
			: JsonValue.Create(value.ToString(CultureInfo.InvariantCulture));
	}

	private static string Json(JsonNode node)
	{
		return node.ToJsonString(new JsonSerializerOptions { WriteIndented = false });
	}
}
