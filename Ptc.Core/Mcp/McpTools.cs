using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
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

	/// <summary>Failure with extra structured fields merged into the {ok:false, error} payload (e.g. conflicts).</summary>
	public McpToolException(string message, JsonObject details)
		: base(message)
	{
		Details = details;
	}

	/// <summary>Optional extra fields for the client-facing error JSON; never contains ok/error.</summary>
	public JsonObject Details { get; }

	/// <summary>
	/// True for transport-level failures (timeout, worker rejection, wrapped unexpected exception):
	/// the MCP result is sent with isError:true.  Deliberate tool failures leave this false and
	/// reach the client as a normal {ok:false, error, ...} result.
	/// </summary>
	public bool Unexpected { get; init; }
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
		"""{"type":"integer","description":"0-based worksheet index (default: active worksheet)"}""";

	private const string WorksheetNameSchema =
		"""{"type":"string","description":"worksheet name or full path (default: active worksheet)"}""";

	private const string SaveSchema =
		"""{"type":"string","enum":["save","prompt","discard"],"description":"default discard"}""";

	/// <summary>Optional at:{x,y} property shared by the top-level insert tools (worksheet DIPs, 96 per inch).</summary>
	private const string AtSchemaProp =
		"\"at\":{\"type\":\"object\",\"properties\":{\"x\":{\"type\":\"number\",\"minimum\":0},\"y\":{\"type\":\"number\",\"minimum\":0}},\"required\":[\"x\",\"y\"]," +
		"\"description\":\"optional {x, y} position in worksheet DIPs (x right, y down); omit to append in the left column\"}";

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
		 "Report running state, pid, version, worksheet count, pristine_blank and active worksheet with its active flag.",
		 """{"type":"object","properties":{}}"""),
		("mathcad_open",
		 "Open and activate a worksheet (.mcdx/.mctx), or new untitled when path omitted; returns worksheet info. / maps to Z:\\.",
		 """{"type":"object","properties":{"path":{"type":"string","description":"worksheet path; omit or empty for a new untitled worksheet"}}}"""),
		("mathcad_open_ex",
		 "Open+activate with WorksheetReadonlyOptions (e.g. FileLocationHistoryDisabled); returns worksheet info + optionResults.",
		 """{"type":"object","properties":{"path":{"type":"string","description":"worksheet path; omit or empty for new"},"options":{"type":"object","description":"map of option name to bool/int value"}}}"""),
		("mathcad_list_worksheets",
		 "List open worksheets with index, name, title, fullName, modified, readOnly and active flag.",
		 """{"type":"object","properties":{}}"""),
		("mathcad_visible",
		 "Read Application.Visible, or set it when visible is given; returns {ok, visible, changed}.",
		 """{"type":"object","properties":{"visible":{"type":"boolean","description":"true to show the Mathcad window, false to hide it"}}}"""),
		("mathcad_active_worksheet",
		 "Return info about the active worksheet, or {active:null} when none is active.",
		 """{"type":"object","properties":{}}"""),
		("mathcad_close_all",
		 "Close all worksheets (save default discard); a leftover blank Untitled counts as closed. {ok, closed, remaining}",
		 """{"type":"object","properties":{"save":""" + SaveSchema + """}}"""),
		("mathcad_activate",
		 "Bring a worksheet to the front; index/worksheet default to active. Returns {ok}.",
		 WsSchema()),
		("mathcad_close",
		 "Close worksheet; index/worksheet default active, save defaults discard. Returns {ok, closed:true, closedIndex}.",
		 WsSchema("\"save\":" + SaveSchema)),
		("mathcad_save",
		 "Save a worksheet in place; index/worksheet default to active. Returns {ok}.",
		 WsSchema()),
		("mathcad_save_as",
		 "Save worksheet under path (.mcdx/.mctx); title is live-only. Returns {ok, path, title?, active, requestedPath}.",
		 WsSchema("\"path\":{\"type\":\"string\"}", "path")),
		("mathcad_recalculate",
		 "Recalculate the worksheet (Synchronize); index/worksheet default active. Returns {ok}.",
		 WsSchema()),
		("mathcad_pause",
		 "Pause worksheet calculation; index/worksheet default active. Returns {ok}.",
		 WsSchema()),
		("mathcad_resume",
		 "Resume worksheet calculation; index/worksheet default active. Returns {ok}.",
		 WsSchema()),
		("mathcad_set_title",
		 "Set the worksheet title; index/worksheet default active. Returns {ok}.",
		 WsSchema("\"title\":{\"type\":\"string\"}", "title")),
		("mathcad_set_calculation_timeout",
		 "Set DefaultCalculationTimeout (seconds); index/worksheet default active. Returns {ok, seconds}.",
		 WsSchema("\"seconds\":{\"type\":\"integer\"}", "seconds")),
		("mathcad_inputs",
		 "List input-control aliases; index/worksheet default active. Returns {count, aliases}.",
		 WsSchema()),
		("mathcad_outputs",
		 "List output-control aliases; index/worksheet default active. Returns {count, aliases}.",
		 WsSchema()),
		("mathcad_set_value",
		 "Set numeric value on an input-control alias (needs Input region); default active. Returns {ok, return_code}.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"value\":{\"type\":\"number\"},\"units\":{\"type\":\"string\"}", "alias,value")),
		("mathcad_get_value",
		 "Read output-control value by alias (needs Output region); default active. Returns real/string/units/error_code.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_get_value_as",
		 "Read output-control value by alias in units (needs Output region); default active. Returns {units, real, error_code}.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"units\":{\"type\":\"string\"}", "alias,units")),
		("mathcad_get_input_value",
		 "Read input-control value by alias; default active sheet. Returns real/string/units/error_code.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_set_string",
		 "Set string value on an input-control alias (needs Input region); default active. Returns {ok, return_code}.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"value\":{\"type\":\"string\"}", "alias,value")),
		("mathcad_get_string",
		 "Read output-control string by alias; default active sheet. Returns {value}.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_set_sexpr",
		 "Set S-expression on an input-control alias (needs Input region); default active. Returns {ok, return_code}.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"expr\":{\"type\":\"string\"}", "alias,expr")),
		("mathcad_get_sexpr",
		 "Read output-control S-expression by alias; default active sheet. Returns {value}.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_set_matrix",
		 "Set numeric matrix on an input-control alias; default active. Returns {ok, return_code, rows, columns, element_errors}.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"values\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"number\"}}},\"units\":{\"type\":\"string\"}", "alias,values")),
		("mathcad_get_matrix",
		 "Read output-control matrix by alias; default active. Returns {rows, columns, values, error_code}.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_get_input_matrix",
		 "Read input-control matrix by alias; default active. Returns {rows, columns, values, error_code}.",
		 WsSchema("\"alias\":{\"type\":\"string\"}", "alias")),
		("mathcad_get_matrix_as",
		 "Read output-control matrix by alias in units; default active. Returns {rows, columns, values, units}.",
		 WsSchema("\"alias\":{\"type\":\"string\"},\"units\":{\"type\":\"string\"}", "alias,units")),
		("mathcad_set_values",
		 "Batch-set input controls by alias (real/string/sexpr/matrix), timeout_seconds default 10; returns per-item codes.",
		 WsSchema("\"items\":{\"type\":\"array\",\"items\":{\"type\":\"object\",\"properties\":{\"alias\":{\"type\":\"string\"},\"type\":{\"type\":\"string\",\"enum\":[\"real\",\"string\",\"sexpr\",\"matrix\"]},\"value\":{},\"units\":{\"type\":\"string\"}},\"required\":[\"alias\",\"type\",\"value\"]}},\"timeout_seconds\":{\"type\":\"integer\",\"description\":\"seconds passed to SetValues (default 10; -1 waits indefinitely)\"}", "items")),
		("mathcad_define",
		 "Insert a live definition region name := expression (name may be f(x)) into the worksheet; returns {ok, name, region}.",
		 WsSchema("\"name\":{\"type\":\"string\"},\"expression\":{\"type\":\"string\"},\"units\":{\"type\":\"string\",\"description\":\"optional unit expression multiplied into the definition\"}," + AtSchemaProp, "name,expression")),
		("mathcad_evaluate",
		 "Insert a live evaluation region, recalculate and return {ok, value, units, error?} from the evaluated expression.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"units\":{\"type\":\"string\",\"description\":\"optional result units\"}," + AtSchemaProp, "expression")),
		("mathcad_insert_text",
		 "Insert a text region (textbox default; block/paragraph: full-width, no at); returns {ok, region, text, at?, shifted?}.",
		 WsSchema("\"text\":{\"type\":\"string\"},\"style\":{\"type\":\"string\",\"enum\":[\"textbox\",\"block\",\"paragraph\"]}," + AtSchemaProp, "text")),
		("mathcad_list_regions",
		 "List regions (type, content, value, status, stale?, at, size) + page layout; solve blocks add guesses/values/bound.",
		 WsSchema()),
		("mathcad_delete_region",
		 "Delete one region by index, name or exact content; returns {ok, deleted (0-based region index), count, warnings?}.",
		 """{"type":"object","properties":{"index":{"type":"integer","description":"0-based region index from mathcad_list_regions (default: active region); not a worksheet index"},""" +
			"\"name\":{\"type\":\"string\",\"description\":\"delete the definition region of this variable (e.g. x or f(x)); must match exactly one\"}," +
			"\"content\":{\"type\":\"string\",\"description\":\"delete the region whose list_regions content equals this (trimmed); must match exactly one\"}," +
			"\"worksheet\":" + WorksheetNameSchema + """},"description":"pass at most one of index, name, content"}"""),
		("mathcad_move_region",
		 "Move one region (index/name/content) to at:{x,y} or by:{dx,dy} DIPs; returns {ok, index, from, at, status?, error?}.",
		 """{"type":"object","properties":{"index":{"type":"integer","description":"0-based region index from mathcad_list_regions (default: active region); not a worksheet index"},""" +
			"\"name\":{\"type\":\"string\",\"description\":\"move the definition region of this variable (e.g. x or f(x)); must match exactly one\"}," +
			"\"content\":{\"type\":\"string\",\"description\":\"move the region whose list_regions content equals this (trimmed); must match exactly one\"}," +
			"\"at\":{\"type\":\"object\",\"description\":\"absolute target top-left in worksheet DIPs (x, y finite >= 0)\",\"properties\":{\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\"}},\"required\":[\"x\",\"y\"]}," +
			"\"by\":{\"type\":\"object\",\"description\":\"relative move in worksheet DIPs (may be negative)\",\"properties\":{\"dx\":{\"type\":\"number\"},\"dy\":{\"type\":\"number\"}},\"required\":[\"dx\",\"dy\"]}," +
			"\"worksheet\":" + WorksheetNameSchema + """},"description":"pass at most one of index, name, content and exactly one of at, by"}"""),
		("mathcad_evaluate_expression",
		 "One-shot scratch worksheet: defines variables, evaluates expression, returns {ok, value, units}; scratch is discarded.",
		 """{"type":"object","properties":{"expression":{"type":"string"},"variables":{"type":"object","description":"map of variable name to number or expression string"},"units":{"type":"string","description":"optional result units"}},"required":["expression"]}"""),
		("mathcad_define_matrix",
		 "Define a live matrix or vector (name := [[...]]); returns {ok, name, region, rows, columns, error?}.",
		 WsSchema("\"name\":{\"type\":\"string\"},\"values\":{\"type\":\"array\",\"items\":{\"type\":\"array\",\"items\":{\"type\":\"number\"}}}," + AtSchemaProp, "name,values")),
		("mathcad_define_range",
		 "Define a live range i := start..end or start, start+step..end; returns {ok, name, region, error?}.",
		 WsSchema("\"name\":{\"type\":\"string\"},\"start\":{},\"end\":{},\"step\":{}," + AtSchemaProp, "name,start,end")),
		("mathcad_insert_derivative",
		 "Insert an evaluation of the order-th derivative of expression over variable; returns {ok, region, value, units}.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"variable\":{\"type\":\"string\"},\"order\":{\"type\":\"integer\"}," + AtSchemaProp, "expression,variable")),
		("mathcad_insert_integral",
		 "Insert a definite or indefinite integral of expression over variable; returns {ok, region, value, units, error?}.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"variable\":{\"type\":\"string\"},\"lower\":{},\"upper\":{}," + AtSchemaProp, "expression,variable")),
		("mathcad_insert_sum",
		 "Insert a summation of expression over variable from lower to upper; returns {ok, region, value, units, error?}.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"variable\":{\"type\":\"string\"},\"lower\":{},\"upper\":{}," + AtSchemaProp, "expression,variable,lower,upper")),
		("mathcad_insert_product",
		 "Insert a product of expression over variable from lower to upper; returns {ok, region, value, units, error?}.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"variable\":{\"type\":\"string\"},\"lower\":{},\"upper\":{}," + AtSchemaProp, "expression,variable,lower,upper")),
		("mathcad_insert_limit",
		 "Insert limit of expression as variable approaches approach (side two|left|right); returns {ok, region, value, units}.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"variable\":{\"type\":\"string\"},\"approach\":{},\"side\":{\"type\":\"string\"}," + AtSchemaProp, "expression,variable,approach")),
		("mathcad_symbolic",
		 "Insert symbolic eval (keywords expand, factor...); defined names are substituted, use unassigned ones. Returns text.",
		 WsSchema("\"expression\":{\"type\":\"string\"},\"keywords\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}}," + AtSchemaProp, "expression")),
		("mathcad_insert_raw",
		 "Insert raw equation-editor s-expression as a live region (escape hatch); returns {ok, region, content, value?, error?}.",
		 WsSchema("\"sexpr\":{\"type\":\"string\"}," + AtSchemaProp, "sexpr")),
		("mathcad_solve_block",
		 "Solve block + bind: {ok, values, value, region, bound[], unbound[], post?, warnings?}; on_conflict error|skip.",
		 WsSchema("\"guesses\":{\"type\":\"object\",\"additionalProperties\":{}},\"constraints\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}},\"find\":{\"type\":\"array\",\"items\":{\"type\":\"string\"}}," +
			"\"bind\":{\"type\":\"boolean\",\"description\":\"default true: define each solved variable as name := value after the block\"}," +
			"\"on_conflict\":{\"type\":\"string\",\"enum\":[\"error\",\"skip\"],\"description\":\"default error: fail with {ok:false, error, conflicts, hint} (nothing created) if a guess/find name is already defined; skip: bind only the rest (skippedBindings; warnings if post uses a skipped name)\"}," +
			"\"post\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"expressions evaluated on the worksheet after binding; per-item {expression, ok, value?, resultText?, error?, region, usedSkippedBindings?}\"}," +
			"\"post_insert\":{\"type\":\"boolean\",\"description\":\"default true: keep post evaluation regions; false: preview only (regions removed; items have region -1, removed:true)\"}," + AtSchemaProp, "guesses,constraints,find")),
		("mathcad_print_preview",
		 "Render the printed worksheet (Mathcad print layout) to <base>.pdf + <base>-N.png; returns {ok, pdf, images, pageCount}.",
		 WsSchema("\"path\":{\"type\":\"string\",\"description\":\"output base path (/tmp/x -> Z:\\\\tmp\\\\x; .pdf/.png suffix stripped); default Z:\\\\tmp\\\\mathcad-preview-<name>\"}," +
			"\"pages\":{\"anyOf\":[{\"type\":\"string\",\"enum\":[\"all\"]},{\"type\":\"integer\",\"minimum\":1},{\"type\":\"array\",\"items\":{\"type\":\"integer\",\"minimum\":1}}]," +
			"\"description\":\"\\\"all\\\" (default) or 1-based page number(s) to keep as PNG; the PDF always has every page\"}")),
		("mathcad_quit",
		 "Close all worksheets (save default discard) then quit; never force-kills if a close failed or is pending.",
		 """{"type":"object","properties":{"save":""" + SaveSchema + """}}"""),
		("mathcad_workspace_create",
		 "Create worksheet, save to path and set title (default: file name); returns worksheet info + requestedPath?.",
		 """{"type":"object","properties":{"path":{"type":"string","description":"optional .mcdx/.mctx path to save the new worksheet to"},"title":{"type":"string","description":"optional title; default file name without extension, else Untitled"}}}"""),
		("mathcad_help",
		 "No tool: compact index (workflow, defaults, error shape, tools by group). tool: that tool's args and return fields.",
		 """{"type":"object","properties":{"tool":{"type":"string","description":"tool name (mathcad_ prefix optional) for per-tool details; omit for the index"}}}""")
	};

	public static bool IsKnownTool(string name)
	{
		foreach ((string toolName, string _, string _) in ToolDefs)
		{
			if (string.Equals(toolName, name, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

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

	private static readonly object CallLock = new object();

	/// <summary>
	/// Evaluation-style tools whose failures must always carry the structured JSON payload
	/// (ok:false, error, value, units, region, rolledBack) instead of a bare text message.
	/// ok:false payloads are sent as normal tool results (isError:false); only timeouts and
	/// unexpected exceptions set isError:true (see McpServer.HandleToolCall).
	/// </summary>
	private static readonly HashSet<string> StructuredFailureTools = new HashSet<string>(StringComparer.Ordinal)
	{
		"mathcad_evaluate", "mathcad_evaluate_expression", "mathcad_insert_derivative", "mathcad_insert_integral",
		"mathcad_insert_sum", "mathcad_insert_product", "mathcad_insert_limit", "mathcad_symbolic"
	};

	public static bool HasStructuredFailures(string name) => StructuredFailureTools.Contains(name ?? "");

	/// <summary>
	/// Worker timeout for a tool call: McpHost.ToolTimeoutMs, except mathcad_print_preview, which waits
	/// up to McpLive.PrintPreviewWaitMs for the print job to render the PDF and PNG pages.
	/// </summary>
	public static int ToolTimeoutMs(string name) =>
		string.Equals(name, "mathcad_print_preview", StringComparison.Ordinal)
			? Math.Max(McpHost.ToolTimeoutMs, McpLive.PrintPreviewWaitMs + 30000)
			: McpHost.ToolTimeoutMs;

	/// <summary>Structured ok:false payload for a failure whose region outcome is unknown (e.g. tool timeout).</summary>
	public static string FailureJson(string error, string tool = null)
	{
		JsonObject payload = new JsonObject
		{
			["ok"] = false,
			["error"] = error ?? "",
			["value"] = null,
			["units"] = ""
		};
		if (!string.IsNullOrEmpty(tool))
		{
			payload["tool"] = tool;
		}
		return Json(payload);
	}

	/// <summary>Client-facing message for a failure: McpToolException text as-is, else "Type: message".</summary>
	public static string ErrorMessage(Exception ex)
	{
		if (ex == null)
		{
			return "tool failed";
		}
		return ex is McpToolException ? ex.Message : ex.GetType().Name + ": " + ex.Message;
	}

	/// <summary>
	/// Generic structured failure payload for every tool: {ok:false, error, tool, ...details}.
	/// Extra fields from McpToolException.Details (e.g. conflicts) are merged in.
	/// </summary>
	public static string ErrorJson(string tool, Exception ex)
	{
		JsonObject payload = new JsonObject
		{
			["ok"] = false,
			["error"] = ErrorMessage(ex)
		};
		if (!string.IsNullOrEmpty(tool))
		{
			payload["tool"] = tool;
		}
		if (ex is McpToolException toolEx && toolEx.Details != null)
		{
			foreach (KeyValuePair<string, JsonNode> kv in toolEx.Details)
			{
				if (kv.Key == "ok" || kv.Key == "error")
				{
					continue;
				}
				payload[kv.Key] = kv.Value?.DeepClone();
			}
		}
		return Json(payload);
	}

	/// <summary>
	/// Makes sure a payload already flagged as an error carries ok:false and an error string;
	/// non-JSON text is wrapped as {ok:false, error:text, tool}.  Richer payloads keep all fields.
	/// </summary>
	public static string NormalizeErrorPayload(string tool, string text)
	{
		JsonObject obj = null;
		try
		{
			obj = JsonNode.Parse(text ?? "") as JsonObject;
		}
		catch (Exception)
		{
		}
		if (obj == null)
		{
			return ErrorJson(tool, new McpToolException(string.IsNullOrEmpty(text) ? "tool failed" : text));
		}
		bool changed = false;
		if (!(obj.TryGetPropertyValue("ok", out JsonNode okNode) && okNode is JsonValue okValue &&
			okValue.TryGetValue(out bool ok) && !ok))
		{
			obj["ok"] = false;
			changed = true;
		}
		if (!obj.TryGetPropertyValue("error", out JsonNode errorNode) || errorNode == null || errorNode.ToString().Length == 0)
		{
			string message = obj.TryGetPropertyValue("message", out JsonNode messageNode) && messageNode != null && messageNode.ToString().Length > 0
				? messageNode.ToString()
				: obj.TryGetPropertyValue("error_code", out JsonNode codeNode) && codeNode != null
					? "tool failed with error_code " + codeNode.ToJsonString()
					: "tool failed";
			obj["error"] = message;
			changed = true;
		}
		return changed ? Json(obj) : text;
	}

	public static string Call(string name, JsonObject args)
	{
		lock (CallLock)
		{
			if (!StructuredFailureTools.Contains(name))
			{
				return CallCore(name, args);
			}
			try
			{
				return CallCore(name, args);
			}
			catch (McpToolException ex) when (!ex.Unexpected)
			{
				// Thrown before a region was left on the sheet (bad arguments, parse errors, rejected
				// expression, worksheet not found); post-insert failures roll back in McpLive.
				return Json(McpLive.FailurePayload(ErrorMessage(ex)));
			}
			catch (Exception ex) when (ex is not McpToolException)
			{
				// Unexpected (COM/reflection/...) failure: McpServer reports it with isError:true,
				// still as the structured evaluation payload.
				throw new McpToolException(ErrorMessage(ex)) { Unexpected = true };
			}
		}
	}

	private static string CallCore(string name, JsonObject args)
	{
		switch (name)
		{
		case "mathcad_status":
			return Json(StatusSnapshot());
		case "mathcad_open":
			return Json(WithOk(OpenWorksheet(StrArg(args, "path"))));
		case "mathcad_open_ex":
			return Json(WithOk(OpenWorksheetEx(args)));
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
			// Mathcad keeps/recreates one pristine blank Untitled sheet after the last close:
			// that is success, not a leftover.
			if (after == 0 || RemainingArePristineBlank(app))
			{
				return Json(new JsonObject
				{
					["ok"] = true,
					["closed"] = before,
					["remaining"] = 0,
					["pristine_blank"] = after > 0
				});
			}
			return Json(new JsonObject
			{
				["ok"] = false,
				["closed"] = Math.Max(0, before - after),
				["remaining"] = after,
				["pristine_blank"] = false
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
			return Json(new JsonObject { ["ok"] = true, ["closed"] = true, ["closedIndex"] = index });
		}
		case "mathcad_save":
		{
			(object ws, _) = ResolveWorksheet(args);
			McpReflect.Invoke(ws, "Save");
			return Json(new JsonObject { ["ok"] = true });
		}
		case "mathcad_save_as":
		{
			(object ws, int index) = ResolveWorksheet(args);
			string requestedPath = StrArg(args, "path") ?? throw new McpToolException("path is required");
			string path = ToWinPath(requestedPath);
			JsonObject saved = SaveAsPreservingTitle(ws, path, index);
			if (!string.IsNullOrEmpty(requestedPath))
			{
				saved["requestedPath"] = requestedPath;
			}
			return Json(saved);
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
			object result = McpReflect.Invoke(ws, "OutputGetValue", alias);
			if (result == null)
			{
				return Json(new JsonObject { ["error"] = "no result (null)" });
			}
			if (TryInt(result, "ErrorCode", out int errorCode) && errorCode != 0)
			{
				return Json(new JsonObject
				{
					["error"] = "alias '" + alias + "' not found or not an output control",
					["error_code"] = errorCode
				});
			}
			string value = "";
			if (SafeGet(result, "StringResult", out object stringResult) && stringResult is string text)
			{
				value = text;
			}
			else
			{
				value = Convert.ToString(McpReflect.Invoke(ws, "OutputGetStringValue", alias)) ?? "";
			}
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
			object result = McpReflect.Invoke(ws, "OutputGetValue", alias);
			if (result == null)
			{
				return Json(new JsonObject { ["error"] = "no result (null)" });
			}
			if (TryInt(result, "ErrorCode", out int errorCode) && errorCode != 0)
			{
				return Json(new JsonObject
				{
					["error"] = "alias '" + alias + "' not found or not an output control",
					["error_code"] = errorCode
				});
			}
			if (SafeGet(result, "StringResult", out object stringResult) && stringResult is string text)
			{
				return Json(new JsonObject { ["value"] = text });
			}
			return Json(new JsonObject { ["error"] = "alias '" + alias + "' has no string or S-expression result" });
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
		case "mathcad_define":
		{
			object ws = WorksheetAt(args);
			string defName = RequiredStr(args, "name");
			string expression = RequiredStr(args, "expression");
			string units = StrArg(args, "units");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.Define(ws, defName, expression, units, at));
		}
		case "mathcad_evaluate":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			string units = StrArg(args, "units");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.Evaluate(ws, expression, units, at));
		}
		case "mathcad_insert_text":
		{
			object ws = WorksheetAt(args);
			string text = RequiredStr(args, "text");
			string style = StrArg(args, "style");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertText(ws, text, style, at));
		}
		case "mathcad_list_regions":
			return Json(McpLive.ListRegions(WorksheetAt(args)));
		case "mathcad_delete_region":
		{
			// index here is the region index, so only the worksheet name/path selects the sheet.
			JsonObject wsArgs = new JsonObject();
			if (args.TryGetPropertyValue("worksheet", out JsonNode wsNode) && wsNode != null)
			{
				wsArgs["worksheet"] = wsNode.DeepClone();
			}
			object ws = WorksheetAt(wsArgs);
			int? regionIndex = null;
			if (args.TryGetPropertyValue("index", out JsonNode regionNode) && regionNode != null)
			{
				regionIndex = ParseIntNode(regionNode, "index");
			}
			string regionName = StrArg(args, "name");
			string regionContent = StrArg(args, "content");
			int selectorCount = (regionIndex.HasValue ? 1 : 0) + (regionName != null ? 1 : 0) + (regionContent != null ? 1 : 0);
			if (selectorCount > 1)
			{
				throw new McpToolException("pass only one of index, name or content");
			}
			return Json(McpLive.DeleteRegion(ws, regionIndex, regionName, regionContent));
		}
		case "mathcad_move_region":
		{
			// index here is the region index, so only the worksheet name/path selects the sheet.
			JsonObject wsArgs = new JsonObject();
			if (args.TryGetPropertyValue("worksheet", out JsonNode wsNode) && wsNode != null)
			{
				wsArgs["worksheet"] = wsNode.DeepClone();
			}
			object ws = WorksheetAt(wsArgs);
			int? regionIndex = null;
			if (args.TryGetPropertyValue("index", out JsonNode regionNode) && regionNode != null)
			{
				regionIndex = ParseIntNode(regionNode, "index");
			}
			string regionName = StrArg(args, "name");
			string regionContent = StrArg(args, "content");
			int selectorCount = (regionIndex.HasValue ? 1 : 0) + (regionName != null ? 1 : 0) + (regionContent != null ? 1 : 0);
			if (selectorCount > 1)
			{
				throw new McpToolException("pass only one of index, name or content");
			}
			bool hasAt = args.TryGetPropertyValue("at", out JsonNode atNode) && atNode != null;
			bool hasBy = args.TryGetPropertyValue("by", out JsonNode byNode) && byNode != null;
			if (hasAt == hasBy)
			{
				throw new McpToolException("pass exactly one of at:{x,y} or by:{dx,dy}");
			}
			System.Windows.Point? at = hasAt ? AtArg(args) : null;
			System.Windows.Vector? by = hasBy ? ByArg(byNode) : null;
			return Json(McpLive.MoveRegion(ws, regionIndex, regionName, regionContent, at, by));
		}
		case "mathcad_evaluate_expression":
		{
			string expression = RequiredStr(args, "expression");
			string units = StrArg(args, "units");
			JsonObject variables = null;
			if (args.TryGetPropertyValue("variables", out JsonNode variablesNode) && variablesNode != null)
			{
				if (variablesNode is not JsonObject varsObject)
				{
					throw new McpToolException("variables must be an object");
				}
				variables = varsObject;
			}
			return Json(McpLive.EvaluateExpression(App(), expression, variables, units));
		}
		case "mathcad_define_matrix":
		{
			object ws = WorksheetAt(args);
			string matrixName = RequiredStr(args, "name");
			if (!args.TryGetPropertyValue("values", out JsonNode valuesNode) || valuesNode == null)
			{
				throw new McpToolException("values is required");
			}
			double[,] data = ParseMatrix2D(valuesNode, out int rows, out int cols);
			if ((long)rows * cols > 10000)
			{
				throw new McpToolException("matrix is too large (limit 10000 elements)");
			}
			double[][] rowsData = new double[rows][];
			for (int r = 0; r < rows; r++)
			{
				rowsData[r] = new double[cols];
				for (int c = 0; c < cols; c++)
				{
					rowsData[r][c] = data[r, c];
				}
			}
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.DefineMatrix(ws, matrixName, rowsData, at));
		}
		case "mathcad_define_range":
		{
			object ws = WorksheetAt(args);
			string rangeName = RequiredStr(args, "name");
			string start = RequiredStr(args, "start");
			string end = RequiredStr(args, "end");
			string step = StrArg(args, "step");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.DefineRange(ws, rangeName, start, end, step, at));
		}
		case "mathcad_insert_derivative":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			string variable = RequiredStr(args, "variable");
			int order = 0;
			if (args.TryGetPropertyValue("order", out JsonNode orderNode) && orderNode != null)
			{
				order = ParseIntNode(orderNode, "order");
			}
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertDerivative(ws, expression, variable, order, at));
		}
		case "mathcad_insert_integral":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			string variable = RequiredStr(args, "variable");
			string lower = StrArg(args, "lower");
			string upper = StrArg(args, "upper");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertIntegral(ws, expression, variable, lower, upper, at));
		}
		case "mathcad_insert_sum":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			string variable = RequiredStr(args, "variable");
			string lower = RequiredStr(args, "lower");
			string upper = RequiredStr(args, "upper");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertSum(ws, expression, variable, lower, upper, product: false, at: at));
		}
		case "mathcad_insert_product":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			string variable = RequiredStr(args, "variable");
			string lower = RequiredStr(args, "lower");
			string upper = RequiredStr(args, "upper");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertSum(ws, expression, variable, lower, upper, product: true, at: at));
		}
		case "mathcad_insert_limit":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			string variable = RequiredStr(args, "variable");
			string approach = RequiredStr(args, "approach");
			string side = StrArg(args, "side");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertLimit(ws, expression, variable, approach, side, at));
		}
		case "mathcad_symbolic":
		{
			object ws = WorksheetAt(args);
			string expression = RequiredStr(args, "expression");
			List<string> keywords = null;
			if (args.TryGetPropertyValue("keywords", out JsonNode keywordsNode) && keywordsNode != null)
			{
				if (keywordsNode is not JsonArray keywordArray)
				{
					throw new McpToolException("keywords must be an array of strings");
				}
				keywords = new List<string>();
				foreach (JsonNode keywordNode in keywordArray)
				{
					if (keywordNode is JsonValue keywordValue && keywordValue.TryGetValue<string>(out string keyword))
					{
						keywords.Add(keyword);
					}
					else
					{
						throw new McpToolException("keywords must be an array of strings");
					}
				}
			}
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.Symbolic(ws, expression, keywords, at));
		}
		case "mathcad_insert_raw":
		{
			object ws = WorksheetAt(args);
			string sexpr = RequiredStr(args, "sexpr");
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.InsertRaw(ws, sexpr, at));
		}
		case "mathcad_solve_block":
		{
			object ws = WorksheetAt(args);
			if (!args.TryGetPropertyValue("guesses", out JsonNode guessesNode) || guessesNode is not JsonObject guessesObj)
			{
				throw new McpToolException("guesses must be an object mapping variable name to value");
			}
			if (!args.TryGetPropertyValue("constraints", out JsonNode constraintsNode) || constraintsNode is not JsonArray constraintsArr)
			{
				throw new McpToolException("constraints must be an array of relation strings");
			}
			if (!args.TryGetPropertyValue("find", out JsonNode findNode) || findNode is not JsonArray findArr)
			{
				throw new McpToolException("find must be an array of variable names");
			}
			bool bind = BoolArg(args, "bind", true);
			List<string> post = null;
			if (args.TryGetPropertyValue("post", out JsonNode postNode) && postNode != null)
			{
				if (postNode is not JsonArray postArr)
				{
					throw new McpToolException("post must be an array of expression strings");
				}
				post = new List<string>();
				for (int i = 0; i < postArr.Count; i++)
				{
					if (postArr[i] is JsonValue postValue && postValue.TryGetValue<string>(out string postText) && !string.IsNullOrWhiteSpace(postText))
					{
						post.Add(postText);
					}
					else
					{
						throw new McpToolException($"post[{i}] must be a non-empty expression string");
					}
				}
			}
			string onConflict = (StrArg(args, "on_conflict") ?? "error").Trim().ToLowerInvariant();
			if (onConflict.Length == 0)
			{
				onConflict = "error";
			}
			if (onConflict != "error" && onConflict != "skip")
			{
				throw new McpToolException("on_conflict must be \"error\" or \"skip\"");
			}
			bool postInsert = BoolArg(args, "post_insert", true);
			System.Windows.Point? at = AtArg(args);
			return Json(McpLive.SolveBlock(ws, guessesObj, constraintsArr, findArr, bind, post, onConflict, postInsert, at));
		}
		case "mathcad_print_preview":
		{
			object ws = WorksheetAt(args);
			string requestedBase = null;
			if (args.TryGetPropertyValue("path", out JsonNode pathNode) && pathNode != null)
			{
				if (pathNode is not JsonValue pathVal || !pathVal.TryGetValue<string>(out requestedBase))
				{
					throw new McpToolException("path must be a string, e.g. /tmp/preview");
				}
			}
			string baseWin = null;
			if (!string.IsNullOrWhiteSpace(requestedBase))
			{
				baseWin = ToWinPath(requestedBase.Trim());
				if (baseWin.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || baseWin.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
				{
					baseWin = baseWin.Substring(0, baseWin.Length - 4);
				}
				bool absolute = (baseWin.Length >= 2 && baseWin[1] == ':') || baseWin.StartsWith("\\\\") || baseWin.StartsWith("\\");
				if (!absolute)
				{
					throw new McpToolException("path must be a string absolute path like /tmp/preview or Z:\\tmp\\preview");
				}
				if (baseWin.EndsWith('\\') || baseWin.EndsWith('/') || baseWin.EndsWith(':'))
				{
					throw new McpToolException("path must name an output file base, e.g. /tmp/preview");
				}
			}
			else
			{
				requestedBase = null;
			}
			return Json(McpLive.PrintPreview(ws, baseWin, requestedBase, PagesArg(args)));
		}
		case "mathcad_quit":
			return Json(Quit(args));
		case "mathcad_workspace_create":
			return Json(WithOk(WorkspaceCreate(args)));
		case "mathcad_help":
			return Json(Help(args));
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
		object sheets = McpReflect.GetProperty(app, "Worksheets");
		if (!McpReflect.TryGetProperty(sheets, "Count", out object raw) || raw == null)
		{
			throw new McpToolException("could not read Worksheets.Count");
		}
		return Convert.ToInt32(raw, CultureInfo.InvariantCulture);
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
			["worksheets"] = count,
			// Same rule as close_all/quit: empty, or only pristine blank Untitled sheets.
			["pristine_blank"] = count == 0 || RemainingArePristineBlank(app)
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
				snapshot["activeWorksheet"] = WorksheetInfo(active, idx, active: true);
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
		return OpenedWorksheetInfo(app, ws);
	}

	/// <summary>
	/// Worksheet info for a sheet just returned by Open/OpenEx: activates it (Mathcad makes the
	/// opened sheet active anyway, but may not have settled yet), then reads the active flag from
	/// Application.ActiveWorksheet so it matches what list_worksheets reports right afterwards.
	/// </summary>
	private static JsonObject OpenedWorksheetInfo(object app, object ws)
	{
		try
		{
			McpReflect.Invoke(ws, "Activate");
		}
		catch (Exception)
		{
		}
		int count = WorksheetCount(app);
		int index = IndexOfWorksheet(app, ws, count - 1);
		return WorksheetInfo(ws, index, active: IsActiveIndex(app, index));
	}

	/// <summary>
	/// Returns a copy of a worksheet info object with "ok": true as its first field (uniform envelope
	/// for workspace_create / open / open_ex); every existing field is kept in order.
	/// </summary>
	private static JsonObject WithOk(JsonObject info)
	{
		JsonObject result = new JsonObject { ["ok"] = true };
		List<KeyValuePair<string, JsonNode>> fields = info.ToList();
		info.Clear();
		foreach (KeyValuePair<string, JsonNode> kv in fields)
		{
			result[kv.Key] = kv.Value;
		}
		return result;
	}

	/// <summary>True when Application.ActiveWorksheet resolves to the worksheet at index (same rule as list_worksheets).</summary>
	private static bool IsActiveIndex(object app, int index)
	{
		try
		{
			object active = GetActiveWorksheet(app);
			return active != null && index >= 0 && IndexOfWorksheet(app, active, -1) == index;
		}
		catch (Exception)
		{
			return false;
		}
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
		args.TryGetPropertyValue("options", out JsonNode optionsNode);
		if (optionsNode != null && optionsNode is not JsonObject)
		{
			throw new McpToolException("options must be an object");
		}
		if (optionsNode is JsonObject opts)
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
		JsonObject info = OpenedWorksheetInfo(app, ws);
		if (optionResults.Count > 0)
		{
			info["optionResults"] = optionResults;
		}
		return info;
	}

	/// <summary>
	/// SaveAs that keeps the live worksheet title: Mathcad may clear or reset it on SaveAs, so the
	/// title captured beforehand is re-applied. Mathcad does not store the title in the .mcdx, so a
	/// reopened file still reports an empty title. The result's active flag uses the same
	/// IsActiveIndex (Application.ActiveWorksheet) rule as open/workspace_create.
	/// </summary>
	private static JsonObject SaveAsPreservingTitle(object ws, string path, int index)
	{
		bool hadTitle = TryInvokeString(ws, "GetTitle", out string title) && title.Length > 0;
		McpReflect.Invoke(ws, "SaveAs", path);
		bool reapplied = false;
		if (hadTitle)
		{
			TryInvokeString(ws, "GetTitle", out string after);
			if (!string.Equals(after, title, StringComparison.Ordinal))
			{
				McpReflect.Invoke(ws, "SetTitle", title);
				reapplied = true;
			}
			// The title must be in the saved file, not just in memory: save again when it was
			// re-applied or the sheet is still marked modified after SaveAs.
			if (reapplied || GetBool(ws, "Modified", false))
			{
				McpReflect.Invoke(ws, "Save");
			}
		}
		JsonObject result = new JsonObject { ["ok"] = true, ["path"] = path };
		if (TryInvokeString(ws, "GetTitle", out string finalTitle))
		{
			result["title"] = finalTitle;
		}
		result["active"] = IsActiveIndex(App(), index);
		return result;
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
		object active = GetActiveWorksheet(app);
		if (active == null)
		{
			return new JsonObject { ["active"] = null };
		}
		int idx = IndexOfWorksheet(app, active, -1);
		return WorksheetInfo(active, idx, active: true);
	}

	private static bool RemainingArePristineBlank(object app)
	{
		try
		{
			object sheets = McpReflect.GetProperty(app, "Worksheets");
			int count = GetStrictInt(sheets, "Count");
			if (count == 0)
			{
				return true;
			}
			for (int i = 0; i < count; i++)
			{
				object ws = McpReflect.Invoke(sheets, "Item", i);
				if (ws == null)
				{
					return false;
				}
				string full = GetString(ws, "FullName", "");
				string name = GetString(ws, "Name", "");
				if (full.Length > 0 || !name.StartsWith("Untitled", StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				if (GetBool(ws, "Modified", true))
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static JsonObject Quit(JsonObject args)
	{
		int saveOption = SaveOptionValue(StrArg(args, "save") ?? "discard");
		object app = App();
		int closed = 0;
		int failed = 0;
		int initial = 0;
		try
		{
			initial = WorksheetCount(app);
			int guard = initial + 8;
			while (closed < initial && guard-- > 0)
			{
				object sheets = McpReflect.GetProperty(app, "Worksheets");
				int count = WorksheetCount(app);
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
						// A closed or disposed worksheet cannot report IsOpen; treat as closed.
						isOpen = false;
						break;
					}
					Thread.Sleep(50);
				}
				if (isOpen)
				{
					failed++;
					continue;
				}
				closed++;
			}
		}
		catch (Exception)
		{
			failed++;
		}
		int leftOpen;
		try
		{
			leftOpen = WorksheetCount(app);
		}
		catch (Exception)
		{
			leftOpen = -1;
		}
		bool pristineOk = leftOpen > 0 && RemainingArePristineBlank(app);
		IntPtr hwnd = FindMainWindow();
		bool canQuit = hwnd != IntPtr.Zero && failed == 0 && (leftOpen == 0 || pristineOk);
		if (canQuit)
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
				// Only kill after a clean close loop and no user worksheets left open.
				try
				{
					int remaining = WorksheetCount(app);
					if (remaining == 0 || RemainingArePristineBlank(app))
					{
						using System.Diagnostics.Process self = System.Diagnostics.Process.GetCurrentProcess();
						self.Kill();
					}
				}
				catch (Exception)
				{
				}
			});
		}
		else if (failed > 0 || leftOpen != 0)
		{
			CoreLogger.Write("mcp", "quit skipped: failed=" + failed + " leftOpen=" + leftOpen);
		}
		JsonObject result = new JsonObject
		{
			["ok"] = canQuit,
			["was_running"] = true,
			["closed"] = closed,
			// A pristine blank Untitled sheet Mathcad recreates after the last close is not a leftover.
			["remaining"] = pristineOk ? 0 : leftOpen,
			["pristine_blank"] = pristineOk,
			["close_failures"] = failed,
			["graceful"] = canQuit,
			["forced_kill"] = false
		};
		if (!canQuit)
		{
			result["error"] = failed > 0 || (leftOpen != 0 && !pristineOk)
				? "quit skipped: worksheets did not all close cleanly (failed=" + failed + ", remaining=" + leftOpen + "); resolve prompts or unsaved worksheets first"
				: "quit skipped: main window not found";
		}
		return result;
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

	private static object GetActiveWorksheet(object app)
	{
		if (!McpReflect.TryGetProperty(app, "ActiveWorksheet", out object active))
		{
			return null;
		}
		return active;
	}

	private static JsonArray ListWorksheets()
	{
		object app = App();
		object sheets = McpReflect.GetProperty(app, "Worksheets");
		int count = GetStrictInt(sheets, "Count");
		object active = null;
		try
		{
			active = GetActiveWorksheet(app);
		}
		catch (Exception)
		{
			active = null;
		}
		int activeIndex = active != null ? IndexOfWorksheet(app, active, -1) : -1;
		JsonArray list = new JsonArray();
		for (int i = 0; i < count; i++)
		{
			object ws = McpReflect.Invoke(sheets, "Item", i);
			list.Add(WorksheetInfo(ws, i, active: i == activeIndex));
		}
		return list;
	}

	private static (object ws, int index) ResolveWorksheet(JsonObject args)
	{
		object app = App();
		object sheets = McpReflect.GetProperty(app, "Worksheets");
		int count = GetStrictInt(sheets, "Count");

		string byName = StrArg(args, "worksheet");
		if (!string.IsNullOrEmpty(byName))
		{
			string win = ToWinPath(byName);
			string rawBase = BaseName(byName);
			string rawStem = StripExtension(rawBase);
			bool hasDirectory = byName.IndexOf('/') >= 0 || byName.IndexOf('\\') >= 0 || (byName.Length >= 2 && byName[1] == ':');
			List<string> names = new List<string>();
			List<(object ws, int index)> matches = new List<(object ws, int index)>();
			for (int i = 0; i < count; i++)
			{
				object ws = McpReflect.Invoke(sheets, "Item", i);
				string name = GetStrictString(ws, "Name");
				string full = GetStrictString(ws, "FullName");
				names.Add(name.Length > 0 ? name : full);
				string fullBase = BaseName(full);
				string fullStem = StripExtension(fullBase);
				bool match;
				if (hasDirectory)
				{
					match = string.Equals(full, byName, StringComparison.OrdinalIgnoreCase) ||
						string.Equals(full, win, StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					match = string.Equals(name, byName, StringComparison.OrdinalIgnoreCase) ||
						string.Equals(name, rawStem, StringComparison.OrdinalIgnoreCase) ||
						string.Equals(fullBase, rawBase, StringComparison.OrdinalIgnoreCase) ||
						string.Equals(fullStem, rawStem, StringComparison.OrdinalIgnoreCase) ||
						string.Equals(full, byName, StringComparison.OrdinalIgnoreCase) ||
						string.Equals(fullBase, byName, StringComparison.OrdinalIgnoreCase);
				}
				if (match)
				{
					matches.Add((ws, i));
				}
			}
			if (matches.Count == 1)
			{
				return matches[0];
			}
			if (matches.Count > 1)
			{
				throw new McpToolException("worksheet '" + byName + "' is ambiguous: matches " + string.Join(", ", matches.Select(m => m.index + ":" + names[m.index])) +
					"; pass index or a full path");
			}
			throw new McpToolException("no open worksheet matches '" + byName + "' (open: " + string.Join(", ", names) + ")");
		}

		if (args.TryGetPropertyValue("index", out JsonNode indexNode) && indexNode != null)
		{
			int index = ParseIntNode(indexNode, "index");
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

		// Default: the active worksheet.
		object active = GetActiveWorksheet(app);
		if (active == null)
		{
			throw new McpToolException("no active worksheet; open or create one, or pass index or worksheet");
		}
		int activeIndex = IndexOfWorksheet(app, active, -1);
		if (activeIndex < 0)
		{
			throw new McpToolException("active worksheet is not in the Worksheets collection; pass index or worksheet");
		}
		return (active, activeIndex);
	}

	private static object WorksheetAt(JsonObject args) => ResolveWorksheet(args).ws;

	private static int IndexOfWorksheet(object app, object ws, int fallback)
	{
		string full = GetString(ws, "FullName", "");
		string name = GetString(ws, "Name", "");
		try
		{
			full = GetStrictString(ws, "FullName");
			name = GetStrictString(ws, "Name");
		}
		catch (Exception)
		{
		}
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

	private static JsonObject WorksheetInfo(object ws, int index, bool active = false)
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
				["readOnly"] = true,
				["active"] = active
			};
		}
		string name = GetStrictString(ws, "Name");
		string fullName = GetStrictString(ws, "FullName");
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
			["readOnly"] = readOnly,
			["active"] = active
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

	private const int MaxMatrixElements = 100000;

	private static readonly Dictionary<Type, MethodInfo> MatrixElementGetters = new Dictionary<Type, MethodInfo>();

	private static MethodInfo GetMatrixElementMethod(object matrix)
	{
		Type type = matrix.GetType();
		lock (MatrixElementGetters)
		{
			if (MatrixElementGetters.TryGetValue(type, out MethodInfo cached))
			{
				return cached;
			}
		}
		MethodInfo found = null;
		foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
		{
			if (string.Equals(method.Name, "GetMatrixElement", StringComparison.OrdinalIgnoreCase) &&
				method.GetParameters().Length == 3)
			{
				found = method;
				break;
			}
		}
		if (found == null)
		{
			throw new McpToolException("GetMatrixElement not found on " + type.FullName);
		}
		lock (MatrixElementGetters)
		{
			MatrixElementGetters[type] = found;
		}
		return found;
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
			else if (rows > 10000 || cols > 10000 || (long)rows * cols > MaxMatrixElements)
			{
				info["matrix_error"] = $"matrix too large to read ({rows}x{cols}; limit {MaxMatrixElements} elements)";
			}
			else
			{
				MethodInfo getter = GetMatrixElementMethod(matrix);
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
							int erc = Convert.ToInt32(getter.Invoke(matrix, elementArgs), CultureInfo.InvariantCulture);
							double v = Convert.ToDouble(elementArgs[2], CultureInfo.InvariantCulture);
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
							row.Add(null);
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
		int timeout = IntArg(args, "timeout_seconds", 10);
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

	// ------------------------------------------------------------------ workspace

	/// <summary>Compact index returned by mathcad_help without a tool argument.</summary>
	private const string HelpText =
		"Flow: mathcad_workspace_create -> mathcad_define -> mathcad_evaluate / mathcad_solve_block -> mathcad_list_regions -> mathcad_save -> mathcad_close.\n" +
		"Defaults: omit index/worksheet to act on the active worksheet (index is 0-based); close/close_all/quit default to save:\"discard\".\n" +
		"Errors: failures are normal results {ok:false, error, tool?, ...} (isError:false); isError:true only for timeouts and unexpected exceptions.\n" +
		"After close_all, Mathcad keeps one pristine blank Untitled sheet (status shows it with pristine_blank:true); remaining:0 from close_all means no real worksheets.\n" +
		"Expressions use Mathcad Prime syntax (+ - * / ^, sqrt, sin, ln, pi, f(x), comparisons); Linux paths /tmp/x map to Z:\\tmp\\x.\n" +
		"Placement: " + AtHelp + "\n" +
		"Details: mathcad_help {tool:\"<name>\"} gives one tool's arguments and return fields. Tools (prefix mathcad_):\n" +
		"  worksheets: workspace_create, open, open_ex, list_worksheets, active_worksheet, activate, save, save_as, close, close_all, quit, status, visible, set_title\n" +
		"  calculation: recalculate, pause, resume, set_calculation_timeout\n" +
		"  authoring: define, evaluate, insert_text, define_matrix, define_range, insert_raw, list_regions, move_region, delete_region\n" +
		"  calculus/symbolic: insert_derivative, insert_integral, insert_sum, insert_product, insert_limit, symbolic\n" +
		"  solving: solve_block, evaluate_expression (one-shot scratch worksheet)\n" +
		"  print/export: print_preview (print layout as PDF + PNG pages)\n" +
		"  input/output controls (by alias): inputs, outputs, set_value, set_string, set_sexpr, set_matrix, set_values, get_value, get_value_as,\n" +
		"    get_input_value, get_string, get_sexpr, get_matrix, get_input_matrix, get_matrix_as\n" +
		"  help: help";

	/// <summary>Placement rule for the optional at:{x,y} argument of the top-level insert tools.</summary>
	private const string AtHelp =
		"insert tools (define, evaluate, insert_text, define_matrix, define_range, insert_*, symbolic, solve_block) take optional " +
		"at:{x, y} in worksheet DIPs (96 per inch; grid 19.2 typical); x=0 is the left edge of the page body, y=0 the top, larger x = " +
		"further right; omit at to append below the existing regions in the left column. Place regions side by side with different x " +
		"(e.g. x~19 left column, x~400 right column; see layout.pageBodyWidth from mathcad_list_regions). Mathcad evaluates " +
		"top-to-bottom (left-to-right within a row): place a region at a y below the definitions it uses, or it sees them as undefined/units. " +
		"mathcad_list_regions reports each region's at:{x,y}, size:{width,height} and the page layout; plan free space from them. " +
		"An at inside an existing region is rejected with an error naming that region; regions Mathcad moves to make room " +
		"are reported in shifted [{index, from, to}] (+ warnings).";

	private const string EvalFailure ="on failure: {ok:false, error, value:null, units, hint?, region:-1, rolledBack:true} (nothing left on the sheet)";

	/// <summary>Help line for the shifted field of the top-level insert tools.</summary>
	private const string ShiftedHelp =
		"shifted? [{index, from {x, y}, to {x, y}}] = pre-existing regions Mathcad moved during this insert (+ warnings entry); " +
		"omitted when none; mathcad_list_regions reports current positions";

	/// <summary>Per-tool return fields and notes for mathcad_help {tool}; arguments come from the input schema.</summary>
	private static readonly Dictionary<string, string[]> HelpDetails = new Dictionary<string, string[]>(StringComparer.Ordinal)
	{
		["mathcad_workspace_create"] = new[] { "returns: {ok, index, name, title, fullName, modified, readOnly, active, requestedPath?}", "requestedPath echoes the raw path argument (e.g. /tmp/x.mcdx) when one was given; fullName is the normalized Windows path (e.g. Z:\\tmp\\x.mcdx)","best first call: creates, saves (when path given) and titles a new worksheet; the title is live-only (Mathcad does not store it in the .mcdx)" },
		["mathcad_open"] = new[] { "returns: {ok, index, name, title, fullName, modified, readOnly, active}",
			"the opened worksheet is activated; active is read from Application.ActiveWorksheet (matches list_worksheets)",
			"reopened worksheets report title \"\": Mathcad does not store the title in the .mcdx (title is live-only, same as save_as/workspace_create)" },
		["mathcad_open_ex"] = new[] { "returns: {ok, index, name, title, fullName, modified, readOnly, active, optionResults?}",
			"the opened worksheet is activated; active is read from Application.ActiveWorksheet (matches list_worksheets)",
			"reopened worksheets report title \"\": Mathcad does not store the title in the .mcdx (title is live-only, same as save_as/workspace_create)" },
		["mathcad_save_as"] = new[] { "returns: {ok, path, title?, active, requestedPath}",
			"path is the normalized Windows path (e.g. Z:\\tmp\\x.mcdx); requestedPath echoes the raw path argument (e.g. /tmp/x.mcdx)",
			"active is read from Application.ActiveWorksheet (same rule as open/workspace_create/list_worksheets)",
			"the live title is re-applied after SaveAs if Mathcad changed it; Mathcad does not store the title in the .mcdx (a reopened file reports title \"\")" },
		["mathcad_close"] = new[] { "returns: {ok, closed:true, closedIndex}", "closedIndex is the 0-based index the closed worksheet had", "save defaults to \"discard\"; pass \"save\" or \"prompt\" to keep changes" },
		["mathcad_close_all"] = new[] { "returns: {ok, closed, remaining}; the blank Untitled sheet left afterwards counts as closed (pristine_blank:true)" },
		["mathcad_quit"] = new[] { "returns: close results; never force-kills Mathcad if a close failed or is pending" },
		["mathcad_define"] = new[] { "returns: {ok, name, region, shifted?, warnings?}", "name may be a function f(x); units are multiplied into the definition", ShiftedHelp },
		["mathcad_evaluate"] = new[] { "returns: {ok, value, units, region, error?, shifted?, warnings?}", EvalFailure, "undefined-name errors add hint naming the symbol", ShiftedHelp },
		["mathcad_evaluate_expression"] = new[] { "returns: {ok, value, units}; the scratch worksheet is discarded", EvalFailure },
		["mathcad_insert_text"] = new[] { "returns: {ok, region, style, text, at?, shifted?, warnings?}",
			"at {x, y} = the inserted region's actual position (omitted when unreadable)",
			"style textbox (default) is placed at at; style block/paragraph is a full-width flow region: it does not accept at",
			"  (error) and is inserted below the existing regions",
			ShiftedHelp },
		["mathcad_define_matrix"] = new[] { "returns: {ok, name, region, rows, columns, error?, shifted?, warnings?}", ShiftedHelp },
		["mathcad_define_range"] = new[] { "returns: {ok, name, region, error?, shifted?, warnings?}", "start, step .. end when step is given", ShiftedHelp },
		["mathcad_insert_derivative"] = new[] { "returns: {ok, region, value, units, error?, shifted?, warnings?}", EvalFailure, "the variable must be defined on the worksheet first (e.g. mathcad_define x := 1)",
			"results are numeric evaluations at the variable's current worksheet definition (e.g. with x := 2 defined, d/dx(x^3) returns 12)", ShiftedHelp },
		["mathcad_insert_integral"] = new[] { "returns: {ok, region, value, units, error?, shifted?, warnings?}", EvalFailure, "omit lower/upper for an indefinite integral", ShiftedHelp },
		["mathcad_insert_sum"] = new[] { "returns: {ok, region, value, units, error?, shifted?, warnings?}", EvalFailure, ShiftedHelp },
		["mathcad_insert_product"] = new[] { "returns: {ok, region, value, units, error?, shifted?, warnings?}", EvalFailure, ShiftedHelp },
		["mathcad_insert_limit"] = new[] { "returns: {ok, region, value, units, error?, shifted?, warnings?}", EvalFailure, ShiftedHelp },
		["mathcad_symbolic"] = new[] { "returns: {ok, region, value, resultText, content, units, substituted?, note?, error?, shifted?, warnings?}", EvalFailure,
			"symbolic results use the sheet's current definitions: with x := 2 defined, (x+1)^3 expand gives 27;",
			"  the result then adds substituted:[\"x\"] + note \"defined name(s) substituted from the sheet: x\" (omitted when none)",
			"  use unassigned symbol names (e.g. t) when a symbolic polynomial is wanted", ShiftedHelp },
		["mathcad_insert_raw"] = new[] { "returns: {ok, region, content, value?, error?, shifted?, warnings?}; escape hatch, read-back guarded (rejected input leaves no region)", ShiftedHelp },
		["mathcad_list_regions"] = new[]
		{
			"returns: {count, regions:[{index, type, at?, size?, ...}], layout?}; type math | text | solveBlock | <control type>",
			"at {x, y}: the region's position in worksheet DIPs (96 per inch) on math, text and solveBlock regions (omitted when unreadable);",
			"  pass the same shape as at to the insert tools to place new regions (e.g. a different x for a second column)",
			"size {width, height}: the region's rendered size in DIPs on every region (width 0 / height 28 when unreadable); the",
			"  region occupies [x, x+width) x [y, y+height): an insert at or move target inside it is rejected with an error",
			"positions are current: inserts that move existing regions report them in shifted, so re-list before planning more",
			"layout {pageBodyWidth, pageBodyHeight, gridCellSize {width, height}}: page geometry in DIPs (omitted when unreadable)",
			"math: content, kind definition|evaluation, value?, units?, resultText?, error?, status ok|error",
			"  status:\"error\" = the region has an error (e.g. undefined after a deletion); any value shown there is stale",
			"  stale:true + stale_reason \"worksheet definition H is an unknown of solve block region N, which is in error; its value may be stale\"",
			"    on a definition whose name is an unknown of a solve block with status:\"error\" (bound or not, the block's solution is unknown)",
			"  stale:true + stale_reason \"references stale definition H (solve block region N is in error)\" on any other math region whose",
			"    expression uses a stale name (whole identifiers, transitive); its status and cached value are left as-is, so do not trust it",
			"  trusted:false accompanies every stale:true (definitions and downstream regions); non-stale regions omit trusted",
			"solveBlock: guesses, constraints, solver, values, status ok|error, error? (also set when a constraint/guess is broken)",
			"  hint? \"undefined identifier: Ka\" on a block in error whose guesses/constraints/solver use names with no definition",
			"  provenance vs top-level definitions: bound [names defined with the solved value], unbound [names with no definition]",
			"    (both always present as arrays, possibly empty; empty for a block in error),",
			"  skippedBindings {name: reason} [defined with another value; same shape as solve_block] + warnings [\"solve block solved H = ... but the worksheet defines H := 0.5 (not bound)\"]",
			"text: content"
		},
		["mathcad_delete_region"] = new[]
		{
			"returns: {ok, deleted (0-based index of the removed region), count, warnings?}",
			"pass one selector; zero or several name/content matches is an error; the sheet is recalculated afterwards",
			"errors carry a hint: name not found lists the defined names (unknowns of a solve block in error marked \" (stale)\", e.g. \"A (stale), C\"); content not found notes reopened sheets may re-canonicalize content (e.g. 1.8E-05 -> 1.8 * 10 ^ -5); ambiguous name/content adds candidates [0-based indices] (retry with index)",
			"warnings name regions referencing a deleted definition that are in error after the recalculation (mathcad_list_regions shows",
			"  them with status:\"error\"); references that still evaluate (e.g. C as the built-in coulomb) are not listed; omitted when none",
			"  e.g. \"deleted definition 'C' (was region 0); still referenced by region(s) 1 (indices after this deletion)\"",
			"deleting a definition whose name is an unknown of a remaining solve block (even one in error) also warns,",
			"  e.g. \"solve block region 2 still exists; H is now unbound (delete it with mathcad_delete_region index 2)\" (indices after this deletion)"
		},
		["mathcad_move_region"] = new[]
		{
			"returns: {ok, index (0-based region index after the move), from {x, y}, at {x, y}, status?, error?, warnings?}",
			"select the region like mathcad_delete_region: one of index, name, content (default: active region); same errors, hints and candidates",
			"pass exactly one of at:{x, y} (absolute top-left) or by:{dx, dy} (relative; may be negative); coordinates are worksheet DIPs,",
			"  the same units as the insert tools' at argument and list_regions at (96 per inch); the resulting position must be >= 0",
			"  and must not fall inside another region (list_regions at/size): error \"target position (X, Y) overlaps region N (...)\" + hint",
			"from = position before the move; at = position read back after the move (the requested target when unreadable)",
			"the sheet is recalculated afterwards (a timeout becomes warnings [\"calculation timed out\"]); status:\"error\" + error are added",
			"  when the moved region is now in error (e.g. a definition moved below the regions that use it); region indices may change"
		},
		["mathcad_solve_block"] = new[]
		{
			"returns: {ok, values, value, resultText, region, bound[], unbound[], skippedBindings?, post?, shifted?, warnings?}",
			"  shifted? lists only regions that existed before the call and were moved (not the block, bindings or post regions); " + ShiftedHelp,
			"  value is always a flat array of numbers in find order (one unknown -> [x]); values is the {name: value} map",
			"  bound [\"H\", \"A\"] = names whose x := value definitions were inserted after the block (same shape as list_regions bound;",
			"    solved values are in values/value); skippedBindings {name: reason}",
			"  unbound [names] = find names with no top-level worksheet definition after the call (not in bound or skippedBindings;",
			"    same shape as list_regions unbound); always present, possibly empty; with bind:false = find names not already defined",
			"  post [{expression, ok, value?, resultText?, error?, region, usedSkippedBindings?}]; with post_insert:false items come back with region:-1 and removed:true",
			"conflict (on_conflict \"error\"): {ok:false, error, tool, conflicts:[...], hint}, nothing created",
			"  e.g. error \"solve_block: variable(s) already defined on the worksheet: H\", hint \"pass on_conflict:\\\"skip\\\" to bind only the rest\"",
			"on_conflict \"skip\" binds the rest and warns when post uses a skipped name",
			"warnings also flag a find variable solved negative from a positive guess (add a constraint such as H > 0 for a positive root)",
			"with at the block goes at {x, y} and the bound definitions / post evaluations stack directly below it at the same x"
		},
		["mathcad_print_preview"] = new[]
		{
			"returns: {ok, pdf, images:[{page, path, width, height}], pageCount, dpi, requestedBase?, warnings?}",
			"output is what Mathcad prints (print layout pages: page size, margins, headers/footers), rendered via Mathcad's own PDF export",
			"writes <base>.pdf (all pages) and <base>-1.png, <base>-2.png, ... (width/height in pixels at dpi = [wine] pdf_dpi, default 150)",
			"pdf and image paths are Windows-style (e.g. Z:\\tmp\\preview-1.png = /tmp/preview-1.png); requestedBase echoes the raw path argument",
			"pages [1,3] keeps only those PNGs (others are deleted; the PDF still has every page); pages beyond pageCount add warnings",
			"a PNG write failure adds warnings but keeps the PDF; fails with {ok:false, error:\"print preview failed: ...\"} when no PDF/pages are produced",
			"the export can take a while on large sheets (waits up to 60 s for the print job)"
		},
		["mathcad_set_values"] = new[] { "returns: {count, timeout_seconds, results:[per-item return codes]}" },
		["mathcad_help"] = new[] { "returns: {help, flow, defaults, errors, syntax, placement, tools:{group: [full mathcad_ names]}} (index) or {ok, tool, help} (details for one tool)" }
	};

	/// <summary>Short meanings for arguments whose schema has no (short) description.</summary>
	private static readonly Dictionary<string, string> HelpArgMeanings = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["alias"] = "input/output control alias (see mathcad_inputs / mathcad_outputs)",
		["value"] = "value to set",
		["units"] = "unit expression, e.g. m or kN",
		["expr"] = "S-expression text",
		["values"] = "rows of numbers [[1,2],[3,4]]",
		["items"] = "array of {alias, type real|string|sexpr|matrix, value, units?}",
		["path"] = "worksheet path (.mcdx/.mctx)",
		["title"] = "worksheet title",
		["seconds"] = "timeout in seconds",
		["name"] = "variable name (definition left-hand side)",
		["expression"] = "Mathcad expression, e.g. a*b + sqrt(c)",
		["text"] = "text content",
		["style"] = "textbox (default), block or paragraph (block/paragraph: full-width flow region, no at)",
		["variable"] = "variable of the operation",
		["order"] = "derivative order (default 1)",
		["lower"] = "lower bound",
		["upper"] = "upper bound",
		["approach"] = "value the variable approaches",
		["side"] = "two (default), left or right",
		["keywords"] = "symbolic keywords, e.g. [\"simplify\"]",
		["sexpr"] = "raw equation-editor s-expression",
		["guesses"] = "initial guesses {x:1, y:1}",
		["constraints"] = "relations [\"x + y = 10\", ...]",
		["find"] = "unknowns to solve for [\"x\",\"y\"]",
		["start"] = "range start",
		["end"] = "range end",
		["step"] = "optional second value of the range",
		["on_conflict"] = "error (default) or skip when a guess/find name is already defined",
		["post"] = "expressions evaluated after binding",
		["post_insert"] = "default true; false = preview (post regions removed)",
		["at"] = "optional {x, y} position in worksheet DIPs (x right, y down); omit to append in the left column"
	};

	/// <summary>
	/// No-tool mathcad_help result: the packed help string (unchanged, for compatibility) plus structured
	/// fields parsed from it: flow, defaults, errors, syntax and tools {group: [full mathcad_ names]}.
	/// </summary>
	private static JsonObject HelpIndex()
	{
		string flow = "", defaults = "", errors = "", syntax = "", placement = "";
		JsonObject tools = new JsonObject();
		JsonArray currentGroup = null;
		foreach (string rawLine in HelpText.Split('\n'))
		{
			if (rawLine.StartsWith("Flow:", StringComparison.Ordinal))
			{
				flow = rawLine;
			}
			else if (rawLine.StartsWith("Defaults:", StringComparison.Ordinal))
			{
				defaults = rawLine;
			}
			else if (rawLine.StartsWith("Errors:", StringComparison.Ordinal))
			{
				errors = rawLine;
			}
			else if (rawLine.StartsWith("Expressions ", StringComparison.Ordinal))
			{
				syntax = rawLine;
			}
			else if (rawLine.StartsWith("Placement:", StringComparison.Ordinal))
			{
				placement = rawLine;
			}
			else if (rawLine.StartsWith("    ", StringComparison.Ordinal) && currentGroup != null)
			{
				// Continuation of the previous group's tool list.
				AddHelpToolNames(currentGroup, rawLine);
			}
			else if (rawLine.StartsWith("  ", StringComparison.Ordinal))
			{
				int colon = rawLine.IndexOf(':');
				if (colon < 0)
				{
					continue;
				}
				string group = StripHelpParenthetical(rawLine.Substring(0, colon)).Trim();
				currentGroup = new JsonArray();
				tools[group] = currentGroup;
				AddHelpToolNames(currentGroup, rawLine.Substring(colon + 1));
			}
		}
		return new JsonObject
		{
			["help"] = HelpText,
			["flow"] = flow,
			["defaults"] = defaults,
			["errors"] = errors,
			["syntax"] = syntax,
			["placement"] = placement,
			["tools"] = tools
		};
	}

	/// <summary>Adds "mathcad_"-prefixed names from a comma-separated help tool list (parenthetical notes dropped).</summary>
	private static void AddHelpToolNames(JsonArray target, string list)
	{
		foreach (string part in StripHelpParenthetical(list).Split(','))
		{
			string name = part.Trim();
			if (name.Length > 0)
			{
				target.Add(JsonValue.Create("mathcad_" + name));
			}
		}
	}

	/// <summary>Removes "(...)" notes from a help index fragment.</summary>
	private static string StripHelpParenthetical(string text)
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder(text.Length);
		int depth = 0;
		foreach (char c in text)
		{
			if (c == '(')
			{
				depth++;
			}
			else if (c == ')')
			{
				if (depth > 0)
				{
					depth--;
				}
			}
			else if (depth == 0)
			{
				sb.Append(c);
			}
		}
		return sb.ToString();
	}

	/// <summary>mathcad_help: compact index, or one tool's description, arguments and return fields.</summary>
	private static JsonObject Help(JsonObject args)
	{
		string tool = StrArg(args, "tool")?.Trim() ?? "";
		if (tool.Length == 0)
		{
			return HelpIndex();
		}
		string fullName = tool.StartsWith("mathcad_", StringComparison.Ordinal) ? tool : "mathcad_" + tool;
		int defIndex = Array.FindIndex(ToolDefs, d => string.Equals(d.name, fullName, StringComparison.Ordinal));
		if (defIndex < 0)
		{
			throw new McpToolException("unknown tool '" + tool + "'; call mathcad_help without tool for the list of tools");
		}
		(string name, string description, string schema) def = ToolDefs[defIndex];
		List<string> lines = new List<string> { def.name + ": " + def.description };
		JsonObject schemaObj = JsonNode.Parse(def.schema) as JsonObject;
		JsonObject props = schemaObj?["properties"] as JsonObject;
		HashSet<string> required = new HashSet<string>(StringComparer.Ordinal);
		if (schemaObj?["required"] is JsonArray requiredArr)
		{
			foreach (JsonNode r in requiredArr)
			{
				if (r != null)
				{
					required.Add(r.ToString());
				}
			}
		}
		// delete_region / move_region use index as the REGION index: list their index? and worksheet? separately
		// (from the schema descriptions) instead of the combined worksheet-target line.
		bool worksheetPair = props != null && props.ContainsKey("index") && props.ContainsKey("worksheet") &&
			def.name != "mathcad_delete_region" && def.name != "mathcad_move_region" &&
			(props["index"]?["description"]?.ToString() ?? "").IndexOf("region index", StringComparison.OrdinalIgnoreCase) < 0;
		if (props == null || props.Count == 0)
		{
			lines.Add("args: none");
		}
		else
		{
			lines.Add("args (? = optional):");
			if (worksheetPair)
			{
				lines.Add("  index?, worksheet?: target worksheet by 0-based index or name/path (default: active worksheet)");
			}
			foreach (KeyValuePair<string, JsonNode> prop in props)
			{
				if (worksheetPair && (prop.Key == "index" || prop.Key == "worksheet"))
				{
					continue;
				}
				string meaning = prop.Value?["description"]?.ToString();
				if ((string.IsNullOrEmpty(meaning) || meaning.Length > 110) && HelpArgMeanings.TryGetValue(prop.Key, out string known))
				{
					meaning = known;
				}
				if (string.IsNullOrEmpty(meaning))
				{
					meaning = prop.Value?["type"]?.ToString() ?? "any";
				}
				lines.Add("  " + prop.Key + (required.Contains(prop.Key) ? "" : "?") + ": " + meaning);
			}
		}
		if (HelpDetails.TryGetValue(def.name, out string[] details))
		{
			lines.AddRange(details);
		}
		else
		{
			int returnsAt = def.description.IndexOf("eturns", StringComparison.Ordinal);
			lines.Add(returnsAt > 0 ? "returns: " + def.description.Substring(returnsAt + 6).Trim().TrimEnd('.') : "returns: see description");
		}
		// move_region's at is a move target (no append default); its own HelpDetails explain the coordinates.
		if (props != null && props.ContainsKey("at") && def.name != "mathcad_move_region")
		{
			lines.Add("placement: at:{x, y} in worksheet DIPs (96 per inch; grid 19.2 typical); x=0 left edge of the page body, y=0 top,");
			lines.Add("  larger x = further right; omit at to append below existing regions in the left column; side by side: different x");
			lines.Add("  (e.g. x~19 left column, x~400 right column; see layout.pageBodyWidth from mathcad_list_regions)");
			lines.Add("  Mathcad evaluates top-to-bottom (left-to-right within a row): place a region at y below the definitions it uses");
			lines.Add("  plan free space from mathcad_list_regions at/size; an at inside an existing region is rejected with an error naming it");
			lines.Add("  (\"at position (X, Y) overlaps region N (...)\" + hint); regions Mathcad moves to make room are reported in shifted");
		}
		lines.Add("failure: {ok:false, error, tool?, ...} as a normal result (isError:false)");
		return new JsonObject
		{
			["ok"] = true,
			["tool"] = def.name,
			["help"] = string.Join("\n", lines)
		};
	}

	private static JsonObject WorkspaceCreate(JsonObject args)
	{
		object app = App();
		string path = StrArg(args, "path");
		string target = string.IsNullOrEmpty(path) ? "" : ToWinPath(path);
		object ws = McpReflect.Invoke(app, "Open", "");
		if (ws == null)
		{
			throw new McpToolException("Open returned null for a new worksheet");
		}
		int count = WorksheetCount(app);
		int index = IndexOfWorksheet(app, ws, count - 1);
		if (!string.IsNullOrEmpty(target))
		{
			McpReflect.Invoke(ws, "SaveAs", target);
		}
		string title = StrArg(args, "title");
		if (title == null)
		{
			title = string.IsNullOrEmpty(path)
				? "Untitled"
				: StripExtension(BaseName(path));
			if (title.Length == 0)
			{
				title = "Untitled";
			}
		}
		McpReflect.Invoke(ws, "SetTitle", title);
		object active = null;
		try
		{
			active = GetActiveWorksheet(app);
		}
		catch (Exception)
		{
			active = null;
		}
		int activeIndex = active != null ? IndexOfWorksheet(app, active, -1) : -1;
		JsonObject info = WorksheetInfo(ws, index, active: activeIndex == index);
		if (!string.IsNullOrEmpty(path))
		{
			// Raw caller input (e.g. /tmp/x.mcdx) next to the normalized Windows fullName.
			info["requestedPath"] = path;
		}
		return info;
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

	private static string GetStrictString(object target, string name)
	{
		if (!McpReflect.TryGetProperty(target, name, out object value) || value == null)
		{
			throw new McpToolException("could not read " + target?.GetType().Name + "." + name);
		}
		return value as string ?? Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
	}

	private static int GetStrictInt(object target, string name)
	{
		if (!McpReflect.TryGetProperty(target, name, out object value) || value == null)
		{
			throw new McpToolException("could not read " + target?.GetType().Name + "." + name);
		}
		return Convert.ToInt32(value, CultureInfo.InvariantCulture);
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

	private static readonly Lazy<bool> IsWine = new Lazy<bool>(() =>
	{
		try
		{
			return System.Runtime.InteropServices.NativeLibrary.TryLoad("ntdll.dll", out IntPtr module) &&
				System.Runtime.InteropServices.NativeLibrary.TryGetExport(module, "wine_get_version", out IntPtr _);
		}
		catch (Exception)
		{
			return false;
		}
	});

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
		if (path.StartsWith('/') && IsWine.Value)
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
			return isOperationsOption ? 0 : false;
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

	/// <summary>mathcad_print_preview pages: null for all (omitted or "all"), else the set of 1-based page numbers.</summary>
	private static HashSet<int> PagesArg(JsonObject args)
	{
		if (!args.TryGetPropertyValue("pages", out JsonNode node) || node == null)
		{
			return null;
		}
		HashSet<int> pages = new HashSet<int>();
		if (node is JsonArray array)
		{
			foreach (JsonNode item in array)
			{
				if (item == null)
				{
					throw new McpToolException("pages must be \"all\" or 1-based page numbers");
				}
				pages.Add(ParseIntNode(item, "pages"));
			}
		}
		else if (node is JsonValue value && value.TryGetValue<string>(out string text))
		{
			text = text.Trim();
			if (text.Length == 0 || string.Equals(text, "all", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			foreach (string part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
			{
				if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out int page))
				{
					throw new McpToolException("pages must be \"all\" or 1-based page numbers");
				}
				pages.Add(page);
			}
		}
		else
		{
			pages.Add(ParseIntNode(node, "pages"));
		}
		if (pages.Count == 0)
		{
			throw new McpToolException("pages must not be empty; omit it or pass \"all\" for every page");
		}
		foreach (int page in pages)
		{
			if (page < 1)
			{
				throw new McpToolException("pages are 1-based: " + page + " is not a page number");
			}
		}
		return pages;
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
			if (v.TryGetValue<double>(out double d))
			{
				if (!double.IsFinite(d) || Math.Floor(d) != d || d < int.MinValue || d > int.MaxValue)
				{
					throw new McpToolException(key + " must be an integer");
				}
				return (int)d;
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

	private const string AtArgError = "at must be an object with numeric x and y (>= 0)";

	/// <summary>
	/// Optional insertion point at:{x,y} (worksheet DIPs) for the top-level insert tools; null when
	/// omitted.  x and y must be JSON numbers (int or double), finite and >= 0.
	/// </summary>
	private static System.Windows.Point? AtArg(JsonObject args)
	{
		if (!args.TryGetPropertyValue("at", out JsonNode node) || node == null)
		{
			return null;
		}
		if (node is not JsonObject at)
		{
			throw new McpToolException(AtArgError);
		}
		double x = AtCoordinate(at, "x");
		double y = AtCoordinate(at, "y");
		return new System.Windows.Point(x, y);
	}

	private const string ByArgError = "by must be an object with numeric dx and dy";

	/// <summary>Relative move by:{dx,dy} (worksheet DIPs) for mathcad_move_region; finite JSON numbers, may be negative.</summary>
	private static System.Windows.Vector ByArg(JsonNode node)
	{
		if (node is not JsonObject by)
		{
			throw new McpToolException(ByArgError);
		}
		return new System.Windows.Vector(ByComponent(by, "dx"), ByComponent(by, "dy"));
	}

	private static double ByComponent(JsonObject by, string key)
	{
		if (!by.TryGetPropertyValue(key, out JsonNode node) || node is not JsonValue v)
		{
			throw new McpToolException(ByArgError);
		}
		double value;
		if (v.TryGetValue<double>(out double d))
		{
			value = d;
		}
		else if (v.TryGetValue<long>(out long l))
		{
			value = l;
		}
		else if (v.TryGetValue<int>(out int i))
		{
			value = i;
		}
		else
		{
			throw new McpToolException(ByArgError);
		}
		if (!double.IsFinite(value))
		{
			throw new McpToolException(ByArgError);
		}
		return value;
	}

	private static double AtCoordinate(JsonObject at, string key)
	{
		if (!at.TryGetPropertyValue(key, out JsonNode node) || node is not JsonValue v)
		{
			throw new McpToolException(AtArgError);
		}
		double value;
		if (v.TryGetValue<double>(out double d))
		{
			value = d;
		}
		else if (v.TryGetValue<long>(out long l))
		{
			value = l;
		}
		else if (v.TryGetValue<int>(out int i))
		{
			value = i;
		}
		else
		{
			throw new McpToolException(AtArgError);
		}
		if (!double.IsFinite(value) || value < 0)
		{
			throw new McpToolException(AtArgError);
		}
		return value;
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
				if (!double.IsFinite(d))
				{
					throw new McpToolException(what + " must be a finite number");
				}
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
				if (!double.IsFinite(ds))
				{
					throw new McpToolException(what + " must be a finite number");
				}
				return ds;
			}
		}
		if (double.TryParse(node.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
		{
			if (!double.IsFinite(parsed))
			{
				throw new McpToolException(what + " must be a finite number");
			}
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
