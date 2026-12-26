# wingspan-companion
An unofficial, ad-free companion web app for the board game Wingspan.

Not affiliated with or endorsed by Stonemaier Games. *Wingspan* is a trademark of Stonemaier Games.

**Site:** https://wingspan.ahzborn.com (planned)

The first feature generates a balanced set of four end-of-round goals for a new game and prints them as 1-inch goal cards with a notes sheet.

## Repo layout

| Path | What's there |
|---|---|
| [`SPEC.md`](SPEC.md) | The app specification |
| [`CLAUDE.md`](CLAUDE.md) | Working notes for Claude Code sessions |
| `data/goals/catalog/` | Goal catalog: official goals, fan-made goals (credited), and later generated goals |
| `assets/icons/` | Original SVG icon set used on the cards and in the app (`icons-preview.png` shows them all) |
| `tools/catalog/` | Script that builds the catalog JSON |
| `tools/icons/` | Scripts that draw the icons and render the preview sheet |
| `data/goals/drafts/` | Generated goals awaiting review |
| `tools/goal-gen/` | Prompt template and scripts for generating goal batches |
