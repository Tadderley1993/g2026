# Balance notes

Owner: algorithm-designer. Values live in `config/balance.json` (schemaVersion 1, configVersion 1.1.0-endless). This file explains where they come from.
2026-12-13 · Steps 1-4 of docs/plans/algorithm-designer.md, re-aimed at **Endless mode** per docs/plans/decisions-log.md (A2). Chapters, bosses and economy are placeholders.
2026-12-14 · Revamp per Terrence: obstacle hits no longer cost bananas, the mob ends every run, bananas get scarcer with distance. See section 15; sections 5, 7, 8, 9, 11 and 14 are updated to match.

Tools (stdlib only, run from anywhere):
- `python3 -I tools/balance/fairness.py`: prints min safe gaps across the speed range and checks every fairness rule. Exit code 1 on any violation. `--write-table` regenerates `fairness.minGapTimeTable` in balance.json after movement or obstacle changes.
- `python3 -I tools/balance/endless_sim.py --runs 400`: bot runs at three skill levels; run length, cause of death, mob stats. (The old `--catch-prehit` what-if is gone: the 2026-12-14 rules made it moot.)

Units: metres, seconds, m/s; 1 Unity unit = 1 m; 128 px per unit (A14).

## 1. JSON layout rules (for JsonUtility)

- Objects and arrays only. Named lists (obstacles, chunks, sections, items, bosses, steps) are arrays of objects with an `id`; the loader builds its own lookup.
- No nulls. "Not used" is `false`, `0` or an empty array, and a boolean says which (`pigeonsEnabled: false`, `openEnded: true`).
- Curves are `{ "_doc", "points": [ { "distance", "value" } ] }`, piecewise linear, clamped to the first/last value outside the range. Integer-valued curves (mashTapsRequired) are rounded **up**.
- `fairness.minGapTimeTable` uses `{ "speed", "value" }` points (indexed by speed, not distance); same interpolation.
- Fields starting with `_` are documentation; the C# classes can ignore them.

## 2. Movement constants (player block)

| Value | Number | Why |
|---|---|---|
| gravity | 36 m/s² | Snappy mobile-runner arc (about 3.7 g). |
| jumpHeight | 2.2 m | Clears the tallest jump obstacle (1.3 m rider + 0.1 m buffer) with room for timing slack. |
| doubleJumpHeight | 1.6 m | Second press resets vertical speed; max apex 3.8 m. Clotheslines (top 4.5 m) can't be double-jumped. |
| collider | 0.8 m wide, 1.6 m tall, 0.8 m sliding | Four-legged knuckle run with Gerald about 2 m tall in art. To confirm with the art director. |
| slideDuration / slideEnterTime | 0.65 s / 0.06 s | |

Derived: take-off speed v0 = sqrt(2gH) = 12.59 m/s; apex time = v0/g = 0.350 s; airtime t_air = 2·v0/g = **0.699 s**; jump length at 12 m/s = 8.4 m.

## 3. Fairness

All checks work in **time**, so they hold as speed changes. The checker sweeps every speed from `fairness.minCheckSpeed` (7 m/s, the slowest speed Gerald can be at when post-hit invulnerability ends) to `maxCheckSpeed` (17 m/s, above the 16 m/s cap) in 0.25 m/s steps.

**Closing speed.** vc = v + ownSpeed (delivery rider 3.5 m/s, pigeon 9 m/s; static obstacles 0).

**Action window for one obstacle.** Put t = 0 when the obstacle's front edge reaches Gerald's front edge. Overlap lasts b = (obstacleWidth + colliderWidth + 2·horizontalBuffer) / vc.
- Jump over top height h: feet must be above h' = h + clearanceBuffer during the overlap. Feet are above h' between t_lo and t_hi after take-off, the roots of v0·t − g·t²/2 = h'. Valid take-off times: **[b − t_hi, −t_lo]**, width (t_hi − t_lo) − b.
- Slide under bottom height h_b (needs h_b ≥ slideHeight + buffer): valid slide starts **[b − slideDuration, −slideEnterTime]**.
- Rule: every window is at least `minTimingWindow` = **0.15 s** at every speed. Narrowest today: trash pile 0.166 s and delivery rider 0.164 s, both at 7 m/s.

**Reaction.** A player first sees an obstacle when it enters the screen, visibleAheadM / vc + warningTime before it arrives. Rule: `visibleAheadM / vc + warningTime + latestValidStart ≥ reactionTime(distance)`.
- visibleAheadM = **12.5 m**: the 16:9 worst case with the A14 camera (8.44 m tall view, 15 m wide) and Gerald at 15% from the left. The iPhone 15 (19.5:9) sees about 15.6 m.
- reactionTime curve: 0.8 s at 0 m → 0.7 s at 1,500 m → 0.6 s from 3,000 m (D7, re-read for distance).
- Delivery riders get a 0.5 s bell marker at the right edge before they enter. Without it they fail reaction at top speed (closing at 19.5 m/s they cross 12.5 m in 0.64 s).
- Tightest margin: chalkboard sign at 16 m/s, 0.655 s available against 0.6 s. That's why the speed cap is 16 m/s with this camera.

**Pairs (safe landing and no impossible mixes).** For obstacle A followed by B with an edge-to-edge gap G (in seconds: A's back edge to B's front edge reaching Gerald), assume the player cleared A at the **latest** valid moment. Gerald is busy until:
- after a jump: take-off + t_air + landingRecoveryTime (0.1 s), so the landing spot and 0.1 s after it are always clear;
- after a slide: start + slideDuration + landingRecoveryTime.

B's window, shifted by A's width/vc + G, must still have ≥ 0.15 s of valid timing after that moment. The checker bisects for the smallest G at each speed:

Min safe gap (seconds, rounded up to 0.05; stored as `fairness.minGapTimeTable`):

| pair \ speed | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 | 16 | 17 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| jump → jump | 0.90 | 0.95 | 0.95 | 0.95 | 1.00 | 1.00 | 1.00 | 1.00 | 1.00 | 1.00 | 1.00 |
| jump → slide | 0.85 | 0.85 | 0.90 | 0.90 | 0.90 | 0.90 | 0.90 | 0.95 | 0.95 | 0.95 | 0.95 |
| slide → jump | 0.90 | 0.90 | 0.90 | 0.95 | 0.95 | 0.95 | 0.95 | 0.95 | 0.95 | 0.95 | 0.95 |
| slide → slide | 0.80 | 0.85 | 0.85 | 0.85 | 0.85 | 0.85 | 0.85 | 0.85 | 0.85 | 0.90 | 0.90 |
| jump → pigeon | 0.90 | 0.90 | 0.90 | 0.95 | 0.95 | 0.95 | 0.95 | 0.95 | 1.00 | 1.00 | 1.00 |
| pigeon → jump | 0.95 | 0.95 | 0.95 | 0.95 | 0.95 | 1.00 | 1.00 | 1.00 | 1.00 | 1.00 | 1.00 |

The same gaps in metres for static obstacles: jump → jump is 8.5 m at 9 m/s, 12.0 m at 12 m/s and 16.0 m at 16 m/s. The spawner converts seconds to metres with the current closing speed, so the metre gap grows with speed automatically.

**Seams.** Any obstacle can follow any other across a chunk seam, so each section's `seamGapMin` must be ≥ the worst pair gap at the section's top speed (0.93 s in warmUp, 0.99 s in noMercy). All seams are 1.2 s or more.

**Pigeons.** These are checked at every lock height from 0.6 to 3.4 m in 0.1 m steps; there is always a dodge. Below about 1.0 m, jump. Mid heights, slide. Above Gerald's head, stay on the ground. A pigeon's arrival must be ≥ `pigeonClearanceTime` (1.1 s) from any ground obstacle's, both ways (worst pair is 1.0 s). That way a pigeon locked high, while Gerald is jumping, never lands on top of a jump. Reaction for pigeons counts from the lock: lockTime 0.5 s + (12.5 + 1) m / (v + 9) ≥ reaction.

**Post-hit.** Speed when invulnerability ends must be ≥ minCheckSpeed, so obstacles already on screen stay clearable after the pass-through. Slowest case: 7.32 m/s at 0 m. The espresso dip (0.85 × 9 = 7.65 m/s) is also above it.

**Clearable heights.** Jump obstacle top + 0.1 m < jumpHeight. Slide obstacle bottom ≥ slideHeight + 0.1 m and < standing height.

**Not checked yet (runtime spawner must enforce):** pickups never ask for an action that conflicts with an obstacle (place them on the natural jump arc or the ground between obstacles); a lid thrown at a pigeon never changes what's required.

## 4. Speed

Target speed by distance (`endless.curves.speed`): 9.0 → 9.5 (300 m) → 10.5 (1 km) → 11.8 (2 km) → 13.0 (3.5 km) → 14.2 (5.5 km) → 15.2 (8 km) → **16.0 cap** (12 km).

| Distance | 400 m | 1 km | 2 km | 3 km | 5 km | 10 km | 25 km |
|---|---|---|---|---|---|---|---|
| Clean-run time | 0.7 min | 1.7 min | 3.2 min | 4.6 min | 7.1 min | 12.7 min | 28.3 min |

The cap comes from the reaction check (see above), not taste. A wider camera (more road ahead) is the lever if we want faster late runs.

**Hit** (`hit` block): speed drops to 65% (speedLossFrac 0.35), holds 0.3 s, then ramps back linearly over 1.5 s. Gerald passes through the obstacle with no knock-back (A5). Since 2026-12-14 a hit costs **no bananas** (`health.obstacleDamage` 0, every `obstacles[].damage` and `pigeon.damage` 0); its cost is speed plus the mob surge.

## 5. Mob (speed-gap model, A3)

```
mobSpeed = targetSpeed(d) × (1 + hitSurgeFrac)   for hitSurgeTime after a hit
         = targetSpeed(d)                         otherwise
gapRate  = geraldSpeed − mobSpeed + (clean ? regrowRate(d) : 0)
gap      = clamp(gap, 0, maxGap);  caught when gap ≤ 0 and not invulnerable
```
- startGap 15 m, maxGap 24 m (HUD bar = gap / 24), escapeGap 12 m (half the bar), closeWarningGap 5 m.
- Cost of one hit ≈ v·speedLossFrac·(hold + ramp/2) + v·hitSurgeFrac·hitSurgeTime = 0.37v + 1.2v ≈ **1.57 × speed**: 14.1 m (59% of the bar) at 9 m/s, 18.8 m (78%) at 12 m/s, 20.4 m (85%) at 13 m/s, 23.6 m (98%) at 15 m/s. Early, two hits close together are a catch; past about 15 m/s (8 km+) one hit from a full bar is nearly a catch, so mistakes cost more late in a run.
- **Why the surge.** With the pure speed model a hit costs only 0.37v (3-6 m) and the mob would almost never catch anyone. The surge is the mob lunging (2.2× target speed for 1 s) when Gerald stumbles. It keeps the model and the "never hit = never caught" property. Since 2026-12-14 the surge is the *only* way mistakes end a run, so it went from 0.6 to 1.2.
- `mobRegrowRate` (m/s while clean): 0.4 → 0.28 (1.5 km) → 0.18 (3.5 km) → 0.12 (6 km) → 0.08 (10 km). Refilling half the bar (12 m) takes 30 s at the start and 100 s at 6 km, so Gerald "pulls away slower" later in a run (A3) and hits pile up. Peels (+4 m) and espresso (full bar) are the real comebacks.
- **Peels:** cap 5, start 0. The mob keeps its speed until its front is 0.5 m past the peel (`peels.mobSlipStepInM`), on or off screen: about 0.2 s after the drop at a 2 m gap, 1.7 s at 15 m (9 m/s). A slip gives +4 m (17% of the 24 m bar) over 0.8 s. With slow late regrowth, peels become the main way to buy back distance.
- **Catch rule** (decisions-log "Mob catch escape"): caught with ≥ 2 bananas (`health.mashEscapeMinBananasAtCatch`) → button-mash; success leaves 1 banana (`health.bananasAfterEscape`). Caught with 1, or a failed mash → game over. Bananas only drop at escapes, so a run starts with one guaranteed mash, and every later mash needs a banana picked up since the last escape.
- **Mash escape:** 12 taps in 3 s at 0 m (A4), rising to 13 (3 km), 14 (6 km) and 15 (10 km); 15 taps in 3 s is 5 taps a second. Success: gap = 12 m, 1 banana left, 1 s invulnerable. Tutorial: 10 taps in 4 s.

## 6. Post-hit invulnerability and recovery (A3, A5)

Reading of "recovery time grows to balance it": the recovery window is the time after a hit when **no newly spawned obstacle or pigeon may arrive**, so the player can find the rhythm again. It grows while gap regrowth shrinks. Invulnerability (flashing pass-through) covers obstacles already on screen.

| Distance | 0 | 3 km | 8 km+ |
|---|---|---|---|
| postHitInvulnTime | 1.0 s | 1.2 s | 1.4 s |
| postHitRecoveryTime | 1.2 s | 1.6 s | 2.0 s |

If Terrence meant "speed ramp-back time" instead, that is `hit.speedRecoveryTime` (constant 1.5 s). Making it grow would make late hits harsher, not more balanced.

## 7. Espresso (C7, A11)

Pickup → **1.0 s pause** (world and mob frozen, chest-beat gag) → 5.0 s at **1.5× speed**, invincible to obstacles and the mob, mob pushed to the full 24 m (`mobGapOnStart`) → speed dips to 0.85× for 0.4 s → ramps back in **0.6 s** (a normal hit ramps in 1.5 s). After it ends: 0.75 s invulnerable, and nothing new arrives for 1.2 s (the spawner was placing obstacles for the boosted speed). Rate: 0.3-0.4 per km from section 1.

## 8. Inventory, lid, pickups (A6, A7)

- 3 slots. Max stack: trashLid 3, coffeeMug 5, stapler 3, secondChance 1 (only the lid is in the first playable). Overflow pickups add 25 points at run end.
- **Trash can lid.** Auto-picked from upright cans (lidCanPerKm 2.0 → 0.8). Boomerang: 20 m/s out, 22 m/s back (relative to Gerald), 11 m range (inside the 12.5 m visible road, so players see what it clears). 3 throws per lid, then destroyed; one lid in the air at a time. Pierces: clears every obstacle with `lidClears` and every pigeon in its path. A manhole is a hole, so it can't be cleared. Thrown at 0.9 m above Gerald's feet, so a jump-throw hits high pigeons.
- Bananas (2026-12-14): 6.0 → 4.5 → 3.4 → 2.6 → 2.0 → 1.7 → 1.5 → 1.5 per km by section, a 4× drop over the run. Each gives +1 health (max 3), +1 peel (max 5) and +1 banana currency (A10). Health only matters after an escape (you need a 2nd banana before the next catch) and peels get scarcer with it, so late scarcity bites twice.
- Easter eggs: 2% chance per run (placeholder).

## 9. Endless difficulty table

Sections are step changes at fixed distances (`endless.sections`); speed, reaction, regrow, invulnerability, recovery, pigeon tracking and mash taps are smooth distance curves (`endless.curves`). Ranges below are the curve value at the section's start and end. The last section is open-ended; its numbers are shown up to 12 km.

| # | id | metres | clean-run time | speed m/s | reaction s | gapScale | seam s | weights e/m/h/b | regrow m/s | invuln s | recovery s | pigeon tracking s | mash taps | banana / espresso / lid per km |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | warmUp | 0–400 | 0.0–0.7 min | 9.00–9.64 | 0.80–0.77 | 1.8 | 1.8–2.6 | .80/.12/0/.08 | 0.40–0.37 | 1.00–1.03 | 1.20–1.25 | – | 12 | 6.0 / 0 / 2.0 |
| 1 | sidewalk | 400–1000 | 0.7–1.7 min | 9.64–10.50 | 0.77–0.73 | 1.6 | 1.6–2.3 | .55/.35/0/.10 | 0.37–0.32 | 1.03–1.07 | 1.25–1.33 | – | 12 | 4.5 / 0.3 / 1.5 |
| 2 | blockParty | 1000–1800 | 1.7–2.9 min | 10.50–11.54 | 0.73–0.68 | 1.45 | 1.5–2.1 | .40/.42/.08/.10 | 0.32–0.27 | 1.07–1.12 | 1.33–1.44 | – | 12–13 | 3.4 / 0.4 / 1.2 |
| 3 | pigeonSquare | 1800–2800 | 2.9–4.3 min | 11.54–12.44 | 0.68–0.61 | 1.3 | 1.4–2.0 | .30/.45/.15/.10 | 0.27–0.21 | 1.12–1.19 | 1.44–1.57 | 3.00–2.66 | 13 | 2.6 / 0.4 / 1.0 |
| 4 | rushHour | 2800–4000 | 4.3–5.9 min | 12.44–13.30 | 0.61–0.60 | 1.2 | 1.35–1.9 | .22/.45/.25/.08 | 0.21–0.17 | 1.19–1.24 | 1.57–1.68 | 2.66–2.25 | 13 | 2.0 / 0.35 / 1.0 |
| 5 | uptown | 4000–5500 | 5.9–7.7 min | 13.30–14.20 | 0.60 | 1.12 | 1.3–1.8 | .15/.45/.32/.08 | 0.17–0.13 | 1.24–1.30 | 1.68–1.80 | 2.25–1.80 | 13–14 | 1.7 / 0.3 / 0.9 |
| 6 | longHaul | 5500–7500 | 7.7–10.0 min | 14.20–15.00 | 0.60 | 1.05 | 1.25–1.7 | .10/.42/.40/.08 | 0.13–0.10 | 1.30–1.38 | 1.80–1.96 | 1.80–1.50 | 14 | 1.5 / 0.3 / 0.8 |
| 7 | noMercy | 7500+ | 10.0+ min | 15.00–16.00 | 0.60 | 1.0 | 1.2–1.6 | .08/.40/.45/.07 | 0.10–0.08 | 1.38–1.40 | 1.96–2.00 | 1.50 | 14–15 | 1.5 / 0.3 / 0.8 |

Difficulty levers per section: speed, density (gapScale × authored chunk gaps, plus seam gaps), chunk tier weights, new obstacle types, pigeon frequency and tracking time, mob regrowth, and fewer bananas.

## 10. Spawn table

| # | Allowed ground obstacles | Ground obstacles / min (≈ per 100 m) | Pigeon every (s) | Max pigeons in flight | Object speeds (ground frame) |
|---|---|---|---|---|---|
| 0 | spilled trash can, trash pile | 24.5 (4.4) | – | 0 | static |
| 1 | + chalkboard sign, clothesline | 28.0 (4.6) | – | 0 | static |
| 2 | + manhole, delivery rider | 30.7 (4.6) | – | 0 | rider 3.5 m/s toward Gerald |
| 3 | all six + pigeons | 33.5 (4.6) | 14–20 | 1 | rider 3.5, pigeon 9 m/s |
| 4 | all | 36.6 (4.7) | 11–16 | 1 | same |
| 5 | all | 39.0 (4.7) | 9–14 | 1 | same |
| 6 | all | 41.6 (4.8) | 8–12 | 1 | same |
| 7 | all | 44.2 (4.7) | 7–11 | 2 | same |

Obstacles per 100 m stay about flat while obstacles per minute rise with speed. The challenge comes from speed, timing and variety, not walls of obstacles.

**Obstacles:**

| id | action | width × top (m) | own speed | warning | lid clears | first section |
|---|---|---|---|---|---|---|
| trashCanSpilled | jump | 1.0 × 0.8 | 0 | – | yes | 0 |
| trashPile | jump | 1.3 × 1.0 | 0 | – | yes | 0 |
| chalkboardSign | jump | 0.6 × 1.2 | 0 | – | yes | 1 |
| clothesline | slide (bottom 1.1, top 4.5) | 0.8 | 0 | – | yes (A7 "clears everything") | 1 |
| manhole | jump (hole) | 1.4 × 0.05 | 0 | – | no | 2 |
| deliveryRider | jump | 1.7 × 1.3 | 3.5 m/s | 0.5 s bell | yes | 2 |
| pigeon | dodge by height | 0.7 × 0.45 hitbox, height 0.6–3.4 | 9 m/s | tracking 3.0 → 1.5 s, then 0.5 s lock | yes | 3 |

**Chunk rules** (`spawn`, `chunks`): 18 starter chunks (6 easy, 6 medium, 5 hard, 1 breather), each 1-3 obstacles with authored gaps in seconds × section gapScale. A chunk is eligible once distance ≥ its minDistanceM and all its obstacles are allowed. A hard chunk is always followed by a breather or easy chunk (maxHardInRow 1). No chunk repeats within the last 3. Pigeons are scheduled on their own timer into windows that keep pigeonClearanceTime from ground obstacles. Every chunk passes the pair check at every speed from 7 m/s to its sections' top speed (tightest: H01 and H02 in noMercy, exactly at the 1.00 s and 0.90 s minimums). The Lean GDD's 30-50 chunks per chapter is a content target; add chunks freely, as long as fairness.py passes.

**Seeds:** one System.Random per run. Daily seed = FNV-1a 32-bit of "gerald-daily-" + UTC yyyyMMdd, masked to 31 bits (daily off in the first playable). Endless sections have no start jitter (no cutscenes to hide); jitter is a Crazy Ape feature.

## 11. Simulation results (endless_sim.py, 400 runs per skill, seed 1)

Bot model (an assumption until real run logs exist): hit chance per obstacle = baseHit × (1 + 1.1·(v − 9)/7) × tier (easy 1, medium 1.25, hard 1.6; pigeons 1.3 and more as tracking shortens). baseHit is 2% for good, 5.5% for average, 12% for weak. The bot drops peels when the mob is close and saves lids for hard chunks and pigeons.

Mash success in the bot: good 97%, average 88%, weak 65%, minus 4 points per tap above 12.

2026-12-14 rules (current config):

| skill | p25 | median | p75 | median time | ≥1 km | ≥2 km | ≥5 km | caught with 1 banana | failed mash | escapes / run | runs with 0 escapes | mash success | hits/km | bananas picked / run |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| good | 3,256 m | 4,303 m | 5,463 m | 6.3 min | 98% | 93% | 34% | 79% | 21% | 1.89 | 10% | 90% | 1.6 | 12.7 |
| average | 1,120 m | 1,703 m | 2,359 m | 2.9 min | 78% | 37% | 0% | 73% | 27% | 1.48 | 13% | 85% | 3.5 | 6.0 |
| weak | 271 m | 541 m | 851 m | 1.0 min | 15% | 0% | 0% | 52% | 48% | 0.77 | 37% | 62% | 6.5 | 1.9 |

100% of runs end by the mob (the two columns add to 100%). Typical good run: first catch around 3.3 km, a mash escape, a banana found, maybe a second escape, then caught on 1 banana. Achievement ladder still fits: Bronze 1 km common, Silver 5 km for a third of good runs, Gold 10 km is now under 1% of good runs.

Before the revamp (hits cost 1 banana; for comparison): good median 4,311 m, average 1,701 m, weak 595 m; 58% / 18% / 7% of runs ended by the mob, 0 escapes in 1,200 runs.

## 12. Tutorial and debug

Tutorial: constant 8 m/s, obstacles 2.5 s apart. Steps: jump + double jump, slide, lid throw, bananas/hit, mob + mash (10 taps in 4 s), peel drop (A6 sixth step). No game over; a mistake replays the step.
Debug: readout on, live edit on, colliders off, forceSeed 0 (random), startDistanceM (start a run at any section for testing), last 20 run logs.

## 13. Placeholders

`chapters` (5 entries: distances and target times from the brief, Ch3 at 315 s per D6), `bosses` (5 entries, hp 0), `economy`, `secondChance` (all flags off; ad max 1 per run), `endless.miniBoss` (disabled). Score is metres only in the first playable.

## 14. Open questions and values I'm unsure of

1. **Escapes are now common, maybe too common.** Resolved the old "0 escapes" problem (2026-12-14), but every run starts on 3 bananas and hits no longer take them, so the first catch is always a mash: escapes per run can't go much below the mash success rate (~0.9 for good players). Sim: good 1.9 escapes per run, above the old "1 every 1-3 runs" target. Cutting late bananas further barely helps (0.7/km late gave 1.7), because most good runs find one banana between catches. If Terrence wants fewer, the levers are a lower escapeGap (the next catch comes sooner, before a banana turns up) or more mash taps. startBananas doesn't help: 2 still qualifies for the first mash. My view: an escape about twice a run is a good moment and fine for now.
2. **visibleAheadM 12.5 m** is my camera assumption (A14 scale, Gerald at 15% from the left). It sets the 16 m/s speed cap and the rider warning. The game-script-writer must confirm the camera shows at least this much road.
3. **Mob surge** (hitSurgeFrac 1.2 for 1 s since 2026-12-14; was 0.6) is my addition, needed for the mob to matter at all. The mob visibly lunges to 2.2× speed after a hit; animation should sell it. Needs a nod from the GDD writer and Terrence.
4. **"Recovery time"** reading (section 6).
5. **Clothesline is lid-clearable** per A7's "clears everything". The earlier suggestion excluded it.
6. Collider sizes and obstacle sizes need the art director's sprite sizes.
7. Bot hit chances are guesses; replace with device run logs (plan step 5).
8. Espresso rate (0.3-0.4/km) makes "Over-Caffeinated, Seriously" Silver (5 in one run) need about 14 km. Achievement thresholds aren't in balance.json yet; tune them together later.

## 15. 2026-12-14 revamp: obstacles slow, only the mob costs bananas

Terrence (2026-12-14): "instead of hits with obstacles costing bananas they only slow you down. the mob is the only thing that costs bananas. make bananas more sparing as the level goes on."

**What changed in config/balance.json (1.1.0-endless):**

| key | before | after | why |
|---|---|---|---|
| health.obstacleDamage | 1 | **0** | Hits cost no bananas. HealthModel returns `Ignored` and RunDirector still applies slow, surge, invulnerability and recovery. |
| obstacles[].damage (all 6), pigeon.damage | 1 | **0** | Per-obstacle damage overrides obstacleDamage when > 0, so these had to go to 0 too. |
| health.mobCatchDamage, health.mashEscapeMinBananas | 2, 3 | deleted | Retired by the game-script-writer on 2026-12-13; code no longer reads them. |
| mob.hitSurgeFrac | 0.6 | **1.2** | The surge is now the only way mistakes end runs. |
| mob.startGap / maxGap | 12 / 18 m | **15 / 24 m** | With a bigger surge, an 18 m bar made a single hit at 13 m/s a catch. 24 m keeps one early hit at 59% of the bar and one 13 m/s hit at 85%. |
| espresso.mobGapOnStart | 18 m | **24 m** | Still "full bar". |
| endless.curves.mobRegrowRate | 1.0 → 0.2 | **0.4 → 0.08** (×0.4) | Hits must accumulate. With the old regrowth a good player shook off nearly every hit and runs went 8+ km. |
| endless.sections[].bananaPerKm | 6, 6, 5.4, 4.8, 4.2, 3.6, 3, 3 | **6, 4.5, 3.4, 2.6, 2.0, 1.7, 1.5, 1.5** | Scarcer with distance (4× drop). Section step values only; no new curve key. |

Unchanged: catch rule (≥ 2 bananas at the catch → mash, success leaves 1; 1 banana or failed mash → game over), escapeGap 12 m, mash taps curve, hit speed loss, invulnerability and recovery curves, all fairness values.

**Sweep (120-300 bot runs per point, good / average / weak median m, good escapes per run):** old mob values with no banana loss: 8,329 / 3,856 / 1,285, 3.0. Surge 1.0: 5,492 / 2,386 / 700. Surge 1.0 + regrow ×0.7: 5,025 / 2,175 / 669. Surge 1.4 + regrow ×0.7 on an 18 m bar: 3,506 / 1,467 / 499 but one 13 m/s hit = catch, rejected. Surge 1.0, 24 m bar, regrow ×0.45: 4,556 / 2,138 / 634. **Chosen: surge 1.2, 24 m bar, start 15, regrow ×0.4: 4,303 / 1,703 / 541, 1.9 escapes.** Banana schedules from 3.0/km down to 0.7/km late moved good escapes only 1.9 → 1.7 and run length under 5%.

**Rule of thumb now:** a clean run is never caught; early, two hits within about 15 s are a catch; from about 3 km, two hits almost anywhere in the same minute are a catch; past 8 km, one hit from a full bar nearly is.

**Note for the game code:** no code change is required; obstacleDamage 0 falls through to `HitResult.Ignored` and RunDirector carries on with the slow, surge, invulnerability and recovery. Cosmetic follow-ups for the game-script-writer: the HitEvent still fires with unchanged BananasLeft (the HUD should not play a "lost a banana" effect on it), and the tutorial's "bananasHit" step text needs rewording (hits slow you; the mob takes bananas).
