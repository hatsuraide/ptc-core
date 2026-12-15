# Agent usability trial v3 — chemistry over the embedded MCP (50 tools)

Same task as v2 after the solve-block / list_regions / hint / rollback /
delete_region fixes (commit `8718a8a`). Subagent restricted to `mathcad_*`
tools only. Main sheet `/tmp/mcp-test/agent-chem3.mcdx`, binding test
`/tmp/mcp-test/agent-chem3-bind.mcdx`.

**Rating: 8 / 10** (v1 2/10, v2 6/10).

## What worked

- `mathcad_workspace_create` (path, title, active), Linux path mapped to `Z:\...`
- `mathcad_define` + `mathcad_evaluate`: Ka, C, H quadratic → `H = 0.00133267…`,
  `pH = 2.875277…`; one-shot `evaluate_expression` agrees
- Solve block `{H:1e-3, A:1e-3}`, constraints `["H*A/(C - H) = Ka","A = H"]`,
  find `["H","A"]` → `values {H, A} = 0.00133267…`; `bound` + `skippedBindings`
  returned; `post:["H","A","-log(H)","pH"]` evaluated → 2.875277…
- Clean second sheet: `bound {H, A}`, post ok, and a following
  `mathcad_evaluate "-log(H)"` succeeded → solve results are usable downstream
- `mathcad_list_regions` unpacks the solve block: guesses, constraints,
  `solver: "find(H, A)"`, values; bound definitions and post regions visible
- bad evaluate → error JSON with
  `hint:"undefined identifier: nosuchvar"`, `rolledBack:true`, region count
  unchanged
- derivative without x → hint "the differentiation variable x must already be
  defined on the worksheet (e.g. mathcad_define x := 1 first)", rollback ok
- derivative after `x := 0.10` → `-2.1860387615338865`
- `mathcad_delete_region {index:11}` → `{ok:true, deleted:11, count:11}`

## Still rough

- **`post` and binding use the pre-existing variable when a name collides.**
  On the main sheet `H` was already defined from the quadratic, so `H` was
  skipped from binding and `post` evaluated `-log(H)` against the old `H` — it
  happened to be right, but a stale definition would silently look valid.
- **Failed evaluations return as MCP errors (isError) rather than a normal
  `ok:false` result** — fine for humans, but a batch script stops unless it
  wraps each call.
- **`post` inserts permanent regions** (4 posts → 4 regions); no preview mode.
- **Region indexes shift** after delete/insert; no stable IDs.

## Prioritized suggestions

1. Make solve-block binding explicit when a name already exists: fail by
   default or add an `overwrite`/`shadow` option; warn in the result that
   `post` may have used the stale definition.
2. Return failed evaluations as structured results (`ok:false`,
   `rolledBack:true`) instead of throwing isError, so scripts can continue.
3. Preview-only mode for `post` (compute without leaving regions).
4. Stable region identifiers, or delete by expression/name.
5. Document the pre-existing-variable interaction in `solve_block` help.
