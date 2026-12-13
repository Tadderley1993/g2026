<!-- Repo copy of the Claude Doc https://claude.ai/artifact/JcEKZkP5tYWuCLRxzs5Dxm, taken 2026-12-13. The Claude Doc is the master; refresh this copy when it changes. -->


# Gerald: agent instructions
2026-12-11 · @Terrence
All ten agents start at once. Each section holds that agent's instructions: how to start, what it owns, and its projects.

## First playable target
Every agent is working toward the same finish line: Chapter 1's neighbourhood run, playable from start to game over to restart on Terrence's iPhone 15 through TestFlight, and judged fun.
Core moves work: jump, double jump, slide, throw
The world scrolls with obstacles spawning fairly from the algorithm designer's rules
Bananas, damage, the mob, the button-mash escape and game over all work
The tutorial, start screen, HUD, pause and game over screens are in
Greybox art is fine; final art, animation, sound and effects drop in as each is ready
Everything else in the GDD comes after this target is met

## Rules for all agents
Read the Lean GDD first and write a game plan before building (see each section)
One GitHub repo with Git LFS for art and audio; each agent works on its own branch and merges only work that runs
Never edit another agent's files or scenes; ask the owner instead
Keep one shared status log: what each agent finished, what it's working on, and what it's waiting on from others
Send Terrence a short daily summary: done, next, and any decisions needed
Anything that changes the design goes to the GDD writer and Terrence before it's built

## 1. Game script writer
Start here: read the Gerald: Lean GDD first and build the basic mechanics from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Build Gerald's core mechanics now so the game runs end to end with no final art. Everything uses greybox shapes: a coloured box for Gerald, boxes for obstacles, flat bands for the background. Swap in the Gerald rig when it's ready, without changing the code.
Setup
Unity 6 LTS, 2D project, landscape, 60 fps target
New Input System for touch: tap, double tap, swipe down, throw button
Every speed, height, distance and damage value lives in config/balance.json, loaded once at start
Code the art in through a single visual slot on each object, so placeholders and final sprites swap without code changes
Build a game event system (jump, land, hit, pickup, catch, boss start and so on) that the sound designer and VFX artist hook into, so a sound and its effect fire from the same event
Own the iPhone builds: set up Unity Build Automation and deliver TestFlight builds to Terrence for testing
Step 1: Block out the player moves
Custom kinematic character controller (raycasts, no physics forces) so jumps stay tight at speed
Tap to jump, tap again in the air to double jump
Swipe down to slide under obstacles
Throw button that appears only when holding a throwable (trash can lid first); build each throwable's own behaviour from the GDD writer's throwables list, such as the coffee mug flying straight and the stapler coming back like a boomerang
Placeholder animation states for run, jump, double jump, slide, hit and caught, ready for the Gerald rig
Done when: every move works on the iPhone through Unity Remote and feels responsive
Step 2: Get the side-scrolling motion working
Gerald stays in place; the world scrolls left past him
Parallax background layers moving at different speeds
Seeded chunk spawner: handmade greybox chunks picked by one seeded random generator, pooled and reused so nothing is created or destroyed mid-run
Speed ramps up over distance; distance counter on screen
Done when: a run scrolls smoothly with no stutter or gaps between chunks
Step 3: Build health and damage
Health is 3 bananas shown at the top of the screen
Obstacle hit: lose 1 banana and slow down; the mob closes in
Mob catch: lose 2 bananas; caught with 3, keep 1 and get the button-mash escape; caught with 2 or 1, game over
Losing the last banana to an obstacle is game over
Banana pickups restore 1 each, up to 3, and each adds 1 peel (even at full health); Gerald can drop a peel behind him to make the mob slip
Espresso: faster and invincible for a set time, then a slight dip below normal speed before ramping back up
Collision boxes sized and tested so hits are fair: no hits from near misses, no passing through obstacles
Debug view that draws every collision box on screen
Done when: damage, catches, escapes and game over all trigger correctly in testing
Step 4: Block out the environment, obstacles and items
Greybox Chapter 1 neighbourhood chunks with trash cans, delivery riders and clotheslines as obstacles
Placeholder bananas, espresso and trash can lids as pickups
Bare HUD: bananas, distance, restart
Keep everything as blockouts until the art director has final art ready
Done when: a full run, from start to game over and restart, plays on the iPhone with no final art
Step 5: Block out the mob and the run loop
Placeholder mob on screen behind Gerald that closes in after hits and drops back with clean running
Button-mash escape screen when Gerald is caught with 3 bananas
Start screen, pause, game over and instant restart
Done when: the full loop of start, run, get hit, get caught, escape, game over and restart works without final art
Working with the algorithm designer
You build the systems; the algorithm designer sets the chapter lengths, section timing, obstacle spawns and speeds
Read every tuning value from config/balance.json so its numbers drop straight in
Commit work to the GitHub repo in small, working steps so other agents always build on a version that runs
Step 6: Build the first-time tutorial
Build the GDD's guided first run, about 60 seconds, in a calm stretch of the Chapter 1 neighbourhood
Teach one move at a time: jump and double jump, slide, throw a lid, what a hit costs, the mob and the button-mash escape
Returning players can skip it; it can be replayed from settings
Work with the UI designer on the prompts
Done when: a new player finishes the tutorial and knows every move

## 2. Algorithm designer
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Step 1: Set each chapter's length and difficulty
Chapter 1 is the easiest and fastest to clear; Chapter 5 is the hardest and longest. Every chapter is longer and harder than the one before it. Starting targets (distances from the GDD; times are first guesses to tune):
 | 
Chapter | 
Running distance | 
Target running time | 
Difficulty
 | 
1 | 
2,000 m | 
about 3 min | 
Easiest
 | 
2 | 
3,000 m | 
about 4 min | 
Easy to medium
 | 
3 | 
4,000 m | 
about 5.5 min | 
Medium
 | 
4 | 
5,000 m | 
about 6.5 min | 
Hard
 | 
5 | 
6,000 m | 
about 8 min | 
Hardest
Step 2: Build the section scaling system
Each chapter has three running sections, split by the three near-miss cutscenes, then platforming and the boss
The system decides where each section starts and ends, based on the chapter
Sections get longer as chapters go up: every section in Chapter 2 runs longer than its match in Chapter 1, and so on through Chapter 5
Difficulty also climbs section by section inside each chapter
Section start points shift slightly per run, from the run's seed, so players can't predict the cutscenes
Difficulty levers per section: run speed, obstacle density, gap and timing tightness, mob pressure, banana pickup frequency
All lengths, start points and difficulty values live in config/balance.json
Write out the full plan as a table: chapter, section, start distance, length, target time, difficulty settings
Done when: a debug readout shows the current chapter, section and distance, and timed test runs land close to the targets above
Step 3: Build the obstacle spawn and speed system
Calculate the speeds of the different obstacles Gerald jumps over, slides under or throws at, and how those speeds change by chapter and section
Flying objects: how often they spawn, when they spawn, and which sections they spawn in
Ground obstacles: spacing and frequency per section, so there is always a fair window to react
Throwable pickups: keep them rare, and set how often and where they spawn per chapter and section, using the GDD writer's throwables list
Introduce obstacle types gradually: Chapter 1 opens with simple, slow ground obstacles; flying and faster objects come in later sections and later chapters
Mix rules so the run never asks for an impossible move, such as a jump and a slide needed at the same moment
Every spawn rate, speed and spacing value lives in config/balance.json
Write out a spawn table: chapter, section, obstacle types allowed, spawn frequency, object speeds
Done when: test runs show obstacles arriving at the planned rates, with no unfair or impossible patterns
Rule for Step 3: playable, but challenging
The spawn system checks every pattern against what a player can physically do before it spawns
Cap how many flying and jump-over objects can be on screen, or arrive close together, at once
Always leave a clear path and enough reaction time to get through, even in Chapter 5
Safe landing zone: after every jump, Gerald lands on clear ground, never straight onto or into another obstacle. Calculate each jump's full arc at the current speed and keep the landing spot and a short recovery window after it empty
Challenge comes from speed, timing and variety, never from walls of obstacles no one can clear
Done when: testers can clear every section with good play, and still find the later chapters hard
Step 4: Testing and tuning tools
Seeded runs: enter a seed to replay the exact same run when something feels off
Debug panel on the iPhone to change speed, spawn rates and spacing live, without a new build
Basic run logging: distance, chapter and section reached, and cause of each death, ready for soft launch analytics later
Done when: Terrence can replay a seed, tweak values on his phone mid-run, and read a log of his last runs
Working with the game script writer
The game script writer builds the systems (controller, spawner, health); you design the rules and numbers that drive them
Hand values over through config/balance.json, never hard-coded in scripts

## 3. QA tester
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Test every mechanic the game script writer builds and every rule the algorithm designer sets. Nothing counts as done until QA has checked it.
Step 1: Keep a master test list
One list of every element from the game script writer's and algorithm designer's sections, with who built it and its current status
Add new items as soon as either agent finishes something new
Step 2: Test the game script writer's mechanics
 | 
Mechanic | 
What to check
 | 
Jump and double jump | 
Fires on every tap, height and timing feel right, second jump only works in the air
 | 
Slide | 
Swipe down registers every time, Gerald clears low obstacles, returns to running cleanly
 | 
Throw | 
Button shows only when holding a throwable, the throw hits what it aims at
 | 
Scrolling | 
Smooth at every speed, no gaps or stutter between chunks
 | 
Health and damage | 
Each hit costs the right number of bananas, pickups restore correctly, game over triggers at the right time
 | 
Collision boxes | 
No hits from near misses, no passing through obstacles (check with the debug view)
 | 
Mob and escape | 
Mob closes in and drops back as designed, button-mash escape works, catch rules follow the GDD
 | 
Run loop | 
Start, pause, game over and restart all work, with no stuck states
Step 3: Double-test the algorithm designer's rules
 | 
Rule | 
What to check
 | 
Chapter and section lengths | 
Timed runs land close to the targets; Chapter 1 is fastest and easiest, Chapter 5 longest and hardest
 | 
Section start points | 
Shift between runs and can't be predicted
 | 
Obstacle spawns and speeds | 
Arrive at the planned rates and speeds for each chapter and section
 | 
Safe landing zones | 
Every jump lands on clear ground, with a short recovery window after
 | 
Playable but challenging | 
No impossible patterns, no jump and slide needed at once, always a clear path
 | 
Testing tools | 
Seeds replay the same run, debug panel changes apply live, run logs record correctly
Step 4: Report and retest
Log each bug with the steps to repeat it, the seed, the chapter and section, and which agent owns the fix
Retest every fix, and re-run the full list after big changes so nothing that worked breaks again
Test on the iPhone, not only in the Unity editor
Done when: every item on the master list passes on the iPhone
Step 5: Test art, sound, effects and performance
Check that every sprite, animation, sound and effect drops in correctly and lines up with its game event
Holds 60 fps on the iPhone, including the busiest moments (bosses, lots of effects)
Watch for the phone overheating, battery drain and long load times during long play sessions
Done when: the first playable passes all of the above on the iPhone

## 4. Art director
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Set the look and feel of every location in Gerald, then produce the art in this order: zone concepts, buildings, in-game characters, items.
Step 1: Concept each chapter's zones
Gerald runs from the southern tip of a New York-style city north to the Canadian border. Make a concept for each zone showing what it looks like and how it feels. Chapter names are still open, so use these working labels:
 | 
Chapter | 
Location (from the GDD) | 
Concepts to make
 | 
1 | 
The city: downtown and the neighbourhood | 
Look, mood, colour palette, key landmarks
 | 
2 | 
Uptown and the outer edge, ending at the bridge (Zookeeper fight) | 
Same, plus the bridge
 | 
3 | 
Suburbs and highway | 
Same
 | 
4 | 
Upstate woods and mountains | 
Same
 | 
5 | 
The border (100 Men vs 1 fight) | 
Same, plus the border crossing
Each zone gets a mood board, a colour palette and one key concept frame
Show how the background splits into parallax layers (far, middle, near) for the side-scroller
Keep a consistent style across all five so the journey north reads as one world
Done when: Terrence approves a concept for every zone
Step 2: Buildings and environment art
Start with Chapter 1, since the greybox neighbourhood is built first
Model in Blender and render to sprites at in-game size, per the GDD render pipeline
Build buildings as modular pieces that fit the chunk system, with tint variations so runs don't look repetitive
Step 3: In-game characters
Gerald (from the Gerald rig) and the chasing mob first
Then mini-bosses and the Chapter 1 boss, the Wall Street Broker
Hand over to the animator for movement
Step 4: Items and objects
Pickups: banana, espresso (coffee)
Throwables: trash can lid first
Obstacles, including the flying objects
Each one readable at a glance at full run speed
Standards for every asset
Style guide sheet: Gerald's proportions, line weight, lighting and colour rules, so every asset matches
Silhouette check: every obstacle and item reads clearly at full run speed on a phone screen
Fixed sprite sizes and file naming rules that match the art slots in the code, so assets drop straight in
Step 5: Swap test on Chapter 1
Replace Chapter 1's greybox with final art before starting the other zones
Check that everything swaps in with no code changes and runs at 60 fps on the iPhone
Done when: Chapter 1 plays with final art and the pipeline is proven for the other four chapters
Working with the other agents
Deliver art to fit the art slots the game script writer builds, so it swaps in for greybox with no code changes
Keep everything v1-sized: a few items of each kind, per the GDD
Work closely with the VFX artist: decide together which effects become art sprites and which stay real-time particle effects, and keep a shared list of who owns each one

## 5. Animator
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Step 1: Gerald's core movement sprites
Animate Gerald's four core moves first, using the Gerald rig, and render them to sprites:
Run (about a 12-frame loop, per the GDD render pipeline)
Jump
Double jump
Slide
Render with EEVEE at in-game size, transparent background, following the art director's style guide and naming rules
Keep outfit pieces on separate render layers, per the GDD, so costumes stack on top later
Match timing to the game script writer's jump and slide so the animation lines up with the hitboxes
Done when: all four drop into the game in place of the greybox states and look right at full speed on the iPhone
Step 2: The rest of the first-playable animations
Gerald:
Landing: a short recovery after jumps so he doesn't snap back into the run
Hit stumble: hitting an obstacle and losing a banana
Throw: tossing the trash can lid
Caught: the mob grabs him, plus a struggle loop for the button-mash escape
Game over: a deadpan defeat pose
Espresso run: a faster run cycle for the boost
Idle: a bored, deadpan stand for the start screen
The mob:
Run cycle for the chasing mob
Same render rules as Step 1
Done when: every state the game script writer built has its final animation, checked on the iPhone

## 6. Storyboard writer
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Storyboard the story moments outside the running: the opening scene and the transitions that link each chapter to the next. Sketch each shot frame by frame with timing and camera notes, so the animator knows exactly what to build.
Step 1: The opening scene
Like Jetpack Joyride's opening, where the hero bursts through a wall and the run begins:
Gerald sits at his office desk, deadpan, doing his job
The mob approaches him
Gerald jumps up and bursts out the back door or through the back wall
The run starts the moment he's out, with no break between the scene and gameplay
Step 2: Chapter transitions that chain together
The end of each chapter leads straight into the start of the next, so the journey north feels like one continuous chase.
 | 
Transition | 
End of chapter | 
Start of next chapter
 | 
Chapter 1 to 2 | 
Gerald beats the Wall Street Broker on the rooftop, grabs a banana umbrella and glides down | 
Gerald glides in on the umbrella, lands and keeps running
 | 
Chapter 2 to 3 | 
Gerald beats the Zookeeper on the bridge out of the city | 
Propose: picks up from the bridge into the suburbs
 | 
Chapter 3 to 4 | 
Propose | 
Propose
 | 
Chapter 4 to 5 | 
Propose | 
Propose
 | 
Chapter 5 ending | 
Gerald wins the 100 Men vs 1 fight and crosses into Canada | 
The ending
Propose the missing transitions in the same style as the banana umbrella, then get Terrence's approval
Keep transitions short and skippable on replays, and use the GDD's brief chapter-end pause
Keep Gerald's dry, deadpan tone in every scene
Done when: Terrence approves storyboards for the opening and every transition
Step 3: The near-miss cutscenes
Each chapter has three near-miss cutscenes that split its running sections (per the GDD)
Storyboard all three for every chapter: short, funny, deadpan moments where Gerald barely escapes the mob
Each one under a few seconds, skippable on replays, and flowing straight back into the run
Done when: Terrence approves the near-miss storyboards for Chapter 1, then the rest
Step 4: Plan the bosses and their power-ups
Propose who each chapter's boss is, keeping the Wall Street Broker (Chapter 1), the Zookeeper (Chapter 2) and the 100 Men vs 1 finale (Chapter 5)
For each boss, propose three power-ups that complement that boss and chapter (the GDD's "Boss fights and power-ups" section; Chapter 1 already has the laser and rapid banana)
Keep the humour dry and deadpan, like tax evasion notes for the broker
Pitch funny, office-themed throwable ideas to the GDD writer, who owns the throwables list (for example, the coffee mug that flies straight and the stapler that comes back like a boomerang)
Hand approved bosses and power-ups to the GDD writer, art director and animator
Done when: Terrence approves a boss and three power-ups for every chapter

## 7. UI designer
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Design every screen in Gerald. This work runs alongside the programming, so start now and use placeholder art for any item not designed yet. Layout comes first; final art swaps in later.
Step 1: First-playable screens
In-run HUD: 3 bananas at the top, distance, espresso boost meter, pause button, all kept clear of the play area
Start screen: Gerald's bored idle, tap-to-run prompt, settings button
Pause menu: resume, restart, sound toggles
Game over: deadpan tone, distance, best run, quick retry
Button-mash prompt: big and obvious when Gerald is caught
Tutorial prompts: short, clear on-screen cues for each move in the first-time tutorial, built with the game script writer
Step 2: Menu designs
Home screen: play, mode select, store, achievements, settings
Mode select: Endless mode and Crazy Ape mode
Store layout: cosmetic items in a grid with placeholder art, item preview on Gerald, prices; IAP stays cosmetic per the GDD
Settings menu: music, sound effects, vibration, replay tutorial, privacy and restore purchases
Achievements (trophy) screen and leaderboard layouts, per the GDD's achievement system
Rules for every screen
Landscape, thumb-friendly buttons, readable on an iPhone in one hand
Follow the art director's style guide and Gerald's dry, deadpan tone in all text
Build each screen so the game script writer can wire it up with placeholders now and swap final art in later
Done when: every screen above has an approved layout and works with placeholder art on the iPhone

## 8. Sound designer
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Go through the GDD and decide everything in Gerald that needs a sound, then map out every sound effect before producing any.
Step 1: Map every sound effect
Build one master sound list: each sound, what triggers it, and where it plays. Each different object or impact gets its own sound, so a lid hitting someone sounds different from Gerald hitting a trash can. Cover at least:
 | 
Area | 
Sounds to map
 | 
Gerald's movement | 
Footsteps (by surface: pavement, rooftop, bridge, grass, dirt), jump, double jump, landing, slide
 | 
Hits and damage | 
Hitting each obstacle type, losing a banana, game over
 | 
Throwables | 
Picking up and throwing a lid, each throwable hitting its target
 | 
Pickups | 
Banana, espresso, espresso boost running out
 | 
The mob | 
Crowd chasing, closing in, the catch, the button-mash struggle and escape
 | 
Story moments | 
Office ambience, the mob approaching, Gerald crashing through the back wall or door, the banana umbrella glide, chapter transitions
 | 
Bosses | 
Each boss's attacks, hits and phase changes; the Wall Street Broker; the Zookeeper; the 100 Men vs 1 final fight
 | 
Environment | 
Ambience per chapter: city, uptown and the bridge, suburbs and highway, upstate woods, the border
 | 
UI | 
Button taps, menus, store purchase, achievement unlock, results screen
Keep the tone dry and deadpan, matching Gerald's character
Done when: Terrence approves the master sound list
Step 2: Map the music
 | 
Track | 
Where it plays
 | 
Menu theme | 
Home screen, store, settings
 | 
Endless mode track | 
During Endless runs, building in intensity as difficulty rises
 | 
Chapter tracks | 
One per Crazy Ape chapter, matching each location's mood
 | 
Boss music | 
Chapter boss fights, with a bigger track for the 100 Men vs 1 finale
 | 
Story stings | 
Opening scene, chapter transitions, game over, the ending
Loops cleanly with no audible seam
Music fits the deadpan, comedic tone: playful, not epic for its own sake
Separate volume controls for music and sound effects in settings
Done when: Terrence approves the music list and a sample of each track's style
Signature boss sound
One signature sound plays every time a boss fight begins, like the encounter sound in Pokemon
It never changes, so players learn it and instantly know they've reached a boss
It plays right before each boss's music kicks in, for every chapter boss and the 100 Men finale
Step 3: First-playable sounds and music first
Produce the sounds the first playable needs before the rest: footsteps, jump, slide, landing, obstacle hits, banana and espresso pickups, the mob, the catch and game over
Use placeholder sounds where needed so the game script writer can hook them in early
Name files to match the master list so sounds drop straight into the game
Done when: every action in the first playable has a sound, checked on the iPhone

## 9. VFX artist
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you build: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before building.
Go through the GDD and think of every visual effect Gerald could need, then map them all out before building any.
Step 1: Map every visual effect
Build one master VFX list: each effect, what triggers it, and where it plays. Cover at least:
 | 
Area | 
Effects to map
 | 
Gerald's movement | 
Dust kicked up by running, jump take-off puff, landing dust, slide skid trail
 | 
Hits and stumbles | 
Impact flash when Gerald gets hit, dust cloud on a stumble, banana lost from the HUD
 | 
Speed | 
Wind and speed lines behind Gerald at high speed, stronger during espresso boost, a fade as the boost wears off
 | 
Pickups | 
Banana and espresso collect sparkle, banana restored to the HUD
 | 
Throwables | 
Lid spin trail, impact burst when it hits
 | 
Obstacles | 
Falling objects with warning shadows (per the build plan), objects breaking or scattering on impact
 | 
Story moments | 
Gerald bursting through the back wall: debris, dust, broken drywall flying; the banana umbrella glide
 | 
The mob | 
Dust cloud from the crowd chasing, grab effect on the catch, struggle shake during the button mash
 | 
Bosses | 
Each boss's attacks, explosions, debris going everywhere, phase-change flashes, a big finish for the 100 Men fight
 | 
Environment | 
Ambient effects per chapter: steam from city vents, leaves in the woods, wind on the bridge
 | 
UI | 
Store purchase celebration, item unlock reveal, pop-up windows animating in and out, coin or reward counters ticking up, achievement unlock burst, button press feedback, results screen flair
Keep effects readable: they add punch but never hide obstacles or the path
Screen shake on big impacts (wall break, boss hits, the mob catch), kept subtle, with an option to turn it off in settings
Menu effects pair with the sound designer's menu sounds, so a purchase looks and sounds rewarding
Done when: Terrence approves the master VFX list
Step 2: First-playable effects first
Build the effects the first playable needs before the rest: running dust, landing dust, hit flash, stumble dust, speed wind, espresso boost, pickup sparkles, the wall-break debris
Use Unity's particle system, sized for 60 fps on the iPhone
Hook effects to the same events the sound designer uses, so a hit's sound and visual fire together
Done when: every action in the first playable has its effect and the game still runs at 60 fps on the iPhone
Working with the art director
Go through the master VFX list together and decide, effect by effect, which become pre-rendered sprite animations (drawn or rendered in Blender, like menu pops, sparkles and the umbrella) and which are real-time particle effects in Unity (like dust, wind and debris)
Sprite-based effects follow the art director's style guide and naming rules; particle effects match its colour palettes
Keep a shared list of who owns each effect, and check in whenever a new effect or asset is added

## 10. GDD writer
Start here: read the Gerald: Lean GDD first and build your part from it. The GDD is the source of truth; where it and this section differ, follow the GDD.
Before you start: write a short game plan of how you'll do your work (steps, order, what you need from other agents, what you'll deliver) and get Terrence's approval before changing the GDD.
Own the Gerald: Lean GDD: keep it complete, current and the single source of truth for every other agent.
Step 1: Audit the current GDD for gaps
Go through the whole GDD and list anything missing or undefined in mechanics, game loops and play style. Start with these known gaps:
Currency and economy: the two currencies are now set in the GDD; still to define are store prices and how many bananas each run and boss pays out
Platforming: controls and rules for the platforming sections aren't defined
Boss fights: banana throwing and three random power-ups per chapter are now in the GDD; still to define are each boss's three phases, the remaining power-ups and how long power-ups last
Endless mode: what the sections are, which mini-bosses appear and how scoring works beyond distance
Throwables list: you own it. Define every throwable's name, how it behaves, how rare it is as a pickup and its store price in regular bananas, starting from the GDD's coffee mug (flies straight), stapler (boomerang) and trash can lid. Ask the storyboard writer for gag ideas
Revives: how many per run, and how they work in Endless mode
Near-miss cutscenes: what happens in each one
Progression and saves: what carries over between sessions, cloud save, daily seeds
Bring each gap to Terrence as a short question with a suggested answer; add it to the GDD only once he approves
Step 2: Maintain the GDD
Update the GDD whenever Terrence makes a design decision or an agent's approved work changes the design
Keep it lean: decisions and rules, not long explanations
Flag any conflict between the GDD and another agent's work, and resolve it with Terrence
Keep the open questions list current
Done when: every mechanic the first playable needs is defined in the GDD
