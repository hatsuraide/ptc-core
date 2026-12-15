# Agent usability trial v9 — end-to-end test runner

Same demanding run as v7/v8 over the 50-tool embedded MCP (chemistry, calculus,
symbolic, matrix, range, save/reopen, conflict/skip, failure payloads, delete +
stale propagation, close_all). Restricted to `mathcad_*` tools.

**Rating: 9 / 10 — zero friction on every step except one minor nit.**

## Result by step

- **help / status**: no friction — help matched actual return shapes field-for-field.
- **workspace_create**: no friction.
- **pH solve block**: no friction — `post_insert:false` left zero regions, `bound`
  matched `values`, solve-block `list_regions` carried guesses/constraints/solver/values/
  status/bound.
- **math features**: no friction — derivative exact `12`, integral exact `9`, symbolic
  returned `substituted`/`note` for assigned `x`, matrix/range/det clean.
- **save/reopen**: no friction — `active:true` matched `list_worksheets`; reopened
  `title:""` is the documented live-only behavior.
- **conflict flow**: no friction — conflict came back normal `ok:false` with
  `conflicts` + `hint`, count unchanged; skip returned map-shaped `skippedBindings`,
  `warnings`, `usedSkippedBindings:["H"]`, matching `list_regions`.
- **failures / cleanup**: one minor nit — `delete_region {name:"NoSuchName"}` had no
  `hint` (evaluate/derivative do). Everything else no friction: delete warning wording,
  solve block flips to error, stale flags propagate to bound defs and downstream eval
  with reasons, close_all/status pristine_blank.

## Fix (polish round 8)

`mathcad_delete_region` failure payloads gain `hint` (via `McpToolException` details):
- name not found → `"hint":"defined names on this worksheet: alpha, f"` (or
  "the worksheet has no definitions; see mathcad_list_regions").
- content not found → `"hint":"content must equal the trimmed exact content shown by mathcad_list_regions"`.
- ambiguous name/content → `"hint":"use index instead (matching region indices: 2, 3)"` plus
  `"candidates":[2,2…]` (sorted 0-based indices).
- index out of range → `"hint":"use mathcad_list_regions to see the current region indices"`.

Messages unchanged; `mathcad_delete_region` help entry notes hints/candidates.
