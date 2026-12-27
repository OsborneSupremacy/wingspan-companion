# Goal review: batch-001

40 generated goals: 39 approved and 1 rejected by the owner. A ticked box means approved. Decisions are recorded in `tools/goal-gen/batch_001.py`, which writes approved goals to `data/goals/catalog/generated.json` and leaves the rest in the batch file.


## eggs

- [x] **Full House** (`gen-full-house`, green + blue)  
  Count your birds whose nests are full: they hold as many eggs as their egg limit. Birds with an egg limit of 0 don't count.  
  *Tie:* Most eggs on those birds.  
  *Friendly:* Birds one egg short of full also count.  
- [x] **Empty Nest** (`gen-empty-nest`, green + blue)  
  Count your birds with an egg limit of 3 or more that have no eggs on them.  
  *Friendly:* Any bird with room for 3 or more eggs counts, eggs or not.  
- [x] **All Your Eggs in One Basket** (`gen-all-eggs-one-basket`, green only)  
  Count the eggs on your single most-loaded bird.  
  *Tie:* Eggs on your second most-loaded bird.  
- [x] **Eggs in Many Baskets** (`gen-eggs-many-baskets`, green + blue)  
  Count your birds holding exactly one egg.  
  *Friendly:* Birds holding exactly two eggs also count.  
- [x] **Feather Your Nest** (`gen-feather-your-nest`, green + blue)  
  Count the eggs on your birds worth 5 or more points.  
- [x] **Eggs on brown-power birds** (`gen-eggs-on-brown`, green + blue)  
  Count the eggs on your birds with brown (when-activated) powers.  

## tableau

- [x] **Pecking Order** (`gen-pecking-order`, green + blue)  
  Find your longest run of birds side by side in one row where each bird is worth more points than the bird to its left. Score the number of birds in that run.  
  *Tie:* Highest point total in that run.  
  *Friendly:* Equal point values don't break the run.  
- [x] **Even Keel** (`gen-even-keel`, green + blue)  
  Count the birds in your shortest habitat row.  
  *Tie:* Birds in your second-shortest row.  

## habitat

- [x] **Fair-Weather Friends** (`gen-fair-weather-friends`, green + blue)  
  Count your birds whose cards show only one habitat.  

## powers

- [x] **Full Spectrum** (`gen-full-spectrum`, green + blue)  
  Count complete sets of three birds: one brown-power, one pink-power and one white-power (or no-power) bird. Each bird counts in only one set.  
  *Tie:* Most different power colors among your birds.  
  *Friendly:* Teal and yellow powers can stand in for any color.  
- [x] **Safety in Numbers** (`gen-safety-in-numbers`, green + blue)  
  Count your birds whose power tucks cards, whether or not anything is tucked under them yet.  
- [x] **Squirrel It Away** (`gen-squirrel-it-away`, green + blue)  
  Count your birds whose power caches food, whether or not anything is cached on them yet.  
- [x] **Clutch Performance** (`gen-clutch-performance`, green + blue)  
  Count your birds whose power lays eggs, on themselves or on other birds.  

## food

- [x] **Varied Diet** (`gen-varied-diet`, green + blue)  
  Count how many different food types appear in your birds' costs. Wild doesn't count; nectar does.  
  *Tie:* Most food symbols in your birds' costs.  
- [x] **Eat Like a Bird** (`gen-eat-like-a-bird`, green + blue)  
  Count your birds that cost 1 food or less. A slash (either-or) cost counts as 1.  
- [x] **Big Appetite** (`gen-big-appetite`, green + blue)  
  Count your birds that cost 3 or more food. A slash (either-or) cost counts as 1.  
- [x] **Sweet Tooth** (`gen-sweet-tooth`, green + blue; needs oceania)  
  Count your birds with nectar in their food cost.  
  *Friendly:* Birds with fruit in their cost also count.  

## nests

- [x] **Mixed Neighborhood** (`gen-mixed-neighborhood`, green + blue)  
  Count complete sets of four birds: one each with a bowl, cavity, ground and platform nest. A star nest fills any one spot. Each bird counts in only one set.  
  *Tie:* Most different nest types among your birds.  
- [x] **Make Yourself at Home** (`gen-make-yourself-at-home`, green + blue)  
  Count your birds with star (wild) nests.  
  *Tie:* Most eggs on those birds.  
  *Friendly:* Birds with no nest also count.  

## cards

- [x] **Total tucked cards** (`gen-total-tucked`, green + blue)  
  Count every card tucked under your birds.  

## resources

- [x] **Saving for a Rainy Day** (`gen-rainy-day`, green + blue)  
  Add the food tokens in your supply to the bird cards in your hand. Cached food doesn't count.  

## actions

- [x] **Spread Your Wings** (`gen-spread-your-wings`, green only)  
  Count how many different actions you took this round: play a bird, gain food, lay eggs, draw cards (at most 4).  
  *Tie:* More cubes on "play a bird".  
- [x] **Cubes on "lay eggs"** (`gen-cubes-lay-eggs`, green + blue)  
  Count the action cubes you placed on "lay eggs" this round.  

## bird-attributes

- [x] **Top Bird** (`gen-top-bird`, green only)  
  Score the point value of your single most valuable bird.  
  *Tie:* Your second most valuable bird.  
- [x] **Spread Eagle** (`gen-spread-eagle`, green only)  
  Your single widest wingspan wins. '*' wingspans don't count.  
  *Tie:* Your second-widest wingspan.  

## bird-art

- [x] **Taking Flight** (`gen-taking-flight`, green + blue)  
  Count your birds pictured in flight. Judged from the card art; when players disagree, it doesn't count.  
  *Friendly:* Birds with their wings spread also count.  
- [ ] **Two's Company** (`gen-twos-company`, green + blue; **rejected**)  
  Count your cards whose art shows two or more birds.  
- [x] **Don't Talk with Your Mouth Full** (`gen-mouth-full`, green + blue)  
  Count your birds pictured holding food or prey. Judged from the card art; when players disagree, it doesn't count.  
  *Friendly:* Birds pictured at a flower, feeder or on the hunt also count.  

## names-and-novelty

- [x] **Keep It Short** (`gen-keep-it-short`, green + blue)  
  Count your birds whose common name is a single word (Osprey, Killdeer, Bobolink).  
  *Friendly:* Two-word names count if one word is Common, Great or Lesser.  
- [x] **Long-Winded** (`gen-long-winded`, green + blue)  
  Count your birds whose common name has three or more words. A hyphenated word counts as one word.  
- [x] **Alphabet Soup** (`gen-alphabet-soup`, green only)  
  Count how many different letters start your birds' common names. Ignore Common, Great and Lesser.  
  *Friendly:* Any word in a name can supply its letter.  
- [x] **Menu in the Name** (`gen-menu-in-the-name`, green + blue)  
  Count your birds whose common name includes another (non-bird) animal: Flycatcher, Kingfisher, Oystercatcher, Bee-eater, Snail Kite.  
  *Friendly:* Any food word also counts (Seedeater, Fruitcrow).  
- [x] **Body Language** (`gen-body-language`, green + blue)  
  Count your birds whose common name includes a body part: bill, beak, tail, wing, throat, crown, head, breast, back, belly, eye and so on.  
- [x] **Size Matters** (`gen-size-matters`, green + blue)  
  Count your birds whose common name includes a size word: Great, Greater, Lesser, Least, Little, Giant, Dwarf or Pygmy.  
  *Friendly:* Long, Short and Tiny count too.  

## expansion-mechanic

- [x] **Garden Variety** (`gen-garden-variety`, green + blue; needs americas, hummingbirds)  
  Count the lanes on your hummingbird track where your marker has left the start.  
  *Tie:* Your highest single marker.  
- [x] **High Flyer** (`gen-high-flyer`, green only; needs americas, hummingbirds)  
  Count how far your furthest-advanced marker has climbed on your hummingbird track.  
  *Tie:* Your second-highest marker.  

## duet-position

- [x] **Rubbing Shoulders** (`gen-duet-rubbing-shoulders`, duet only; needs asia)  
  Count your duet tokens that touch at least one of your opponent's tokens.  

## duet-total

- [x] **Island Hopping** (`gen-duet-island-hopping`, duet only; needs asia)  
  Count your separate groups of duet tokens. Tokens that touch belong to the same group.  
  *Tie:* Fewer tokens in your largest group.  

## duet-symbols

- [x] **Feature Creature** (`gen-duet-feature-creature`, duet only; needs asia)  
  Count your duet tokens on spaces showing a bird feature: beak direction, wingspan or egg.  

## duet-habitat

- [x] **Habitat Hopper** (`gen-duet-habitat-hopper`, duet only; needs asia)  
  Count your duet tokens in whichever habitat (forest, grassland or wetland) holds the fewest of them.  
  *Tie:* Tokens in your second-weakest habitat.  
