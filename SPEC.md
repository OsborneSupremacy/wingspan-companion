# Wingspan Companion — Specification

**Site:** https://wingspan.ahzborn.com
**Status:** Draft v0.7 (2026-12-27). First generated goal batch reviewed.
**Repo:** https://github.com/OsborneSupremacy/wingspan-companion
**Owner:** Ben Osborne

An unofficial, ad-free companion web app for the board game *Wingspan*. The first feature generates a balanced set of four end-of-round goals for a new game and produces a printable PDF of goal cards. The design leaves room for more features later (custom bonus cards, game history, ratings and so on).

> Unofficial fan project. Not affiliated with or endorsed by Stonemaier Games. *Wingspan* is a trademark of Stonemaier Games.

---

## 1. Goals and non-goals

### 1.1 Release 1 goals
- Keep a catalog of end-of-round goals from three sources: **official** (all expansions), **fan-made**, and **generated** (made with Claude, reviewed by the owner).
- Let a visitor choose the **game mode** (standard or duet), which **sets** and **modules** they're playing with, and which **goal board side** (green or blue) they're using.
- Generate **4 goals** (one per round) using balancing rules (§5), with **lock and reroll** for each round.
- Produce a **PDF** on US Letter paper with official-size (1 in × 1 in) goal cards with cut marks, and a **notes** column explaining each goal (§8).
- Let visitors **browse** the whole catalog.
- **Public and read-only.** No accounts and nothing written server-side. The catalog changes only through the repo (§6).

### 1.2 Non-goals for Release 1
- User accounts, logins, or an admin UI
- Saving games or ratings on the server
- Generating goals live in the app with AI
- Custom bonus cards and other features (see §11 Roadmap)

---

## 2. Domain concepts

| Concept | Definition |
|---|---|
| **Set** | A product that adds content: `core`, `european`, `oceania`, `asia`, `americas`. |
| **Module** | An optional part of a set that can be played or left out. Release 1 has one: `hummingbirds` (Americas). The hummingbird goals need it. |
| **Hummingbird track** | Each player's track has five lanes: bee, purple flower, emerald, ruby and diamond. A marker climbs each lane. The five symbol-only goal tiles compare how far your marker has climbed in that lane. "Hummingbird points" compares the points you'd score from hummingbirds right now. |
| **Game mode** | `standard` or `duet` (Wingspan Asia's two-player duet mode). A standard game uses the main goal board (green or blue side). A duet game uses **only** the duet board: a hex map of symbol spaces where players place duet tokens, with its own four round slots. The main goal board isn't used. |
| **Duet goals** | Goals with the duet-token (yin-yang) symbol work only in duet mode. Standard goals can also fill duet-board slots, so duet games mix the two. The duet board ranks the players on each goal (like the green side), so only standard goals that work on the green side are eligible. |
| **Goal board side** | Standard mode only. `green`: players are ranked on each goal, and points rise each round. `blue`: 1 point per qualifying item, up to 5. The owner switches sides from game to game, so the app asks every time. |
| **Goal** | One end-of-round objective. A goal works in one or both modes and, in standard mode, on one or both board sides. |
| **Goal set** | Four goals assigned to rounds 1–4, together with the mode, sets, modules and board side (standard mode) in use. |
| **Category** | The broad thing a goal measures. Used to keep a goal set varied (§5). |
| **Similarity group** | A tag for goals that are close variants of each other (for example Americas "Birds worth odd points" and the fan goal "Odd Duck"). Two goals from the same group never appear together. A group can span categories: the core "Eggs in … nests" and "…-nest birds with eggs" goals share one. |
| **Notes** | A short explanation of how the goal scores, printed beside the cards. Required for fan and generated goals, since a 1-inch card has room for only a name (§8). |

### 2.1 Categories (initial)
`habitat` · `eggs` · `nests` · `food` · `cards` (hand, tucked, bonus) · `powers` · `tableau` (rows, columns, totals) · `actions` · `resources` · `bird-attributes` (wingspan, points, cost) · `bird-art` (pose, beak direction) · `names-and-novelty` · `expansion-mechanic` · `duet-symbols` · `duet-position` · `duet-habitat` · `duet-total` · `special` (for example "No goal")

The duet goals are split across four categories so that the one-per-category rule (§5) still lets a duet game draw more than one of them.

The list can grow. Goals that need a set or module list it in `requiresSets` / `requiresModules`.

---

## 3. Goal data model

Goals are written as JSON in the repo (the source of truth) and loaded into DSQL (§7.3).

Goals have a lot of freedom: they can include subtraction, tiebreakers and friendly variants. Most goals use the structured `measure` field. Goals that can't be expressed that way use `kind: "custom"` and rely on their rules text.

```jsonc
{
  "id": "ch-chicken-and-egg",           // stable slug, unique
  "title": "Chicken & Egg",             // shown in the app
  "cardLabel": "Chicken & egg",         // the text printed on the 1-inch card (≤ ~44 chars, ≤ 3 short lines)
  "icons": [],                          // keys into the shared icon set (§8.2); may be empty
  "notes": "Count birds with an egg limit of 1 that have an egg. Red Junglefowl is the one exception allowed, and it counts twice.",
  "friendlyVariant": "Birds with an egg limit of 2 holding exactly one egg also count.",  // optional
  "tiebreaker": null,                   // optional

  "source": {
    "type": "fan",                      // official | fan | generated
    "set": null,                        // the set it comes from, for official goals
    "credit": "CH — fan-made end-of-round goal tiles v3.0"
  },
  "requiresSets": [],
  "requiresModules": [],                // for example ["hummingbirds"]
  "modes": ["standard", "duet"],        // duet-token goals are ["duet"] only
  "scoringSides": ["green", "blue"],    // standard-mode sides; empty for duet-only goals

  "category": "eggs",
  "similarityGroup": "egg-limit-1",
  "difficulty": null,                   // 1 (easy) to 5 (hard); set at review time, could be calculated later
  "birdShare": 0.08,                    // optional: rough share of all birds that qualify (fan notes give these)

  "measure": {                          // optional for official/fan goals in Release 1; required for generated goals
    "kind": "count",                    // count | most | sum | custom
    "subject": "bird",
    "scope": "preserve",
    "filter": { "eggLimit": 1, "hasEgg": true }
  },

  "status": "approved",                 // draft | approved | rejected (only approved goals reach the site)
  "needsReview": false,                 // true while the owner needs to confirm something
  "reviewNotes": null,                  // what to confirm
  "tags": []
}
```

**Validation rules** (enforced by the catalog checker in CI, §6.3):
- `id` is unique. `cardLabel` stays within its length limit.
- `notes` is not empty for `fan` and `generated` goals.
- `modes` is not empty. Goals that include `standard` need at least one value in `scoringSides`. Duet-only goals have no `scoringSides`.
- If a goal subtracts points or compares players, it must not include `blue`. No field records this, so the checker looks for telltale wording in `notes` (such as "subtract", "−2" or "than any other player"). Reviewers should still check for it.
- Values in `requiresModules` must belong to a set in `requiresSets`.
- Every icon key exists in the icon set.
- Every value in `requiresSets` is a known set.
- Every `category` value is known.
- `generated` goals must be `approved` before they're seeded.

---

## 4. Catalog content and sources

| Source | How it gets in |
|---|---|
| Official goals (all 5 sets) | Transcribed from photos of the owner's tiles into `data/goals/catalog/official.json`. |
| Fan-made goals | Transcribed from the owner's fan sheets: `fan-ch.json` (CH's tiles v3.0) and `fan-house.json` (Odd Duck, Birds of a Letter). Each is credited, and the notes are in our own words. |
| Generated goals | Claude generates them in batches, using the official and fan goals as reference (§6). Each one starts as `draft` and is reviewed by the owner. Like the fan goals, every generated goal **must** come with notes. |

### 4.1 Initial catalog (v0.2, 2026-12-27)

| File | Goals | Breakdown | Needs review |
|---|---|---|---|
| `official.json` | 56 | core 16 · european 10 · oceania 8 · asia (duet) 12 · americas 10 | 0 |
| `fan-ch.json` | 30 | 16 "basic" + 14 "something a bit different" | 0 |
| `fan-house.json` | 2 | Odd Duck, Birds of a Letter | 0 |
| `generated.json` | 39 | batch 001: 35 for both modes + 4 duet-only | 0 |

111 goals work in both modes and 16 are duet-only. Goals marked `needsReview` stay in the catalog, but the generator skips them until they're cleared (none are flagged now). Their `reviewNotes` say what to confirm. In Release 1, `difficulty` is blank and gets set during review.

**Content rules for the public site:** the catalog stores each goal's rules in our own words, not scans or official artwork. All card art and icons are original (§8.2).

---

## 5. Goal set generation

### 5.1 Inputs
- `mode`: `standard` | `duet`
- `sets[]`: the sets in use (saved in the browser)
- `modules[]`: optional modules in use (for example `hummingbirds`)
- `side`: `green` | `blue` (standard mode only)
- `allowNoGoal`: whether Oceania's "No goal" tile can be drawn (off by default)
- `sourceMix`: include official / fan / generated goals (each can be switched on or off; all on by default)
- `locked`: goal IDs to keep, by round
- `exclude[]`: goal IDs to leave out, newest first (for example recently played goals, sent from the browser's history)
- `seed`: optional. The same inputs and seed always give the same result, so a set can be shared.

### 5.2 Rules

**Hard rules:**
1. Only `approved` goals without `needsReview`, whose `modes` include `mode`, and whose `requiresSets` ⊆ `sets` and `requiresModules` ⊆ `modules`. In standard mode, `scoringSides` must include `side`. In duet mode, standard goals must include `green`.
2. No two goals from the same `category`.
3. No two goals from the same `similarityGroup`.
4. Locked goals stay in their rounds, even if they're excluded or their source is turned off. A locked goal must still pass rule 1, and locked goals must not clash with each other.
5. Excluded goals are left out. If there aren't enough goals left, exclusions are relaxed, oldest first.

**Soft rules (scored):**
6. Total difficulty within a target range (default 9–14), with at most one goal at difficulty 5. Goals with no difficulty yet count as 3.
7. When more than one source is turned on, prefer a mix of sources.
7a. In duet mode, aim for a set number of duet-token goals (setting `duetGoals`, default 2 of 4). The rest are standard goals.
8. Optional: arrange the rounds by difficulty (later rounds get harder). Off by default.

**Algorithm:** filter the candidates, draw a random set with the seed (skipping any goal that would break a hard rule), score the soft rules, and keep the best of 200 tries. In duet mode, each try draws the target number of duet goals when it can. Rerolling one round runs the same process with the other three rounds locked and the replaced goal first in `exclude[]`. The random number generator is our own (SplitMix64), so a .NET upgrade can't change what a seed produces. Changing the catalog can.

### 5.3 Shareable links
Each goal set can be written as a URL, for example
`/game?r1=core-eggs-bowl&r2=fan-odd-duck&r3=…&r4=…&side=green&sets=core,european`.
`mode=duet` and `modules=` are added when they apply; `mode` is left out for standard games, and `side` for duet games. That makes sets reprintable and shareable without saving anything on the server.

### 5.4 Recent-goal history (Release 1)
Kept in the browser's `localStorage`: the last 5 generated or printed sets. A swap updates the set it changed instead of adding another. These goals are sent as `exclude[]` when the "avoid recent goals" option is on, and visitors can clear the history. History moves to the server in Phase 2.

---

## 6. Goal authoring pipeline (offline, in the repo)

Release 1 is read-only, so the review process happens in the repo:

1. **Generate:** Claude writes a batch of goals into `data/goals/drafts/<batch>.json`, using prompt templates in `tools/goal-gen/` and the approved catalog as reference. It aims for gaps in coverage (thin categories, sets with few goals, blue-compatible goals). Each generated goal must have:
   - a short, catchy `cardLabel` that fits on a 1-inch card (fan goals often use a bird idiom as the name, such as "Sitting Duck")
   - `notes` explaining exactly what counts, with edge cases called out
   - a `measure`, a `tiebreaker` where ties are likely, and a `friendlyVariant` where it helps
   - `birdShare` only when it can be worked out from bird data; otherwise `null` (filled in later by the Phase 2 difficulty work)

   The prompt template is `tools/goal-gen/PROMPT.md`. The owner reviewed batch 001 (40 goals) on 2026-12-27: 39 approved, 1 rejected. Its checklist is in `data/goals/drafts/`.
2. **Review:** the owner sets each goal's `status` to `approved` or `rejected` and edits text, difficulty or icons as needed. Decisions are recorded in the batch script, which moves approved goals to `data/goals/catalog/generated.json`. Rejected goals stay in the batch file for the record.
3. **Validate:** a CI step (a .NET console app, `api/tools/CatalogCheck`) runs the checks from §3 and flags possible duplicates (similar titles or measures).
4. **Seed:** each deploy runs `api/tools/CatalogSeed`, which makes DSQL match the approved catalog: it upserts goals by `id` and removes any that are no longer there. It's safe to run again.

---

## 7. Architecture

```
            wingspan.ahzborn.com (Route 53 alias)
                         │
                    CloudFront (ACM cert, us-east-1)
                    ├── /*      → S3 (React + Vite SPA, private bucket, OAC)
                    └── /api/*  → API Gateway (HTTP API)
                                      │
                                Lambda (.NET)
                                      │
                                 Aurora DSQL
```

### 7.1 Frontend
- React + Vite SPA, built to static assets in a private S3 bucket. CloudFront reaches the bucket through Origin Access Control. The bucket name is in the account-regional namespace.
- CloudFront routes SPA paths back to `index.html`.
- Visitor choices (mode, sets, source mix and options) and recent history are kept in `localStorage`. The board side isn't, because the app asks for it every time (§2).
- The goal set on show is always the one in the address bar (§5.3), so reloading, sharing and the back button all work. Swapping a goal uses the game in the link; regenerating uses the visitor's current choices. Opening a link fills in the form with the link's mode, side, sets and modules, so regenerating stays with that game unless the visitor changes it. The visitor's saved choices aren't touched until they change something in the form.
- The card preview follows the PDF's layout rules (§8.2), and shares its icons.

### 7.2 API (Lambda, .NET)
Read-only, so `GET` endpoints can be cached by CloudFront.

| Method & path | Purpose |
|---|---|
| `GET /api/goals?mode=&sets=&modules=&side=&source=&category=` | Catalog listing, filtered |
| `GET /api/goals/{id}` | One goal's details |
| `GET /api/goal-sets/generate?mode=&sets=&modules=&side=&sources=&allowNoGoal=&locked=&exclude=&duetGoals=&arrangeByDifficulty=&seed=` | Returns 4 goals and the seed used |
| `GET /api/goal-sets/pdf?r1=&r2=&r3=&r4=&mode=&side=&sets=&modules=` | Returns `application/pdf` (§8). Takes the same query string as a share link (§5.3) and prints the goals it names without checking that they make a balanced set |
| `GET /api/meta` | Sets, categories, catalog version |

- Lists are comma-separated. `locked` is written as `round:id`, for example `locked=1:core-eggs-bowl,3:fan-odd-duck`. Leaving a filter out of `GET /api/goals` means no filtering on it.
- Unknown parameter values return 400 with `{"error": "…"}`, and unknown goals return 404.
- Responses are cached by browsers for 5 minutes and by CloudFront for a day (deploys invalidate CloudFront). Errors, and generated sets requested without a seed, are never cached.
- One Lambda handles every route, using HTTP API payload format 2.0. The domain logic (generation, validation, PDF layout) lives in a shared class library with unit tests.
- Uses the current .NET LTS that Lambda supports.
- PDFs are returned as binary through API Gateway, and CloudFront caches them by query string.

### 7.3 Persistence (Aurora DSQL)
- Release 1 tables: `goal`, `goal_icon`, `goal_required_set`, `goal_required_module`, `goal_mode`, `goal_scoring_side`, plus `catalog_version`. Table names are general enough that bonus cards (§11) can use the same patterns.
- The Lambda connects using the [Aurora DSQL connector for Npgsql](https://github.com/awslabs/aurora-dsql-connectors/tree/main/dotnet/npgsql) (NuGet package `Amazon.AuroraDsql.Npgsql`), which handles IAM authentication automatically.
- The schema is a Liquibase changelog in `db/`, with one statement per file because DSQL allows one DDL statement per transaction. The child tables use foreign keys with cascading deletes, which DSQL now supports.
- The Lambda connects as `wingspan_api`, which can only read. Migrations and seeding run as `admin` from CI.
- Fields used only for authoring (`measure`, `tags`, `status`, `reviewNotes`) aren't stored.
- `catalog_version` holds one row: a hash of the catalog, written last when seeding. The Lambda keeps the catalog in memory and checks the version on each request, so it never serves an old catalog.
- Seeding uses one transaction per goal, because DSQL limits a transaction to 3,000 changed rows.
- *Considered and rejected:* bundling the catalog JSON into the Lambda. It's simpler for Release 1, but the history and ratings planned for Phase 2 need the database anyway, so DSQL is used from the start.

### 7.4 Infrastructure and delivery
- Everything defined in Terraform in `iac/`, following the same patterns as the owner's other apps (ses-ui). State is in the shared `bro-tfstate` bucket.
- The Route 53 hosted zone for `ahzborn.com` belongs to the landing zone (`ahzborn-aws`), and this app reads its ID from the landing zone's state. This app adds an alias record for `wingspan`, and an ACM certificate in us-east-1.
- GitHub repo: `OsborneSupremacy/wingspan-companion`. CI/CD with GitHub Actions and AWS OIDC, using the landing zone's `github-actions` role.
  - **CI** runs on pull requests and `main`: API and frontend tests, frontend build, catalog check, Terraform formatting and validation.
  - **Deploy** is started by hand from `main`: test, check the catalog, build the Lambda, `terraform apply`, update the schema with Liquibase, seed DSQL, upload the SPA, invalidate CloudFront, and check the live site. The SPA is tested and built before anything is changed on AWS.
- A CloudFront function serves `index.html` for SPA routes. Custom error responses would also rewrite the API's 404s.
- API Gateway is limited to 20 requests a second (bursts of 40), to cap what a flood can cost. CloudFront's cache answers most traffic.
- DSQL and S3 use AWS's default encryption and DSQL has no deletion protection, because all the data is public and can be rebuilt from the repo. Revisit this in Phase 2.

---

## 8. PDF and card design

### 8.1 Layout
Modeled on the fan sheet the owner already prints: cards on the left, notes on the right.

- **Paper:** US Letter (8.5 × 11 in), portrait, 0.5 in margins.
- **Card size:** **1 in × 1 in (25.4 mm)**, the same as the official tiles. Stored as one configuration value.
- **Cut marks:** corner crop marks outside each card, 3 mm long with a 2 mm gap. Cards have a 1.5 mm bleed so small cutting errors don't leave white edges.
- **Left column:** the 4 cards in round order, each labeled "Round 1–4" outside the cut lines.
- **Right column (notes):** for each round, the goal's title, `notes`, tiebreaker and friendly variant. Official goals that explain themselves show a one-line note.
- **Header:** mode, board side, sets and modules in use, and the share URL.
- **Footer:** a reminder to print at 100%, and the unofficial-project disclaimer.
- Made with **QuestPDF** in the .NET Lambda, under its free Community license (individuals, open-source projects, and businesses under $1M in annual revenue). Icons are drawn from SVG, and text uses the Lato font that comes with QuestPDF. A character Lato doesn't have makes printing fail, so the tests print every goal, drafts included.

### 8.2 Card design
A 1-inch card holds very little, so there are two card styles, chosen per goal:

- **Icon style** (most official-type goals): 1–3 icons plus a short connecting phrase from `cardLabel` ("In", "With", "In food cost of your birds"). Used when the goal can be shown with icons. The label sits below the icons, unless it leads into one: "In", "On", "With" and similar go between the icons, and "Sets of" goes above them.
- **Name style** (most fan and generated goals): `cardLabel` on its own, without quotes ("Sitting duck"). The rules live in the notes column.

On both styles:
- A ✦ marks goals with a friendly variant.
- A small mark at the bottom shows the source (core / EE / OE / A / AM for official sets, "fan", "gen") and the board sides the goal works on, as green and blue dots.
- Duet goals get a distinct corner color, as the official Asia tiles do.

**Icons:** an original SVG icon set kept in the repo and shared by the frontend and the PDF. Nothing is copied from official artwork. Draft v0.1 is in `assets/icons/*.svg`, generated by `tools/icons/build_icons.py`. `tools/icons/icon_preview.py` renders a review sheet with mock 1-inch cards.

Style rules for new icons:
- 48×48 viewBox, with shapes kept inside about 4–44.
- Flat fills, round caps and joins, ink `#2d2a26` with 2.5-unit outlines on light shapes.
- Fixed palette: habitats forest `#2f6b3f`, grassland `#d9a521`, wetland `#2f6fae`; foods invertebrate `#5f8f2f`, seed `#c89b3c`, fruit `#b8323a`, fish `#2a86b8`, rodent `#7d6e62`; nests `#7a5534`; power colors as named.
- Card corners are quarter circles (gray for standard, rose for duet), not the official triangles.

The keys the initial catalog needs (all 44 drawn) are: `action-cube, beak-left, beak-right, bird-card, bonus-card, column, duet-token, egg, egg-set, food-any, food-cached, food-fish, food-fruit, food-invertebrate, food-rodent, food-seed, habitat-forest, habitat-grassland, habitat-wetland, hand-cards, hummingbird, map-edge, nest-bowl, nest-cavity, nest-ground, nest-platform, no-goal, not, plus, points-feather, power-brown, power-pink, power-teal, power-white, power-yellow, predator, row, symbol-bee, symbol-diamond, symbol-drop, symbol-flower, symbol-gem, tucked-card, wingspan`.

Before release, print a test page and check text size against real tiles. At 1 inch, a label of about 3 lines at 6–7 pt is the practical limit.

---

## 9. Frontend pages

1. **New Game** (home)
   - Mode (standard or duet), set selection (checkboxes, remembered; core is always included, and Asia is in duet mode), hummingbird module switch, board side switch (standard mode only), duet-goal count (duet mode), source switches, "avoid recent goals" and "allow No Goal" switches.
   - **Generate**, which shows 4 round slots. Each slot has the goal card preview, its notes, **Lock** and **Swap** (which rerolls that round).
   - **Print PDF**, **Copy link**, **Regenerate all**.
2. **Goal Browser:** filter by set, category, source, board side and difficulty (once goals have one). Opening a goal shows its full details, credit and print preview.
3. **About:** how it works, credits for fan goals, the unofficial-project disclaimer, and a link to Ahzborn Architects.

Mobile-friendly. Printing works from any device because the PDF is made on the server.

---

## 10. Quality

- **Unit tests:** generation rules (hard and soft), catalog validation, URL encoding, PDF layout measurements (card size in points).
- **Golden test:** a fixed seed with a fixed catalog always produces the same goal set.
- **Manual check:** print a test page and compare cards with an official tile before release.
- **Performance target:** generation < 300 ms warm, PDF < 2 s warm.

---

## 11. Roadmap (designed for, not built in Release 1)

| Phase | Feature |
|---|---|
| 2 | Owner login (Cognito); review and approve goals in the app instead of through the repo |
| 2 | Game history and goal ratings ("was this fun?") saved in DSQL; ratings feed into generation |
| 2 | Calculated difficulty: estimate how hard each goal is from bird-card data for the sets in use (for example, what share of birds have bowl nests) |
| 3 | "Invent a goal" in the app (Amazon Bedrock); new goals arrive as drafts for review |
| 3 | Custom **bonus cards**: same pipeline (structured definitions → generation → review → print) |
| later | Score pad, stats, other Wingspan helpers |

---

## 12. Open items

1. **Credit for Odd Duck / Birds of a Letter:** the creator is unknown. Credit "fan-made" unless the source turns up.
2. **Playing Asia without the core set:** core goals don't list `core` in `requiresSets`, so they're always eligible, and the app shows core as always included. Decide whether to support Asia on its own.
3. **Default duet goal count and difficulty range:** tune after a few games.
