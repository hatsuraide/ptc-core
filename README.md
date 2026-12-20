# Ptc.Core 12.0.0.1 — decompiled, buildable

Source tree for `Ptc.Core.dll` as shipped with **PTC Mathcad Prime 12.0.0.1**
(`AssemblyVersion 12.0.0.1`, strong-name token `c6e6b6be0a20486f`),
recovered from the shipped binary and rebuilt into a normal MSBuild project.

It is here so the library can be read, patched and recompiled instead of
hex-edited. 639 source files, 583 types, no stubs: what compiles is the whole
assembly.

What this build adds, all configured from one `Ptc.Core.ini`:

* **`[license]`** — rolling licence forcing; no provider call, dates reset daily.
* **`[discord]`** — Discord Rich Presence with reconnect/backoff and a live worksheet-name state.
* **`[wine] pdf_patch`** — in-DLL XPS → PDF export (no replacement DLL, no helper binary).
* **`[wine] titlebar`** — real caption/frame on the WPF main window (no window-manager rules).
* **`[mcp]`** — an HTTP MCP endpoint served from inside Mathcad's process (no separate stdio server).

```
Ptc.Core.csproj                  SDK-style project, net8.0-windows (WPF + WinForms)
Properties/AssemblyInfo.cs       version 12.0.0.1, build id, InternalsVisibleTo
Ptc/  Ptc.Core/  Ptc.Wpf/  ...   the decompiled sources (namespace folders)
Ptc.UI/*.xaml                    the two XAML files, re-emitted for the compiler
Ptc.*.xsd  *.xsx                 embedded XML schemas (logical names preserved)
app.config                       user settings keys
Ptc.Core.pubkey.snk              PTC public key, used for public signing
docs/PARITY.md                   what the rebuild was verified against
docs/V11-VS-V12.md               API delta between Prime 11 and Prime 12
tools/postprocess.py             decompiled-output fixups (see below)
tools/apicheck/                  API surface diff tool
tools/pdfharness/                functional test for the in-DLL PDF export
tools/regen.sh                   decompile + postprocess from the shipped DLL
```

## Build

```sh
dotnet build -c Release Ptc.Core.csproj
```

Works on Linux, macOS and Windows. `EnableWindowsTargeting` lets a non-Windows
host compile the Windows desktop target; the output still only *runs* on
Windows.

Output: `bin/Release/net8.0-windows/Ptc.Core.dll` plus `Ptc.Core.dll.config`
(the app.config renamed by the SDK — Mathcad expects that file next to the DLL).

## Editing

Sources are plain C# — change a method, build, drop the DLL in next to
`MathcadPrime.exe`. A few things to know:

* **Assembly identity.** The shipped DLL is strong-name signed. This project
  public-signs with the extracted public key, so the assembly name, version and
  token match the original. That is enough for .NET 8, which does not verify
  signatures. It is *not* a valid signature — anything that actually verifies
  (older .NET Framework hosts, some installers) will reject it.
* **Embedded resources.** The 25 schemas and `Ptc.Core.AppVersion.json` are
  embedded under their original logical names; the runtime asks for them by
  string. Don't rename them.
* **XAML.** `Ptc.FunctionalitiesLimitation/FunctionalitiesLimitationDictionary.xaml`
  is a 877-entry table keyed by `EnumFunctionalityKey` values, and
  `Ptc.UI/ScrollableMessageBox.xaml` is a small dialog. Both are regenerated
  from BAML each time the tree is decompiled — edit them in a branch, not in
  the decompiler output.
* **Decompiled code is not the original source.** Field and local names are
  recovered from metadata where possible, otherwise synthetic (`val`, `flag`,
  `num2`). Behaviour is equivalent, structure is not identical. Compiler
  generated closure classes get renumbered, so the type list differs by a few
  `<>c__DisplayClass` names.

## Regenerating from the shipped DLL

`tools/regen.sh` reruns the whole pipeline (ILSpy project decompile with the
reference assemblies, then `tools/postprocess.py` for the parts ILSpy cannot
emit validly). Point it at a Mathcad Prime 12.0.0.1 install:

```sh
./tools/regen.sh "/path/to/Mathcad Prime 12.0.0.1"
```

The tree in this repo was produced by exactly that script — running it against
the same DLL reproduces these files byte for byte.

## Verifying a build

`tools/apicheck` dumps every public/protected type, field, method, property and
event (decoded signatures) and diffs two assemblies:

```sh
dotnet run --project tools/apicheck -- \
    "/path/to/original/Ptc.Core.dll" bin/Release/net8.0-windows/Ptc.Core.dll
```

Last run against the shipped DLL: **9127 expected members, 0 missing**, and 7
added — `XamlGeneratedNamespace.GeneratedInternalTypeHelper`, which the WPF
markup compiler emits for every XAML assembly. Details in `docs/PARITY.md`.

## Local patches

Everything below is configured from one file, `Ptc.Core.ini` (see
`Ptc.Core.ini.example`). Lookup order, first file that exists wins:

1. the path in the `PTC_CORE_CONFIG` environment variable
2. `Ptc.Core.ini` next to `MathcadPrime.exe`, next to `Ptc.Core.dll`, or in
   the current directory

There is no `license.ini` fallback any more — one file, one name.

### License — `[license]`

`Ptc.License/LicenseManager.cs` carries the licensing edits that used to be
applied by hand to the 11.0.0.0 assembly, with the provider cut out entirely:

| member | stock 12.0.0.1 | this tree |
| --- | --- | --- |
| `IsValidLicense()` | asks `_provider.HasLicense(...)` | always `true`; the provider is never consulted |
| `HasValidLicense` get | `return _hasValidLicense == true` | `true`, or `false` when the ini says `NoLicense` |
| `HasValidLicense` set | stores `value` | forces `_hasValidLicense = true` |
| `DetermineLicenseType()` | derives from provider data | ini `type`, else `Commercial` |
| `UpdateIsEducationalLicense()` | `_provider.IsAcademicLicense()` | true for the `Education*` types |
| `UpdateIssueDate()` | provider | today − `issue_days_ago` (default 7) |
| `UpdateExpirationDate()` | provider | today + `valid_days` (default 365) |
| `UpdateProductCodeAndDerivedValues()` / `UpdateServiceContractNumber()` / `UpdateLicenseBorrowStatus()` | provider | cleared / `CannotBorrow` |
| `RefreshLicense()` | provider round trip | re-dates the rolling window, returns `true` |
| `LaunchLicenseWizardAtStartupIfNeeded()` | opens the wizard when unset | no-op when the ini names a type |

The validity window is relative to today, so it resets every day and on every
hourly refresh: issued one week ago, expiring one year from now, never aging.

```ini
[license]
type = Commercial        ; NoLicense | Trial | Education | EducationSub |
                         ; EducationTerm | Commercial | CommercialSub | CommercialTerm
issue_days_ago = 7
valid_days = 365
```

`NoLicense` reports the build as unlicensed (`HasValidLicense = false`).
Missing file, missing `type=`, or an unknown value falls back to `Commercial`.

### Discord Rich Presence — `[discord]`

`Ptc.Core/DiscordPresence.cs` (new, internal) starts from a
`[ModuleInitializer]` as soon as the assembly loads, on a background thread,
and reconnects by itself: when the socket dies it drops the connection, probes
again after 3 s (backing off 3 -> 5 -> 7 ... -> 15 s while nothing is
listening) and re-sends the activity as soon as Discord is back. The log carries
one line per state change — `connection ended`, `no IPC socket, waiting for
Discord`, `reconnected` — not one per probe. It speaks the Discord IPC protocol directly — no
library, no Discord SDK: 8-byte little-endian frame header (opcode, length),
`HANDSHAKE` (`{"v":1,"client_id":...}`), then `SET_ACTIVITY` every 20 s with
the process start timestamp.

```ini
[discord]
enabled = true
application_id = 1582098569463201885
details = PTC Mathcad Prime
state = file               ; file | off | literal text
# state = Engineering calculations
# large_image = ptc        ; asset key uploaded for the Discord application
# large_text = PTC Mathcad Prime
# socket = /run/user/1000/discord-ipc-0   ; optional, pin the IPC endpoint
```

`state = file` reads the main window title on every update and sends the
worksheet name (`worksheet.mcdx`, `Untitled`) as the presence state, so the
Discord card follows whatever is open. `off` omits the line, anything else is
sent verbatim.

Endpoint probing: the configured `socket`, then `discord-ipc-0..9` in
`$XDG_RUNTIME_DIR` and `$WINE_HOST_XDG_RUNTIME_DIR`, then `/run/user/*` (found
by listing `Z:\run\user`, because Wine hides `XDG_RUNTIME_DIR` from the
Windows environment), then `/tmp`; named pipes `\\.\pipe\discord-ipc-N` are
tried only when not running under Wine. From inside Wine the host Discord's
Unix socket is reachable directly — Wine forwards `AF_UNIX`.

### PDF export in the DLL — `[wine]`

`Ptc.Wine/XpsPdfPatch.cs` (new, internal) starts from its own
`[ModuleInitializer]` and hooks the print path whenever the process is running
under Wine (`ntdll!wine_get_version` resolves) and the ini says
`[wine] pdf_patch = true` (the default):

1. `LoadLibrary("XpsPrint.dll")` and a 12-byte export hot-patch
   (`mov rax, imm64 ; jmp rax`) on `StartXpsPrintJob`, pointing at a managed
   stdcall delegate with the native signature.
2. The hook returns hand-built `IXpsPrintJob` / `IXpsPrintJobStream` COM
   objects (`5ab89b06-…`, `7a77dc5f-…`): writes are captured in memory, `Close`
   parses the XPS with WPF (`XpsDocument` → `FixedDocumentSequence` →
   `DocumentPaginator`), renders each page with `RenderTargetBitmap` and
   JPEG-encodes it, then writes a minimal valid PDF (one `/DCTDecode` image
   XObject per page, page size in points) atomically to `outputFileName`.
   Conversion runs on a dedicated STA thread, so `Close` is safe from any
   caller thread.
3. `winspool.drv!EnumJobsA/W` are hot-patched the same way to a stub that
   returns `TRUE` with zero jobs, so WPF's `PrintQueue.GetPrintJobInfoCollection`
   does not throw after the PDF is written.
4. Errors (bad/empty output path, invalid XPS, cancelled job, timeout) still
   set `XPS_JOB_FAILED` / `XPS_JOB_CANCELLED`, set `jobStatus` and signal the
   completion event — the caller never hangs.

```ini
[wine]
pdf_patch = true             ; false leaves Wine's builtin XpsPrint.dll alone
pdf_dpi = 150                ; 48..600, default 150
```

`pdf_patch = true` needs no replacement DLL, no helper script and no
environment variable: Wine's builtin `XpsPrint.dll` is what gets patched. If a
third-party `XpsPrint.dll` replacement is present next to `MathcadPrime.exe`,
that module is what `LoadLibrary` picks up and the same hook applies, so both
setups work.
`tools/pdfharness` is the functional test: it creates a sample XPS with WPF,
loads `Ptc.Core.dll` to run the patch, calls `StartXpsPrintJob` on Wine's
builtin `XpsPrint.dll`, writes the XPS into the returned stream and checks the
PDF, cancelled job and corrupt-input failure path.

### Titlebar — `[wine]`

`Ptc.Wine/TitlebarPatch.cs` (new, internal) starts from its own
`[ModuleInitializer]` when the process runs under Wine
(`ntdll!wine_get_version` resolves) and `[wine] titlebar = true` (the default).
Mathcad's main window is a WPF `WindowStyle=None` window, so Wine maps it
undecorated and the desktop draws no titlebar. The patch:

1. waits on a background thread for the main window (`Process.MainWindowHandle`,
   falling back to an `EnumWindows` scan for a visible top-level window of this
   process whose title contains "Mathcad");
2. adds `WS_CAPTION | WS_SYSMENU | WS_MINIMIZEBOX | WS_MAXIMIZEBOX |
   WS_THICKFRAME | WS_CLIPSIBLINGS` with `GetWindowLongPtr` / `SetWindowLongPtr`
   and calls `SetWindowPos(SWP_FRAMECHANGED | SWP_NOMOVE | SWP_NOSIZE |
   SWP_NOZORDER | SWP_NOACTIVATE)`. The bits are already present on Mathcad's
   main window, but WPF's custom chrome reports a client rect that covers the
   caption, so Wine's `get_mwm_decorations` keeps `_MOTIF_WM_HINTS` decorations
   at 0. The patch subclasses the window procedure for `WM_NCCALCSIZE` and
   returns `DefWindowProcW` there, giving the window a real non-client area;
   the framed `SetWindowPos` then makes Wine publish decorations, so the
   window manager draws the caption;
3. nudges the window down once when its top is above the caption height
   (`SetWindowPos`, `SWP_NOSIZE | SWP_NOZORDER`), skipped when maximized;
4. watches the style for WPF resetting it (every 2 s for the first minute, then
   every 10 s for another two minutes, up to 10 re-applications) and re-applies
   it, logging each reset.

```ini
[wine]
titlebar = true              ; false leaves the window borderless
```

Nothing else is involved: no window-manager rule, no X11 helper script. If a
desktop rule or launcher helper is already forcing a frame on this window,
remove it — otherwise the frame is applied twice and the window gets a double
titlebar. With `titlebar = false` the window stays borderless, as Wine maps it.

### MCP endpoint — `[mcp]`

`Ptc.Core/Mcp/McpServer.cs` (new, internal) serves an MCP JSON-RPC endpoint
from inside the Mathcad process itself, so the install is just `Ptc.Core.dll`
plus `Ptc.Core.ini` — no launcher, no COM client, no extra executable.

```ini
[mcp]
enabled = true               ; code default is false
port = 8765                  ; default 8765
```

The server starts from its own `[ModuleInitializer]` on a background thread
only when `enabled = true` and never slows startup. It waits for Mathcad's
shell to finish initializing (`Spirit.MathcadPrimeComServerManager.Instance`
reports `_isComServerReady`), then binds a minimal HTTP/1.1 `TcpListener` on
**127.0.0.1 only** — loopback, no authentication, not reachable from other
hosts. `HttpListener`/http.sys is deliberately not used because it is
unreliable under Wine. If the port is already in use the server logs once and
retries every 30 s; a failed bind or tool error never crashes or blocks
Mathcad.

Transport: `POST /mcp` with a JSON-RPC 2.0 body (single message or batch;
JSON reply with `Content-Type: application/json`; notifications and response
objects get `202 Accepted` and no JSON-RPC reply; a UTF-8 BOM is stripped).
`GET /mcp` returns `405` plain text (no SSE stream); unknown paths return
`404`; other methods `405`; missing `Content-Type: application/json` `415`.
Requests are guarded: `Host` must be `127.0.0.1:<port>` or `localhost:<port>`,
an `Origin` header is rejected unless it is a loopback origin (403). Request
bodies are capped at 1 MB, concurrent connections and tool workers are capped,
each request has an 8 s read deadline, and connections are closed after each
response. `initialize` reports `serverInfo.name = "mathcad-mcp-embedded"`,
`ping` answers `{}`, unknown methods return `-32601`, malformed JSON `-32700`,
and bad `tools/call` params (unknown tool, non-object `arguments`, bad types)
`-32602`.

**52 tools**, all flat JSON results, matching the standalone server's shapes (plus the live construct / solve-block tools below):

| group | tools |
| --- | --- |
| status / window | `mathcad_status`, `mathcad_visible`, `mathcad_active_worksheet`, `mathcad_quit` |
| open / close | `mathcad_open`, `mathcad_open_ex`, `mathcad_workspace_create`, `mathcad_list_worksheets`, `mathcad_activate`, `mathcad_close`, `mathcad_close_all`, `mathcad_save`, `mathcad_save_as` |
| calculation | `mathcad_recalculate`, `mathcad_pause`, `mathcad_resume`, `mathcad_set_title`, `mathcad_set_calculation_timeout` |
| authoring | `mathcad_define`, `mathcad_evaluate`, `mathcad_insert_text`, `mathcad_list_regions`, `mathcad_move_region`, `mathcad_delete_region`, `mathcad_evaluate_expression` |
| export | `mathcad_print_preview` (print layout → PDF + PNG page images) |
| constructs | `mathcad_define_matrix`, `mathcad_define_range`, `mathcad_insert_derivative`, `mathcad_insert_integral`, `mathcad_insert_sum`, `mathcad_insert_product`, `mathcad_insert_limit`, `mathcad_symbolic`, `mathcad_insert_raw`, `mathcad_solve_block` |
| aliases | `mathcad_inputs`, `mathcad_outputs` |
| values | `mathcad_set_value`, `mathcad_get_value`, `mathcad_get_value_as`, `mathcad_get_input_value`, `mathcad_set_string`, `mathcad_get_string`, `mathcad_set_sexpr`, `mathcad_get_sexpr`, `mathcad_set_matrix`, `mathcad_get_matrix`, `mathcad_get_input_matrix`, `mathcad_get_matrix_as`, `mathcad_set_values` |
| help | `mathcad_help` (compact index; `{tool}` gives one tool's args + return fields) |

`mathcad_workspace_create {path?, title?}` creates a new worksheet, saves it
to `path` when given (Linux paths map to `Z:\...`), sets the live document
title (default: file name without extension, else `Untitled`; Mathcad does not
store the title in the `.mcdx`, so a reopened file reports an empty title) and returns
`{index, name, fullName, title, active}`. Everywhere `index`/`worksheet` is
optional the default is the **active worksheet** (`Application.ActiveWorksheet`);
if nothing is active the tool returns a clear error. `index` is 0-based.
`mathcad_close`, `mathcad_close_all` and `mathcad_quit` default to
`save:"discard"`. Listings and `mathcad_status` carry an `active` boolean per
worksheet. Tool calls are serialized; a call runs on a worker with a 15 s
timeout (a timeout reports "outcome unknown"). Failed tool calls return a
structured JSON payload with `ok:false` and `error` as a normal result
(`isError:false`, so scripts can keep going and read `hint`, `conflicts`,
`rolledBack`, …); the MCP `isError` flag is reserved for timeouts and
unexpected host exceptions. Bad protocol input (unknown tool, non-object
`arguments`) stays a JSON-RPC `-32602` error. `mathcad_quit` skips both `WM_CLOSE` and the fallback kill when
any worksheet failed to close or a save prompt may still be open.

Typical agent flow: `mathcad_workspace_create` -> `mathcad_define` (variables
and functions) -> `mathcad_evaluate` -> `mathcad_list_regions` ->
`mathcad_save` -> `mathcad_close`. `mathcad_evaluate_expression` is the
one-shot form: it opens a scratch worksheet, defines the supplied variables,
evaluates the expression, recalculates, reads the result and closes the scratch
sheet with discard. Alias-based value tools need Input/Output Control regions in
the worksheet; discover aliases with `mathcad_inputs` / `mathcad_outputs`.

Authoring is **live**: `mathcad_define`, `mathcad_evaluate`,
`mathcad_insert_text` and `mathcad_evaluate_expression` run on the WPF
dispatcher against the open `EngineeringDocument` and use its own
`WorksheetViewModel` (`CreateNewEquation`, `CreateTextboxControl`,
`CreateTextBlockControl`) and calculation engine (`Recalculate` /
`WaitForCalculation`). Regions appear immediately in the UI, mark the worksheet
modified, and results are read from the live `EquationControl.EngineResult` /
`Error*` state. The `.mcdx` package is never rewritten, so human and agent edits
coexist in the same sheet; `mathcad_list_regions` reads the live
`WorksheetItems` collection plus `EngineResult` for each region.

Expression syntax is Mathcad Prime text translated to the equation editor's
S-expression form: numbers (including scientific notation), Unicode/ASCII
identifiers, `+ - * / ^`, unary minus, parentheses, implicit multiplication,
`sqrt`, `abs`, function calls (`sin`, `cos`, `tan`, `exp`, `ln`, `log`, ...,
and user-defined functions), comparisons and logical operators; `pi` maps to
`π`. `mathcad_define` accepts a function signature as `name` (`f(x)` or
`f(x, y)`). `units` on `mathcad_define` multiplies the expression by a Mathcad
unit expression (e.g. `m/s`, `mol/L`); `units` on `mathcad_evaluate` /
`mathcad_evaluate_expression` sets the result scaling/unit override (e.g.
`km/hr`). Note Mathcad's `log(x)` is base-10; use `ln(x)` for natural logarithm.
`mathcad_get_sexpr` reads `OutputGetValue(alias).StringResult`; missing aliases
return an error in both `mathcad_get_string` and `mathcad_get_sexpr`.

### Construct authoring — new tools

All construct tools insert live math regions through the same
`CreateNewEquation` / `RecalculateAndWait` path and return the same flat shape
as `mathcad_evaluate` (`{ok, region, value?, units, error?}`), adding tool
specific fields where useful.

| tool | arguments | s-expression inserted / semantics |
| --- | --- | --- |
| `mathcad_define_matrix` | `name`, `values` (2D number array) | `(:= name (@MATRIX rows cols cells...))`, row-major cells; returns `{ok, name, region, rows, columns}`. Evaluate the name for the matrix result (`value` is a nested array), or call `det(M)` etc. |
| `mathcad_define_range` | `name`, `start`, `end`, `step?` | `(:= name (@RANGE start end))` or `(:= name (@STEPRANGE start (+ start step) end))`. `@STEPRANGE` stores the first value, second value (`start+step`) and upper bound, matching Mathcad's `1, 3 .. 7` syntax. |
| `mathcad_insert_derivative` | `expression`, `variable`, `order?` | `(= (@DERIV var order body))`; `order` omitted emits `@PLACEHOLDER` (first derivative). Numeric evaluation needs the variable defined in the sheet (e.g. `x := 2`). |
| `mathcad_insert_integral` | `expression`, `variable`, `lower?`, `upper?` | Definite: `(= (@INTEGRAL lower upper body var))`. Indefinite (both bounds omitted): `(@SYM_EVAL (@INTEGRAL @PLACEHOLDER @PLACEHOLDER body var))` because Prime rejects numeric evaluation of an indefinite integral; result is symbolic text. One bound without the other is a clear error. |
| `mathcad_insert_sum` / `mathcad_insert_product` | `expression`, `variable`, `lower`, `upper` | `(= (@SUM (@IS var lower) upper body))` / `(= (@PRODUCT (@IS var lower) upper body))`. |
| `mathcad_insert_limit` | `expression`, `variable`, `approach`, `side?` | `(@SYM_EVAL (@LIMIT var approach side body))`; `side` is `two` (default, `@TWO_SIDED`), `left`/`-` (`@LEFT_HAND`) or `right`/`+` (`@RIGHT_HAND`). Prime only evaluates limits symbolically, so this is a symbolic region and returns `value` (numeric when the rendered result parses as a number) plus `resultText`. |
| `mathcad_symbolic` | `expression`, `keywords?` | `(@SYM_EVAL body (@KW_STACK kw1 kw2 ...))`; keywords are bare identifier atoms (`expand`, `factor`, `simplify`, `solve`, ...) — the equation editor labels them `KEYWORD`; an explicit `(@LABEL KEYWORD ...)` node is rejected by the symbolic engine. Returns `{ok, region, value, resultText, units, content}` where `resultText` is the rendered third child of the read-back `@SYM_EVAL` s-expression (Prime's `EngineResult.ResultXml` is a placeholder for symbolic regions). `value` is numeric when the text parses as a number, otherwise the symbolic text. |
| `mathcad_insert_raw` | `sexpr` | Inserts any balanced equation-editor s-expression (the escape hatch for programs, control flow, plots, indexed access, `@DET`, `@ASSIGN`, `@FOR`, `@WHILE`, `@IF`, `@BODY`, `@BREAK`, `@CONTINUE`, `@RETURN`, `@TRY`, etc.). Returns `{ok, region, sexpr, content, value?, units?, error?}`. |
| `mathcad_solve_block` | `guesses` (object), `constraints` (array of relation strings), `find` (array of variable names), `bind?`, `on_conflict?`, `post?`, `post_insert?` | Creates a solve block and returns `{ok, values: {x: 6, y: 4}, value: [[6],[4]], resultText: "6, 4", region, bound, skippedBindings?, post?, warnings?}`. Constraints are infix relations parsed by the same expression grammar (`x + y = 10` -> `(@EQ (+ x y) 10)`; also `!=`, `<`, `>`, `<=`, `>=`). `bind` (default true) defines each solved find variable as `name := value` on the sheet and reports `bound`/`skippedBindings`; `on_conflict` is `"error"` (default: fail before creating anything if a guess/find name is already defined) or `"skip"` (bind the rest, warn when `post` uses a skipped name, mark `usedSkippedBindings`); `post` evaluates expressions after binding; `post_insert:false` removes the temporary post regions (`region:-1, removed:true`). A positive guess converging negative adds a `warnings` entry suggesting a positivity constraint. |

Solve block sequence used inside `McpLive.SolveBlock`: create the block with
`WorksheetViewModel.CreateSolveBlockControl()` (it becomes the active item),
then for each guess `vm.CreateNewEquation("(:= x 1)")`, each constraint
`vm.CreateNewEquation("(@EQ (+ x y) 10)")` and finally the solver
`vm.CreateNewEquation("(= (@APPLY (@LABEL KEYWORD find) (@ARGS (@SEP x y))))")`.
Every inner region is validated by its read-back s-expression and `Commit()`-ed
explicitly; each next region's insertion point is advanced inside the block so
the Guess Values / Constraints / Solver sections stack cleanly; then
`sb.Commit()`, `RecalculateAndWait()`, and the solution matrix is read from the
solver region's `EngineResult` and mapped to the `find` variable names. On a
failed/unsatisfiable solve the block is deleted (`DeleteActiveItem` /
`RemoveItem`), and on success the worksheet's active item is cleared so later
regions land on the worksheet, not inside the block.

**Malformed input behaviour.** Every named tool parses and validates its
arguments before touching the worksheet (`InvalidSExpression` / parser errors
come back as `{ok:false, error}` JSON with `isError:false`).
`mathcad_insert_raw` checks balanced parentheses and strings before insertion,
then reads back `EquationSExpression`; an empty/placeholder read-back, a
Mathcad error on the new region, or placeholders introduced by implicit child
padding (e.g. `(@MATRIX 2 2 1)`) deletes the region and returns an error. All
dispatcher callbacks catch exceptions inside the callback and rethrow on the
MCP worker thread, so a rejected expression can never reach Mathcad's
dispatcher unhandled-exception handler. An unsatisfiable solve block reports
the solver error and removes the partial block; failed evaluation/derivative/
integral/sum/limit/symbolic regions are rolled back (`region:-1,
rolledBack:true`) and unknown identifiers get a `hint` naming the missing
symbol; the sheet stays clean. `mathcad_list_regions` reports `status`
("ok"/"error") per region, unpacks solve blocks (`guesses`, `constraints`,
`solver`, `values`, `bound`, `skippedBindings`, `warnings`) and marks
definitions bound from a broken solve block with `stale:true`.

**Placement.** Every top-level insert tool (`mathcad_define`, `mathcad_evaluate`,
`mathcad_insert_text`, `mathcad_define_matrix`, `mathcad_define_range`,
`mathcad_insert_derivative`/`_integral`/`_sum`/`_product`/`_limit`, `mathcad_symbolic`,
`mathcad_insert_raw`, `mathcad_solve_block`) takes an optional `at:{x, y}` in worksheet
DIPs (96 per inch, grid 19.2 typical; x=0 left edge of the page body, y=0 top, larger x =
further right). Omitting `at` appends below the existing regions in the left column;
different x values lay regions side by side (e.g. x≈19 left, x≈400 right — see
`layout.pageBodyWidth`). `mathcad_solve_block` with `at` stacks its bound definitions and
post evaluations directly below the block at the same x. `mathcad_list_regions` reports
each region's `at:{x,y}` and `size:{width,height}` plus the top-level `layout` (page body size,
grid cell). An explicit `at` that lands inside an existing region is rejected with a clear error
naming the overlapped region (inserts and `move_region`); insertions that make Mathcad auto-move
other regions report `shifted` entries and a warning. `mathcad_insert_text` styles
`block`/`paragraph` are full-width flow regions and reject `at` (use the default `textbox` for
free placement at `at`). Mathcad evaluates top-to-bottom (left-to-right within a row), so a
region must sit at a lower y than the definitions it uses. `mathcad_move_region {index?|name?|content?, at?|by?}`
repositions an existing top-level region (absolute `at:{x,y}` or relative `by:{dx,dy}`),
recalculates and returns `{ok, index, from, at, status?, error?}`.

**Print preview.** `mathcad_print_preview {path?, pages?}` runs Mathcad's own PDF export for
the worksheet (`IEngineeringDocument.SaveAsPdf_ForApiOnly`, captured by the in-DLL Xps→PDF
pipeline) and returns the print-layout output: `<base>.pdf` for all pages plus `<base>-1.png`,
`<base>-2.png`, … page images (`{ok, pdf, images:[{page,path,width,height}], pageCount, dpi}`).
`path` is an absolute base path (Linux path maps to `Z:\...`; `.pdf`/`.png` suffix stripped);
default `Z:\tmp\mathcad-preview-<sheet name>`. `pages` can limit which PNGs are kept (PDF always
has every page). Page PNGs are rendered at the `[wine] pdf_dpi` resolution (default 150).

**Remaining limits.** The infix grammar covers arithmetic, comparisons, logic,
`sqrt`, `abs`, function calls (including `det(M)` as a normal function call),
`pi`, definitions/function definitions and unit scaling; it has no infix
literal/index syntax for matrices or ranges (use `mathcad_define_matrix` /
`mathcad_define_range`, then evaluate the name), no infix program syntax (use
`mathcad_insert_raw`), and no symbolic keyword grammar in infix (use
`mathcad_symbolic`). `mathcad_solve_block` uses Mathcad's own `find` solver
only (guess-based numeric solve; no arbitrary symbolic system solver, and one
solver call per block — `minerr`/`minimize`/`maximize`/`odesolve`/`pdesolve`
or multiple solvers can be sent through `mathcad_insert_raw`). Limits and
indefinite integrals are symbolic regions; definite integrals and derivatives
are numeric evaluation regions. `mathcad_define_matrix` takes literal numbers
only (no unit per element); unit handling on the named construct tools is
limited to what the expression grammar supports (`mathcad_define` /
`mathcad_evaluate` scaling). Symbolic results are returned as Mathcad's
rendered s-expression text, not as a structured expression tree.

Client config (remote HTTP MCP, opencode form; adapt the wrapper for other
clients — the URL is the whole endpoint):

```json
{"mcp": {"servers": {"mathcad": {"type": "remote", "url": "http://127.0.0.1:8765/mcp"}}}}
```

How it reaches Mathcad: the DLL waits for the shell-ready flag, constructs the
same public `Spirit.CMathcadPrimeApplication` real subject that
`MathcadPrimeClassFactory` wraps for COM (worksheets come from
`Worksheets.Item(index)` as `Spirit.CMathcadPrimeWorksheet`), and every call
marshals to the WPF dispatcher through `MathcadPrimeComServerManager`'s
`InvokeDelegate`. Tool calls are serialized on the server.

Not contained in the embedded endpoint: `mathcad_launch` (Mathcad is already
running — the endpoint lives inside it), `mathcad_kill` (use `mathcad_quit`),
`mathcad_subscribe_events`/`mathcad_events_poll` (COM event sinks stay in the
standalone server), and the direct on-disk `.mcdx` package reader
(`mathcad_mcdx_info`/`mathcad_mcdx_regions`/`mathcad_mcdx_results`), which
lives in the separate stdio server. The embedded `mathcad_list_regions` reads
the live open document instead of the package on disk.

Log lines use the `mcp` category (`module init`, `shell ready`,
`listening on 127.0.0.1:<port>`, bind retry, timeouts, request failures).

### Autosave and crash recovery — `[autosave]`

`Ptc.Core/AutosaveService.cs` (module initializer, on by default) snapshots every open
worksheet into a temp folder using Mathcad's detached-copy save (`DetachedCopyOptions` —
the user's documents, paths and dirty flags are untouched; pristine blank Untitled sheets
are skipped). Every tick writes `ws-<n>.mcdx` snapshots + `manifest.json` and updates
`session.json` in the configured folder:

```ini
[autosave]
enabled = true
dir = Z:\tmp\mathcad-autosave
interval_seconds = 60
```

- **Normal close / quit:** `ProcessExit` / `Application.Exit` removes `session.json`,
  `manifest.json` and the snapshots (folder removed when empty).
- **Crash / killed / wedged and restarted:** `session.json` is still there on the next
  start, so the service moves the snapshots to a sibling folder
  `<dir>-recovered-<yyyyMMdd-HHmmss>` (e.g. `Z:\tmp\mathcad-autosave-recovered-…`), reopens
  every recovered `.mcdx` in Mathcad, and starts a fresh autosave session. Recovered
  folders are kept (never auto-deleted) so a save-as in a recovered sheet cannot be lost
  when the autosave folder is cleaned.

### Debug log — `[debug]`

```ini
[debug]
log = /tmp/ptc-core.log
```

One line per event from all subsystems — ini source, licence type/dates,
Discord connect, handshake and the activity reply, Wine patch / PDF job
events and the embedded MCP server (`[mcp]`). Off when unset.

### Packaging — what a fresh install needs

Two files, dropped next to `MathcadPrime.exe`:

```
Ptc.Core.dll          license patch, Discord presence, PDF export, titlebar, MCP endpoint
Ptc.Core.ini          the switches (see sections above)
```

Nothing else is required: the PDF export, the window frame and the MCP
endpoint all live inside `Ptc.Core.dll`, so any workaround DLLs, helper
scripts, environment variables or window-manager rules you may have used
before can be dropped. If a replacement `XpsPrint.dll` is left next to
`MathcadPrime.exe`, that is fine too — the patch hooks whichever
`StartXpsPrintJob` the process loads.

### Stock baseline

Tag `stock-12.0.0.1` is the unmodified rebuild; `git diff stock-12.0.0.1` shows
the full delta on its own. `tools/regen.sh` restores the stock source, so
cherry-pick the patch commits again after regenerating.

## Notes

* Mathcad Prime 11 shipped `Ptc.Core` 11.0.0.0 targeting .NET Framework 4.8.
  Prime 12 moved to net8.0-windows. `docs/V11-VS-V12.md` lists the 299 members
  added and 46 dropped between the two.
* Decompiled with ILSpy 11.3 (`ilspycmd 11.3.0.10298`), reference paths set so
  PresentationCore types resolve.
