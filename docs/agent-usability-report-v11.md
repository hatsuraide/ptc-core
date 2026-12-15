# Agent usability trial v11 — end-to-end test runner

Same demanding run over the 50-tool embedded MCP. Restricted to `mathcad_*` tools.

**Rating: 8 / 10 — discovery, solve blocks, math authoring, conflict handling and
failure payloads clean; deductions for shape/status inconsistencies below.**

## Friction found

1. `solve_block.bound` is an object `{H: value, A: value}` while `list_regions` solveBlock
   `bound` is an array `["H","A"]`; `list_regions` help mentions `unbound` but it never
   appeared.
2. After `delete_region {name:"Ka"}`, the solve block in error reports only
   `"error":"calculation error"` — does not name the missing identifier.
3. `stale_reason` for definitions wrongly said "bound value from solve block region 2"
   even for a pre-existing skipped definition `H := 0.5`.
4. Deleting `C := 0.1` warned "still referenced by region(s) 1, 3, 4", but downstream
   `evaluate "C"` regions recalculated fine as the built-in unit coulomb (status ok) —
   warning and status disagreed.
5. Minor: `symbolic` value type flips (string for unassigned, number for substituted —
   documented behaviour); `save_as` returns the Windows `Z:\...` path; reopened title `""`.

## Fixes (polish round 10)

- `solve_block.bound` is now an array of bound names `["H","A"]` (values remain in
  `values`/`value`); `list_regions` solveBlock always emits `bound` + `unbound` arrays.
- Solve blocks in error add `"hint":"undefined identifier: Ka"` naming missing identifiers
  (derived from guesses/constraints/solver vs sheet definitions + builtins).
- Definition stale wording: `"worksheet definition H is an unknown of solve block region N,
  which is in error; its value may be stale"` (accurate whether bound or pre-existing).
- `delete_region` warning is computed after recalculation and lists only referencing regions
  that are actually in error after the deletion — unit-resolved evaluations are excluded, so
  warning and status agree; warning omitted when nothing broken remains.
- Help/description texts updated.
