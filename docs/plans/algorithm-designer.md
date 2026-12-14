# Algorithm designer: game plan
2026-12-13 · status: draft, awaiting Terrence's approval. No balance.json changes until approved.

Owns: `config/balance.json`, `docs/balance-notes.md`, `tools/balance/*.py` (simulations). Source of truth: Lean GDD.
Scope now: first playable = Chapter 1 neighbourhood run only. Ch 2-5, bosses, platforming, Endless mini-bosses and economy get placeholder keys, tuned later.

## Steps (in order)
1. **Movement constants + fairness math.** Agree jump/double-jump/slide numbers with the game script writer; write the reach and gap formulas (below) as a Python check.
   Done when: `balance-notes.md` has the formulas and a script prints min safe gaps for every speed 8-16 m/s.
2. **Chapter 1 speed and mob curve.** Base speed, growth, hit penalty, clean recovery, max speed, mob gap and catch threshold, mash escape. Simulate 1,000 bot runs at three skill levels (hit chance per obstacle 2% / 8% / 20%).
   Done when: a good player clears 2,000 m in about 3 min, an average player is caught at least once, a weak player rarely reaches 2,000 m.
3. **Chapter 1 sections + spawn rules.** Three sections with seeded start jitter; per-section density, allowed obstacle types, breather and no-repeat rules, banana/espresso/lid rates.
   Done when: the simulator generates 10,000 seeded Ch1 layouts with zero fairness violations; spawn table in notes.
4. **Write balance.json v1 (Ch1 real, rest placeholder).** Hand over to the game script writer.
   Done when: Unity loads it with no missing keys; schema version bumped; handoff logged.
5. **Tune on device.** Use the debug panel and run logs from Terrence's iPhone runs; adjust only via balance.json.
   Done when: Terrence calls Ch1 fun, timed runs land within ±15% of 3 min, and no death log says "unfair spawn".
6. **After first playable:** scale to Ch 2-5 and Endless, then boss tuning, then interim economy.

## Planned balance.json structure (game script writer can code against these keys)
Units: metres, seconds, m/s; 1 Unity unit = 1 m. Every list indexed by chapter is length 5.
```
version, units
player:    gravity, jumpHeight, doubleJumpHeight, coyoteTime, jumpBufferTime,
           slideDuration, slideHeight, hitInvulnTime, colliderWidth, colliderHeight
speed:     baseSpeed[ch], growthPerMinute[ch], maxSpeed[ch], hitSpeedLoss,
           recoveryPerSecond, recoveryDelayAfterHit, espresso{duration, speedMult,
           dipMult, dipDuration, fastRecoveryMult}
health:    maxBananas(3), obstacleDamage(1), mobCatchDamage(2), mashEscapeMinBananas(3)
mob:       startGap, catchGap, maxGap, closeRate, peelSlowDuration, peelGapGain,
           mash{tapsRequired[ch], timeLimit, decayPerSecond}
fairness:  reactionTime, landingRecoveryTime, minClearanceBuffer,
           maxAirborneObstaclesOnScreen, noJumpSlideWithin (s)
chapters[]: id, runDistance, targetTime, difficulty,
           sections[]: {startFrac, lengthFrac, startJitterM, speedMult,
                        densityPerMin, minGapTime, mobPressure, bananaPerKm,
                        allowedObstacles[], chunkWeights{easy,medium,hard}}
obstacles: {trashCan, deliveryRider, clothesline, ...}: action (jump|doubleJump|
           slide|throw), width, height, ownSpeed, firstChapter, firstSection
chunks:    poolPerChapter, noRepeatWindow, breatherAfterHard, breatherAfterMedium,
           maxHardInRow
pickups:   bananaPerKm[ch], espressoPerKm[ch], throwablePerKm[ch], lidChance,
           minGapBetweenPickupsM
seed:      dailySeedFormula ("yyyymmdd" hash), sectionJitterFromSeed, eggChance
endless:   (placeholder) sectionLengthM, difficultyStep, miniBossEveryM
bosses[]:  (placeholder) hp, phaseThresholds[], attackInterval[], powerUpDuration
tutorial:  speed, obstacleGapM, noMobUntilStep
economy:   (placeholder, interim)
debug:     showColliders, allowLiveEdit
```

## Section scaling (first pass)
- Section lengths per chapter: S1 30%, S2 33%, S3 37% of runDistance (later sections longer, so difficulty and length climb together). Ch1: about 600 / 660 / 740 m.
- Each section start shifts by seed: ±8% of section length (Ch1 about ±50 m), clamped so no section drops below 25%.
- Section n of chapter c is always longer than section n of chapter c-1 (guaranteed since runDistance grows 1,000 m a chapter).
- Difficulty index d = chapterBase[c] + 0.15 x sectionIndex, d in 0..1. Levers scale off d: speedMult, density, minGapTime, mobPressure, and banana rate inversely.
- Target times imply average speed: Ch1 2,000 m / 180 s = 11.1 m/s; Ch5 6,000 m / 480 s = 12.5 m/s. Planned Ch1 curve: start 9.5 m/s, cap 13 m/s.

## Spawn fairness (jump arc and safe landing)
With jump height h and gravity g: apex time t_up = sqrt(2h/g), airtime t_air = 2 t_up, jump length L = v x t_air.
Example h = 2.2 m, g = 36 m/s² gives t_air = 0.70 s; at 12 m/s, L = 8.4 m.
- **Clearable:** obstacle height + buffer < jump height, and obstacle width < L minus 2 x a body width.
- **Reactable:** obstacle visible for at least `reactionTime` (planned 0.6 s, Ch1 0.8 s) before the last moment to jump: gap from screen edge >= v x (reactionTime + t_up).
- **Safe landing:** min gap between two jump obstacles = v x (t_air + landingRecoveryTime) + width. Recovery 0.25 s, so at 12 m/s about 11.4 m + width. Landing spot plus recovery window is checked empty.
- **No impossible mixes:** jump and slide obstacles never closer than v x (t_air + slideEnterTime); max 1 airborne obstacle on screen in Ch1.
- Moving obstacles (delivery rider) use closing speed v + ownSpeed in every formula.
- Checks run on gap *time*, not metres, so they stay valid as speed rises. Chunks are validated offline at maxSpeed by the Python script; the runtime spawner re-checks the seam between chunks.

## What I need from other agents
- **Game script writer:** actual jump height, gravity, slide timing and collider sizes once the controller feels right; a debug readout (chapter, section, distance, speed, mob gap); run logs (distance, section, cause of death, seed).
- **GDD writer:** Ch1 obstacle list with actions, throwables list, espresso rules, chunk tags.
- **Art director:** Gerald and obstacle sprite sizes in metres, so hitboxes match art.
- **QA tester:** seeded replay of any spawn that feels unfair.

## Deliverables
- `config/balance.json` v1 (Ch1 tuned, other sections placeholder with clear names)
- `docs/balance-notes.md`: formulas, sim results, section table, spawn table
- `tools/balance/` Python sims: speed and mob curve, spawn fairness checker, seed layout generator
- Status board and handoff log updates; daily summary line to Terrence

## Questions for Terrence (suggested answer in brackets)
1. Ch3's target (4,000 m in 5.5 min = 12.1 m/s) is slower on average than Ch2 (12.5 m/s). Fine, or adjust? [Change Ch3 target to about 5.25 min so average speed rises every chapter.]
2. "Three cutscenes" and "three sections": does the third cutscene end the running and lead into platforming, or are there four running sections? [Three sections; cutscenes 1 and 2 split them, cutscene 3 bridges into platforming.]
3. Reaction time for fairness checks? [0.8 s in Ch1, 0.6 s from Ch3; generous for touch on phone.]
4. Should the mob be able to catch a player who never gets hit? [No: with zero hits the gap only grows; only hits create danger.]
5. Button-mash escape difficulty? [Ch1: 12 taps in 3 s; +2 taps per chapter.]
6. Do banana health pickups also count as banana currency? (GDD open item; affects economy only.) [Yes, 1 each, so pickups always feel worth it.]
7. My agent brief mentions coins, revives prices and a season pass; the GDD has bananas, golden bananas and no season pass. Hold all economy until after first playable? [Yes, placeholder keys only for now.]
8. Unity units: 1 unit = 1 m OK? [Yes; agree with the game script writer.]
