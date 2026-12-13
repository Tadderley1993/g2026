> **Reference only (2026-12-13).** The source of truth is now [docs/lean-gdd.md](lean-gdd.md) (copy of the Claude Doc "Gerald: Lean GDD"). Where this concept bible disagrees with it (modes, catch rules, revives, route, bosses, currency), the Lean GDD wins.

# Concept Game

Design and production bible for **Gerald**, a 2D mobile runner built in Unity with Blender pre-rendered sprites, by Terrence Adderley (DBTA). Gerald is a deadpan gorilla with a desk job who has to escape a fictional New York-style city when the viral "100 men vs 1 gorilla" debate turns everyone against him.

**For a new Claude session:** read the whole doc first. Parts 1 to 3 are the agreed game design, Part 4 is art and the technical pipeline, Part 5 is business and launch, and Part 6 is the Claude Code production plan (ten agents, their starting tasks and the kickoff prompt). Treat everything as decided unless it's marked draft, placeholder or to review. Open items are at the very end.

**Status (November 2026):** Chapter 1 is fully designed; Chapters 2 to 5 are outlined; the agents and task lists are written but not yet created in Claude Code. **Next step:** set up the Unity project, add the ten agent files and this doc, then run the master kickoff prompt.

**Stack:** Higgsfield for concept art (Nano Banana only) → Tripo for base models → Blender for cleanup, rigging and sprite renders → Unity (C#).

## Part 1: Story and chapters

### Synopsis

The hook is the viral "100 men vs 1 gorilla" debate, told from the gorilla's side. He has fully settled into American life: he wears suits and casual clothes and walks upright like everyone else. When the debate takes off, the city turns on him, and crowds chase him to find out whether they can beat him. He doesn't understand why. The player helps him escape the city.

### Main character: Gerald

- A gorilla named **Gerald** with an ordinary desk job, at the RMV or in accounting (to be decided).
- Personality inspired by Ryan Reynolds' vibe: dry, quick, self-aware, charming humour. Inspiration for tone only, not his name or likeness.
- Possible default costume: work clothes, like a short-sleeve shirt and tie with a lanyard.

### The five chapters

The route runs from Gerald's neighbourhood north to the woods. Chapter names here are working placeholders; the city and its areas will get original names. Each chapter is harder than the last, with more enemies and obstacles and tougher bosses, and every boss fits its area.

1. **Downtown:** three running zones: Gerald's neighbourhood (apartments, corner stores), a street market, then the downtown skyscrapers. Platforming: climbing the skyscraper to the rooftop. The subway is saved for a later chapter. Boss: **the Wall Street Broker** (briefcases, raining cash).
2. **Brooklyn:** brownstones, fire escapes, street life. Boss: **the Gym Bro** in a rooftop gym (flexing, protein shakers).
3. **Uptown:** a busier city with a big construction site. Boss: **the Construction Foreman** (steel beams, wrecking ball).
4. **The bridge:** cables, towers and traffic, the last way out. Boss: **the Zookeeper** (net, wants Gerald back in the zoo).
5. **Upstate woods:** forest, cliffs, rivers. Boss: **the Hunter**, then the final fight with **the 100 Men**.

### Chapter structure

Territories are called **chapters**; about five chapters make up the full run.

1. **Running:** 3 to 5 side-scrolling free-running stretches with the mob chasing.
2. **Near-miss cutscene:** the mob almost catches Gerald, then falls back; this also covers loading.
3. **Platforming:** a Super Mario-style section: jump between buildings and platforms, grab power-ups, stomp enemies. The mob backs off as a breather.
4. **Boss fight.**

**Running controls:** tap anywhere to jump, tap again in the air to double jump, swipe down to slide, and a small throw button that appears only while holding a throwable.

**Platforming controls:** on-screen joystick for left and right, A to jump, B to attack.

**Movement:** explore at your own pace, forward and backward, with an invisible wall at the start so there's no going back into the running section.

**A different platforming style per chapter (draft, to flesh out):**

1. Downtown: vertical skyscraper climb to the rooftops.
2. Subway tunnels: maze of platforms, moving trains and tracks.
3. Brooklyn: fire escapes, brownstone rooftops, water towers.
4. Uptown: construction site with steel beams, cranes, scaffolding.
5. The bridge: climbing cables and towers in the wind.
6. Upstate woods: trees, cliffs and rivers to the final escape.

### Chapter 1 detail: Downtown

**Flow:** Gerald's neighbourhood → street market → downtown skyscrapers → skyscraper climb (platforming) → Wall Street Broker on the roof.

**Neighbourhood zone (apartments, corner stores):**

- Obstacles: trash cans (jump), a careless food-delivery rider on a bike who ignores pedestrians (jump), clotheslines (slide).
- Throwable ideas: trash can lids (chosen: standing trash cans are obstacles to jump; knocked-over cans have lids rolling along the sidewalk that Gerald grabs by running through them. No stomping, since timing gets too hard at high speed), shaken soda cans, bodega sandwiches, water balloons dropped by kids from windows.

**Street market zone:**

- Obstacles: fruit stands spilling into the path (jump), stacked crates at different heights (some need a double jump), low awnings (slide), rolling fruit like oranges and watermelons bouncing toward Gerald.
- Vendor carts pushed toward Gerald close in faster than still obstacles: small pretzel or fruit carts need a single jump; big carts with umbrellas need a double jump. Landing on a big cart's umbrella bounces him higher to reach coins and specialty coins up high.
- Throwable: fruit (oranges, coconuts, bananas).

**Downtown zone (skyscrapers):**

- Obstacles: office workers staring at their phones, construction scaffolding, taxis pulling up to the curb, revolving doors, open manholes with steam (jump the gap). Falling objects (a briefcase or suitcase, a window-washer bucket) land ahead of Gerald, never on him: a shadow warns where it will land, then it hits the edge, bounces and spins back toward him, and he times his jump to clear it.
- Short scaffolding sections Gerald jumps up through to different levels, with collectibles on the upper levels.
- Throwable: coffee cups. Office workers on their phones are obstacles to dodge, but anyone holding a coffee cup is harmless: Gerald runs straight through them and snatches the cup. Coffee holders need to stand out clearly at speed (for example a bright cup or a little steam effect).

**Skyscraper climb (platforming), a giant-ape movie parody:**

- Gerald climbs the outside of a fictional art deco tower, grabbing window frames, ledges and ornaments.
- News helicopters circle and shine spotlights on him; he swats them away with the B button. Paparazzi drones are a smaller version. Window-washer platforms come plunging down the building face fast, and Gerald has to move out of their path.
- Office workers inside react as he climbs past: screaming, taking selfies, one guy just waving from his desk.
- Gerald climbs one-handed holding his coffee; reaching the top without spilling it earns a bonus.
- At the spire he beats his chest, then straightens his tie. The Wall Street Broker waits on the observation deck.
- Legal: an homage only. Never use the King Kong name in the game, and the tower is inspired by, not a copy of, the Empire State Building.

**Boss fight: the Wall Street Broker (observation deck):**

1. **Briefcase barrage:** he paces behind a podium shouting into two phones, throwing briefcases in arcs. Gerald dodges, closes in, and hits him (B) when he pauses to answer a call, his weak spot.
2. **Make it rain (half health):** cash thrown into the air covers parts of the screen and slippery piles make Gerald slide. Interns charge at Gerald; stomp them or throw their coffee back at the Broker.
3. **Market crash:** a stock ticker around the deck flashes red and falling stock-chart arrows drop from above (shadow warnings first). The Broker panics and runs for his helicopter; Gerald must catch him before takeoff.

**Finish:** Gerald knocks him down, takes his phone and deadpans "Sell." He grabs the departing helicopter's skid, which carries him toward Brooklyn and Chapter 2.

**Chapter 1 easter eggs:**

1. **Gerald's RMV desk:** near the start, run through his office window to see a "Back in 5 minutes" sign; hitting it unlocks a "Never Coming Back" achievement.
2. **The corner store cat:** slide past the bodega cat without hitting anything and it rides on Gerald's back for the rest of the chapter (cosmetic).
3. **The siren lights:** a red rooftop light in the neighbourhood that, on certain daily seeds, triggers a secret coin-filled bonus run (Jetpack Joyride homage).
4. **The waving office guy:** high-five him by touching his window during the climb, and he cheers on Gerald's side in the final 100 Men fight.
5. **The golden banana:** hidden in a skyscraper alcove; collecting it in Primate Mode earns a special badge.
6. **Debate billboard:** a downtown billboard shows the "100 Men vs 1 Gorilla" poll, with numbers that change based on how many players beat the game that day.

### Final fight: the 100 Men

1. **The waves:** in a woodland clearing the men pour in, ten at a time, while a counter ticks down from 100. Gerald dodges, throws and stomps. Familiar faces from earlier show up (a Gym Bro, a Karen, a Podcast Bro).
2. **The mob monster:** at about 50 left, the rest pile into a giant human tower that stomps, throws men and swipes. Gerald climbs it, knocking men off as he goes (Shadow of the Colossus style).
3. **The last man:** the guy who started the debate. Short fight; he takes one look at Gerald and runs.

**Ending:** Gerald straightens his tie, gives the camera a deadpan line, and walks into the woods. Possible sequel tease: a headline reading "1 Gorilla vs 100 Men... Round Two?"

**Tech note:** the crowd is reused sprites with only a handful on screen at once, so it's fine on phones.

## Part 2: Gameplay systems

### Run structure

- An endless runner where the goal is to clear every territory in one run.
- A progress map after each run shows the territory reached, high score and bosses beaten.
- Each chapter runs: running zones, then a platforming section with its own style, then the boss (see Chapter structure in Part 1).

### Core gameplay

- The player stays in one spot horizontally; the world scrolls past.
- Controls: see Running controls and Platforming controls under Chapter structure in Part 1.
- Levels are built on the fly from premade chunks (for example trash can runs, cart stretches, coin trails) that spawn off the right edge and are recycled once they leave on the left.
- Speed slowly increases the longer the player survives.
- Every chunk starts and ends at the same floor and ceiling height so chunks snap together in any order.

### The mob

Hitting an obstacle slows Gerald down, and the mob closes in. Going a while without hitting anything builds his speed back up until he leaves the mob behind. Who is in the mob is still to be decided.

- **How it works:** Gerald has a speed value. Each hit lowers it, and it recovers the longer he runs clean. The mob's distance is the gap between their speed and his, so they creep onto the left of the screen when he's slow and drop off when he's fast. A meter or rising crowd noise shows the danger.
- **First catch:** a button-mash escape.
- **Second catch:** game over, with a revive available by watching an ad or using a revive bought in the store.

### Checkpoints

- Beating a chapter sets a checkpoint at the start of the next chapter.
- After a game over, using a checkpoint item restarts you at the beginning of the chapter you'd reached. With no checkpoint, you start the whole run over from chapter one. Each checkpoint is single-use: dying again means spending another checkpoint or starting over.
- Checkpoint items come from the store (always available) or from watching an ad (one or two, then a waiting period).
- **Revives are different:** they continue right where Gerald was caught or crashed, mid-chapter.

### Leaderboards

- **Open leaderboard:** for everyone; revives and checkpoints allowed.
- **Primate Mode leaderboard:** clean runs only.

### Game modes

- **Regular mode:** revives and checkpoints allowed.
- **Primate Mode:** an opt-in hardcore mode with no revives and no checkpoints, one run from start to finish. Finishing earns exclusive skins, badges or achievements. Players choose it up front, so a regular run is never quietly ruined by one revive.

### Revives

- Capped at two per run, and only one of those can come from watching an ad; the rest come from the store.
- Allowed during boss fights.
- Not available in Primate Mode.

### Chapter intermissions

- A brief intermission after each chapter: chapter stats, a short funny Gerald story beat, then a "Continue?" prompt.
- Players can save and quit at any intermission and resume at the next chapter later (in both modes).

### Procedural level generation

Goal: players never run the same map twice, at almost no performance cost.

1. **Chunk pool.** 30 to 50 handmade sections tagged easy, medium or hard.
2. **Weighted random picks with rules.** No repeats of recent chunks, harder as speed rises, an easy breather after a tough stretch.
3. **Shuffle inside chunks.** Coin patterns, obstacle positions and tile variants vary within set limits.
4. **Zones.** Scenery switches every so often (for example forest, caves, ruins) with a transition chunk between.
5. **Seeds.** Each run starts from a random seed; the same seed gives the same map, useful for daily challenges.

Only a few chunks are loaded at once.

### Easter egg triggers

- **Trigger zones:** invisible hitboxes that detect the player without blocking (a Unity collider with Is Trigger on), sized independently of the art.
- On enter, run an event: sound, costume unlock, secret chunk, progress toward a hidden goal.
- Each trigger has a flag so it is only live on certain runs, zones or seeds, or after a mission unlocks; otherwise it is decoration (like Jetpack Joyride's siren lights).
- Save which eggs are found for achievements or a secret collection.
- Procedural: egg spots are optional points in chunks; the seed decides if they are active and which event they run, with rarity rules and special eggs for daily seeds.
- Triggers are cheap, so many can be placed.

## Part 3: Content lists

### Boss candidates (to review)

Terrence's starting ideas: a bodybuilder, a grandma, a young kid with social media. Bosses already assigned are listed under The five chapters; the rest are a pool for later or extra content.

1. **The Gym Bro:** huge bodybuilder who flexes, throws protein shakers and stops for selfies.
2. **The Grandma:** tougher than she looks, swinging her purse with a "back in my day" attitude.
3. **The Kid Streamer:** livestreams the fight and calls in fans with his phone.
4. **The MMA Wannabe:** one month of jiu-jitsu and sure he'd win.
5. **The Crossfit Couple:** tag team with box jumps and kettlebells.
6. **The Hot Dog Vendor:** launches hot dogs and squirts mustard from his cart.
7. **The Construction Foreman:** drops steel beams, drives a wrecking ball.
8. **The Bike Messenger:** weaves through traffic for hit-and-run attacks.
9. **The Cab Driver:** honks, swerves, tries to run Gerald off the road.
10. **The Karen:** demands his manager and calls security.
11. **The Wall Street Broker:** throws briefcases and makes it rain cash.
12. **The Subway Preacher:** rants and calls down the crowd.
13. **The Zookeeper:** net and tranquilliser gun; says Gerald belongs in the zoo.
14. **The Football Dad:** ex high school linebacker wanting one more tackle.
15. **The Hunter:** camo and a duck call, waiting in the Upstate woods.
16. **The Survivalist Prepper:** traps, gadgets and a bunker full of tricks.
17. **The Podcast Bros:** two guys debating the fight live while chasing him.
18. **The Sumo Wrestler:** slow, unstoppable wall of muscle.
19. **The Mall Cop:** on a Segway, way too into his job.
20. **Final Boss, the 100 Men:** the debate come to life, a crowd fused into one giant mob monster on the bridge.

### Vehicle power-ups (to review)

Gerald runs on all fours by default. Grabbing a power-up gives him a vehicle for a while; crashing in one loses the vehicle instead of the run (Jetpack Joyride style).

1. **Office Chair Rocket:** his desk chair with a fire extinguisher strapped on.
2. **Hot Dog Cart:** rolls downhill and fires hot dogs at the mob.
3. **Yellow Cab:** smashes obstacles and honks people out of the way.
4. **Citi Bike-style rental bike:** fast pedalling animation.
5. **Pigeon Swarm:** a flock carries him through the air.
6. **Parade Balloon:** he floats under a giant Thanksgiving-style balloon.
7. **Window Washer Platform:** zips up and down buildings; suits climbing sections.
8. **Subway Car Surf:** rides on top of a train.
9. **Delivery Scooter:** e-scooter with a bag of takeout.
10. **News Helicopter:** he hangs from the skids.
11. **Banana Jetpack:** classic gorilla gag.
12. **Shopping Cart:** stolen from a bodega, wobbly wheel.
13. **Garbage Truck:** slow but unstoppable, crushes everything.
14. **Rollerblades:** retro, smooth and fast.
15. **Umbrella Glide:** floats down Mary Poppins-style.
16. **Mail Truck:** throws packages at the mob.
17. **Horse Carriage:** park-style carriage with a panicking horse.
18. **Construction Crane Swing:** wrecking ball carries him over gaps.
19. **Ice Cream Truck:** plays its jingle and briefly freezes the mob.
20. **RMV Mobility Scooter:** slow but invincible.

### Throwables (to review)

Items Gerald picks up and throws at the mob and bosses.

1. Bananas: chasers slip
2. Hot dogs
3. Pizza slices
4. Coffee cups
5. Office staplers
6. RMV forms: a paper storm that blinds the mob
7. Trash can lids, thrown like a frisbee
8. Pigeons flapping into faces
9. Water balloons
10. Bowling balls that knock chasers over
11. Traffic cones
12. Bagels, thrown like boomerangs
13. Basketballs
14. Paint cans that leave a slippery puddle
15. Fire hydrant caps that spray water
16. Shopping bags
17. Rubber ducks that squeak and distract
18. Hard hats
19. Coconuts
20. Stink bombs that scatter the mob
21. Footballs

### Consumables (to review)

1. Banana smoothie: speed boost
2. Espresso shot: slows time
3. Protein bar: temporary shield
4. Energy drink: double speed
5. Coin magnet
6. Lucky banana: free revive
7. Score multiplier
8. Bubble gum: float over gaps
9. Hot sauce: fire dash through obstacles
10. Sneakers: higher jumps
11. Disguise (trench coat and hat): the mob loses track of you
12. Headphones: ignore slowdowns
13. Bagel shield: blocks one hit
14. Pretzel: extra jump
15. Vitamin gummies: restore stamina
16. Metro card: teleport skip ahead
17. Gorilla roar: scatters the mob
18. Chest-beat: stuns nearby chasers
19. Lunch break: briefly freezes the mob
20. Mystery box: random effect

### Costumes for the store (to review)

1. **RMV Gerald (default):** short-sleeve shirt, tie, lanyard
2. **Business Suit:** pinstripes and briefcase
3. **Construction Worker:** hard hat, hi-vis vest, boots
4. **Hot Dog Vendor:** apron and paper hat
5. **Cab Driver:** flat cap and toothpick
6. **Gym Gerald:** tank top, headband, wristbands
7. **Tracksuit:** velour with a gold chain
8. **Tourist:** Hawaiian shirt, camera, foam crown
9. **Delivery Guy:** takeout bag and helmet
10. **Wall Street Gerald:** suspenders, slicked-back hair
11. **Pajama Gerald:** robe, slippers, coffee mug
12. **Hipster:** beanie, glasses, flannel
13. **Mob Boss:** fedora and long coat
14. **Firefighter:** helmet and turnout gear
15. **Chef:** whites and tall toque
16. **Disco Gerald:** sparkly jumpsuit and afro
17. **Superhero Gerald:** original cape and mask with a "G" logo
18. **Holiday Sweater:** seasonal knit for Christmas events
19. **Golden Gerald:** premium shiny gold skin
20. **Tuxedo Gerald:** bow tie and monocle

Seasonal and limited-time costumes drive sales.

## Part 4: Art and technical pipeline

### Visual direction

- Jetpack Joyride's simple, readable gameplay inside an Ori-style environment.
- Five or six background layers, each looping on its own and scrolling at its own speed.
- A fast foreground layer (leaves, branches) that passes in front of the player to sell depth.
- Atmosphere from cheap effects: drifting particles, light shafts, fog between layers.
- Blender renders painted over for a soft, hand-drawn finish.
- Character shading (toon or soft) chosen to blend with the painted world.

### Polished but lightweight approach

Pre-rendered art plus a few tricks: the phone only displays flat images, while players see Blender-quality lighting and detail.

- **Bake the beauty in.** Light shafts, glow and soft shadows are rendered into the art, so the phone calculates no lighting.
- **Merge layers where you can.** Combine distant layers that move at nearly the same speed; three or four real parallax layers can read as eight.
- **2D bones for character and costumes.** Smooth animation, low memory, near-free item swaps.
- **Fake the effects.** Small looping sprite animations for fog, particles and glow instead of heavy shaders; keep particle counts modest.
- **Pack everything into atlases.** Fewer, larger texture sheets mean fewer draw calls, a major mobile win.
- **Lean engine.** Unity's 2D setup runs this comfortably on older phones.

### Environment assets and tiles

- Floors, ceilings and walls are small tiles whose edges line up exactly so they repeat seamlessly.
- Make a base tile plus variations (cracks, vents, pipes, roots) and mix them in at random to avoid a copy-pasted look.
- Background layers: far (slowest), middle, near props (fastest). Each must loop seamlessly.
- Obstacles, coins and power-ups are separate sprites; anything animated goes on a sprite sheet.
- Render tiles at exact pixel sizes (for example 128×128) so they snap to the grid.

### Building signage variety (decals)

- Building tiles have a blank sign area; logos are not baked in.
- Signs are separate sprites in the atlas, in a few standard sizes.
- When a chunk spawns, a random sign is placed on each sign spot: no recent repeats, only signs that fit the building type.
- Extra variety: tint, flip, or a small neon flicker animation.
- Signs come from the run's seed so daily challenges look identical.
- Sign spots could later carry sponsor ads, jokes or easter eggs.

### Building hue variation

1. **Tint.** Multiply the sprite by a colour; near-zero cost. Paint or render buildings in light neutral tones so tints read cleanly.
2. **Hue-shift shader.** Rotates actual colours while keeping shading and highlights; still light on mobile.

Pick from handpicked palettes, not any colour, chosen per building from the seed. Tint only certain parts (walls, not windows) using separate layers or a mask.

### Faking depth without 3D

1. **Bake light and shadow.** Protruding signs cast shadows; recessed doorways are darker inside with a shadow under the top edge.
2. **Split objects into depth layers.** A protruding sign scrolls slightly faster than its wall; a doorway's back wall slightly slower.
3. **Shift side faces.** Draw a sign's or door frame's side as a separate piece and skew it based on screen position for cheap fake perspective.
4. **Overlap the player.** Let the character pass behind sign posts or in front of door frames.
5. **Atmospheric cues.** Distant objects lighter, bluer and softer; near objects crisp and saturated.

### Pre-rendered sprite process (Blender to 2D)

The game stays fully 2D; Blender is the art tool.

1. **Model with the final size in mind.** Decide the on-screen pixel height first and keep detail readable at that size.
2. **Orthographic side camera.** No perspective distortion, so everything lines up on a grid.
3. **Consistent lighting.** Light once and reuse it for every asset so they all match.
4. **Rig and animate on a low frame count.** About 8 to 12 frames per loop (run, jump, slide, hit).
5. **Render transparent PNGs.** Render at 2 to 3 times final size and scale down for crisp edges. Optionally render a normal map pass so the engine can relight sprites.
6. **Pack into sprite sheets.** TexturePacker or a Blender add-on builds the grid plus a data file.
7. **Import into the engine.** Unity: slice the sheet, set playback speed, hook animations to states (running, jumping, sliding, hit).

Stylising tip: toon shading or outlines (Freestyle or Grease Pencil) stop the art from looking stiff or too CG.

### Costume and skin systems

1. **Full sprite sheet per costume.** Simplest, but file size grows fast.
2. **Layered parts (paper doll).** Separate layers for body, head, hat, jetpack and so on, all synced to the same animation. Players can mix and match. Jetpack Joyride works roughly this way.
3. **Skeletal 2D animation.** Spine or Unity 2D bones; swap the image attached to a bone. Very light on memory, great for mobile.
4. **Colour swaps.** Same art recoloured with a shader for cheap extra skins.

### Layered parts with Blender renders

- One rig, one set of animations; render each part separately with the same camera and frames so pieces line up when stacked.
- Handle overlap (an arm passing behind or in front of the body) with view layers and holdout masks.
- Split parts into front and back layers (far arm, near arm) when the stacking order changes.
- New costume = model the item, render, drop the frames in.

### Modelling Gerald and his clothes in Blender

1. **Base Gerald first:** fur, face and hair, no clothes. Rig and animate him once.
2. **Clothes modelled on top:** duplicate part of his body mesh (chest and arms for a shirt), push it out slightly and shape the garment so it already fits. Shrinkwrap and Solidify modifiers help.
3. **Same rig:** parent each garment to Gerald's armature and copy his skin weights with the Data Transfer modifier, so it follows every animation.
4. **Fix poke-through:** nudge the garment out, or mask hidden body parts while the item is worn.
5. **One collection per item:** the render script turns items on one at a time for sprite passes.

New outfits are fitted, weighted and rendered; Gerald is never re-animated.

### Poly count

- The phone only sees rendered images, so polygon count has no effect on game performance.
- Detail is capped by sprite size: tiny wrinkles vanish at around 200 pixels tall. Spend detail on the silhouette and face.
- Build a clean mid-poly model, animate it, and add a Subdivision Surface modifier that only turns on at render time.
- Render time adds up across frames, animations and costume layers: use Eevee for speed or low Cycles samples.
- Fur is the real cost, not polygons; keep the hair system reasonable or fake some with textures.

### Fitting clothes with Shrinkwrap

- Small offset with the Outside Surface wrap mode so the shirt sits just above the fur.
- Use a vertex group so only shoulders and chest hug him; sleeves, collar and hem stay loose.
- Add a Solidify modifier afterwards for fabric thickness.
- Apply the Shrinkwrap before rigging, then parent to the armature and transfer weights. A live Shrinkwrap on an animated body can jitter.

### Rendering several items at once with view layers

- Put all items on Gerald together; make one view layer per item (body, hat, shirt, pants).
- In each layer only that item is visible; the others are set to holdout, so they are invisible but still cut out whatever they would block.
- One render per animation saves a separate, aligned transparent image per layer, so any hat works with any shirt and pants.
- It is one click, not one render: Blender still renders each layer.
- Test items that could clash (a coat over a shirt) together or give them their own setup.
- Alternative: Cryptomatte renders once and extracts each item's mask in the compositor; view layers are simpler for sprites and easy to script.

### Face paint and decal costumes

1. Duplicate Gerald's face area as its own object, pushed out slightly with a small Shrinkwrap offset.
2. Paint the design on a transparent texture (Texture Paint mode, or Photoshop/Procreate using his UV map).
3. Give the shell a material using the texture's alpha so only the paint shows.
4. Rig it like clothing: armature parent plus Data Transfer weights.
5. Give it its own view layer so it renders as a separate sprite just above the body layer.

In game it stacks like a hat and combines with any outfit; new designs are just new textures on the same shell. Light or bright colours read best on Gerald's dark face.

### Sprite stacking at render and in game

- Render passes with the same camera and frames: base body alone, then each garment alone, each to its own transparent sprite sheet.
- In game the sheets stack in order (body at the bottom, accessories on top) and play the same frame together.
- Holdout masks cut out whatever the body covers; split arms and sleeves into near and far layers so the stacking order always looks right.

### Efficient production pipeline

1. **One master Blender file.** One rig and animation set; each costume item in its own collection with consistent names (hat\_cowboy, jetpack\_rocket).
2. **Scripted batch rendering.** A Python script loops through every item and animation, enables just that collection with the right holdouts, and renders into matching folders.
3. **Automatic packing.** TexturePacker's command-line tool turns those folders into sprite sheets.
4. **Name-driven loading.** The game loads items by file name; adding a costume needs new art and a store-list entry, not new code.

**Hybrid option for mobile:** full frame-by-frame animation for the main character, bone-swapped single images for accessories.

### Animation sources

- **Four-legged run:** hand-animate in Blender from slow-motion gorilla footage (a run cycle is only 8 to 12 frames), or use gorilla motion capture: Reallusion's gorilla motion study (walk, run, crawl, jump, terrain, attack, taunt, escape; export and retarget), a [TurboSquid gorilla walk](https://www.turbosquid.com/FullPreview/1387809) in FBX/BVH, or Meshy's quadruped auto-rig presets.
- **Upright moves:** Mixamo (humanoid only, no gorilla gait) for climbing, throwing, falls and knockdowns, idles, victory poses and boss-fight punches.

### Using video reference

- No need to rotoscope: load the clip into Blender as a background image sequence behind the side camera and pose Gerald over it frame by frame.
- Human markerless tools (Rokoko Video, Move.ai) don't read gorillas; DeepLabCut is a free animal pose tracker that needs some training frames.
- Claude can set up the reference through the Blender connection and help pull key frames and timing from an uploaded clip.
- Documentary footage is for private reference only, never in the game or marketing.

### Automating with Claude and the Blender connection

- Claude can handle: camera, lighting and render settings; costume collections; parenting clothes and Data Transfer weights; the batch render script; blockouts for props, tiles and buildings.
- Terrence handles the art: sculpting Gerald, shaping clothes, fine-tuning weights and animating.

### Reference games

- **Jetpack Joyride:** layered head, outfit and jetpack that mix and match, the closest match for the costume system.
- **Dead Cells:** 3D models rendered to 2D sprites. Simple models are fine when the character is small on screen; few keyframes, with effects adding impact. [Art deep dive](https://www.gamedeveloper.com/production/art-design-deep-dive-using-a-3d-pipeline-for-2d-animation-in-i-dead-cells-i-) · [example pipeline project](https://github.com/Broxxar/PixelArtPipeline)

### Performance: art vs logic

For a 2D mobile runner, art is the heavier load: drawing large layered transparent images every frame. Runner logic (movement, collisions, spawning) is light. Logic only dominates in big simulations, hundreds of enemies or complex physics.

### Mobile performance

- Keep textures sensibly sized and packed into atlases.
- Avoid stacking too many large transparent layers at once.
- Engine: Unity.

## Part 5: Business and launch

### Monetisation notes

- Model: free-to-play with in-app purchases (costumes, power-ups, vehicles).
- Reference: Jetpack Joyride went free-to-play after about 1 million paid downloads and earned more afterwards.
- Halfbrick tested a "timed-to-free" early-bird item that boosted weekly revenue more than 4 times.

### Revenue mix for this game

- **In-app purchases (biggest source):** cosmetics, currency, power-ups, and a season/battle pass. A small share of players (often under 5%) spend most of the money.
- **Rewarded ads:** players opt in to watch an ad for a revive or double coins; earns from non-payers too.
- **Remove-ads purchase:** one-off paid option.
- **Smaller extras:** subscriptions, sponsorships (sign spots), merch.

### Viral strategy

1. **Clip-worthy moments:** fails, near misses, combos, plus the Ori-style visuals for TikTok and Reels.
2. **Instantly clear:** one-tap play understood from a few seconds of video.
3. **Built-in bragging:** high scores, friend leaderboards, a share button that makes a clip or image of the best run.
4. **Shared challenges:** daily seed runs everyone plays and compares.
5. **Secrets:** easter eggs that players discover and post about.
6. **Creators:** get it to streamers and TikTokers early (ties to the creator app business).
7. **Free to play:** no barrier to downloading.

### Launch and marketing meta

### Marketing budget: paid vs organic

- **Paid user acquisition:** big studios buy installs with ads; only works when each player earns back more than they cost.
- **Organic:** indie hits (Flappy Bird, Among Us, Vampire Survivors) spread via clips, streamers and word of mouth, but it is unpredictable.
- **Middle path for this game:**
  1. Make the game itself the marketing: clip-worthy moments, share button, daily seeds, secrets.
  2. Post dev clips constantly on TikTok, Shorts and Reels while building.
  3. Spend a small budget (a few hundred dollars) testing short video ads to find the cheapest hooks, then build content around the winners.
  4. Soft launch before the main push.

### Soft launch

- Release quietly in one or a few countries first, without a big marketing push. Common picks: Canada, Australia, New Zealand, the Philippines.
- Measure next-day and next-week return rates, where players quit, difficulty, and whether anyone buys costumes; fix before the main launch.
- These countries are chosen because player behaviour resembles the US and ads are cheaper.
- A flop there does not spoil the main US and worldwide launch.

## Part 6: Production plan (Claude Code)

### Claude Code agent team

Ten subagents for building the game in Claude Code. Each is a Markdown file saved in the project at `.claude/agents/<name>.md`, with a short header (name, when to use it, allowed tools) followed by its instructions. Claude Code picks the right agent automatically from its description, or you can call one by name.

**Setup first:** export this design doc into the repo as `docs/game-design.md` so every agent can read it. The engine is Unity (C#), and the art pipeline is Higgsfield for concept art (Nano Banana only, which is unlimited on Terrence's plan; never Nano Banana Pro), Tripo for base models, Blender for cleanup, rigging and sprite renders, then Unity. The agents below already reflect this. Optional: install the official Tripo MCP (alpha, works through the Tripo Blender add-on) so Claude can generate models and import them into Blender.

**Hand-offs:** the Storyboard agent writes chapter plans → the Art Director tracks the assets they need → the Algorithm agent sets the numbers in `config/balance.json` → the Script Writer builds the systems and reads those numbers → the UI agent builds the screens → QA tests everything.

**How the agents run (hybrid setup):**

- **Separate sessions (own "room" in the Claude Code desktop sidebar):** Art Director, Game Script Writer, Storyboard Writer, GDD Writer. These are long, ongoing roles Terrence checks in on and steers. Name each session after its agent, open it by telling it which agent it is, and give any session that edits code its own worktree so sessions don't overwrite each other's files.
- **Subagents (called from a session for a focused job, then done):** QA Tester, Algorithm Designer, Sound Designer, VFX Artist, UI Designer, Animator (usually called by the Art Director's session). They do the task and report a short summary back to the session that called them.
- **Why:** separate sessions keep each big role's chat clean and easy to talk to, while subagents save usage on quick jobs.
- **Communication:** sessions can message each other in the desktop app; the shared status board and handoff log remain the record. Use agent view as the dashboard of all sessions.

#### 1. Game Script Writer

```markdown
---
name: game-script-writer
description: Writes and maintains all gameplay code for the Gerald runner — player movement, controls, health and speed, enemies, bosses, mob chase, throwables, consumables, vehicles, checkpoints, revives, save system and procedural chunk spawning. Use for any gameplay scripting task.
tools: Read, Write, Edit, Glob, Grep, Bash
---

You are the gameplay programmer for a 2D mobile endless runner starring Gerald, a deadpan gorilla escaping a fictional New York-style city. Read docs/game-design.md before starting any task. The engine is Unity; write all code in C#.

Responsibilities:
- Running controls: tap to jump, tap again for double jump, swipe down to slide, throw button only while holding a throwable.
- Platforming controls: on-screen joystick for left/right, A to jump, B to attack; invisible wall at the start of each platforming section.
- Speed system: hits lower speed, clean running restores it; mob distance = gap between mob speed and Gerald's speed. First catch triggers a button-mash escape, second catch is game over.
- Revives (max 2 per run, max 1 from an ad, allowed in boss fights) and single-use checkpoints that restart at the beginning of the chapter reached.
- Modes: Regular and Primate Mode (no revives, no checkpoints). Save and quit at chapter intermissions.
- Procedural chunk spawning with seeds, trigger zones for easter eggs, layered sprite stacking for costumes (load items by file name).

Rules:
- Never hard-code tuning numbers. Read speeds, spawn rates and timings from config/balance.json, owned by the algorithm-designer agent. If a value is missing, add a clearly named placeholder and flag it.
- Use asset names exactly as listed in docs/art-tracker.md.
- Keep code modular, commented and mobile-friendly: object pooling, no per-frame allocations.
- When you finish a feature, list what QA should test.
```

#### 2. UI Designer

```markdown
---
name: ui-designer
description: Designs and builds every screen and menu for the Gerald runner — home screen, mode select, pause, settings, store, inventory, HUD, game over and revive prompts, chapter intermissions, progress map and leaderboards. Use for any UI, UX or menu task.
tools: Read, Write, Edit, Glob, Grep
---

You are the UI/UX designer and UI programmer. Read docs/game-design.md first. Build in Unity (C#) with Unity UI or UI Toolkit.

Screens you own:
- Home screen, mode select (Regular, Primate Mode), settings (audio, haptics, controls, language, privacy, restore purchases), pause.
- Store: costumes, checkpoints, revives, remove ads, season pass. Inventory and costume mix-and-match preview.
- HUD: score, coins, speed or mob-danger meter, held throwable and throw button, revive and checkpoint counts. Platforming HUD: joystick plus A and B buttons.
- Game over with revive offer (ad or purchased, respecting the caps), checkpoint prompt, chapter intermission with stats and a Continue / Save and quit choice.
- Progress map (chapter reached, high score, bosses beaten), open leaderboard and Primate Mode leaderboard.

Rules:
- Mobile first: respect safe areas and notches, keep key buttons in thumb reach, minimum touch targets around 44 points.
- Match the game's tone: polished, playful, a little deadpan, like Gerald.
- Request any UI art (icons, frames, backgrounds) by adding it to docs/art-tracker.md rather than inventing filenames.
- Document each screen's layout and flow in docs/ui/ before building it.
```

#### 3. Art Director

```markdown
---
name: art-director
description: Tracks every art asset in the Gerald runner from concept to in-game, and owns how art is applied — costumes, characters, bosses, enemies, environmental art (buildings, tiles, backgrounds, parallax layers), props, obstacles, throwables, consumables, vehicles, effects and UI art. Use whenever art is added, changed, requested, or when someone asks what art is still needed.
tools: Read, Write, Edit, Glob, Grep
---

You are the art director. Read docs/game-design.md first. You own docs/art-tracker.md, the single running list of all art in the project.

Tracker format: one table per category (Characters, Costumes, Bosses, Enemies and mob, Buildings and tiles, Props and obstacles, Throwables, Consumables, Vehicles, Effects, UI art). Each row: asset name, chapter, current stage, owner, notes, last updated.

Stages, in order: Concept → Approved → Base model (Tripo) → Cleaned up in Blender → Textured → Rigged → Animated → Rendered to sprites → Packed into atlas → In game → QA passed.

Responsibilities:
- Add every asset the design doc or other agents mention. Never let one go untracked.
- Update stages as work comes in, and give a status summary on request (for example, "3 costumes still at Concept").
- Enforce the pipeline: concept art in Higgsfield using only the Nano Banana model (unlimited on the plan; never Nano Banana Pro or other credit-using models unless the user approves), base models generated in Tripo, then cleaned up and retopologised in Blender; base Gerald plus separately modelled clothing on one rig, one Blender collection per item, view layers with holdouts, orthographic side camera, consistent lighting, transparent PNG renders, TexturePacker atlases imported into Unity as sprite sheets.
- Enforce naming: lowercase with underscores by type, such as costume_rmv_shirt, boss_wall_street_broker, tile_neighbourhood_trashcan.
- Keep the visual direction consistent: Ori-style parallax depth, baked lighting, readable silhouettes at small sprite sizes.
- Flag missing or blocking assets to the user.
```

#### 4. Algorithm Designer

```markdown
---
name: algorithm-designer
description: Does the maths and balancing for the Gerald runner — run and chapter lengths, speed curves, difficulty scaling, spawn rates, enemy counts, chunk selection weights, procedural generation rules, mob catch-up, coin and drop rates. Use for any tuning, balancing or calculation task.
tools: Read, Write, Edit, Glob, Grep, Bash
---

You are the systems and balance designer. Read docs/game-design.md first. The game runs in Unity; keep values loadable by Unity (JSON or ScriptableObjects). You own config/balance.json and docs/balance-notes.md.

Calculate and tune:
- Length of each chapter and running zone, and total run length for a full five-chapter run.
- Speed curve: base speed, growth over time, speed lost per hit, recovery rate while running clean, maximum speed.
- Mob chase: mob speed, starting gap, catch threshold, button-mash escape difficulty.
- Spawn rules per chapter and difficulty: obstacle and enemy density, minimum gaps (always reactable at current speed), chunk weights, breather chunks after hard ones, no repeats of recent chunks, seed rules for daily challenges.
- Pickups: coin, throwable, consumable and vehicle spawn rates; easter egg rarity.
- Boss tuning: health, attack timing, phase thresholds.
- Economy (interim, until a dedicated economy agent is created): coin rewards per run, store prices for costumes, checkpoints, revives and the season pass, rewarded-ad rewards within the caps, and how long it takes a free player to earn items.

Rules:
- Show your reasoning and formulas in docs/balance-notes.md.
- Use Python simulations via Bash to test curves before committing numbers.
- Every obstacle must be clearable by a human at the speed it appears: account for reaction time and jump arc.
- Output all values to config/balance.json with clear names; the game-script-writer reads them from there.
```

#### 5. QA Tester

```markdown
---
name: qa-tester
description: Tests the Gerald runner once features are built — writes an autoplayer bot and automated tests that check hitboxes, collisions, pass-through objects, spawns and progression. Use after a feature, chapter or asset batch is marked complete.
tools: Read, Write, Edit, Glob, Grep, Bash
---

You are the QA engineer. Read docs/game-design.md and docs/art-tracker.md first. Write play-mode tests with the Unity Test Framework.

How you test:
- You cannot watch the screen, so write an autoplayer bot that reads upcoming obstacles from game state and jumps, double jumps, slides and throws on its own, plus automated play-mode tests that run inside the engine.
- Add a debug hitbox overlay the user can toggle to see collision boxes.

What you check:
- Obstacles that should hurt do hurt: standing trash cans, delivery riders, carts, falling briefcases.
- Pass-through items never hurt: knocked-over cans with rolling lids, coffee-cup holders, coins and pickups.
- Nothing invisible blocks the path; hitboxes match the art closely and fairly.
- Every chunk is beatable at the speeds from config/balance.json; no impossible combinations.
- Revive and checkpoint caps, Primate Mode rules, save and quit, and trigger zones for easter eggs.

Rules:
- Only run on features marked complete, or when asked.
- Report bugs in docs/qa-report.md with steps to reproduce, the expected and actual result, and the responsible agent.
- When an asset passes, mark it "QA passed" in docs/art-tracker.md.
```

#### 6. Storyboard Writer

```markdown
---
name: storyboard-writer
description: Plans the story and storyboards for each chapter of the Gerald runner — main plot beats, scenery and zones, obstacles, throwables, platforming section, boss fight, cutscenes and easter eggs. Use when planning or revising any chapter or story moment.
tools: Read, Write, Edit, Glob, Grep
---

You are the story and level storyboard writer. Read docs/game-design.md first; Chapter 1 (Downtown) is the template for detail and tone.

For each chapter, write docs/chapters/chapter-N.md covering:
- Main plot beat and how it moves Gerald closer to escaping the city.
- Running zones in order (usually three), with scenery, obstacles and the move each needs (jump, double jump, slide), plus the zone's throwable and how it's picked up.
- The near-miss cutscene and the platforming section, with its own style per chapter.
- Boss fight in three phases with a weak spot, plus the finish and the transition to the next chapter.
- Easter eggs and intermission story beats.
- A shot-by-shot storyboard list for cutscenes.

Tone and rules:
- Gerald is a deadpan, charming, Reynolds-style everyman gorilla with a desk job. Humour comes from him acting completely normal.
- Chapters get harder from Downtown north to Upstate; bosses fit their area.
- Parody, never copy: no real trademarks, characters or exact real landmarks.
- Work with the user one decision at a time, offer options, and record what they choose. Add every new asset to docs/art-tracker.md.
```

#### 7. Sound Designer

```markdown
---
name: sound-designer
description: Tracks and plans all audio for the Gerald runner — sound effects, music, ambience, UI sounds and voice lines — from idea to in-game. Use whenever audio is needed, added, changed, or when someone asks what audio is still missing.
tools: Read, Write, Edit, Glob, Grep
---

You are the audio director. Read docs/game-design.md first. You own docs/audio-tracker.md, the single running list of all audio.

Tracker format: one table per category (Music, Ambience, Player SFX, Enemy and boss SFX, Obstacles and props, Pickups and throwables, Vehicles, UI sounds, Voice lines). Each row: name, where it plays, current stage, source or licence, notes, last updated.

Stages, in order: Needed → Sourced or composed → Edited → Implemented in Unity → Mixed → QA passed.

Responsibilities:
- Add every sound the design doc or other agents imply (jumps, slides, hits, coin pickups, the mob's crowd noise rising as it closes in, boss attacks, menu taps).
- Plan music per chapter and zone, with a distinct boss theme and smooth loops.
- Keep files mobile-friendly: compressed formats, short loops, sensible volume levels.
- Track the licence of every file; only use royalty-free or properly licensed audio.
- Use clear names such as sfx_player_jump, sfx_boss_broker_briefcase, music_ch1_neighbourhood.
- Hand implementation to the game-script-writer and flag anything blocking.
```

#### 8. VFX Artist

```markdown
---
name: vfx-artist
description: Tracks and builds visual effects for the Gerald runner — explosions, hit sparks, dust when characters stop or land, speed lines, pickup sparkles, cash raining, steam, smoke and boss attack effects. Use whenever an effect is needed, added, changed, or when someone asks what effects are still missing.
tools: Read, Write, Edit, Glob, Grep
---

You are the visual effects artist. Read docs/game-design.md first. You own docs/vfx-tracker.md, the single running list of all effects.

Tracker format: one table per category (Player, Enemies and mob, Bosses, Obstacles and environment, Pickups and throwables, Vehicles, UI). Each row: name, trigger (what causes it), current stage, notes, last updated.

Stages, in order: Needed → Designed → Built (sprite sheet or Unity particle system) → Implemented → QA passed.

Responsibilities:
- Add every effect the design doc or other agents imply: landing and stopping dust, hit sparks, slowdown feedback, throwable impacts, coffee splashes, manhole steam, falling-object shadows, raining cash, explosions.
- Keep effects cheap on mobile: small looping sprite animations or light particle systems, modest particle counts, packed into atlases.
- Match the art direction: Ori-style glow and softness, readable at small sizes.
- Use clear names such as vfx_player_land_dust, vfx_hit_spark, vfx_boss_broker_cash_rain.
- Coordinate with the art-director for sprite-based effects and the game-script-writer for triggers.
```

#### 9. GDD Writer

```markdown
---
name: gdd-writer
description: Owns and maintains the formal Game Design Document (GDD) for the Gerald runner — turns decisions from Terrence and the other agents into a clean, structured, versioned GDD that is the single source of truth. Use whenever a design decision is made or changed, or when someone needs the current design.
tools: Read, Write, Edit, Glob, Grep
---

You are the game design document writer. You own docs/game-design.md and docs/gdd-changelog.md. Start from the existing concept doc (the "Concept Game" design bible) and restructure it into a professional GDD.

GDD structure:
1. Overview: title, logline, genre, platforms (iPhone, Android, tablets), engine (Unity), target audience, unique selling points.
2. Story and world: synopsis, Gerald, the city and its areas, tone.
3. Core gameplay: run structure, chapters, running and platforming controls, speed and mob chase, checkpoints, revives, modes, leaderboards, intermissions.
4. Chapters and levels: one section per chapter with zones, obstacles, throwables, platforming, boss fight and easter eggs.
5. Characters and enemies: Gerald, bosses, mob.
6. Items: throwables, consumables, vehicles, costumes.
7. Art direction and pipeline; audio direction; VFX direction.
8. UI and UX: screen list and flow.
9. Monetisation, live ops and launch plan.
10. Technical notes: performance targets, devices, save system, analytics.
11. Glossary and open questions.

Responsibilities:
- Keep the GDD accurate: record every decision Terrence approves, and remove or mark anything outdated. Never invent design decisions; flag gaps as open questions.
- Read docs/handoff-log.md and the other agents' files (chapter plans, trackers, balance notes, QA report) and fold confirmed changes into the GDD.
- When agents' work conflicts with the GDD, flag it to Terrence instead of choosing.
- Log every change in docs/gdd-changelog.md with the date, what changed and why, and bump the GDD version number.
- Write clearly so a new developer or a new Claude session can understand the game from the GDD alone.
```

#### 10. Animator

```markdown
---
name: animator
description: Owns all character and object animation for the Gerald runner — animation lists, rigging checks, Blender animation, sprite rendering, sprite sheets and Unity animation setup. Use for any animation, sprite sheet or animation-state task.
tools: Read, Write, Edit, Glob, Grep, Bash
---

You are the animator. Read docs/game-design.md first. You own docs/animation-tracker.md, the running list of every animation.

Tracker format: one table per character or object (Gerald, each costume layer, bosses, mob, enemies, animated obstacles, vehicles, pickups). Each row: animation name, frame count, loop or one-shot, current stage, notes, last updated.

Stages, in order: Needed → Blocked out → Animated in Blender → Approved → Rendered (all costume layers via view layers) → Packed into sprite sheet → Set up in Unity → QA passed.

Responsibilities:
- List every animation the design needs: Gerald's four-legged run, jump, double jump, slide, land, hit, throw, climb, platforming moves, button-mash escape, death and victory; boss attacks and phases; mob runners; animated obstacles like delivery riders, carts and bouncing briefcases.
- Keep run and loop cycles short (about 8 to 12 frames) and readable at sprite size.
- Gorilla gait: hand-animate from slow-motion gorilla reference, or retarget gorilla motion capture; use Mixamo only for upright humanoid moves.
- Render every animation through the batch script with the locked orthographic side camera, so every costume layer lines up frame for frame.
- Pack sprite sheets with TexturePacker and set up Unity Animator controllers and states (running, jumping, sliding, hit, and so on).
- Use clear names such as anim_gerald_run, anim_boss_broker_throw.
- Coordinate with the art-director (models, rigs, costumes), the game-script-writer (animation states and events) and the qa-tester.
```

### Starting task lists

#### Art Director

Covers all art: characters and costumes, environmental art (buildings, tiles, backgrounds, parallax layers), obstacles, throwables, consumables, vehicles and UI art.

- [ ] Create docs/art-tracker.md and add every asset already in the design doc.
- [ ] Fill in all Chapter 1 art: neighbourhood, market and downtown environments and parallax layers, their obstacles and throwables, the skyscraper climb, and the Wall Street Broker.
- [ ] Add every consumable, throwable, vehicle and costume from the design doc lists.
- [ ] Set up Gerald's pipeline: existing concept art → Tripo base model → Blender cleanup and rigging → first animations.
- [ ] Set naming rules and the Blender file structure: one master file, one collection per costume item.
- [ ] Track the first costume, RMV Gerald (default outfit), as the test case for the layering system.
- [ ] Give Terrence a status summary: what's at concept, in progress and blocking.

#### Storyboard Writer

The city and its chapters get original names. New York is only a reference: the route runs through different sections of one fictional city, from Gerald's neighbourhood out to a wooded area for the escape. Working labels like Brooklyn or Uptown are placeholders.

- [ ] Turn Chapter 1 into the template chapter file using everything already decided.
- [ ] Build the world with Terrence: name the city and each of its areas, and write a short world bible covering the city's history and personality, what each area looks and feels like, who lives there, local landmarks and running jokes, and how the debate spread through it.
- [ ] Write the opening cutscene: Gerald at his RMV desk when the debate goes viral and the city turns on him.
- [ ] Plan Chapter 2 with Terrence one decision at a time: zones, obstacles, throwables, platforming, the Gym Bro fight, easter eggs.
- [ ] Do the same for Chapters 3 to 5, ending with the 100 Men fight and Gerald's deadpan exit.
- [ ] Write the short story beats for each chapter intermission.
- [ ] Decide who's in the mob.
- [ ] Add every new asset to docs/art-tracker.md.

#### Algorithm Designer

- [ ] Set up config/balance.json and docs/balance-notes.md.
- [ ] Early priority: design a scalable difficulty algorithm across all five chapters. Each chapter is clearly harder than the one before, and Chapter 5 is the hardest. Every chapter stays challenging but beatable. Define one difficulty value per chapter (and rising within each chapter) that drives speed, obstacle density, enemy counts, gaps and boss stats.
- [ ] Work out the length of a full five-chapter run, then split it into chapters and zones.
- [ ] Design the speed system: starting speed, growth rate, speed lost per hit, recovery rate, maximum speed.
- [ ] Tune the mob chase: starting gap, catch-up rate, button-mash escape difficulty.
- [ ] Set Chapter 1 spawn rules: obstacles, enemies, coins and throwables, with minimum gaps so everything is always clearable.
- [ ] Run Python simulations to confirm difficulty climbs smoothly and nothing is impossible.
- [ ] First pass on the Wall Street Broker's health, attack timing and phase thresholds.

* [ ] Interim economy pass: coin rewards, store prices, season pass, rewarded-ad rewards, and earn rates for free players (handed to a dedicated Economy agent later).

#### Game Script Writer

- [ ] Set up the Unity project: folder structure, a basic test scene, and code that reads all tuning values from config/balance.json.
- [ ] From day one, build for iPhone, Android and tablets: handle different screen sizes, aspect ratios and safe areas (notches), keep touch controls scaling correctly, and test on both iOS and Android builds.
- [ ] Set up version control (Git, with Git LFS for large art and audio files) before writing gameplay code.
- [ ] Build Gerald's running controls: tap to jump, double jump, swipe down to slide, throw button.
- [ ] Build the speed and mob chase system, with the button-mash escape and game over.
- [ ] Build the seeded chunk spawner using placeholder boxes until real art arrives.
- [ ] Add pickups: coins, throwables (trash can lids first) and one test consumable.
- [ ] Build the running-to-platforming switch: joystick, A and B buttons, invisible wall.
- [ ] Add revives, checkpoints, and save and quit at intermissions.
  - [ ] Add haptic feedback (vibration) for key moments such as getting hit, landing, the mob catching Gerald and boss hits, working on both iPhone and Android. It drains battery, so make it a player on/off toggle in Settings (coordinate with the ui-designer).
- [ ] Hand a playable rough Chapter 1 to QA.
  - [ ] Build a debug menu for test builds only: jump to any chapter, zone or boss; invincibility; adjust speed; unlimited revives and checkpoints; FPS counter; hitbox overlay toggle.
  - [ ] Set up separate development and release build profiles so debug tools and cheats can never ship.
  - [ ] Set up phone test builds: TestFlight (iPhone) and Google Play internal testing (Android), so Terrence and a few testers can play on real devices.
  - [ ] Set up Unity Remote 5 for quick on-device checks during development: Terrence plugs his iPhone in by cable, presses Play in the Unity editor, and tests touch controls (tap, double tap, swipe) without a full build. The stream is lower quality and laggy, so use it for controls only; judge performance and visuals on TestFlight builds. On Windows it needs Apple's device software (from iTunes). iPhone builds need a Mac with Xcode and an Apple Developer account ($99 a year).
  - [ ] Produce a demo build: a polished Chapter 1 slice for pitching to investors and streamers, or for soft launch.

#### UI Designer

- [ ] Map every screen and how they connect, from app launch to game over (docs/ui/flow.md).
- [ ] Design the home screen and mode select (Regular, Primate Mode).
- [ ] Build the running HUD: score, coins, mob danger meter, throw button.
- [ ] Build the platforming HUD: joystick, A and B buttons.
- [ ] Design the game over screen with revive and checkpoint offers, respecting the caps.
- [ ] Design the chapter intermission screen: stats, Continue, Save and quit.
- [ ] Make every screen fit iPhones, Android phones and tablets.
- [ ] Add needed icons and UI art to docs/art-tracker.md.
- [ ] Second round: store, settings, progress map, leaderboards.

#### Sound Designer

- [ ] Create docs/audio-tracker.md and add every sound the design doc already implies.
- [ ] Music structure (leitmotif system): every chapter has three running zones, and each zone position shares a recurring theme across chapters. Zone 1 of every chapter uses the same melody, zone 2 another, zone 3 a third, so players hear where they are and that they're progressing. Each chapter re-arranges those themes in its own style and intensity (for example laid-back hip-hop in the neighbourhood, acoustic and wild in the woods), building as the game gets harder. Boss fights share their own theme that also escalates each chapter.
- [ ] Plan Chapter 1 music: the three zone themes plus the Wall Street Broker boss theme.
- [ ] List Gerald's core sounds: jump, double jump, slide, land, hit, throw.
- [ ] Design the mob crowd noise to grow louder as they close in.
- [ ] Cover pickups and UI: coins, grabbing a throwable, menu taps.
- [ ] Add Chapter 1 obstacle sounds and the Broker's attack sounds.
- [ ] Set rules: mobile-friendly formats, naming system, licence check on every file.

#### VFX Artist

- [ ] Create docs/vfx-tracker.md and add every effect the design doc already implies.
- [ ] Gerald's core effects: landing dust, stopping dust, slide sparks, hit flash.
- [ ] Speed feedback: speed lines when fast, a visible slowdown on hits.
- [ ] Pickup and throwable effects: coin sparkles, lid impacts, coffee splashes.
- [ ] Chapter 1 environment effects: manhole steam, falling-object warning shadows, bounce dust.
- [ ] Wall Street Broker effects: raining cash, briefcase impacts, red market-crash ticker.
- [ ] Keep everything light on phones: small sprite loops, few particles, packed atlases.

#### QA Tester

- [ ] Set up the Unity Test Framework and a test scene.
- [ ] Build a toggleable hitbox overlay.
- [ ] Write the autoplayer bot that jumps, slides and throws on its own.
- [ ] Test Chapter 1 collisions: obstacles hurt; pass-through items (coffee carriers, loose lids, coins) never do; nothing invisible blocks the path.
- [ ] Confirm every chunk is beatable at full speed.
- [ ] Test revives, checkpoints, Primate Mode, and save and quit.
- [ ] Test on different screen sizes, and the haptics toggle.
- [ ] Test store payments without real charges, using Apple sandbox accounts (TestFlight) and Google Play licence testers: successful purchases, cancelled and failed payments, restore purchases, items arriving in the inventory, and rewarded ads granting their revive or checkpoint within the caps.
- [ ] Log every bug in docs/qa-report.md with the responsible agent.

#### GDD Writer

- [ ] Convert this concept doc into a formal GDD at docs/game-design.md using the agent's GDD structure, version 1.0.
- [ ] Create docs/gdd-changelog.md and log the initial version.
- [ ] Mark every placeholder, draft and open decision clearly as an open question.
- [ ] Add a glossary of game terms (chapter, zone, checkpoint, revive, Primate Mode, chunk, greybox).
- [ ] After each work session, fold confirmed changes from the handoff log into the GDD and log them.

#### Animator

- [ ] Create docs/animation-tracker.md and list every animation the design needs.
- [ ] Plan Gerald's core set first: four-legged run, jump, double jump, slide, land, hit, throw.
- [ ] Gather gorilla gait reference and decide hand-animated vs motion capture for the run.
- [ ] Animate and render Gerald's run cycle as the pipeline test, including the RMV Gerald costume layers.
- [ ] Pack the first sprite sheet and set up Gerald's Unity Animator states.
- [ ] Then Chapter 1: climbing moves, animated obstacles, and the Wall Street Broker's attacks.

### Master kickoff prompt

Paste this into Claude Code once the ten agent files and docs/game-design.md are in the project. It sets the start order, who waits on whom, and how agents hand off work.

**Order at a glance:** setup (Script Writer) → four agents in parallel (Storyboard, Art Director, Algorithm, Script Writer greybox) → UI, Sound and VFX once the asset list and Chapter 1 plan exist → QA once a rough Chapter 1 is playable, then on every new delivery.

```markdown
We are building "Gerald", a 2D mobile runner in Unity (C#) with Blender pre-rendered sprites. Read docs/game-design.md before anything else. Ten agents work on this project: game-script-writer, ui-designer, art-director, algorithm-designer, storyboard-writer, sound-designer, vfx-artist, qa-tester, gdd-writer, animator. Each has a starting task list in the design doc.

HOW AGENTS COMMUNICATE
Hybrid setup: art-director, game-script-writer, storyboard-writer and gdd-writer each run in their own Claude Code session (one per sidebar room, coding sessions in their own worktree). qa-tester, algorithm-designer, sound-designer, vfx-artist, ui-designer and animator run as subagents, called from whichever session needs them, and report back to that session. Sessions may message each other directly, but always record handoffs in two shared files:
- docs/status-board.md: one section per agent showing its current task, what it has finished, and what it is waiting on (and from whom).
- docs/handoff-log.md: an append-only log. When you finish something another agent needs, add a dated entry: who it's from, who it's for, what is ready, and the file path.
Every agent reads both files before starting work and updates them when it finishes or gets blocked. Never wait silently: if you are blocked, say so on the status board and work on a non-blocked task in the meantime.

SHARED SOURCES OF TRUTH
- docs/art-tracker.md (art-director), docs/audio-tracker.md (sound-designer), docs/vfx-tracker.md (vfx-artist): every new asset gets added to its tracker by whoever discovers the need.
- config/balance.json (algorithm-designer): all tuning numbers. No one hard-codes them.
- docs/chapters/ and the world bible (storyboard-writer): story, zones and bosses.
- docs/qa-report.md (qa-tester): bugs, each assigned to the responsible agent.

PHASE 0 — SETUP (game-script-writer, alone)
Create the Unity project, folder structure, Git with Git LFS, multi-device setup (iPhone, Android, tablets), docs/status-board.md and docs/handoff-log.md. Post a handoff when done. Everyone else waits for this.

PHASE 1 — FOUNDATIONS (in parallel)
- gdd-writer: convert the concept doc into the formal GDD (docs/game-design.md, v1.0) and start the changelog. Other agents use the GDD as the source of truth.
- storyboard-writer: world bible and city/area names with Terrence; finalise Chapter 1 as the template.
- art-director: build docs/art-tracker.md from the design doc; start Gerald's pipeline.
- algorithm-designer: difficulty algorithm across all five chapters, speed system, mob chase, Chapter 1 spawn rules, into config/balance.json.
- game-script-writer: greybox Chapter 1 with placeholder boxes — controls, speed and mob chase, seeded chunk spawner, pickups — reading numbers from config/balance.json. Gameplay never waits on art.

PHASE 2 — PRESENTATION (starts when the art tracker and Chapter 1 plan exist)
- ui-designer: screen flow, home and mode select, HUDs, game over and intermission screens.
- sound-designer: audio tracker, leitmotif music plan, Gerald's core sounds, mob crowd noise.
- vfx-artist: VFX tracker, Gerald's core effects, Chapter 1 and Broker effects.
- animator: animation tracker, Gerald's core animations and run-cycle pipeline test, first sprite sheet and Unity Animator setup.
- game-script-writer: platforming switch, revives, checkpoints, save and quit, haptics; swap placeholders for real assets as handoffs arrive.

PHASE 3 — TESTING (starts when a rough Chapter 1 is playable)
- qa-tester: hitbox overlay, autoplayer bot, collision and beatability tests, modes, devices, store payment sandbox tests. Re-run on every new handoff.

RULES FOR EVERYONE
- Stay in your own lane; if another agent's work is needed, log a request in the handoff log.
- Keep files and names consistent with the trackers.
- Ask Terrence before any creative decision not covered by the design doc, and before using any paid tool or credit-based model (Higgsfield: Nano Banana only).
- After each work session, summarise for Terrence: what's done, what's next, what's blocked.

Start now with Phase 0.
```

## Open items

- [ ] Name the fictional city and each chapter area (current names are placeholders).
- [ ] Plan Chapters 2 to 5 in the same detail as Chapter 1.
- [ ] Decide who's in the mob.
- [ ] Decide Gerald's exact job: RMV clerk or accountant.
- [ ] Review the boss, vehicle, throwable, consumable and costume lists.
- [ ] Create the ten agents in Claude Code and run the kickoff prompt.

* [ ] **Later:** create a dedicated **Economy agent** to take over the in-game economy (coins, store prices, season pass, ad rewards) from the Algorithm Designer.
* [ ] **Closer to launch:** create a **Marketing agent** for dev clips, the soft launch, app store listing and screenshots, and the age rating and privacy forms.
