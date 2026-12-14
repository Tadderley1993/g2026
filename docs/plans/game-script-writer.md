# Game plan: game script writer

Status: draft, waiting for Terrence's approval. No code is written until it's approved.
Sources: docs/lean-gdd.md (source of truth), docs/agent-instructions.md section 1, "First playable target", "Rules for all agents".

## Goal
Chapter 1's neighbourhood run is playable on Terrence's iPhone 15 in greybox, from start to run, hit, catch, escape, game over and instant restart, with a tutorial. All tuning values come from config/balance.json. Art, sound and VFX plug in later through visual slots and game events, with no code changes.
Not in this plan: platforming, bosses, Crazy Ape chapters, store and achievements. Those come after the first playable.

## How work reaches Terrence (no Mac, no Unity editor in the cloud)
- I write C# in the cloud container. Scenes, prefabs and ScriptableObjects are built by editor menu items (`Gerald > Build ...`) that Terrence runs once after pulling. They're idempotent, so running one twice rebuilds the asset cleanly and leaves no duplicates.
- Daily testing: Unity Remote 5 on the iPhone 15 (touch input through the Input System; frame rate isn't representative).
- TestFlight and Unity Build Automation stay blocked until the Apple Developer enrolment. I'll write the setup steps now and switch them on when the account exists.
- Tests: EditMode tests for pure logic (health, speed/mob maths, seeded RNG, config parsing, pooling). PlayMode tests for the controller, spawner gaps and the run loop. Terrence runs them from Test Runner and sends me the failures (or a log file, see Q5).
- Each change is small and keeps compiling. Every hand-off lists what to pull, which menu item to run, and what QA should test.

## Steps (in order)
0. **Foundations.** Folders, asmdefs, event bus, balance loader, object pool, visual slot, input layer, debug collider overlay. Plus `Gerald > Build Greybox Scenes`, which creates Boot, Run and Test scenes.
   Done when: the project compiles, EditMode tests pass, and the Run scene opens and logs the loaded balance values.
1. **Player moves.** Kinematic raycast controller: tap to jump, tap in the air to double jump, swipe down to slide, and a throw button that only appears while Gerald holds a throwable. Trash can lid first, then mug (straight) and stapler (boomerang) once the GDD writer's list exists. Placeholder animation states: run, jump, double jump, slide, hit, caught.
   Done when: every move works through Unity Remote, input-to-jump feels instant, and the PlayMode controller tests pass.
2. **Side-scrolling.** Gerald stays fixed and the world scrolls left. Parallax bands, a seeded chunk spawner (pooled, nothing created or destroyed mid-run), a speed ramp over distance and a distance counter.
   Done when: a 5-minute run has no gaps or seams between chunks, there's no GC allocation per frame (Profiler), and the same seed gives the same chunk order.
3. **Health and damage.** 3 bananas. An obstacle hit costs 1 banana and slows Gerald. A mob catch costs 2: caught with 3, he keeps 1 and gets the button-mash escape; caught with 2 or 1, it's game over. Losing the last banana to an obstacle is game over. A banana pickup gives +1 health (max 3) and +1 peel every time. Peel drop makes the mob slip. Espresso: faster and invincible, then a short dip below normal speed and a quick ramp back. Fair hitboxes and a debug view of every collider.
   Done when: EditMode tests cover every row of the health/catch table, and each case triggers in play.
4. **Chapter 1 greybox content.** Chunks with trash cans, delivery riders and clotheslines. Pickups: banana, espresso and lid. Bare HUD (bananas, distance, restart).
   Done when: a full run, start to game over to restart, plays on the iPhone.
5. **Mob and run loop.** A mob behind Gerald whose distance follows the speed gap between him and Gerald. Button-mash escape, plus start, pause, game over and instant restart (pooled reset, no scene reload).
   Done when: the whole loop runs 10 times in a row with no errors or leaks.
6. **Tutorial.** A guided ~60 s first run, one move at a time, with prompts from the UI designer. It can be skipped and replayed from settings, and each step fires an analytics event.
   Done when: a new player finishes it and knows every move.

## C# architecture
- **Folders:** `Assets/_Project/Scripts/Runtime/{Core, Config, Events, Input, Player, World, Health, Mob, Items, UI, Tutorial, Debug}`, `Scripts/Editor` (scene/prefab builders, balance sync), `Assets/_Project/Tests/{EditMode, PlayMode}`. Asmdefs: `Gerald.Runtime`, `Gerald.Editor`, `Gerald.Tests.EditMode`, `Gerald.Tests.PlayMode`.
- **Game events:** a static `GameEvents` hub of typed C# events (`Jumped`, `DoubleJumped`, `Landed`, `Slid`, `Hit`, `Pickup(type)`, `Caught`, `Escaped`, `PeelDropped`, `Thrown(type)`, `EspressoStart/End`, `GameOver`, `RunStart`, `BossStart` ...). Payloads are structs so raising an event allocates nothing. Sound and VFX each subscribe in their own component, so their code never touches mine. The event list is published in `docs/plans/` for them.
- **Balance loader:** config/balance.json sits outside Assets, so a phone build can't read it directly. An editor hook copies it to `Assets/StreamingAssets/balance.json` before Play and before each build. `BalanceConfig` parses it once at boot with `JsonUtility` into plain serializable classes. Missing keys fall back to named placeholder constants in one file (`BalanceDefaults.cs`) and log a warning; I flag each placeholder to the algorithm designer. A later debug panel can override values at runtime.
- **Visual slot:** each entity has a child `VisualSlot` component that owns the SpriteRenderer/Animator and listens for state changes (run, jump, slide, hit, caught). The greybox is a coloured box today; the rig or sprites swap in on the prefab, with no code change. Costume layers stack as extra slots later, loaded by asset name from docs/art-tracker.md.
- **Pooling:** a generic `ObjectPool<T>` pre-warmed at boot for chunks, obstacles, pickups, peels and throwables. Reset happens through `IPoolable.OnSpawn/OnDespawn`. No Instantiate/Destroy and no LINQ, boxing or string building in Update.
- **Input:** an Input System actions asset with touch press/position. A small `GestureReader` turns touches into tap and swipe-down (thresholds from balance.json) and ignores touches over UI buttons. It sends intents to the controller, so the PlayMode tests can feed intents directly.
- **Controller:** a `KinematicMover2D` using `Physics2D` casts and no Rigidbody forces. Gravity, jump heights, coyote time and the jump buffer all come from balance.json.
- **Seeds:** one `RunRandom` (System.Random wrapper) per run, seeded from the run seed and shared by the spawner and the section offsets.

## What I need from other agents, and when
- **Algorithm designer**, before step 2: balance.json schema and first values (speeds, ramp, gravity/jump, mob gap, espresso timings, spawn rules). Until then I use flagged placeholders.
- **Algorithm designer**, before step 4: spawn rules and chunk-selection rules for Chapter 1.
- **GDD writer**, before the throwables in step 1: throwables list (behaviour per item, trash can lid flight).
- **Art director**, before step 4: asset names in art-tracker.md for greybox prefab naming (Gerald, mob, Ch1 obstacles, pickups).
- **UI designer**, steps 4-6: HUD/menu layouts and tutorial prompt text. I build bare functional versions first.
- **Sound designer and VFX artist**, any time after step 0: they subscribe to `GameEvents`. Nothing blocks me.
- **QA**, from step 1: a test list with every hand-off.

## What I deliver
Runtime scripts, editor builder menu items, EditMode/PlayMode tests, the greybox Run scene, the event list doc, Build Automation/TestFlight setup steps (ready for enrolment), and a status-board, handoff-log and QA test list at each step.

## Decisions and questions for Terrence (suggested answer in brackets)
1. **GDD and my standing brief disagree.** The brief says "Primate Mode, max 2 revives, first catch = escape, second = game over". The GDD says Crazy Ape mode, a revive restores 3 bananas, and catches follow banana count. [Follow the GDD everywhere; I'll update my brief.]
2. **Where balance.json lives at runtime.** [Keep config/balance.json as master, auto-copy to StreamingAssets on Play/build.]
3. **Scene/prefab creation by menu items you run once.** OK? [Yes; plus a single `Gerald > Rebuild All` button.]
4. **Restart method.** [Pooled reset in place, no scene reload, so restart feels instant.]
5. **How test results reach me.** [You run Test Runner and commit the XML results file, or paste failures. I can't run Unity here.]
6. **Joystick/A/B platforming controls.** [Out of scope until after the first playable.]
7. **Unity Remote's limits.** Frame rate and feel aren't true to device. [Accept it for daily work; do a real on-device check once the Apple account exists. Enrol soon, since approval can take days.]
8. **Android.** The Philippines soft launch needs Android. [Keep code platform-neutral now; add an Android build config later. A cheap Android phone would let you install builds now, without waiting on Apple.]
9. **Daily cadence at 1-2 h/day.** [One small step per day: pull, run the menu item, test the listed items, reply with notes.]
