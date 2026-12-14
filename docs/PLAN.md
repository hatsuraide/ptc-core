# Plan — "ini + DLL, everything else inside"

Goal: the Mathcad folder needs **two files** — `Ptc.Core.dll` and `Ptc.Core.ini` —
and the app comes up with:

1. the license patch (shipped),
2. Discord Rich Presence (shipped),
3. a PDF export that does not need the `XpsPrint.dll` shim / `xps2pdf.py`,
4. a window frame that does not need the KWin rule / `_window_fix`,
5. an MCP endpoint served from inside the process.

Plus the loose ends: no `license.ini` fallback, Prime logo as the Rich Presence
image, `state = file | off | <text>`.

---

Status: phases 0-4 done and verified under Wine; phase 5 complete except the
manual Save-as-PDF confirmation and retiring the standalone MCP repo.

## Phase 0 — small items

### 0.1 Drop the `license.ini` fallback
`Ptc.Core/CoreIni.cs`: `FileName` only. `PTC_CORE_CONFIG` still wins. Remove
`LegacyFileName` and the fallback loop; update the example and README.

### 0.2 Logo for Rich Presence
The apphost has no icon resource; the square Prime mark is the document icon:
`MCDXFile.ico` → 256×256 RGBA PNG (`assets/mathcad-prime.png`, extracted).
A wordmark also exists at `Help/en/connect/ptc_mathcad_RGB_color.png` (5148×791).

Rich Presence images must be known to Discord. Two ways:
- **app asset** (clean): upload the PNG in the Discord Developer Portal for
  application `1582098569463201885` as e.g. `mathcad_prime`, then
  `large_image = mathcad_prime` — one manual step, best rendering;
- **external asset** (zero manual step): `large_image = mp:external/<md5(url)>/https/<url…>`
  pointing at the PNG in the public repo (raw.githubusercontent.com). Format
  needs a spike against the live client.

The ini accepts either (`large_image` is a free string); `large_text` as before.

### 0.3 `state = file | off | <text>`
- `file` → state is the current worksheet file name (`worksheet.mcdx`,
  `Untitled`); poll the main window title every few seconds (format
  `PTC Mathcad Prime 12.0.0.1 [- ACADEMIC] - <name>`) and re-send
  `SET_ACTIVITY` when it changes;
- `off` → no `state` field;
- anything else → literal text (`Engineering calculations` as today).

---

## Phase 1 — MCP server, separate track (subagent, own repo `mathcad-mcp`)

No DLL changes. Extend the existing stdio server with everything the COM
automation surface offers, and add a direct `.mcdx` reader for what COM cannot
reach:

| area | tools / work |
| --- | --- |
| matrices | `mathcad_set_matrix`, `mathcad_get_matrix` (CreateMatrix, SetMatrixValue, OutputGetMatrixValue) |
| units | `OutputGetRealValueAs`, `OutputGetMatrixValueAs` — read in requested units |
| batch | `ValuesSetter` (AddScalar/Matrix/String/SExpr + `SetValues(seconds)`) — one recalculation per sweep |
| app | `Visible`, `ActiveWorksheet`, `CloseAll`, `OpenEx` + `WorksheetReadonlyOptions` |
| worksheet | working dir, calc timeout (settable), closing prompt, tab name/icon |
| addressing | lookup by name/path; 0-based index stays |
| events | subscribe (`OnWorksheetModified/Saved/Closed/Renamed`, `OnExit`, `OnRequestToUpdateInputs`, states generating/generated) + `mathcad_events_poll` |
| lifecycle | reattach after Mathcad restart (stale RCW), per-call timeout |
| `.mcdx` reader | unzip `mathcad/worksheet.xml`, `mathcad/result.xml`, `mathcad/settings/*`, `docProps/*`; list regions, labels, results, cached errors — the things aliases do not expose |

---

## Phase 2 — PDF patch inside the DLL (replaces `XpsPrint.dll` shim)

Current state: Mathcad's Save-as-PDF writes an XPS through
`XpsPrint.dll!StartXpsPrintJob`; the shim in the app folder captures it, runs
`bin/xps2pdf.py` (PyMuPDF) and also hot-patches `winspool.drv!EnumJobsA/W` so
WPF's `PrintQueue.GetPrintJobInfoCollection` does not throw.

In-DLL design (`[wine] pdf_patch = true`, only when `wine_get_version` exists):

1. On module init: `LoadLibrary("XpsPrint.dll")`, resolve `StartXpsPrintJob`,
   hot-patch the export with a jump to a managed delegate
   (`Marshal.GetFunctionPointerForDelegate`) — same 12-byte stub the shim uses
   for `EnumJobs`.
2. Managed implementation of `IXpsPrintJob` / `IXpsPrintJobStream`
   (GUIDs `5ab89b06-…`, `7a77dc5f-…`): capture the stream, on `Close()` convert,
   write the output file, set job status, signal `completionEvent`.
3. Conversion, in-process, no helper binary: WPF is already loaded —
   `XpsDocument` → `FixedDocumentSequence` → paginator → `RenderTargetBitmap`
   per page (DPI from config) → JPEG/PNG → minimal PDF writer (Catalog, Pages,
   one image XObject per page). Raster output first; text layer optional later.
4. Port the `winspool.drv!EnumJobsA/W` hot-patch.
5. Failure → `XPS_JOB_FAILED` + completion event, never hang.
6. Remove the shim `XpsPrint.dll`, `xps2pdf.py`, `MATHCAD_XPS2PDF` once
   verified.

Spikes: confirm the Save-as-PDF call really goes through `XpsPrint.dll` from
WPF (rename shim, `WINEDEBUG=+loaddll`); confirm `XpsDocument` works on a
captured stream under Wine; measure page count/quality vs PyMuPDF.

---

## Phase 3 — Titlebar patch inside the DLL (replaces KWin rule + `_window_fix`)

The main window is WPF `WindowStyle=None`; Wine maps it undecorated.

In-DLL design (`[wine] titlebar = true`):

1. Find the main window HWND (poll `Process.MainWindowHandle`; or
   `Application.Current.Windows` on the UI thread).
2. On the UI thread: add `WS_CAPTION | WS_SYSMENU | WS_THICKFRAME |
   WS_MINIMIZEBOX | WS_MAXIMIZEBOX` via `SetWindowLongPtr`, then
   `SetWindowPos(SWP_FRAMECHANGED)`; optionally also
   `window.WindowStyle = SingleBorderWindow`.
3. Re-apply if WPF resets the style on state changes (hook
   `WM_STYLECHANGING` / short timer).
4. Fix the off-screen placement with `SetWindowPos` (no xdotool).
5. Verify with screenshots: titlebar, min/max/close buttons, client area,
   maximize/restore.
6. Drop `_window_fix`, the KWin rule and the xdotool nudge once verified.

Spike: whether Wine/KWin draws the frame from the style change alone and
whether WPF re-lays out correctly.

---

## Phase 4 — MCP server inside the DLL

Today: separate `MathcadMcp.exe` under Wine speaking COM to the running app.
Target: an endpoint inside the process; only ini + DLL to install.

Key find: `MathcadPrime.dll` has `Spirit.MathcadPrimeComServerManager.Instance`
(static singleton) exposing `PrimeApp` (`Application`), `PrimeWindow`
(`SpiritMainWindow`), `ListOfControlledWorksheets`, and `InvokeDelegate`
(marshals onto the UI thread). The `Spirit.Automation*` classes are the real
automation subjects. So the DLL can call the same things the COM server does,
without COM.

Design:
- `[mcp] enabled = true`, `port = 8765`, bind `127.0.0.1`.
- Transport: Streamable HTTP (POST JSON-RPC, SSE when asked) — MCP client
  config becomes a URL, not a command. Under Wine `HttpListener` (http.sys) is
  risky → implement minimal HTTP/1.1 on `TcpListener`.
- Same tool names/schemas as the standalone server where they map; calls
  marshalled to the UI thread with `InvokeDelegate` and a timeout.
- Because it is in-process it can go past COM: edit/read document objects
  directly (the `.mcdx` reader from phase 1 is still the file-level tool).
- Lifecycle: start after `MathcadPrimeComServerManager` reports ready.

Spike: reach `Instance` from a module initializer; confirm `PrimeApp`,
`ListOfControlledWorksheets` and the `Spirit.Automation*` real subject from
inside the process; confirm a TcpListener HTTP round-trip under Wine.

---

## Phase 5 — packaging

Installer/README: two files (`Ptc.Core.dll`, `Ptc.Core.ini`). Remove from the
tree: `src/xpsprint`, `bin/xps2pdf.py`, `_window_fix`, KWin rule, the external
MCP launcher. Update `docs/PARITY.md` and the tool list.

Final `Ptc.Core.ini`:

```ini
[license]
type = Commercial
issue_days_ago = 7
valid_days = 365

[discord]
enabled = true
application_id = 1582098569463201885
details = PTC Mathcad Prime
state = file                 ; file | off | literal text
large_image = mathcad_prime  ; or mp:external/...
large_text = Mathcad Prime 12

[wine]
pdf_patch = true
titlebar = true

[mcp]
enabled = true
port = 8765

[debug]
# log = /tmp/ptc-core.log
```

## Order and gates

1. Phase 0 → build → parity check → Wine run → commit → push.
2. Phase 1 runs in parallel (subagent), independent repo.
3. Phase 2 → keep the shim until the in-DLL export passes the same worksheet
   save; then remove it.
4. Phase 3 → screenshot-verified before removing the KWin rule.
5. Phase 4 → behind `[mcp] enabled`, standalone server stays until it works.
6. Each gate: `apicheck` (0 missing), Wine launch, log/visual check, commit,
   push to GitHub (GitLab mirror pulls).
