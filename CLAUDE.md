# Wingspan Companion: notes for Claude

An unofficial, ad-free companion web app for the board game *Wingspan*, hosted at **wingspan.ahzborn.com**.
Release 1 generates a balanced set of four end-of-round goals and prints them as 1-inch cards with a notes column.

**Read `SPEC.md` before doing anything.** It is the source of truth for scope, data model, generation rules, API, PDF layout and infrastructure. If code and spec disagree, raise it; don't quietly diverge. Update the spec in the same change when a decision changes.

## Repo layout

| Path | Purpose |
|---|---|
| `SPEC.md` | Specification |
| `data/goals/catalog/*.json` | Approved goals: `official.json`, `fan-ch.json`, `fan-house.json`, `generated.json` |
| `data/goals/drafts/` | Generated goals awaiting review or rejected, each batch with a `-review.md` checklist |
| `assets/icons/*.svg` | Original icon set (44 icons), used by the frontend and the PDF |
| `tools/catalog/build_catalog.py` | Builds the official and fan catalog JSON |
| `tools/icons/` | `build_icons.py` draws the icons; `icon_preview.py` renders a review sheet |
| `tools/goal-gen/` | `PROMPT.md` (template for new goal batches) and batch scripts |
| `api/` | .NET solution: `src/WingspanCompanion.Domain` (catalog, validation, generation, share links), `.Data` (DSQL access), `.Pdf` (the printable page), `.Api` (the Lambda), tests, `tools/CatalogCheck` and `tools/CatalogSeed` |
| `db/` | Liquibase changelog for DSQL, one statement per file. Never edit a file that has been applied; add a new one |
| `web/` | React + Vite SPA, in TypeScript. No router or state library. `src/game.ts` and `src/cardFace.ts` mirror `GoalSetLink.cs` and `CardFace.cs`, so change them together |
| `iac/` | Terraform. A new API route has to be added to `api_routes` in `locals.tf` as well as to `Function.cs` |
| `.github/workflows/` | `ci.yml` checks pull requests and `main`; `deploy.yml` is started by hand |
| `scripts/build-lambda.sh` | Builds the Lambda zip that Terraform deploys |

## Stack and architecture

The owner favors serverless, scale-to-zero services and avoids always-on ones.

- **Frontend:** React + Vite static SPA in a private S3 bucket, served by CloudFront through OAC. SPA routes fall back to `index.html`.
- **API:** API Gateway HTTP API at `/api/*` (routed by CloudFront), backed by AWS Lambda in C# on the current .NET LTS that Lambda supports.
  - The API is read-only in Release 1.
  - `GET` endpoints, PDFs included, should be cacheable by CloudFront.
- **Data:** Aurora DSQL, accessed through the [Aurora DSQL connector for Npgsql](https://github.com/awslabs/aurora-dsql-connectors/tree/main/dotnet/npgsql) (`Amazon.AuroraDsql.Npgsql`). It handles IAM authentication automatically, so don't write token code.
  - Catalog JSON in the repo is the source of truth; each deploy seeds DSQL using `CatalogSeed`, which upserts by `id` and removes goals that are gone.
  - Check the current DSQL docs before changing the schema: one DDL statement per transaction, 3,000 changed rows per transaction, and `REPEATABLE READ` only. Foreign keys are supported.
- **PDF:** QuestPDF in the Lambda. Cards are 1 in × 1 in on US Letter, with corner cut marks and 1.5 mm bleed, cards on the left and notes on the right. It uses QuestPDF's free Community license. Card measurements live in `CardSize.cs`.
- **Infra:** everything in Terraform.
  - Route 53 hosted zone for `ahzborn.com` already exists.
  - The ACM certificate must be in `us-east-1`.
  - Never commit `*.tfvars` or state; the `.gitignore` already covers them.
- **CI/CD:** GitHub Actions with AWS OIDC, no long-lived keys. `deploy.yml` runs: test, catalog check, build the Lambda, `terraform apply` (which deploys it), Liquibase, `CatalogSeed`, upload the SPA, invalidate CloudFront, check the live site. The SPA is tested and built before the first AWS step.

### Reference projects (the owner's own)

- **names-out-of-a-hat-api:** the reference for C# Lambda, API Gateway and serverless patterns.
- **ses-ui:** the reference for Terraform structure, as used by the owner's flags app.

If they aren't available locally, ask for paths rather than guessing their conventions.

## Commands

Run these from `api/`:

- Run the tests: `dotnet test WingspanCompanion.slnx` (needs Docker, for Postgres)
- Check the catalog and drafts: `dotnet run --project tools/CatalogCheck`

Run these from `web/` (after `npm ci`):

- Run the tests: `npm test`
- Start the site at localhost:5173, using the live API: `npm run dev`
- Build it and serve it with CloudFront's content security policy: `npm run build`, then `npm run preview`

Run these from the repo root:

- Validate the Terraform without AWS access: `./scripts/build-lambda.sh`, then `terraform -chdir=iac init -backend=false` and `terraform -chdir=iac validate`
- Deploy `main`: `gh workflow run deploy.yml`. Only when the owner asks

## Goal catalog rules

- The goal format is SPEC §3. Validation rules are in §3 and must be enforced by `CatalogCheck` in CI:
  - IDs are unique
  - `cardLabel` is ≤ 44 characters
  - `notes` is required for fan and generated goals
  - `modes` and `scoringSides` are consistent, and duet-only goals have no sides
  - goals that subtract points or compare players are never `blue`
  - every icon key exists
  - every `requiresModules` value belongs to a set in `requiresSets`
- **Generation (SPEC §5)** only uses goals that are `approved`, not `needsReview`, match the mode, and fit the sets, modules and side. Within a set of 4 goals there are no repeated categories or similarity groups.
  - **Standard mode:** goals must work on the chosen side.
  - **Duet mode:** uses only the duet board (no green/blue). It mixes duet-only goals with standard goals that work on the green side, aiming for `duetGoals` (default 2) duet goals.
- **Generated goals** start as drafts in `data/goals/drafts/`. Only the owner approves them. Approved goals move to `data/goals/catalog/generated.json`.
- **Content:**
  - Notes are written in our own words.
  - Fan goals keep their credit.
  - **Never copy official Stonemaier artwork, icons or tile scans.** Icons come only from `assets/icons/`.
  - The site carries the "unofficial, not affiliated" disclaimer.

## Icons

- **`tools/icons/build_icons.py` is the source of truth.** Change icons there and regenerate; don't hand-edit the SVGs.
- **Style:** follow the rules in SPEC §8.2 (48×48 grid, flat fills, ink `#2d2a26`, 2.5-unit outlines, the fixed palette).
- **Previews:** after changes, run `python3 tools/icons/icon_preview.py assets/icons assets/icons-preview.png` and look at the result.

## Working style

- The owner likes lightweight, iterative delivery: small, working increments over big up-front plans.
- **Keep Release 1 scope tight:**
  - no accounts and no server-side writes
  - recent-goal history lives in the browser's `localStorage`
  - goal sets are shareable through URL parameters
- **Tests:**
  - generation rules (hard and soft)
  - catalog validation
  - URL encoding (the same cases in C# and TypeScript)
  - the main flow in the browser app: choose, generate, swap, lock and share
  - PDF measurements (card size in points)
  - a golden test where a fixed seed and catalog give a fixed result
