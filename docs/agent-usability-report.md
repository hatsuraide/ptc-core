# Agent usability trial — chemistry over the embedded MCP

A subagent was given only the `mathcad_*` MCP tools (no shell, file or web
access) and asked to compute the pH of 0.10 M acetic acid (Ka = 1.8e-5) in a
fresh workspace. This is its report, lightly edited for formatting.

**Rating: 2 / 10.** The plumbing around an existing authored worksheet is
coherent and works. An agent cannot author or inspect a single equation, so
the actual calculation is blocked at step one.

## What was attempted

1. Tool discovery — 32 tools visible to the session (note: the DLL serves 34;
   the client session had a stale list and did not see `mathcad_help` or
   `mathcad_workspace_create`).
2. `mathcad_status`, `mathcad_list_worksheets`, `mathcad_active_worksheet` —
   all returned a consistent view of one blank `Untitled` worksheet.
3. `mathcad_inputs` / `mathcad_outputs` on the blank sheet — `count: 0`.
4. Workspace built the only way available: `mathcad_set_title({title:"Acetic
   acid pH test"})` then `mathcad_save_as({path:"/tmp/mcp-test/agent-chem.mcdx"})`.
5. Tried to put the maths in through the input-control aliases (`Ka`, `C`, `pH`):
   - `mathcad_set_value({alias:"Ka", value:1.8e-5})` → `{"ok":false,"return_code":1}`
   - `mathcad_get_value({alias:"pH"})` → `{"error_code":1,"result_type":0,"real":"NaN","units":""}`
   - `mathcad_set_sexpr({alias:"pH", expr:"-log(H)"})` → `{"ok":false,"return_code":1}`
   - `mathcad_set_values({items:[C=0.10 M, Ka=1.8e-5]})` → both items `return_code:1`
   - `mathcad_recalculate` → `{"ok":true}` (nothing to recalculate)
   - `mathcad_get_sexpr({alias:"pH"})` → `MissingMethodException: Method
     'Spirit.CMathcadPrimeWorksheet.OutputGetSExprValue(1 args).' not found.`
   - `mathcad_get_string({alias:"pH"})` → `{"value":""}` — no error for a
     nonexistent alias, unlike `get_value`
6. Alternative route — `mathcad_open("/tmp/mcp-test/test.mcdx")` opened fine,
   `inputs`/`outputs` still 0 (that sheet has no control regions either);
   `mathcad_open` on a missing file gave a clear `Open returned null for …`;
   activate, visibility, calculation timeout, save all worked.
7. Cleanup — `mathcad_close` worked; closing the last worksheet made Mathcad
   auto-create a fresh `Untitled-N`, so "zero worksheets open" is not reachable
   while the app runs.

## Worked

- status / listing / active worksheet / activate / visibility
- open existing `.mcdx`, clear error on a missing file
- set title, `save_as` to `.mcdx`, `save`, clean close
- coherent, flat JSON return shapes; active-worksheet defaults behaved

## Blocked or broken

- **No way to enter maths at all** — no tool creates or edits a math region,
  equation, function definition, solve block, text region or input/output
  control. Every value tool needs a pre-existing alias.
- **No way to inspect a worksheet's contents** — only `inputs`/`outputs`
  aliases; no region list, no equation/text extraction. (The standalone stdio
  server has `mathcad_mcdx_regions` / `_results` for this; the embedded one
  does not.)
- **`mathcad_get_sexpr` throws at the COM layer** — `OutputGetSExprValue` does
  not exist on `CMathcadPrimeWorksheet` in Prime 12.
- **Inconsistent missing-alias handling** — `get_value` returns an error
  object, `get_string` returns `{"value":""}`.
- **Auto-created blank sheet** after closing the last worksheet — no way to
  leave zero worksheets open without quitting.
- Units untestable: no control alias could be created.

## Suggested priority

1. **P0 — region authoring.** `mathcad_insert_region({type:"math"|"text",
   content})`, `mathcad_define_variable`, `mathcad_define_function`, or a
   one-shot `mathcad_evaluate_expression({expression, variables, units})`.
   This is the one missing capability that unlocks everything.
2. **P0 — workspace create with content.** A creation tool that takes a
   path, title and optional region/template list, rather than Untitled →
   `save_as`.
3. **P1 — control creation and region discovery.** `mathcad_define_input` /
   `mathcad_define_output` to create named controls with alias/default/units,
   and `mathcad_list_regions` to read what is already in a worksheet.
4. **P1 — read-back fixes.** Fix or reimplement `get_sexpr`; make missing
   alias reads fail consistently; surface calculation errors/warnings instead
   of only `{"ok":true}`.
5. **P2 — docs.** `mathcad_help` (already in the 34-tool build) and explicit
   documentation of the auto-created blank worksheet on close.
