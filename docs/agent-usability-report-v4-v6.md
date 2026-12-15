# Agent usability trials v4–v6 — summary

Same protocol as v2/v3: a subagent restricted to `mathcad_*` tools does the acetic-acid
chemistry task over the embedded MCP (50 tools).

## v4 (after polish round 2) — 7/10

Found: errors arrive as `Error: {...}` strings with inconsistent formats (solve_block prose vs
evaluation JSON), deleting a referenced definition silently breaks the solve block, help text
mismatch (`solve_block` fields, `delete_region.deleted` indexing), no structured marker for
skipped bindings on `post` entries.

Fixed in polish round 3 (`7ede34c`): every failure is JSON `{ok:false, error, tool?}` (+
`conflicts[]` for solve_block), `delete_region` warns about still-referenced definitions,
`post` items carry `usedSkippedBindings`, help documents exact return shapes.

## v5 (after polish round 3) — 8/10

Found: structured failures still surfaced with `isError:true` as `Error` exceptions (callers had
to parse `Error.message`), `list_regions` had no status/stale marker for a solve block broken by
a deleted definition, no binding provenance for solve blocks, help was one dense blob.

Fixed in polish round 4 (`f4a9681`): structured `ok:false` payloads return `isError:false`
(`isError:true` reserved for timeouts/unexpected exceptions); `list_regions` adds
`status:"ok"/"error"`, solve-block `bound`/`skippedBindings`/`unbound`/`warnings` and `error`;
`mathcad_help` is a compact index without args and per-tool detail with `{tool:"<name>"}`.

## v6 (after polish round 4) — 8/10

Found: bound definitions kept `status:"ok"` after the solve block broke, negative root accepted
without warning, `status` still listed the auto-created pristine blank after `close_all`
returned `remaining:0`.

Fixed in polish round 5: `list_regions` marks definitions bound from a solve block in error with
`stale:true` + `stale_reason`; `solve_block` warns when a positive guess converges negative
(`warnings`: add a positivity constraint); `mathcad_status` reports `pristine_blank`.

Remaining known edge: the stale-name reference scan in `delete_region` can warn when another
function has a parameter with the same name.
