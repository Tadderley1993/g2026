<!-- Repo copy of the Claude Doc https://claude.ai/artifact/5ikFsvfu43yhrkdTckk1qA, taken 2026-12-13. The Claude Doc is the master; refresh this copy when it changes. -->


# Gerald: Lean GDD
2026-12-09 · @Terrence

## Scope
Version 1, the soft launch build, ships both game modes: Endless mode, and Crazy Ape mode with all five chapters, platforming and the boss brawler. Soft launch feedback then decides what to keep, cut, lengthen, shorten or make harder. The full five-chapter design stays in Gerald: build game plan and the concept doc.
Release path: a soft launch of the current feature set in a low-cost market to measure retention, a second stage in a market that behaves like the US, then the US launch. The fuller game gets built from what the soft launch teaches.
Schedule: the Christmas Eve target is pushed. A new schedule will be set once work hours settle, likely 1 to 2 hours a day.

## Game modes
Gerald has two modes: Endless mode is the default, and Crazy Ape mode is the story campaign. Crazy Ape replaces the earlier Primate (hardcore) mode.
 | 
Mode | 
What it is | 
Structure | 
Bosses
 | 
Endless (normal) | 
A pure endless runner, in the style of Jetpack Joyride | 
No chapters; sections with rising difficulty, run until caught | 
Mini-bosses that show up during a run
 | 
Crazy Ape | 
The chapter campaign | 
Five chapters, each with running stretches, a near-miss cutscene, platforming and a boss | 
Five three-phase chapter bosses, ending in the 100 Men vs 1 fight
Crazy Ape route: Gerald runs from the southern tip of a New York-style city north through the state to the Canadian border. The 100 Men vs 1 fight happens at the border, and crossing it means safety. Chapter arc: the city, uptown and the outer edge, suburbs and highway, upstate woods and mountains, the border. Chapter 2 ends with the Zookeeper boss fight on the bridge that leads out of the city into the suburbs.
Crazy Ape flow: each chapter ends with a brief pause, then the player continues. Bananas carry over between chapters with no refill: end Chapter 1 with one banana and Chapter 2 starts with one. Banana pickups along the route are the only way back to full health and the button-mash escape. Losing in a chapter offers a revive (rewind) instead of restarting the whole run. A revive restores all 3 bananas.
Leaderboards and rewards: Endless ranks by distance; Crazy Ape ranks by fastest full clear. Clearing all five chapters without a revive or an ad banana earns an achievement, a special badge, and a place on a separate Primate Extreme leaderboard. Primate Extreme is optional bragging rights: every full clear still counts on the regular Crazy Ape leaderboard, and players are never pushed to play the no-revive way.

## Currency and store
Gerald has two currencies: bananas, the everyday currency, and a rare currency that can only be earned.
 | 
Currency | 
How players get it | 
What it buys
 | 
Bananas | 
Collected in runs; can also be topped up with real money | 
Regular skins and items in the store
 | 
Golden bananas (working name) | 
Earned only from beating bosses and unlocking achievements; never sold | 
Specialty skins, which can only be bought with this currency
Regular skins can also be bought directly with real money
Specialty skins can't be bought with real money, so they stay a mark of beating and playing the game
Open: whether banana health pickups also count toward the banana currency
Bananas, peels and throwables: bananas stay as Gerald's health, and every banana also gives him a peel. A banana pickup restores 1 health and adds 1 peel to his peel count. At full health (3 bananas), a pickup still adds a peel, so no banana is wasted.
Peels are drop-only: when the mob closes in during a run, Gerald drops a peel behind him and the pursuers slip on it
Throwing ahead uses separate throwables, each with its own flight behaviour (table below)
Throwables are rare pickups during runs; players can also top them up in the store and start a run holding some
Most throwables cost regular bananas in the store; a few special throwables may be priced differently later
(?) Leaderboards: bought throwables work in casual runs, with a separate "pure" leaderboard where only throwables picked up during the run count, so rankings aren't pay-to-win. Not yet decided whether this is needed
 | 
Throwable | 
How it behaves
 | 
Coffee mug | 
Flies straight ahead
 | 
Stapler | 
Boomerang: flies out and comes back to Gerald
 | 
Trash can lid | 
The tutorial's first throwable; flight behaviour still to define

## Boss fights and power-ups
Gerald fights bosses by throwing bananas, which deal regular damage. Banana ammo is unlimited during boss fights and never uses his health bananas. During each boss fight, special power-ups appear that make him far more powerful for a short time, like the robot suit collectible in Jetpack Joyride.
Each chapter has its own set of three boss power-ups, themed to that chapter and its boss
The three power-ups appear at random during the boss fight
Chapter 1 ideas: a laser, and rapid banana (fires off many bananas at once); the third is still open
Other ideas to explore: throwing tax evasion notes, and abilities that fit each boss once all five bosses are set
 | 
Chapter | 
Boss | 
Power-up 1 | 
Power-up 2 | 
Power-up 3
 | 
1 | 
Wall Street Broker | 
Laser | 
Rapid banana | 
Open
 | 
2 | 
Zookeeper | 
Open | 
Open | 
Open
 | 
3 | 
Open | 
Open | 
Open | 
Open
 | 
4 | 
Open | 
Open | 
Open | 
Open
 | 
5 | 
100 Men vs 1 | 
Open | 
Open | 
Open
Open: what happens in each boss's three phases, and how long a power-up lasts

## Competitive landscape
Side-scrolling runners earn mostly from ads, big paywalls underperform, and none of the leaders has a story hook like Gerald's "100 men vs 1 gorilla" premise.
 | 
Game | 
Closest to Gerald in | 
Model | 
Scale | 
Lesson for Gerald
 | 
Jetpack Joyride | 
Core loop: side-scroll, coins, hazards | 
Free, ads + IAP (est. 75% ads, 25% IAP on Android) | 
Est. 291.8M+ Android installs, ~31.3M MAU, $1M+/month | 
Rewarded ads carry a runner; keep IAP cosmetic
 | 
Super Mario Run | 
Level and chapter structure, auto-run platforming | 
Free trial, $9.99 unlock | 
300M downloads by Sept 2018; under 10% paid | 
Avoid a big paywall; free-to-play is the right call
 | 
Cookie Run: OvenBreak | 
Jump-and-slide running, modes, characters | 
Free, IAP | 
200+ characters and pets; run by a 50-person live team | 
Collection depth needs a team; cut item lists early
 | 
Alto's Odyssey | 
Art-first indie look | 
$4.99 on iOS, free on Android | 
96% of players on Android; $1M in first 8 months | 
Beauty wins awards, not scale; free on Android reaches more players
 | 
Geometry Dash | 
Solo developer, community, replayability | 
Paid app + free lite version with ads | 
Est. $34M lifetime mobile revenue | 
Community and shareable content keep a game alive for years
Gerald's edge: a story, a deadpan lead, and a meme premise built for TikTok and YouTube. Gerald's risk: it designs a runner, a platformer and a boss brawler at once, more than any of these launched with.

## Soft launch and retention targets
Gerald moves to the next market only after it clears at least 35% day-1 and 15% day-7 retention. The main measure is retention, with cost per install (CPI) tracked alongside it.
 | 
Stage | 
Market (candidates) | 
Goal | 
Gate to move on
 | 
1 | 
Philippines (low CPI, English widely spoken; needs an Android build) | 
Crash testing, early retention, tuning | 
D1 35%+, D7 15%+
 | 
2 | 
Canada or Australia (US-like players) | 
Confirm retention, first monetisation read | 
D1 35%+, D7 15%+, D30 6%+
 | 
3 | 
United States | 
Full launch | 
—
Soft launches rarely earn real money. Their value is proof: strong numbers attract publishers, investors, or a crowdfunding campaign.
2026 retention benchmarks for marketed mobile games (AppAgent):
 | 
Tier | 
Day 1 | 
Day 7 | 
Day 30
 | 
Average | 
25–30% | 
10–15% | 
3–6%
 | 
Good | 
35–40% | 
18–22% | 
8–10%
 | 
Top | 
45%+ | 
25%+ | 
12%+
For context, the median across all mobile games in 2025 was about 22% day 1, 4% day 7 and 0.7% day 30 (GameAnalytics via Game Industry Library).

## Version 1 design
Version 1 includes all five chapters at full structure, so soft launch players can show which parts work. Each chapter is running broken up by three cutscenes, then a platforming section and a three-phase boss. Chapters get longer and harder as Gerald heads north, so reaching a new chapter feels earned. Running distance per chapter: Chapter 1 is 2,000 m, Chapter 2 is 3,000 m, Chapter 3 is 4,000 m, Chapter 4 is 5,000 m, and Chapter 5 is 6,000 m before the border fight (roughly 3 to 8 minutes of running each). Each chapter's three cutscenes land at uneven distances so players can't predict them. All distances and timings are first guesses, tuned from player data. Built in Unity 6, landscape, 60 fps.
The build order stays the same inside v1: Chapter 1's neighbourhood run is greyboxed and judged fun on an iPhone first, then the rest is built on top of it. That first check is internal, not a release.
 | 
Area | 
Version 1 (soft launch)
 | 
Modes | 
Endless mode with sections and mini-bosses; Crazy Ape mode with all five chapters, ending in the 100 Men fight
 | 
Running | 
Tap to jump, tap again to double jump, swipe down to slide, throw button when holding a throwable, drop control for peels; seeded handmade chunks, 30–50 per chapter (150–250 in total)
 | 
Mob and speed | 
Hits lower Gerald's speed and the mob closes in; clean running pulls him away. Health is 3 bananas at the top of the screen. An obstacle hit costs 1 banana and slows Gerald. A mob catch costs 2 bananas: caught with 3, he keeps 1 and gets the button-mash escape; caught with 2 or 1, it's game over. Losing the last banana to an obstacle is also game over. Banana pickups on the route restore 1 each, up to 3, and each adds 1 peel. Espresso: for a set time, Gerald runs faster (so distance and score climb faster) and is invincible. When it wears off, speed dips slightly below his normal pace so the player can find the groove again, then ramps back up to normal faster than usual
 | 
Platforming | 
One style per chapter, starting with the Chapter 1 skyscraper climb
 | 
Bosses | 
Five chapter bosses, three phases each, including the Wall Street Broker in Chapter 1
 | 
Meta | 
Revives, chapter checkpoints, save and quit at intermissions. Rewarded ad for +1 banana, offered at the chapter-end pause and after revives run out (suggested cap: once per chapter)
 | 
Analytics | 
Retention (D1, D7, D30), where players quit, run and section length, boss attempts and deaths
 | 
Tuning | 
Every length, speed and difficulty value in balance.json so it changes without a new build where possible
 | 
Kept small for v1 | 
Vehicles, consumables, costumes and throwables trimmed to a few each; full lists added after feedback
First-time tutorial: a new player's first run is a guided, playable walkthrough rather than a text screen. It teaches one move at a time, each with a short prompt the moment it's needed:
Tap to jump, then tap again to double jump
Swipe down to slide
Pick up and throw a trash can lid
Bananas: what an obstacle hit costs
The mob closing in, and the button-mash escape
Target length is about 60 seconds, set in a calm stretch of Chapter 1's neighbourhood. Returning players can skip it, and it can be replayed from settings. Analytics track how many players finish each step, since tutorial drop-off is a common cause of poor day-1 retention. Crazy Ape mode adds a one-time prompt for platforming and the first boss when the player reaches them.
Art status: Gerald is at the concept art stage. Next steps: concept art to a base model, cleanup in Blender, rig, then render the run cycle to sprites as the pipeline test. Builds use greybox art until that test passes.
Render pipeline:
Gerald's body and each outfit piece (hat, shirt, accessories) sit in their own Blender collections and render on separate View Layers, with holdouts so overlapping parts mask correctly. All layers render in one pass.
In Unity, outfit layers stack on top of the body sprites, so each costume piece renders once instead of every combination.
In-game sprites use EEVEE for speed; Cycles is kept for store screenshots, key art and cutscenes.
Render at actual in-game size, with transparent film, low samples plus denoising, and a run cycle of about 12 frames.
All tuning numbers live in config/balance.json so they can change without code edits.

## Achievements
Achievements give players goals beyond the next run, reward skill without forcing it, and give returning players a reason to come back. They sync to Game Center on iPhone and Google Play Games on Android, and also live on an in-game trophy screen. Names follow Gerald's dry, deadpan tone.
How the system works
Tiers. Most achievements are ladders with Bronze, Silver, Gold and Platinum steps (for example, run 1,000 m, then 5,000 m, then 10,000 m). Each step unlocks on its own, so there is always a next goal in reach.
Ape Points. Every unlock adds points to the player's profile: Bronze 10, Silver 25, Gold 50, Platinum 100, one-off achievements 25, hidden ones 50. The total shows on the profile and on a friends ranking.
Progress bars. The trophy screen shows progress on every ladder ("7,420 / 10,000 m"), and the results screen after a run says which goal is closest.
Unlock moment. A short banner and sound during play, never a pause. Platinum unlocks get a bigger card at the results screen that can be shared to TikTok or Instagram.
Rewards. Most give a badge and Ape Points. A few unlock a cosmetic piece, which fits the layered outfit pipeline. Nothing is sold, and no achievement needs money or ads.
Fair play. Nothing pushes the no-revive style; Primate Extreme stays optional bragging rights. Revives and ad bananas never block any other achievement.
Hidden ones. A few stay secret until unlocked, for surprise and shareable moments.
Tuning and data. Every threshold lives in config/balance.json. Analytics log every unlock, so unlock rates show how far players get and which goals are too hard.
Version 1 scope. The whole system ships in v1, since the counters are cheap to build and the data helps the soft launch. Cosmetic rewards are capped at a few pieces until the costume list grows.
Distance (Endless mode)
 | 
Achievement | 
What counts | 
Bronze | 
Silver | 
Gold | 
Platinum | 
Platinum reward
 | 
Went for a Jog | 
Distance in one run | 
1,000 m | 
5,000 m | 
10,000 m | 
25,000 m | 
Cosmetic: sweatband
 | 
Long Way Round | 
Total distance across all runs | 
10 km | 
50 km | 
100 km | 
500 km (about New York City to the Canadian border) | 
Cosmetic: running shoes
 | 
Personal Best | 
Beat your own best distance | 
1 time | 
5 times | 
25 times | 
100 times | 
Badge
Runs and completions
 | 
Achievement | 
What counts | 
Bronze | 
Silver | 
Gold | 
Platinum | 
Platinum reward
 | 
Showed Up | 
Endless runs finished | 
10 | 
50 | 
250 | 
1,000 | 
Badge
 | 
Again, Apparently | 
Full Crazy Ape clears (all five chapters) | 
1 | 
5 | 
10 | 
25 | 
Cosmetic: scarf
 | 
Chapter and Verse | 
Chapters cleared, any chapter, in total | 
10 | 
50 | 
150 | 
500 | 
Badge
 | 
In a Hurry | 
Full Crazy Ape clear time | 
Under 40 min | 
Under 30 min | 
Under 25 min | 
Under 20 min | 
Badge
Story (Crazy Ape mode, one-off)
 | 
Achievement | 
How to unlock | 
Reward
 | 
Market Correction | 
Beat the Wall Street Broker (Chapter 1) | 
Badge
 | 
Bridge Out | 
Beat the Zookeeper on the bridge (Chapter 2) | 
Badge
 | 
Chapter 3 boss | 
Beat the Chapter 3 boss (name comes once the boss is set) | 
Badge
 | 
Chapter 4 boss | 
Beat the Chapter 4 boss (name comes once the boss is set) | 
Badge
 | 
Border Control | 
Win the 100 Men vs 1 fight and cross into Canada | 
Cosmetic: maple leaf pin
 | 
Primate Extreme | 
Clear all five chapters with no revive and no ad banana | 
Special badge + Primate Extreme leaderboard
Bosses and combat
 | 
Achievement | 
What counts | 
Bronze | 
Silver | 
Gold | 
Platinum | 
Platinum reward
 | 
Not Today | 
Mini-bosses defeated in Endless | 
10 | 
50 | 
250 | 
1,000 | 
Badge
 | 
Lid Service | 
Enemies hit with throwables | 
25 | 
100 | 
500 | 
2,500 | 
Cosmetic: trash can lid shield skin
 | 
Didn't Need It | 
Chapter bosses beaten without taking a hit | 
1 | 
3 | 
5 (one of each) | 
100 Men fight without a hit | 
Badge
Collecting
 | 
Achievement | 
What counts | 
Bronze | 
Silver | 
Gold | 
Platinum | 
Platinum reward
 | 
Potassium | 
Bananas picked up, in total | 
100 | 
1,000 | 
5,000 | 
20,000 | 
Badge
 | 
Over-Caffeinated | 
Espressos picked up, in total | 
10 | 
100 | 
500 | 
2,000 | 
Cosmetic: coffee cup
 | 
Over-Caffeinated, Seriously | 
Espressos in one run | 
3 | 
5 | 
8 | 
12 | 
Badge
Skill
 | 
Achievement | 
What counts | 
Bronze | 
Silver | 
Gold | 
Platinum | 
Platinum reward
 | 
Untouchable | 
Chapters finished without losing a banana | 
1 | 
5 | 
15 | 
All five in one clear | 
Badge
 | 
Clean Hands | 
Endless distance without a single hit | 
500 m | 
1,500 m | 
3,000 m | 
5,000 m | 
Badge
 | 
Wriggled Free | 
Button-mash escapes from the mob | 
1 | 
10 | 
50 | 
200 | 
Badge
 | 
Up, Up | 
Double jumps in one run | 
25 | 
75 | 
150 | 
300 | 
Badge
Returning players
 | 
Achievement | 
What counts | 
Bronze | 
Silver | 
Gold | 
Platinum | 
Platinum reward
 | 
Regular | 
Different days played (no streaks, so missing a day never resets it) | 
3 | 
7 | 
30 | 
100 | 
Cosmetic: sunglasses
Hidden
 | 
Achievement | 
How to unlock | 
Reward
 | 
Fine, I'll Read It | 
Replay the tutorial from settings | 
Badge
 | 
Rough Day | 
Get caught by the mob 50 times | 
Badge
 | 
Ape Escape | 
Get down to your last banana, then finish that chapter anyway | 
Badge
 | 
Commute's Over | 
Quit at an intermission and come back the next day | 
Badge
Completionist
 | 
Achievement | 
How to unlock | 
Reward
 | 
Gerald Has Left the Building | 
Unlock every other achievement, Platinum steps included | 
Gold Gerald outfit + profile frame

## Open questions
Later: a hidden skill reward that brings cutscenes sooner for players who collect coins and land jumps well
Enrol in the Apple Developer Program ($99/yr); approval can take a few days and every iPhone build waits on it
Create a Google Play developer account ($25 one-time) for the Android build
Later: pick fictional chapter names (leaning dry and deadpan)

## Sources
AppAgent: mobile game retention benchmarks
GameAnalytics 2026 benchmarks summary
AppGoblin: Jetpack Joyride
GameSpot: Nintendo on Super Mario Run
Devsisters: CookieRun OvenBreak
PocketGamer.biz: Alto's Odyssey earns $1M
Udonis: Geometry Dash stats
