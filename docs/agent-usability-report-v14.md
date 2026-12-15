# Agent usability trial v14 — end-to-end test runner

Same demanding run over the 50-tool embedded MCP. Restricted to `mathcad_*` tools.

**Rating: 9 / 10 — nothing blocked, every documented behavior matched; only small
return-shape / documentation nits.**

## Friction log

- Step 1 minor: `mathcad_help` index returned one packed string; tool names lacked the
  `mathcad_` prefix in the text list.
- Step 3 minor: `solve_block` had no `unbound` field (only `list_regions` did).
- Step 4 minor docs: `symbolic` help omitted returned `content`/`units`; `insert_derivative`
  help did not state the result is evaluated at the currently defined value.
- Step 5 minor: `close` has no worksheet name; reopened title `""` and re-canonicalized
  content documented.
- Steps 6, 7, 8: no friction.
- Sharp edge (documented): stale evaluation regions keep `status:"ok"` plus `stale:true`.

## Fixes (polish round 13)

- `solve_block` result always includes `unbound` array of find names with no top-level
  definition after the call (mirrors `list_regions`).
- `mathcad_help` index now adds structured fields next to the unchanged `help` text:
  `flow`, `defaults`, `errors`, `syntax`, and `tools` (map group → full `mathcad_*` tool names).
  Per-tool help adds `ok:true`.
- `symbolic` help return line includes `content`/`units`; `insert_derivative` help notes results
  are numeric evaluations at the variable's current worksheet definition.
- `delete_region` deleting a solve-block binding adds warning
  `"solve block region N still exists; <name> is now unbound (delete it with mathcad_delete_region index N)"`.
- Every region marked `stale:true` also gets `"trusted": false`; documented in `list_regions` help.
