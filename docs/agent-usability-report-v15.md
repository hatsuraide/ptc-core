# Agent usability trial v15 — end-to-end test runner

Same demanding run over the 50-tool embedded MCP (help/status, workspace, solve block
with preview `post`, calculus/symbolic/matrix/range, save/reopen, conflict/skip,
failure payloads + hints + rollback, delete warnings / stale flags / orphan warning,
close_all + pristine status). Restricted to `mathcad_*` tools.

## Rating: 10 / 10 — **zero friction on every step**

Every documented field, hint, warning, stale flag, rollback, and conflict shape landed
as described; no exceptions, no retries, no surprises.

### Verified highlights

- `mathcad_help` index: structured `flow`, `defaults`, `errors`, `syntax`, `tools` next to
  `help`; per-tool help returns `{ok:true, tool, help}`.
- `workspace_create`: `{ok:true, index:1, title:"Runner 15", active:true, requestedPath:"/tmp/…"}`.
- Solve block: `value:[0.001332…, 0.001332…]` (flat array in `find` order), `values` map,
  `bound:["H","A"]`, `unbound:[]`, `post:[{expression:"-log(H)", ok:true, value:2.875277…,
  region:-1, removed:true}]`; no leftover post region; `list_regions` solve block carries
  `guesses`, `constraints`, `solver`, `values`, `status:"ok"`, `bound`, `unbound:[]`.
  Single-unknown block: `value:[3]`, `bound:["q"]`, `unbound:[]`.
- Math: `x^3=8`, derivative `12`, integral `9`, symbolic `(y+1)^3` text,
  `(x+1)^3` → `value:27, substituted:["x"], note:…` + `list_regions` value 27,
  `det(M)=-2`, range ok.
- save/reopen: `save_as` `{ok, path, title, active, requestedPath}`; `close`
  `{ok, closed:true, closedIndex:1}`; `open` `{ok:true, …, active:true}` matching
  `list_worksheets`; regions and values intact.
- Conflict/skip: normal `ok:false` with trimmed `error`, `conflicts`, `hint`; count
  unchanged; skip gives `skippedBindings:{"H":"already defined"}`, warnings,
  `usedSkippedBindings:["H"]`; `list_regions` shape matches.
- Failures/cleanup: structured `ok:false` payloads with `hint` + `rolledBack:true`;
  delete `Ka` warning + solve block `status:"error"`, `hint:"undefined identifier: Ka"`,
  stale definitions/evaluations with `stale:true, trusted:false`;
  delete `A` adds `"solve block region 2 still exists; A is now unbound (delete it with
  mathcad_delete_region index 2)"`; no-such-name hint annotates stale names;
  delete `C` warning lists only still-erroring regions while `C*2` → `2 coulomb` ok;
  `close_all` `{ok:true, closed:3, remaining:0, pristine_blank:true}`; `status`
  `pristine_blank:true`.

### Optional future polish (not friction)

1. Mirror `substituted`/`note` on substituted symbolic entries in `list_regions`.
2. Mention reopened-sheet content re-canonicalization (`1.8E-05` → `1.8 * 10 ^ -5`) in
   `open`/`save_as` help as well as `delete_region`.
3. Document that solve_block call `warnings` (post-level) and list_regions region
   `warnings` (binding-level) are intentionally different scopes.
