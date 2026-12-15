# Agent usability trial v10 — end-to-end test runner

Same demanding run over the 50-tool embedded MCP. Restricted to `mathcad_*` tools.

**Rating: 9 / 10 — no friction on every step; only cosmetic nits.**

## Friction log

- Steps 1–3 (help/status, workspace_create, solve block): no friction.
- Step 4 (math features): no friction — one micro: `list_regions` reported the symbolic
  region's `value` as string `"27"` while `mathcad_symbolic` returned numeric `27`.
- Step 5 (save/reopen): tiny cosmetic notes — `open` help did not mention the live-only title;
  region content is re-canonicalized across save/reopen (`Ka:=1.8E-05` → `Ka:=1.8 * 10 ^ -5`);
  `save_as` echoes the Windows `Z:\...` path (documented mapping).
- Step 6 (conflict flow): no friction.
- Step 7 (failures/cleanup): no friction — every failure returned structured `ok:false` + `hint`;
  rollback counts held; ambiguity returned `candidates`.
- Step 8: Mathcad left running.

## Fixes (polish round 9)

- `list_regions` symbolic regions now emit numeric `value` (snapped) when `resultText` parses as
  a finite number, matching `mathcad_symbolic`.
- `mathcad_open`/`mathcad_open_ex` help entries state reopened worksheets report `title:""`
  (Mathcad does not store the title in `.mcdx`; live-only like `save_as`/`workspace_create`).
- `delete_region` content-not-found hint mentions re-canonicalization after reopen
  (`1.8E-05 -> 1.8 * 10 ^ -5`); help entry updated.
