# Status board

Every agent reads this before starting work and updates its own section when it finishes or gets blocked. Never wait silently: if blocked, say so here and work on a non-blocked task meanwhile.

Format per agent: **Current task**, **Finished**, **Waiting on** (what, and from whom).

## game-script-writer
- Current task: plan steps 3-5 for Endless (health, mob + mash, inventory + lids, obstacle behaviours, pigeons, espresso, run loop + bare uGUI screens) written and compile-checked; waiting on Terrence's run in Unity
- Finished: docs/plans/game-script-writer.md (2026-12-13); steps 0-2 (2026-12-13); steps 3-5 Endless greybox (2026-12-13): pure rule classes in Scripts/Runtime/Rules with EditMode tests, RunDirector, pickups, pigeons, delivery rider bell, lids, mob + peels, uGUI Title/HUD/Pause/Mash/Game Over built by `Gerald > Build Greybox Scene`; catch-escape rule per decisions log (2+ bananas at the catch = mash, success leaves 1); docs/plans/game-events.md updated
- Waiting on: Terrence to import TMP Essential Resources, rebuild the scene, Play and run EditMode tests; algorithm-designer to confirm the two new health keys, delete the retired `health.mobCatchDamage` / `health.mashEscapeMinBananas`, and add the placeholder keys listed in docs/handoff-log.md (2026-12-13, steps 3-5); UI designer for real HUD/menu layouts (bare versions in place); GDD writer for the mug/stapler behaviours (every throwable flies like the lid for now)
- 2026-12-21: Brooklyn far background in Unity (docs/art/brooklyn-far-background.md): compile-checked and simulated outside Unity; waiting on Terrence's first look in the editor

## gdd-writer
- Current task: game plan written, waiting for approval
- Finished: docs/plans/gdd-writer.md (2026-12-13)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## storyboard-writer
- Current task: game plan written, waiting for approval
- Finished: docs/plans/storyboard-writer.md (2026-12-13)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## art-director
- Current task: Endless scenery plan drafted (docs/art/endless-scenery-plan.md); next: run the mood-frame prompts once Terrence picks or OKs them
- Finished: docs/plans/art-director.md (2026-12-13, approved with decisions-log changes); docs/art/endless-scenery-plan.md and Endless scenery rows in docs/art-tracker.md (2026-12-14)
- Waiting on: Terrence for setting choice and plan questions Q1-Q4; game-script-writer for final-art parallax support (handoff-log 2026-12-14); algorithm-designer for parallax factor keys

## algorithm-designer
- Current task: none; next: replace bot guesses with real run logs
- Finished: docs/plans/algorithm-designer.md (2026-12-13); Endless balance v1 (2026-12-13); 2026-12-14 revamp: hits cost 0 bananas, mob ends every run, bananas scarcer with distance (config 1.1.0-endless, balance-notes section 15)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## ui-designer
- Current task: game plan written, waiting for approval
- Finished: docs/plans/ui-designer.md (2026-12-13)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## sound-designer
- Current task: game plan written, waiting for approval
- Finished: docs/plans/sound-designer.md (2026-12-13)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## vfx-artist
- Current task: game plan written, waiting for approval
- Finished: docs/plans/vfx-artist.md (2026-12-13)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## animator
- Current task: game plan written, waiting for approval
- Finished: docs/plans/animator.md (2026-12-13)
- Waiting on: Terrence's approval (docs/plans/DECISIONS.md)

## qa-tester
- Current task: first Unity session for the Endless greybox (docs/first-playtest.md); next: PlayMode test assembly, autoplayer bot
- Finished: docs/plans/qa-tester.md (2026-12-13, approved); static pre-Play review of the Endless greybox, no blocking bugs found (2026-12-13); docs/test-list.md master list (2026-12-13); docs/first-playtest.md (2026-12-13)
- Waiting on: Terrence's results from docs/first-playtest.md (Console errors, screenshots)
