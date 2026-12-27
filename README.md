# wingspan-companion
An unofficial, ad-free companion web app for the board game Wingspan.

Not affiliated with or endorsed by Stonemaier Games. *Wingspan* is a trademark of Stonemaier Games.

**Site:** https://wingspan.ahzborn.com

The first feature generates a balanced set of four end-of-round goals for a new game and prints them as 1-inch goal cards with a notes sheet.

## Repo layout

| Path | What's there |
|---|---|
| [`SPEC.md`](SPEC.md) | The app specification |
| [`CLAUDE.md`](CLAUDE.md) | Working notes for Claude Code sessions |
| `data/goals/catalog/` | Goal catalog: official goals, fan-made goals (credited), and approved generated goals |
| `assets/icons/` | Original SVG icon set used on the cards and in the app (`icons-preview.png` shows them all) |
| `tools/catalog/` | Script that builds the catalog JSON |
| `tools/icons/` | Scripts that draw the icons and render the preview sheet |
| `data/goals/drafts/` | Generated goals awaiting review or rejected |
| `tools/goal-gen/` | Prompt template and scripts for generating goal batches |
| `api/` | The .NET API, its tests, and the catalog check and seed tools |
| `web/` | The website (React and Vite) |
| `db/` | Database schema (Liquibase) |
| `iac/` | Terraform for the AWS resources |

## Deploying

Before the first deploy:

1. Apply the `ahzborn-aws` landing zone. It owns the `ahzborn.com` DNS zone and the role GitHub Actions deploys with.
2. Add that role's ARN to this repository as a secret. It's the `github_actions_role` output in `ahzborn-aws`.

   ```bash
   gh secret set AWS_ROLE_ARN --repo OsborneSupremacy/wingspan-companion
   ```

Then, for every deploy, run the Deploy workflow from `main`:

```bash
gh workflow run deploy.yml --repo OsborneSupremacy/wingspan-companion
```

It tests everything, applies the Terraform, updates the database, loads the goal catalog, uploads the website, and checks the live site. The first run takes longest, because it creates the certificate and the CloudFront distribution.
