# Agent usability trial v2 — chemistry over the embedded MCP (49 tools)

Same setup as `agent-usability-report.md`, re-run after live region authoring
and the construct tools landed. Subagent restricted to `mathcad_*` tools only.
Worksheet: `/tmp/mcp-test/agent-chem2.mcdx`.

**Rating: 6 / 10** (v1 was 2 / 10). Straight-line definition / evaluate /
symbolic / matrix work is smooth. Solve blocks compute and return values, but
their results are not bound into the worksheet namespace, so you cannot build
on them on the sheet.

## What worked

- `mathcad_help`, `mathcad_status`, `mathcad_workspace_create`
  (`{index:1, name:"agent-chem2", active:true}`)
- `mathcad_define` ×4: `Ka := 1.8*10^-5`, `C := 0.10`,
  `H := (-Ka + sqrt(Ka^2 + 4*Ka*C))/2`, `pH := -log(H)`
- `mathcad_evaluate H` → `0.001332670973077975`,
  `pH` → `2.8752770615501357`
- `mathcad_evaluate_expression` one-shot agrees (same H value)
- `mathcad_symbolic (x+1)^2 expand` → `x^2 + 2*x + 1`
- `mathcad_insert_integral` from 0 to 14 → `9.255264688114607`
- `mathcad_insert_derivative` after defining `x0 := 3` → `0.03999379699195695`
- `mathcad_define_matrix [[1,2],[3,4]]`, evaluate `M`, `det(M)` → `-2`
- save, close with save, `list_regions` shows the 21 regions

## What hurt

- **Solve block results don't join the worksheet namespace.**
  `mathcad_solve_block {guesses:{H:1e-3,A:1e-3}, constraints:["H*A/C = Ka",
  "A = H"], find:["H","A"]}` → `{H:0.00134164…, A:0.00134164…}` (that is
  sqrt(Ka·C), the usual approximation). A follow-up `mathcad_evaluate "-log(Hs)"`
  failed: `This variable is undefined. Check that the label is set correctly.`
  A linear test `x+y=10, x-y=2` returned `{x:6,y:4}` but `mathcad_evaluate "x"`
  failed the same way. The returned JSON has to be re-entered via
  `mathcad_evaluate_expression {variables:{…}}`.
- **`insert_derivative` needs the differentiation variable to be defined** —
  `Ka/(Ka + 10^(-x))` failed with "This variable is undefined" until `x0 := 3`
  was defined; the error names no variable.
- **Name collision silent**: a global `H` (0.00133267) and a solve-block unknown
  `H` (0.00134164) coexisted with no warning.
- **`list_regions` shows SolveBlock as an opaque `{"type":"SolveBlock"}`** —
  no guesses, constraints or values visible.
- **Failed inserts leave error-valued regions on the sheet** (e.g. region 13
  with `error: "This variable is undefined…"`); no delete-region tool to clean up.

## Prioritized suggestions

1. Bind `mathcad_solve_block` `find` results as worksheet variables (or accept
   a `post:` list of expressions evaluated right after the solve).
2. Name the missing symbol in undefined-variable errors; for
   `insert_derivative` say the differentiation variable must be defined.
3. Include a SolveBlock's guesses, constraints, `find` list and values in
   `mathcad_list_regions`.
4. Roll back failed inserts, or mark them with a structured `status` field, and
   add `mathcad_delete_region`.
5. Warn when `mathcad_solve_block` guesses collide with existing names (or add
   a `scope:"local"` flag).
