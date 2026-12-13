# Handoff log

Append-only. When you finish something another agent needs, add a dated entry at the bottom. Never edit or delete earlier entries.

Entry format:

```
## YYYY-MM-DD: <from agent> → <for agent>
- Ready: <what is ready>
- File: <path>
```

---

## 2026-12-13: game-script-writer → Terrence, qa-tester, algorithm-designer, sound-designer, vfx-artist, animator
- Ready: plan steps 0-2 re-aimed at Endless (decisions A2). Foundations (asmdefs, GameEvents, balance loader + sync, pool, VisualSlot, RunRandom, collider overlay, curve helper), Gerald's moves (tap jump, double jump, swipe-down slide / fast drop, throw intent; keyboard Space/Down/F), endless scrolling (speed curve by distance, parallax bands, seeded chunk spawner from balance.json chunks, pooled, distance readout). Greybox only. Compiles against reference DLLs; not yet run in Unity.
- Terrence: pull, open Unity, let it import, then `Gerald > Build Greybox Scene`, press Play. Run EditMode tests (Window > General > Test Runner). Player Settings > Active Input Handling must be "Input System Package (New)" or "Both".
- QA, please test: tap = jump on finger-up; tap in air = double jump (once per airtime); tap with no jumps left just before landing = jumps on landing (buffer); swipe down on ground = slide (box shrinks, about 0.65 s); swipe down in air = fast drop then slide; jump during slide cancels it; a sideways or slow drag does nothing; same seed (`debug.forceSeed`) = same chunk order; no gaps or stutter in a 5-minute run; no GC allocations per frame in the Profiler (readout off: `debug.showReadout` false); C toggles collider outlines; obstacles never pop in on screen; speed rises over distance (readout); section name changes at 400, 1000, 1800 m ...; 16:9 and iPhone aspect both show at least 12.5 m ahead.
- Algorithm-designer, placeholders in use (please add to config/balance.json; defaults in Assets/_Project/Scripts/Runtime/Config/BalanceDefaults.cs): `mob.escapeUsesPreHitBananas` (true, open design question 14.1), `player.jumpOnPress` (false), `endless.milestoneEveryM` (500), `camera.groundScreenYFraction` (0.2), `camera.referenceAspect` (1.7778), `camera.spawnMarginM` (3), `camera.despawnMarginM` (3), `parallax.bandSpeedFactors` ([0.1, 0.25, 0.5]). Camera note: to show 12.5 m ahead of Gerald's FRONT edge at 16:9 with Gerald's centre at 15%, ortho half-height is 4.27 m (balance-notes says 4.22 m, which gives 12.35 m from the front edge). The code computes it from visibleAheadM, so no change is needed unless you meant 12.5 m from his centre.
- Sound / VFX / animator: event list and animation state names in docs/plans/game-events.md.
- Files: Assets/_Project/Scripts/Runtime/**, Assets/_Project/Scripts/Editor/{BalanceSync,GreyboxSceneBuilder}.cs, Assets/_Project/Tests/EditMode/**, docs/plans/game-events.md
