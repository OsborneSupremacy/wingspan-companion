# Goal review: batch-001

40 generated goals, all `draft`. To approve a goal, tick its box here (or tell Claude) and set
`status` to `approved` in the JSON; approved goals move to `data/goals/catalog/generated.json`.
Rejected goals get `status: rejected` and stay in the batch file for the record.


## eggs

- [ ] **Full House** (`gen-full-house`, green + blue)  
  Count your birds whose nests are full: they hold as many eggs as their egg limit. Birds with an egg limit of 0 don't count.  
  *Tie:* Most eggs on those birds.  
  *Friendly:* Birds one egg short of full also count.  
- [ ] **Empty Nest** (`gen-empty-nest`, green + blue)  
  Count your birds with an egg limit of 3 or more that have no eggs on them.  
  *Friendly:* Any bird with room for 3 or more eggs counts, eggs or not.  
- [ ] **All Your Eggs in One Basket** (`gen-all-eggs-one-basket`, green + blue)  
  Count the eggs on your single most-loaded bird.  
  *Tie:* Eggs on your second most-loaded bird.  
- [ ] **Eggs in Many Baskets** (`gen-eggs-many-baskets`, green + blue)  
  Count your birds holding exactly one egg.  
  *Friendly:* Birds holding exactly two eggs also count.  
- [ ] **Feather Your Nest** (`gen-feather-your-nest`, green + blue)  
  Count the eggs on your birds worth 5 or more points.  
- [ ] **Eggs on brown-power birds** (`gen-eggs-on-brown`, green + blue)  
  Count the eggs on your birds with brown (when-activated) powers.  

## tableau

- [ ] **Pecking Order** (`gen-pecking-order`, green + blue)  
  Find your longest run of birds side by side in one row where each bird is worth more points than the bird to its left. Score the number of birds in that run.  
  *Tie:* Highest point total in that run.  
  *Friendly:* Equal point values don't break the run.  
- [ ] **Even Keel** (`gen-even-keel`, green + blue)  
  Count the birds in your shortest habitat row.  
  *Tie:* Birds in your second-shortest row.  

## habitat

- [ ] **Fair-Weather Friends** (`gen-fair-weather-friends`, green + blue)  
  Count your birds whose cards show only one habitat.  

## powers

- [ ] **Full Spectrum** (`gen-full-spectrum`, green + blue)  
  Count complete sets of three birds: one brown-power, one pink-power and one white-power (or no-power) bird. Each bird counts in only one set.  
  *Friendly:* Teal and yellow powers can stand in for any color.  
- [ ] **Safety in Numbers** (`gen-safety-in-numbers`, green + blue)  
  Count your birds whose power tucks cards, whether or not anything is tucked under them yet.  
- [ ] **Squirrel It Away** (`gen-squirrel-it-away`, green + blue)  
  Count your birds whose power caches food, whether or not anything is cached on them yet.  
- [ ] **Clutch Performance** (`gen-clutch-performance`, green + blue)  
  Count your birds whose power lays eggs, on themselves or on other birds.  

## food

- [ ] **Varied Diet** (`gen-varied-diet`, green + blue)  
  Count how many different food types appear in your birds' costs. Wild doesn't count; nectar does.  
  *Tie:* Most food symbols in your birds' costs.  
- [ ] **Eat Like a Bird** (`gen-eat-like-a-bird`, green + blue)  
  Count your birds that cost 1 food or less. A slash (either-or) cost counts as 1.  
- [ ] **Big Appetite** (`gen-big-appetite`, green + blue)  
  Count your birds that cost 3 or more food. A slash (either-or) cost counts as 1.  
- [ ] **Sweet Tooth** (`gen-sweet-tooth`, green + blue; needs oceania)  
  Count your birds with nectar in their food cost.  
  *Friendly:* Birds with fruit in their cost also count.  

## nests

- [ ] **Mixed Neighborhood** (`gen-mixed-neighborhood`, green + blue)  
  Count complete sets of four birds: one each with a bowl, cavity, ground and platform nest. A star nest fills any one spot. Each bird counts in only one set.  
  *Tie:* Most different nest types among your birds.  
- [ ] **Make Yourself at Home** (`gen-make-yourself-at-home`, green + blue)  
  Count your birds with star (wild) nests.  
  *Friendly:* Birds with no nest also count.  

## cards

- [ ] **Total tucked cards** (`gen-total-tucked`, green + blue)  
  Count every card tucked under your birds.  

## resources

- [ ] **Saving for a Rainy Day** (`gen-rainy-day`, green + blue)  
  Add the food tokens in your supply to the bird cards in your hand. Cached food doesn't count.  

## actions

- [ ] **Spread Your Wings** (`gen-spread-your-wings`, green + blue)  
  Count how many different actions you took this round: play a bird, gain food, lay eggs, draw cards (at most 4).  
  *Tie:* More cubes on "play a bird".  
- [ ] **Cubes on "lay eggs"** (`gen-cubes-lay-eggs`, green + blue)  
  Count the action cubes you placed on "lay eggs" this round.  

## bird-attributes

- [ ] **Top Bird** (`gen-top-bird`, green + blue)  
  Score the point value of your single most valuable bird.  
  *Tie:* Your second most valuable bird.  
- [ ] **Spread Eagle** (`gen-spread-eagle`, green only)  
  Your single widest wingspan wins. '*' wingspans don't count.  
  *Tie:* Your second-widest wingspan.  

## bird-art

- [ ] **Taking Flight** (`gen-taking-flight`, green + blue)  
  Count your birds pictured in flight. Judged from the card art; when players disagree, it doesn't count.  
  *Friendly:* Birds with their wings spread also count.  
- [ ] **Two's Company** (`gen-twos-company`, green + blue)  
  Count your cards whose art shows two or more birds.  
- [ ] **Don't Talk with Your Mouth Full** (`gen-mouth-full`, green + blue)  
  Count your birds pictured holding food or prey. Judged from the card art; when players disagree, it doesn't count.  
  *Friendly:* Birds pictured at a flower, feeder or on the hunt also count.  

## names-and-novelty

- [ ] **Keep It Short** (`gen-keep-it-short`, green + blue)  
  Count your birds whose common name is a single word (Osprey, Killdeer, Bobolink).  
  *Friendly:* Two-word names count if one word is Common, Great or Lesser.  
- [ ] **Long-Winded** (`gen-long-winded`, green + blue)  
  Count your birds whose common name has three or more words. A hyphenated word counts as one word.  
- [ ] **Alphabet Soup** (`gen-alphabet-soup`, green + blue)  
  Count how many different letters start your birds' common names. Ignore Common, Great and Lesser.  
  *Friendly:* Any word in a name can supply its letter.  
- [ ] **Menu in the Name** (`gen-menu-in-the-name`, green + blue)  
  Count your birds whose common name includes another (non-bird) animal: Flycatcher, Kingfisher, Oystercatcher, Bee-eater, Snail Kite.  
  *Friendly:* Any food word also counts (Seedeater, Fruitcrow).  
- [ ] **Body Language** (`gen-body-language`, green + blue)  
  Count your birds whose common name includes a body part: bill, beak, tail, wing, throat, crown, head, breast, back, belly, eye and so on.  
- [ ] **Size Matters** (`gen-size-matters`, green + blue)  
  Count your birds whose common name includes a size word: Great, Greater, Lesser, Least, Little, Giant, Dwarf or Pygmy.  
  *Friendly:* Long, Short and Tiny count too.  

## expansion-mechanic

- [ ] **Garden Variety** (`gen-garden-variety`, green + blue; needs americas, hummingbirds)  
  Count the lanes on your hummingbird track where your marker has left the start.  
  *Tie:* Your highest single marker.  
- [ ] **High Flyer** (`gen-high-flyer`, green + blue; needs americas, hummingbirds)  
  Count how far your furthest-advanced marker has climbed on your hummingbird track.  
  *Tie:* Your second-highest marker.  

## duet-position

- [ ] **Rubbing Shoulders** (`gen-duet-rubbing-shoulders`, duet only; needs asia)  
  Count your duet tokens that touch at least one of your opponent's tokens.  

## duet-total

- [ ] **Island Hopping** (`gen-duet-island-hopping`, duet only; needs asia)  
  Count your separate groups of duet tokens. Tokens that touch belong to the same group.  
  *Tie:* Fewer tokens in your largest group.  

## duet-symbols

- [ ] **Feature Creature** (`gen-duet-feature-creature`, duet only; needs asia)  
  Count your duet tokens on spaces showing a bird feature: beak direction, wingspan or egg.  

## duet-habitat

- [ ] **Habitat Hopper** (`gen-duet-habitat-hopper`, duet only; needs asia)  
  Count your duet tokens in whichever habitat (forest, grassland or wetland) holds the fewest of them.  
  *Tie:* Tokens in your second-weakest habitat.  
