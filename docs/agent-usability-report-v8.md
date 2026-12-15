# Agent usability trial v8 — end-to-end test runner

Same demanding end-to-end run as v7 over the 50-tool embedded MCP (chemistry, calculus,
symbolic, matrix, range, save/reopen, conflict/skip, failure payloads, delete + stale
propagation, close_all). Restricted to `mathcad_*` tools.

**Rating: 9 / 10.** Everything worked; no exceptions or timeouts.

## Friction found

1. `mathcad_save_as` returned `{ok, path, title}` with no `active` field (unlike
   `workspace_create`/`open`).
2. Floating-point fuzz on numeric calculus results: `d/dx x^3` → `12.000000000000014`,
   `∫ x² 0..3` → `9.000000000000002`.
3. `symbolic` with an assigned variable returned `value:27` with no per-result cue that
   the definition was substituted (help note existed).
4. `skippedBindings` shape differed: `solve_block` returned `{"H":"already defined"}` while
   `list_regions` returned `["H"]`.
5. `delete_region` warning mixed pre-delete `deleted` index with post-delete reference
   indices without saying so.

## Fixes (polish round 7)

- `save_as` result adds `active` (same `Application.ActiveWorksheet` rule as
  `open`/`list_worksheets`), documented in description/help.
- Near-integer numeric JSON values are snapped (`|v - round(v)| <= 1e-9 * max(1,|v|)`) in
  scalar/matrix/complex read paths — derivative `12`, integral `9`; `resultText` untouched.
- `symbolic` adds `substituted:[names]` + `note` when defined sheet names were substituted;
  omitted when none.
- `list_regions` solveBlock `skippedBindings` is now `{name: reason}` like `solve_block`.
- `delete_region` warning text names the pre-delete index and notes post-deletion indices.
