# Agent usability trial v12 — end-to-end test runner

Same demanding run over the 50-tool embedded MCP. Restricted to `mathcad_*` tools.

**Rating: 9 / 10 — functionally zero friction; only cosmetic envelope/shape nits.**

## Friction log

- Steps 1–7: **no friction** in behaviour; all documented contracts held first try (solve
  block binding/preview, derivative 12 / integral 9 exact, symbolic substituted/note + numeric
  list value, save/reopen active flags, conflict/skip payloads, structured failure payloads,
  rollback, delete warning consistency, solve block error hint `undefined identifier: Ka`,
  stale propagation, close_all/status pristine_blank).
- Step 2 minor: `workspace_create` returned a bare worksheet object without `ok:true`, unlike
  `save_as`/`close`/`define`.
- Step 5 minor: `close` returned `closed:1` (number index) although help implies a boolean.
- Step 7 minor: `delete_region` name-not-found hint listed stale `H` beside `C` with no
  annotation (`"defined names on this worksheet: C, H"`).

## Fixes (polish round 11)

- `workspace_create`, `open`, `open_ex` now include `"ok": true` as the first field of their
  returned worksheet info (list_worksheets entries unchanged); help entries updated.
- `mathcad_close` returns `{ok: true, closed: true, closedIndex: <0-based index>}`; help
  updated. `close_all`/`quit` keep numeric `closed` counts.
- `delete_region` name-not-found hint annotates names that are unknowns of a solve block in
  error with `" (stale)"`: `"defined names on this worksheet: A (stale), C, H (stale)"`.
