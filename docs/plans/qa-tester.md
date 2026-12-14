# QA tester: game plan

Owner: qa-tester agent · 2026-12-13 · Status: **draft, waiting on Terrence's approval** (no tests written yet)
Sources: docs/lean-gdd.md (source of truth), docs/agent-instructions.md section 3, docs/game-design.md, docs/art-tracker.md.
Goal: nothing counts as done until QA checks it; first target is the Chapter 1 first playable (start, run, game over, restart on the iPhone 15).

## Steps in order

| # | Step | Done when |
|---|---|---|
| 1 | Create the master test list at docs/test-list.md from sections 1 and 2 plus the GDD rules | Every first-playable element has a row with owner and status |
| 2 | Set up test assemblies: `Assets/Tests/EditMode` and `Assets/Tests/PlayMode` (Unity Test Framework) | An empty test of each kind runs green in the Test Runner and from batch mode |
| 3 | EditMode tests for pure rules: health and catch math, banana and peel counts, espresso timer, balance.json loads with every key | All rules from the GDD "Mob and speed" row have a passing test |
| 4 | Debug hitbox overlay (toggle, editor and device), built with the game script writer since the GDD gives it to them | Every collider draws on screen, colour-coded: hurts, pass-through, trigger |
| 5 | Autoplayer bot: reads upcoming obstacles from game state and jumps, double jumps, slides, throws | Bot clears a greybox Chapter 1 run at normal speed with zero hits on a fixed seed |
| 6 | PlayMode tests for mechanics (section 3, Step 2 table): moves, scrolling, damage, collisions, mob, run loop | Each mechanic row on the test list passes in the editor |
| 7 | Chunk beatability sweep: bot runs every chunk at the min and max speeds from balance.json, over many seeds | Every chunk cleared; any failure logged with seed, chunk id and speed |
| 8 | Algorithm rule checks (section 3, Step 3): lengths, section shifts, spawn rates, safe landing, no jump+slide at once, seed replay | Each rule row passes; timed runs within agreed tolerance of targets |
| 9 | Manual iPhone pass via Unity Remote 5 (until TestFlight exists) | Manual checklist rows marked pass on the iPhone 15 |
| 10 | Art, sound, VFX and performance checks as assets land | Asset marked "QA passed" in art-tracker; 60 fps holds in busiest chunk |
| 11 | Regression: re-run full suite after every merge to main and every fix | Suite green before any build goes to Terrence |

Later (after first playable): revive and checkpoint caps, Crazy Ape chapter flow and banana carry-over, Primate Extreme tracking, save and quit at intermissions, easter-egg trigger zones, achievements counters.

## Master test list (docs/test-list.md)

One markdown table per area (Moves, Scrolling, Health, Collisions, Mob, Run loop, Spawning, Tools, Art, Performance):

| ID | Element | Check | Owner (builder) | Test type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| MOV-03 | Double jump | Second tap works only in air, once | game-script-writer | PlayMode | Pass / Fail / Blocked / Not built | 2026-12-20 | BUG-007 |

Test type: EditMode, PlayMode, Bot sweep, Manual (Remote 5), Manual (device build). Only items the owner marks complete on docs/status-board.md get tested.

## Approach

- **EditMode:** fast rule tests, no scene (damage math, catch rules, config parsing, seed determinism of the generator).
- **PlayMode:** load a test scene, inject a fixed seed and balance values, drive input through the Input System test fixture (simulated tap, swipe down, throw), assert on game events and state.
- **Collision checks:** hurt list (standing trash cans, delivery riders, carts, falling briefcases, clotheslines) must cost 1 banana; pass-through list (knocked-over cans and rolling lids, coffee-cup holders, coins, bananas, espresso, throwables) must never hurt; ray sweep along the run path for any collider with no art (invisible blockers); hitbox vs sprite bounds tolerance check.
- **Autoplayer bot:** test-only component, reads the spawner's upcoming-obstacle queue, picks the action from obstacle type and distance at current speed. Bot failure on a chunk = chunk or bot bug; I triage which before filing.
- **Batch runs:** Unity `-runTests` command line so suites run headless; results XML summarised in the test list.
- **iPhone:** Unity Remote 5 checks input feel and touch only (it streams the editor, so fps, heat and battery are NOT valid there). Real-device performance waits for a TestFlight or Xcode build.

## Bug report format (docs/qa-report.md)

```
### BUG-012: <one-line summary>
- Severity: Blocker / Major / Minor / Polish
- Owner: <agent responsible for the fix>
- Build / branch: <commit or branch>  · Seed: <seed> · Chapter / section / chunk: <ids> · Speed: <m/s>
- Steps to reproduce: 1. ... 2. ... 3. ...
- Expected: ...
- Actual: ...
- Evidence: test name, log line, screenshot with hitbox overlay
- Status: Open / Fixed (awaiting retest) / Verified / Won't fix
```

## What I need from other agents

- **game-script-writer:** a hook for the bot to read upcoming obstacles (type, x position, collider size); an input abstraction tests can drive; a fixed-seed and fixed-timestep start for tests; game events exposed; colliders tagged hurt / pass-through / trigger; the debug hitbox draw (or OK for me to add it in test-only code).
- **algorithm-designer:** balance.json filled in with min and max speeds per section; written spawn and section tables with tolerances; a chunk list with ids.
- **art-director:** art-tracker kept current so I know what reached "In game"; sprite bounds for hitbox checks.
- **ui-designer, sound designer, VFX artist:** event-to-asset mapping so I can check each fires on its event.
- **All:** mark items complete on docs/status-board.md; log handoffs in docs/handoff-log.md.

## Questions for Terrence (with suggested answers)

1. **Primate Mode vs Crazy Ape:** game-design.md still has an opt-in Primate Mode with no revives or checkpoints; the Lean GDD replaces it with Crazy Ape plus an optional Primate Extreme achievement. Test the Lean GDD version? *Suggested: yes, Lean GDD wins; GDD writer updates game-design.md.*
2. **Revive and ad caps:** game-design.md says max 2 revives per run, max 1 from an ad; Lean GDD says ad banana once per chapter. Which caps do I test? *Suggested: max 2 revives per run, 1 ad banana per chapter, all values in balance.json.*
3. **Catch rules:** game-design.md says second catch is game over; Lean GDD says caught with 3 bananas keeps 1, with 2 or 1 it's game over. *Suggested: Lean GDD rule.*
4. **Hitbox fairness tolerance:** how close must hitboxes match art? *Suggested: hurt boxes 5 to 10% smaller than the visible sprite (forgiving), pickups 10 to 20% larger.*
5. **Timing tolerance for chapter length:** *Suggested: timed bot runs within plus or minus 10% of target.*
6. **Who builds the hitbox overlay:** it's in the game script writer's Step 3. *Suggested: they build it, I specify colours and test it.*
7. **Device testing until the Apple dev account exists:** Unity Remote 5 can't measure fps or heat. *Suggested: input checks on Remote 5 now; performance sign-off waits for the first TestFlight build, so enrol soon.*
8. **Where tests live and who may edit them:** *Suggested: `Assets/Tests/` owned by QA only; other agents request changes.*
