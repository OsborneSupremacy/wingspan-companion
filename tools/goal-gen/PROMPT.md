# Prompt template: generating a goal batch

Use this when asking Claude for a new batch of end-of-round goals. Fill in the bracketed parts.

---

Generate **[N]** new Wingspan end-of-round goals as batch **[batch-00X]**, following `SPEC.md` §3 and §6.

**Before writing:**
1. Read every goal in `data/goals/catalog/*.json` and `data/goals/drafts/*.json`. Don't repeat any of them, and reuse a goal's `similarityGroup` when yours is a close variant of it.
2. Count goals per `category`, per `scoringSides` and per set/module. Aim the batch at the thinnest areas. This time, also focus on: **[themes, or "none"]**.

**Every goal must have:**
- `cardLabel` ≤ 44 characters that fits a 1-inch card. Name-style goals use a bird idiom or pun, without quotes around it (`Sitting duck`). Icon-style goals use only keys from `assets/icons/`; add new icons only if the batch truly needs them, and say so.
- `notes` that a player can apply at the table without arguing: say exactly what counts, give examples, and settle edge cases (star nests, slash costs, `*` wingspans, wild food, hyphenated names).
- A structured `measure`.
- A `tiebreaker` when ties are likely, and a `friendlyVariant` when an easier version helps.
- Correct `modes` and `scoringSides`. Anything that subtracts points, compares players, or measures a single maximum is green-only. Duet-board goals are `"modes": ["duet"]` and count duet tokens on the duet map.
- `requiresSets` / `requiresModules` for anything that needs an expansion component.
- `birdShare`: only when it can be worked out from bird data; otherwise `null`. Don't guess.
- `status: "draft"`, `source.type: "generated"`, `source.credit: "Generated with Claude ([batch])"`, and `tags: ["[batch]"]`.

**Rules for the goals themselves:**
- Every goal must be checkable from the game state at the end of a round, using only real components.
- Remember that rows fill left to right with no gaps.
- Prefer goals that create a real decision during the round over goals that are mostly luck.
- Don't copy official or fan goal wording.

**Output:** `data/goals/drafts/[batch].json`, plus `[batch]-review.md` (a checklist grouped by category).
