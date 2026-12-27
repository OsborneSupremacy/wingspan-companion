"""Writes generated goal batch 001: approved goals to the catalog, the rest to the drafts, and a review checklist."""
import json, sys, pathlib

REPO = pathlib.Path(sys.argv[1])
DRAFTS = REPO / "data/goals/drafts"
GENERATED = REPO / "data/goals/catalog/generated.json"
DRAFTS.mkdir(parents=True, exist_ok=True)
BOTH, GREEN = ["green", "blue"], ["green"]
BATCH = "batch-001"
goals = []

# The owner's review decisions. Only the owner approves goals.
APPROVED = {
    "full-house", "empty-nest", "all-eggs-one-basket", "eggs-many-baskets", "feather-your-nest", "eggs-on-brown",
    "pecking-order", "even-keel",
    "fair-weather-friends", "full-spectrum", "safety-in-numbers", "squirrel-it-away", "clutch-performance",
    "varied-diet", "eat-like-a-bird", "big-appetite",
    "sweet-tooth", "mixed-neighborhood", "make-yourself-at-home", "total-tucked", "rainy-day", "spread-your-wings",
    "cubes-lay-eggs", "top-bird",
    "spread-eagle", "taking-flight", "mouth-full", "keep-it-short", "long-winded", "alphabet-soup", "menu-in-the-name",
    "body-language", "size-matters", "garden-variety", "high-flyer",
    "duet-rubbing-shoulders", "duet-island-hopping", "duet-feature-creature", "duet-habitat-hopper",
}
REJECTED = {"twos-company"}


def status(slug):
    return "approved" if slug in APPROVED else "rejected" if slug in REJECTED else "draft"


def g(slug, title, label, notes, category, sim, measure, *, icons=(), sides=BOTH, modes=("standard", "duet"),
      requires=(), modules=(), tiebreaker=None, friendly=None, review=None):
    goals.append({
        "id": f"gen-{slug}", "title": title, "cardLabel": label, "icons": list(icons), "notes": notes,
        "friendlyVariant": friendly, "tiebreaker": tiebreaker,
        "source": {"type": "generated", "set": None, "credit": f"Generated with Claude ({BATCH})"},
        "requiresSets": list(requires), "requiresModules": list(modules), "modes": list(modes),
        "scoringSides": sides if "standard" in modes else [],
        "category": category, "similarityGroup": sim, "difficulty": None, "birdShare": None,
        "measure": measure, "status": status(slug), "needsReview": False, "reviewNotes": review,
        "tags": [BATCH],
    })


def m(kind, subject, scope="preserve", **flt):
    return {"kind": kind, "subject": subject, "scope": scope, "filter": flt}


ART = "Judged from the card art; when players disagree, it doesn't count."

# ---------------- eggs
g("full-house", "Full House", "Full house",
  "Count your birds whose nests are full: they hold as many eggs as their egg limit. Birds with an egg limit of 0 don't count.",
  "eggs", "full-nests", m("count", "bird", eggsAtLimit=True),
  tiebreaker="Most eggs on those birds.", friendly="Birds one egg short of full also count.")
g("empty-nest", "Empty Nest", "Empty nest",
  "Count your birds with an egg limit of 3 or more that have no eggs on them.",
  "eggs", "birds-without-eggs", m("count", "bird", eggLimitMin=3, eggs=0),
  friendly="Any bird with room for 3 or more eggs counts, eggs or not.")
g("all-eggs-one-basket", "All Your Eggs in One Basket", "All your eggs in one basket",
  "Count the eggs on your single most-loaded bird.",
  "eggs", "eggs-single-bird", m("most", "egg", scope="single-bird"),
  tiebreaker="Eggs on your second most-loaded bird.", sides=GREEN)
g("eggs-many-baskets", "Eggs in Many Baskets", "Eggs in many baskets",
  "Count your birds holding exactly one egg.",
  "eggs", "eggs-exact", m("count", "bird", eggs=1),
  friendly="Birds holding exactly two eggs also count.")
g("feather-your-nest", "Feather Your Nest", "Feather your nest",
  "Count the eggs on your birds worth 5 or more points.",
  "eggs", "eggs-on-attribute", m("count", "egg", pointValueMin=5))
g("eggs-on-brown", "Eggs on brown-power birds", "On",
  "Count the eggs on your birds with brown (when-activated) powers.",
  "eggs", "eggs-on-power", m("count", "egg", powerColor="brown"), icons=["egg", "power-brown"])

# ---------------- tableau & habitat
g("pecking-order", "Pecking Order", "Pecking order",
  "Find your longest run of birds side by side in one row where each bird is worth more points than the bird to its left. Score the number of birds in that run.",
  "tableau", "row-sequence", m("custom", "bird", scope="row", rule="longest strictly increasing point run, left to right"),
  tiebreaker="Highest point total in that run.", friendly="Equal point values don't break the run.")
g("even-keel", "Even Keel", "Even keel",
  "Count the birds in your shortest habitat row.",
  "tableau", "row-balance", m("custom", "bird", scope="row", rule="min birds across the three rows"),
  tiebreaker="Birds in your second-shortest row.")
g("fair-weather-friends", "Fair-Weather Friends", "Fair-weather friends",
  "Count your birds whose cards show only one habitat.",
  "habitat", "multi-habitat", m("count", "bird", habitatCount=1))

# ---------------- powers
g("full-spectrum", "Full Spectrum", "Full spectrum",
  "Count complete sets of three birds: one brown-power, one pink-power and one white-power (or no-power) bird. Each bird counts in only one set.",
  "powers", "power-sets", m("custom", "bird", rule="sets of {brown, pink, white|none}"),
  tiebreaker="Most different power colors among your birds.", friendly="Teal and yellow powers can stand in for any color.")
g("safety-in-numbers", "Safety in Numbers", "Safety in numbers",
  "Count your birds whose power tucks cards, whether or not anything is tucked under them yet.",
  "powers", "power-effect-tuck", m("count", "bird", powerEffect="tuck"))
g("squirrel-it-away", "Squirrel It Away", "Squirrel it away",
  "Count your birds whose power caches food, whether or not anything is cached on them yet.",
  "powers", "power-effect-cache", m("count", "bird", powerEffect="cache"))
g("clutch-performance", "Clutch Performance", "Clutch performance",
  "Count your birds whose power lays eggs, on themselves or on other birds.",
  "powers", "power-effect-eggs", m("count", "bird", powerEffect="lay-eggs"))

# ---------------- food
g("varied-diet", "Varied Diet", "Varied diet",
  "Count how many different food types appear in your birds' costs. Wild doesn't count; nectar does.",
  "food", "food-variety", m("custom", "food-type", scope="costs", rule="distinct types, wild excluded"),
  tiebreaker="Most food symbols in your birds' costs.")
g("eat-like-a-bird", "Eat Like a Bird", "Eat like a bird",
  "Count your birds that cost 1 food or less. A slash (either-or) cost counts as 1.",
  "food", "food-cost-size", m("count", "bird", foodCostMax=1))
g("big-appetite", "Big Appetite", "Big appetite",
  "Count your birds that cost 3 or more food. A slash (either-or) cost counts as 1.",
  "food", "food-cost-size", m("count", "bird", foodCostMin=3))
g("sweet-tooth", "Sweet Tooth", "Sweet tooth",
  "Count your birds with nectar in their food cost.",
  "food", "food-symbol-in-cost", m("count", "bird", foodInCost="nectar"), requires=["oceania"],
  friendly="Birds with fruit in their cost also count.")

# ---------------- nests
g("mixed-neighborhood", "Mixed Neighborhood", "Sets of",
  "Count complete sets of four birds: one each with a bowl, cavity, ground and platform nest. A star nest fills any one spot. Each bird counts in only one set.",
  "nests", "nest-sets", m("custom", "bird", rule="sets of {bowl, cavity, ground, platform}; star = any"),
  icons=["nest-bowl", "nest-cavity", "nest-ground", "nest-platform"],
  tiebreaker="Most different nest types among your birds.")
g("make-yourself-at-home", "Make Yourself at Home", "Make yourself at home",
  "Count your birds with star (wild) nests.",
  "nests", "nest-type-star", m("count", "bird", nestType="star"),
  friendly="Birds with no nest also count.", tiebreaker="Most eggs on those birds.")

# ---------------- cards, resources, actions
g("total-tucked", "Total tucked cards", "Total",
  "Count every card tucked under your birds.",
  "cards", "tucked", m("count", "card", scope="tucked"), icons=["tucked-card"])
g("rainy-day", "Saving for a Rainy Day", "Saving for a rainy day",
  "Add the food tokens in your supply to the bird cards in your hand. Cached food doesn't count.",
  "resources", "supply-total", m("sum", "resource", scope="supply+hand"))
g("spread-your-wings", "Spread Your Wings", "Spread your wings",
  "Count how many different actions you took this round: play a bird, gain food, lay eggs, draw cards (at most 4).",
  "actions", "action-variety", m("custom", "action-cube", scope="round", rule="distinct action rows used"),
  tiebreaker="More cubes on \"play a bird\".", sides=GREEN)
g("cubes-lay-eggs", "Cubes on \"lay eggs\"", "Cubes on \"lay eggs\"",
  "Count the action cubes you placed on \"lay eggs\" this round.",
  "actions", "action-cubes", m("count", "action-cube", scope="round", action="lay-eggs"), icons=["action-cube", "egg"])

# ---------------- bird attributes
g("top-bird", "Top Bird", "Top bird",
  "Score the point value of your single most valuable bird.",
  "bird-attributes", "point-max", m("most", "bird", attribute="points"),
  tiebreaker="Your second most valuable bird.", sides=GREEN)
g("spread-eagle", "Spread Eagle", "Spread eagle",
  "Your single widest wingspan wins. '*' wingspans don't count.",
  "bird-attributes", "wingspan-max", m("most", "bird", attribute="wingspan"), sides=GREEN,
  tiebreaker="Your second-widest wingspan.")

# ---------------- bird art
g("taking-flight", "Taking Flight", "Taking flight",
  "Count your birds pictured in flight. " + ART,
  "bird-art", "art-pose", m("count", "bird", art="flying"),
  friendly="Birds with their wings spread also count.")
g("twos-company", "Two's Company", "Two's company",
  "Count your cards whose art shows two or more birds.",
  "bird-art", "art-count", m("count", "bird", art="multiple-birds"))
g("mouth-full", "Don't Talk with Your Mouth Full", "Don't talk with your mouth full",
  "Count your birds pictured holding food or prey. " + ART,
  "bird-art", "art-food", m("count", "bird", art="holding-food"),
  friendly="Birds pictured at a flower, feeder or on the hunt also count.")

# ---------------- names
g("keep-it-short", "Keep It Short", "Keep it short",
  "Count your birds whose common name is a single word (Osprey, Killdeer, Bobolink).",
  "names-and-novelty", "name-length", m("count", "bird", nameWords=1),
  friendly="Two-word names count if one word is Common, Great or Lesser.")
g("long-winded", "Long-Winded", "Long-winded",
  "Count your birds whose common name has three or more words. A hyphenated word counts as one word.",
  "names-and-novelty", "name-length", m("count", "bird", nameWordsMin=3))
g("alphabet-soup", "Alphabet Soup", "Alphabet soup",
  "Count how many different letters start your birds' common names. Ignore Common, Great and Lesser.",
  "names-and-novelty", "name-letter", m("custom", "bird", rule="distinct first letters"),
  sides=GREEN, friendly="Any word in a name can supply its letter.")
g("menu-in-the-name", "Menu in the Name", "Menu in the name",
  "Count your birds whose common name includes another (non-bird) animal: Flycatcher, Kingfisher, Oystercatcher, Bee-eater, Snail Kite.",
  "names-and-novelty", "name-animal", m("count", "bird", nameRule="contains non-bird animal"),
  friendly="Any food word also counts (Seedeater, Fruitcrow).")
g("body-language", "Body Language", "Body language",
  "Count your birds whose common name includes a body part: bill, beak, tail, wing, throat, crown, head, breast, back, belly, eye and so on.",
  "names-and-novelty", "name-bodypart", m("count", "bird", nameRule="contains body part"))
g("size-matters", "Size Matters", "Size matters",
  "Count your birds whose common name includes a size word: Great, Greater, Lesser, Least, Little, Giant, Dwarf or Pygmy.",
  "names-and-novelty", "name-size", m("count", "bird", nameRule="contains size word"),
  friendly="Long, Short and Tiny count too.")

# ---------------- hummingbirds (Americas module)
H = dict(requires=["americas"], modules=["hummingbirds"])
g("garden-variety", "Garden Variety", "Garden variety",
  "Count the lanes on your hummingbird track where your marker has left the start.",
  "expansion-mechanic", "hummingbird-lane-count", m("count", "lane", scope="hummingbird-track", started=True),
  tiebreaker="Your highest single marker.", **H)
g("high-flyer", "High Flyer", "High flyer",
  "Count how far your furthest-advanced marker has climbed on your hummingbird track.",
  "expansion-mechanic", "hummingbird-lane", m("most", "lane-position", scope="hummingbird-track"),
  tiebreaker="Your second-highest marker.", sides=GREEN, **H)

# ---------------- duet board (duet mode only)
D = dict(modes=("duet",), requires=["asia"])
g("duet-rubbing-shoulders", "Rubbing Shoulders", "Rubbing shoulders",
  "Count your duet tokens that touch at least one of your opponent's tokens.",
  "duet-position", "duet-contact", m("count", "duet-token", scope="duet-map", adjacentToOpponent=True), **D)
g("duet-island-hopping", "Island Hopping", "Island hopping",
  "Count your separate groups of duet tokens. Tokens that touch belong to the same group.",
  "duet-total", "duet-groups", m("custom", "duet-token", scope="duet-map", rule="number of connected groups"),
  tiebreaker="Fewer tokens in your largest group.", **D)
g("duet-feature-creature", "Feature Creature", "Feature creature",
  "Count your duet tokens on spaces showing a bird feature: beak direction, wingspan or egg.",
  "duet-symbols", "duet-on-feature", m("count", "duet-token", scope="duet-map", spaceType="bird-feature"), **D)
g("duet-habitat-hopper", "Habitat Hopper", "Habitat hopper",
  "Count your duet tokens in whichever habitat (forest, grassland or wetland) holds the fewest of them.",
  "duet-habitat", "duet-habitat-balance", m("custom", "duet-token", scope="duet-map", rule="min across habitats"),
  tiebreaker="Tokens in your second-weakest habitat.", **D)

# ---------------- checks
ids = [x["id"] for x in goals]
assert len(ids) == len(set(ids))
assert {f"gen-{slug}" for slug in APPROVED | REJECTED} <= set(ids)
assert not APPROVED & REJECTED
for x in goals:
    assert x["notes"] and x["measure"] and x["modes"]
    assert len(x["cardLabel"]) <= 44, x["id"]
    if "standard" in x["modes"]:
        assert x["scoringSides"], x["id"]



def write(path, batch):
    path.write_text(json.dumps({"goals": batch}, indent=2, ensure_ascii=False) + "\n")


# generated.json holds every batch's approved goals, so keep the ones from other batches.
others = [x for x in json.loads(GENERATED.read_text())["goals"] if BATCH not in x["tags"]] if GENERATED.exists() else []
write(GENERATED, others + [x for x in goals if x["status"] == "approved"])
write(DRAFTS / f"{BATCH}.json", [x for x in goals if x["status"] != "approved"])

# review checklist
lines = [f"# Goal review: {BATCH}", "",
         f"{len(goals)} generated goals: {len(APPROVED)} approved and {len(REJECTED)} rejected by the owner. A ticked box means approved. "
         "Decisions are recorded in `tools/goal-gen/batch_001.py`, which writes approved goals to `data/goals/catalog/generated.json` "
         "and leaves the rest in the batch file.", ""]
section = None
for x in goals:
    if x["category"] != section:
        section = x["category"]
        lines += ["", f"## {section}", ""]
    meta = []
    meta.append("duet only" if x["modes"] == ["duet"] else ("green only" if x["scoringSides"] == ["green"] else "green + blue"))
    if x["status"] == "rejected":
        meta.append("**rejected**")
    if x["requiresSets"]:
        meta.append("needs " + ", ".join(x["requiresSets"] + x["requiresModules"]))
    lines.append(f"- [{'x' if x['status'] == 'approved' else ' '}] **{x['title']}** (`{x['id']}`, {'; '.join(meta)})  ")
    lines.append(f"  {x['notes']}  ")
    if x["tiebreaker"]:
        lines.append(f"  *Tie:* {x['tiebreaker']}  ")
    if x["friendlyVariant"]:
        lines.append(f"  *Friendly:* {x['friendlyVariant']}  ")
(DRAFTS / f"{BATCH}-review.md").write_text("\n".join(lines) + "\n")

from collections import Counter
print(len(goals), "goals")
print(Counter(x["category"] for x in goals))
print("green-only:", sum(x["scoringSides"] == ["green"] for x in goals), "duet-only:", sum(x["modes"] == ["duet"] for x in goals))
