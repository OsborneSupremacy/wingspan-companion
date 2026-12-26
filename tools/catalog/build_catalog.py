"""Builds the initial goal catalog JSON files from compact definitions."""
import json, sys, pathlib

OUT = pathlib.Path(sys.argv[1])
BOTH = ["green", "blue"]
GREEN = ["green"]


def goal(id, title, label, icons, notes, category, sim, *, set=None, source="official",
         credit=None, sides=BOTH, modes=("standard", "duet"), requires=None, modules=(),
         friendly=None, tiebreaker=None, share=None, review=None):
    return {
        "id": id,
        "title": title,
        "cardLabel": label,
        "icons": icons,
        "notes": notes,
        "friendlyVariant": friendly,
        "tiebreaker": tiebreaker,
        "source": {"type": source, "set": set, "credit": credit},
        "requiresSets": list(requires if requires is not None else ([set] if set and set != "core" else [])),
        "requiresModules": list(modules),
        "modes": list(modes),
        "scoringSides": sides if "standard" in modes else [],
        "category": category,
        "similarityGroup": sim,
        "difficulty": None,
        "birdShare": share,
        "status": "approved" if source != "generated" else "draft",
        "needsReview": review is not None,
        "reviewNotes": review,
    }


# ---------------------------------------------------------------- official
off = []
O = lambda *a, **k: off.append(goal(*a, **k))

# Core (16)
for h in ["forest", "grassland", "wetland"]:
    O(f"core-birds-{h}", f"Birds in {h}", "In", ["bird-card", f"habitat-{h}"],
      f"Count the birds in your {h} row.", "habitat", "birds-in-habitat", set="core")
for h in ["forest", "grassland", "wetland"]:
    O(f"core-eggs-{h}", f"Eggs in {h}", "In", ["egg", f"habitat-{h}"],
      f"Count the eggs on birds in your {h} row.", "eggs", "eggs-in-habitat", set="core")
for n in ["bowl", "cavity", "ground", "platform"]:
    O(f"core-eggs-{n}", f"Eggs in {n} nests", "In", ["egg", f"nest-{n}"],
      f"Count the eggs on your birds with {n} nests. Star (wild) nests count as any nest type.",
      "eggs", "eggs-in-nest", set="core")
for n in ["bowl", "cavity", "ground", "platform"]:
    O(f"core-{n}-birds-with-eggs", f"{n.capitalize()}-nest birds with eggs", "With", [f"nest-{n}", "bird-card", "egg"],
      f"Count your {n}-nest birds that have at least one egg. Star (wild) nests count.",
      "nests", "nest-birds-with-eggs", set="core")
O("core-egg-sets", "Sets of eggs in all habitats", "Sets of … in", ["egg-set", "habitat-wetland", "habitat-grassland", "habitat-forest"],
  "A set is one egg in each of your three habitat rows. Count your complete sets.", "eggs", "egg-sets", set="core")
O("core-total-birds", "Total birds", "Total", ["bird-card"],
  "Count every bird in your preserve.", "tableau", "total-birds", set="core")

# European (10)
E = dict(set="european")
O("eur-birds-tucked-cards", "Birds with tucked cards", "Birds with tucked cards", ["bird-card", "tucked-card"],
  "Count your birds that have at least one card tucked under them.", "cards", "tucked", **E)
O("eur-food-cost-played", "Food cost of played birds", "Food cost of played", ["bird-card", "food-any"],
  "Add up the food symbols in the costs of all birds in your preserve. A slash (either/or) cost counts as 1; wild counts as 1.",
  "food", "food-cost-total", **E)
O("eur-birds-no-eggs", "Birds with no eggs", "With no", ["bird-card", "egg"],
  "Count your birds that have no eggs on them.", "eggs", "birds-without-eggs", **E)
O("eur-birds-one-row", "Birds in one row", "In one row", ["bird-card", "row"],
  "Count the birds in your fullest habitat row.", "tableau", "one-row", **E)
O("eur-brown-powers", "Brown powers", "Brown powers", ["power-brown"],
  "Count your birds with brown (when-activated) powers.", "powers", "power-color", **E)
O("eur-white-no-powers", "White & no powers", "White & no powers", ["power-white"],
  "Count your birds with white (when-played) powers or no power at all.", "powers", "power-color", **E)
O("eur-worth-gt4", "Birds worth more than 4", "Worth >4", ["bird-card", "points-feather"],
  "Count your birds worth 5 or more points.", "bird-attributes", "point-threshold", **E)
O("eur-cards-in-hand", "Cards in hand", "In hand", ["hand-cards"],
  "Count the bird cards in your hand.", "cards", "cards-in-hand", **E)
O("eur-food-in-supply", "Food in personal supply", "In personal supply", ["food-any"],
  "Count the food tokens in your personal supply (not cached on birds).", "food", "food-supply", **E)
O("eur-filled-columns", "Filled columns", "Filled columns", ["column"],
  "Count columns that have a bird in all three habitats.", "tableau", "columns", **E)

# Oceania (8)
C = dict(set="oceania")
O("oce-invertebrate-in-cost", "Invertebrates in food costs", "In food cost of your birds", ["food-invertebrate"],
  "Count the invertebrate symbols in the food costs of your birds.", "food", "food-symbol-in-cost", **C)
O("oce-fish-rodent-in-cost", "Fish + rodents in food costs", "In food cost of your birds", ["food-fish", "plus", "food-rodent"],
  "Count the fish and rodent symbols in the food costs of your birds.", "food", "food-symbol-in-cost", **C)
O("oce-fruit-seed-in-cost", "Fruit + seeds in food costs", "In food cost of your birds", ["food-fruit", "plus", "food-seed"],
  "Count the fruit and seed symbols in the food costs of your birds.", "food", "food-symbol-in-cost", **C)
O("oce-cubes-play-a-bird", "Cubes on \"play a bird\"", "Cubes on \"play a bird\"", ["action-cube"],
  "Count the action cubes you placed on \"play a bird\" this round.", "actions", "action-cubes", **C)
O("oce-beak-right", "Beak pointing right", "Beak pointing right", ["beak-right"],
  "Count your birds whose beak points to the right in the card art.", "bird-art", "beak-direction", **C)
O("oce-beak-left", "Beak pointing left", "Beak pointing left", ["beak-left"],
  "Count your birds whose beak points to the left in the card art.", "bird-art", "beak-direction", **C)
O("oce-worth-le3", "Birds worth 3 or less", "Worth ≤3", ["bird-card", "points-feather"],
  "Count your birds worth 3 points or fewer.", "bird-attributes", "point-threshold", **C)
O("oce-no-goal", "No goal", "No goal", ["no-goal"],
  "No goal this round; nobody scores it. Only drawn when 'Allow No Goal' is on.", "special", "no-goal", **C)

# Asia duet (12)
A = dict(set="asia", modes=("duet",))
# (slug, title, label, icons, notes, category, similarity group, review)
duet = [
    ("on-nest-symbols", "Tokens on nest symbols", "On", ["duet-token", "nest-bowl", "nest-cavity", "nest-ground", "nest-platform"],
     "Count your duet tokens on map spaces showing a nest symbol.", "duet-symbols", "duet-on-symbol", None),
    ("on-food-symbols", "Tokens on food symbols", "On", ["duet-token", "food-fish", "food-fruit", "food-rodent", "food-seed", "food-invertebrate"],
     "Count your duet tokens on map spaces showing a food symbol.", "duet-symbols", "duet-on-symbol", None),
    ("matching-pairs", "Tokens on matching pairs", "On pairs of matching symbols", ["duet-token"],
     "Count pairs of your duet tokens on spaces with the same symbol (for example two tokens on fish spaces).", "duet-symbols", "duet-matching", None),
    ("on-map-edge", "Tokens on edge of map", "On edge of map", ["duet-token", "map-edge"],
     "Count your duet tokens on spaces along the edge of the map.", "duet-position", "duet-edge", None),
    ("not-on-map-edge", "Tokens not on edge of map", "Not on edge of map", ["duet-token", "map-edge", "not"],
     "Count your duet tokens on spaces away from the map's edge.", "duet-position", "duet-edge", None),
    ("rows-with-token", "Rows with your token", "Horizontal rows with at least one of your", ["row", "duet-token"],
     "Count the horizontal map rows that hold at least one of your duet tokens.", "duet-position", "duet-rows", None),
    ("any-one-row", "Tokens in any one row", "In any one horizontal row", ["duet-token", "row"],
     "Count your duet tokens in your best single horizontal map row.", "duet-position", "duet-rows", None),
    ("in-forest", "Tokens in forest", "In", ["duet-token", "habitat-forest"],
     "Count your duet tokens on forest spaces.", "duet-habitat", "duet-habitat", None),
    ("in-grassland", "Tokens in grassland", "In", ["duet-token", "habitat-grassland"],
     "Count your duet tokens on grassland spaces.", "duet-habitat", "duet-habitat", None),
    ("in-wetland", "Tokens in wetland", "In", ["duet-token", "habitat-wetland"],
     "Count your duet tokens on wetland spaces.", "duet-habitat", "duet-habitat", None),
    ("total-on-map", "Total tokens on map", "Total on map", ["duet-token"],
     "Count all your duet tokens on the map.", "duet-total", "duet-total", None),
    ("fewest-on-bonus", "Fewest tokens on bonus spaces", "Fewest … on bonus spaces", ["duet-token", "bonus-card"],
     "The player with the fewest duet tokens on bonus spaces wins this goal.", "duet-total", "duet-bonus", None),
]
for slug, t, lab, ic, n, cat, sim, rev in duet:
    O(f"asia-duet-{slug}", t, lab, ic, n, cat, sim, review=rev, **A)

# Americas (10)
M = dict(set="americas")
O("ame-different-point-values", "Different point values", "Different point values on birds", ["points-feather"],
  "Count how many different point values appear among your birds.", "bird-attributes", "point-values", **M)
O("ame-even-points", "Birds worth even points", "Birds worth even points (0, 2, 4, 6, 8)", ["points-feather"],
  "Count your birds worth 0, 2, 4, 6 or 8 points.", "bird-attributes", "point-parity", **M)
O("ame-odd-points", "Birds worth odd points", "Birds worth odd points (1, 3, 5, 7, 9)", ["points-feather"],
  "Count your birds worth 1, 3, 5, 7 or 9 points.", "bird-attributes", "point-parity", **M)
O("ame-total-egg-limits", "Total of egg limits", "Total of egg limits (blue side: ÷5)", ["egg"],
  "Add up the egg limits of your birds. On the blue side, divide the total by 5 and round down.", "eggs", "egg-limits", **M)
hb = dict(modules=("hummingbirds",), **M)
O("ame-hummingbird-points", "Hummingbird points", "Hummingbird points", ["hummingbird", "points-feather"],
  "Count the hummingbird points you'd score right now.", "expansion-mechanic", "hummingbird-points", **hb)
for slug, name in [("bee", "bee"), ("drop", "orange drop"), ("diamond", "diamond"), ("gem", "green gem"), ("flower", "purple flower")]:
    O(f"ame-lane-{slug}", f"Hummingbird {name} lane", "", [f"symbol-{slug}"],
      f"Compare how far your marker has climbed in the {name} lane of your hummingbird track.",
      "expansion-mechanic", "hummingbird-lane", **hb)

# ---------------------------------------------------------------- fan: CH
CH = "CH — fan-made end-of-round goal tiles v3.0"
fan = []
F = lambda *a, **k: fan.append(goal(*a, source="fan", credit=CH, requires=[], **k))
F("ch-total-cached-food", "Total cached food", "Total cached food", ["food-cached"],
  "Count all food cached on your birds.", "food", "cached-food")
F("ch-total-predators", "Total predators", "Total", ["predator"],
  "Count your predator birds (powers marked with the predator symbol).", "powers", "predators")
F("ch-lowest-total-wingspan", "Lowest total wingspan", "Lowest total", ["wingspan"],
  "Add up the wingspans of your birds; the lowest total wins.", "bird-attributes", "wingspan-total", sides=GREEN)
F("ch-highest-total-wingspan", "Highest total wingspan", "Highest total", ["wingspan"],
  "Add up the wingspans of your birds; the highest total wins.", "bird-attributes", "wingspan-total", sides=GREEN)
F("ch-wingspan-ge65", "Wingspans of 65 cm or more", "With wingspans ≥65 cm", ["bird-card", "wingspan"],
  "Count your birds with a wingspan of 65 cm or more.", "bird-attributes", "wingspan-threshold")
F("ch-wingspan-le30", "Wingspans of 30 cm or less", "With wingspans ≤30 cm", ["bird-card", "wingspan"],
  "Count your birds with a wingspan of 30 cm or less.", "bird-attributes", "wingspan-threshold")
F("ch-colours-in-names", "Colours in their names", "With colours in their names", ["bird-card"],
  "Count your birds whose common name includes a colour (e.g. Blue Jay).", "names-and-novelty", "name-colour")
F("ch-named-after-person", "Named after a person", "Named after a person", ["bird-card"],
  "Count your birds whose common name honours a person (e.g. Cooper's Hawk).", "names-and-novelty", "name-person")
F("ch-geography-names", "Geography terms in names", "With geography terms in their names", ["bird-card"],
  "Count your birds whose name includes a place or landform (e.g. American, Mountain, Prairie).", "names-and-novelty", "name-geography")
F("ch-multi-habitat", "Can live in multiple habitats", "That can live in multiple habitats", ["bird-card"],
  "Count your birds whose cards show more than one habitat.", "habitat", "multi-habitat")
F("ch-card-drawing-powers", "Card-drawing powers", "With card drawing powers", ["bird-card", "hand-cards"],
  "Count your birds whose power lets you draw cards.", "powers", "power-effect-draw")
F("ch-give-to-others", "Give something to others", "That give something to others", ["bird-card"],
  "Count your birds whose power gives something to other players.", "powers", "power-effect-give")
F("ch-eggs-one-column", "Eggs in one column", "Total eggs in one column", ["egg", "column"],
  "Count the eggs in your best single column.", "eggs", "eggs-in-column")
F("ch-most-bonus-cards", "Most bonus cards", "Most bonus cards", ["bonus-card"],
  "Count the bonus cards you hold.", "cards", "bonus-cards")
F("ch-pink-teal-yellow-powers", "Pink, teal or yellow powers", "Pink, teal or yellow powers", ["power-pink", "power-teal", "power-yellow"],
  "Count your birds with pink (between turns), teal (round end) or yellow (game end) powers.", "powers", "power-color")
F("ch-single-food-type-2plus", "2+ food, one type only", "With food cost of 2+ & only 1 type", ["bird-card", "food-any"],
  "Count your birds whose cost is 2 or more food, all of a single type.", "food", "food-cost-shape")

F("ch-ducks-in-a-row", "Get Your Ducks in a Row", "'Get your ducks in a row'", [],
  "Most duck-like birds in any single row; they don't need to be next to each other. Grebes, loons, coots and anything at least two players agree looks duck-ish all count.",
  "names-and-novelty", "duck", tiebreaker="Longest unbroken run in a row.", share=0.06)
F("ch-sitting-duck", "Sitting Duck", "'Sitting duck'", [],
  "Count true ducks, plus any bird pictured sitting: on a nest, perched, or floating. Standing or flying birds don't count.",
  "bird-art", "duck")
F("ch-bird-in-the-hand", "A Bird in the Hand…", "'A bird in the hand…'", [],
  "Score the bird cards in your hand plus each pair of birds you've played. Any two played birds make a pair; a card showing two birds is a pair by itself.",
  "cards", "cards-in-hand")
F("ch-cold-turkey", "Cold Turkey", "'Cold turkey'", [],
  "+1 for each unspent egg, food and card in your supply (cached food excluded). −2 for every bird you've played so far. Highest total wins.",
  "resources", "cold-turkey", sides=GREEN)
F("ch-as-the-crow-flies", "As the Crow Flies", "'As the crow flies'", [],
  "Count corvids: names with crow, raven, magpie, rook, jackdaw, jay or nutcracker (magpie-robins and magpie-larks too).",
  "names-and-novelty", "name-corvid", tiebreaker="More habitats containing a corvid.",
  friendly="Any bird pictured in flight also counts.", share=0.03)
F("ch-night-owl", "Night Owl", "'Night owl'", [],
  "Count birds whose names contain owl, owlet, night or frogmouth (so Scrubfowl, Junglefowl, Malleefowl and Peafowl count), plus any bird in the last three slots of a habitat. An owl-named bird in those slots counts twice.",
  "names-and-novelty", "name-owl", friendly="Any name containing the letters O, W and L counts.")
F("ch-eagle-eye", "Eagle Eye", "'Eagle eye'", [],
  "Count raptors by name: eagle, kite, kestrel, buzzard, vulture, harrier, osprey, merlin, caracara, hobby or condor (eagle-owls count). Birds with a tucked card count twice.",
  "names-and-novelty", "name-raptor", friendly="Any name with two E's and a Y counts.", share=0.05)
F("ch-wild-goose-chase", "A Wild Goose Chase", "'A wild goose chase'", [],
  "Count geese, swans, and birds with a wild food symbol in their cost.",
  "names-and-novelty", "name-goose", share=0.18)
F("ch-chicken-and-egg", "Chicken & Egg", "'Chicken & egg'", [],
  "Count birds with an egg limit of 1 that have an egg. Red Junglefowl is the one exception allowed, and it counts twice.",
  "eggs", "egg-limit-1", friendly="Birds with an egg limit of 2 holding exactly one egg also count.", share=0.08)
F("ch-early-bird", "Early Bird Gets the Worm", "'Early bird gets the worm'", [],
  "Count birds in the first two slots of each row that have an invertebrate in their cost (wild doesn't count). An outright winner also gains one invertebrate.",
  "food", "food-symbol-in-cost", sides=GREEN, tiebreaker="Most invertebrate symbols.")
F("ch-little-birdie", "A Little Birdie Told Me", "'A little birdie told me'", [],
  "Count birds with a wingspan of 20 cm or less. Birds with a '*' wingspan count.",
  "bird-attributes", "wingspan-threshold", share=0.14)
F("ch-two-birds-one-stone", "Two Birds with One Stone", "'Two birds with one stone'", [],
  "Count birds that let you play another bird (when played, at round end or at game end), birds that let you pay their cost with tucked cards, birds that can be played sideways across two spaces, and cards that show two birds.",
  "powers", "two-birds", friendly="Any power that draws 2 or more cards also counts.", share=0.07)
F("ch-birds-of-a-feather", "Birds of a Feather, Flock Together", "'Birds of a feather, flock together'", [],
  "Score your largest group of birds that share the same point value. Where they sit doesn't matter.",
  "bird-attributes", "point-values")
F("ch-doves-and-hawks", "Doves & Hawks", "'Doves & hawks'", [],
  "Count birds whose names contain dove, pigeon, hawk or falcon. Kererū counts as a pigeon, the Luzon Bleeding-heart as a dove, and the Eurasian Hobby and Merlin as hawks.",
  "names-and-novelty", "name-raptor", friendly="Any bird that gives something to another player or takes something from a neighbour also counts.", share=0.05)

# ---------------------------------------------------------------- fan: house card
HOUSE = "Fan-made card (creator unknown)"
house = [
    goal("fan-odd-duck", "Odd Duck", "'Odd duck'", [],
         "Count your birds with odd point values; subtract 1 for each bird with an even point value.",
         "bird-attributes", "point-parity", source="fan", credit=HOUSE, requires=[], sides=GREEN,
         tiebreaker="Highest single odd-valued bird.", friendly="Even-valued birds don't subtract."),
    goal("fan-birds-of-a-letter", "Birds of a Letter", "'Birds of a letter'", [],
         "Most birds whose common names start with the same letter. Ignore Common, Great and Lesser.",
         "names-and-novelty", "name-letter", source="fan", credit=HOUSE, requires=[], sides=GREEN,
         tiebreaker="Second-largest same-letter group.", friendly="Any word in the name can supply the letter."),
]

files = {"official.json": off, "fan-ch.json": fan, "fan-house.json": house}
for name, goals in files.items():
    ids = [g["id"] for g in goals]
    assert len(ids) == len(set(ids)), name
    (OUT / name).write_text(json.dumps({"goals": goals}, indent=2, ensure_ascii=False) + "\n")
    by = {}
    for g in goals:
        k = g["source"]["set"] or g["source"]["type"]
        by[k] = by.get(k, 0) + 1
    print(name, len(goals), by, "needsReview:", sum(g["needsReview"] for g in goals))
