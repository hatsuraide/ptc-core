# Agent usability trial v13 — end-to-end test runner

Same demanding run over the 50-tool embedded MCP. Restricted to `mathcad_*` tools.

**Rating: 9 / 10 — zero blocking friction; only cosmetic dents.**

## Friction log

- Steps 1, 2, 4, 6, 7, 8: **no friction** (help/status, workspace_create, math features exact
  values, conflict/skip payloads, failure payloads + hints + rollback, delete warning
  consistency, stale propagation, close_all/status).
- Step 3 minor: `solve_block.value` shape varies with unknown count — nested column array
  `[[v],[v]]` for two unknowns, scalar for one (`values` map is stable).
- Step 5 minor: `save_as` echoes the normalized `Z:\...` path (no raw request path); title
  reverts to `""` on reopen (documented); `list_regions` content re-canonicalizes after reopen
  (documented in delete hint).
- Step 6 minor: conflict advice duplicated in both `error` text and `hint`.

## Fixes (polish round 12)

- `solve_block.value` is now always a flat JSON array of numbers in `find` order
  (single unknown → `[3]`, two → `[v1, v2]`); `values` stays a name map, `resultText` unchanged;
  help says so.
- `mathcad_save_as` and `mathcad_workspace_create` add `requestedPath` (the raw path argument,
  e.g. `/tmp/x.mcdx`) next to the normalized Windows `path`/`fullName`; omitted when no path
  was passed. Help entries updated.
- Conflict payload `error` trimmed to `"solve_block: variable(s) already defined on the
  worksheet: H"`; advice remains in `hint` and `conflicts` unchanged.
