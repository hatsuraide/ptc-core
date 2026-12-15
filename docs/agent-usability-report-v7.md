# Agent usability trial v7 — end-to-end test runner

Demanding end-to-end run over the 50-tool embedded MCP: workspace, solve block with
preview `post`, calculus/symbolic/matrix/range, save/reopen, conflict/skip flow,
failure payloads, delete + stale marks, close_all. Restricted to `mathcad_*` tools.

**Rating: 8.5 / 10.** All 8 steps completed, no exceptions or timeouts.

## Friction found

1. `mathcad_open` reported `active:false` for the only real opened sheet while
   `list_worksheets` immediately after said `active:true`.
2. Worksheet title set at `workspace_create` was empty after `save_as` → close → reopen.
3. `mathcad_symbolic "(x+1)^3" expand` silently returned `27` when `x := 2` was
   defined (Mathcad substitutes sheet definitions) — the description did not say so.
4. After deleting `Ka`, the bound `H` was marked `stale:true`, but the downstream
   evaluation `-log(H)` still showed `status:"ok"` with no stale marker.
5. `solve_block` conflict payload lacked a `hint` field (evaluate/derivative failures have one).

## Fixes (polish round 6)

- `open`/`open_ex` activate the opened worksheet, then read `active` from
  `Application.ActiveWorksheet` (matches `list_worksheets`).
- `save_as` re-applies the live title after `SaveAs`; help/README state Mathcad does
  not store the title in the `.mcdx`, so a reopened file reports an empty title.
- `symbolic` description/help: defined names are substituted; use unassigned symbols.
- `list_regions` propagates `stale:true` + `stale_reason` to definitions and evaluations
  that reference a stale solve-block binding (chains included).
- `solve_block` conflict payload adds `hint`; help entries added for `open_ex`/`save_as`.
