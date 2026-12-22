# Master test list (QA)

Owner: qa-tester. Source of truth: docs/lean-gdd.md, then docs/plans/decisions-log.md (it overrides plans; first playable = Endless greybox, decisions A2).
Status values: Pass / Fail / Blocked / Not run / Not built. Bugs go in docs/qa-report.md (BUG-nnn).
Test types: EditMode, PlayMode, Bot sweep, Manual (editor), Manual (Remote 5), Manual (device build).
Unity Remote 5 streams the editor: use it for touch and feel only, never for fps, heat or battery.

Current build under test: Endless greybox, game-script-writer steps 0-5 (handoff-log 2026-12-13). Not yet run in Unity.
Rows marked FP are in Terrence's first session (docs/first-playtest.md).

## Setup and boot

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| BOOT-01 FP | Scripts compile | Unity 6.3 opens with zero red Console errors after import | game-script-writer | Manual (editor) | Not run | | |
| BOOT-02 FP | Scene builder | Gerald > Build Greybox Scene logs "Built ... Endless.unity" and no "[Gerald] Builder: no serialized field" errors | game-script-writer | Manual (editor) | Not run | | |
| BOOT-03 FP | Balance load | On Play the Console shows "[Balance] Loaded config ..." and no "[Balance]" errors (JsonUtility has never parsed balance.json yet) | game-script-writer / algorithm-designer | Manual (editor) | Not run | | |
| BOOT-04 | Balance sync | Editing config/balance.json then pressing Play copies it to Assets/StreamingAssets ("[BalanceSync] Copied ...") | game-script-writer | Manual (editor) | Not run | | |
| BOOT-05 FP | TMP text | All UI text visible after Import TMP Essential Resources + rebuild | game-script-writer | Manual (editor) | Not run | | |
| BOOT-06 FP | Sprites render | Greybox boxes visible in colour (URP 2D renderer, scene has no 2D light) | game-script-writer | Manual (editor) | Not run | | |
| BOOT-07 | EditMode suite | All EditMode tests green in Test Runner (Gerald.Tests.EditMode) | game-script-writer | EditMode | Not run | | |
| BOOT-08 | Replay safety | Play, stop, Play again 3 times (domain reload is off): no duplicate events, no stale colliders, no errors | game-script-writer | Manual (editor) | Not run | | |

## Moves (MOV)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| MOV-01 FP | Jump | Tap (finger-up) / Space = jump, apex about 2.2 m | game-script-writer | PlayMode + Manual (Remote 5) | Not run | | |
| MOV-02 FP | Double jump | Second tap in air jumps again, only once per airtime | game-script-writer | PlayMode | Not run | | |
| MOV-03 | Jump buffer | Tap with no jumps left just before landing jumps on landing (0.1 s) | game-script-writer | PlayMode | Not run | | |
| MOV-04 | Coyote time | Jump within 0.08 s of leaving ground still works | game-script-writer | PlayMode | Not run | | |
| MOV-05 FP | Slide | Swipe down / Down arrow on ground: box shrinks to 0.8 m for about 0.65 s | game-script-writer | PlayMode + Manual (Remote 5) | Not run | | |
| MOV-06 | Fast drop | Swipe down in air: fast drop, then slide on landing | game-script-writer | PlayMode | Not run | | |
| MOV-07 | Slide cancel | Jump during slide cancels it | game-script-writer | PlayMode | Not run | | |
| MOV-08 FP | Gesture rejects | Sideways or slow drag does nothing | game-script-writer | EditMode + Manual (Remote 5) | Not run | | |
| MOV-09 FP | UI taps | Tapping THROW / PEEL / DROP / pause / menu buttons never also jumps | game-script-writer | Manual (Remote 5) | Not run | | |
| MOV-10 | No jump+slide at once | Slide and jump intents never both active | game-script-writer | PlayMode | Not run | | |

## Scrolling and camera (SCR)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| SCR-01 FP | Scroll | Road and parallax bands scroll smoothly, no gaps or stutter for 5 minutes | game-script-writer | Manual (editor) | Not run | | |
| SCR-02 | Speed curve | Speed follows endless.curves.speed by distance (9 m/s at 0 m, 10.5 at 1000 m) | game-script-writer | PlayMode | Not run | | |
| SCR-03 | Sections | Section changes at 400, 1000, 1800 m ... (readout) | game-script-writer | PlayMode | Not run | | |
| SCR-04 FP | Look-ahead | 16:9 and iPhone 15 aspect both show at least 12.5 m ahead of Gerald | game-script-writer | Manual (editor) | Not run | | |
| SCR-05 FP | No pop-in | Obstacles and pickups never appear on screen, they scroll in | game-script-writer | Manual (editor) | Not run | | |
| SCR-06 | Seed replay | Same debug.forceSeed = same chunk, pickup and pigeon order | game-script-writer | PlayMode | Not run | | |

## Collisions and hitboxes (COL)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| COL-01 FP | Overlay | C toggles outlines: green Gerald, orange obstacles, cyan ground, magenta pickups / pigeons / lids | game-script-writer | Manual (editor) | Not run | | |
| COL-02 | Hurt list | Spilled can, trash pile, chalkboard sign, manhole, delivery rider, clothesline (unless sliding), flying pigeon each cost 1 banana | game-script-writer | PlayMode | Not run | | |
| COL-03 | Pass-through list | Upright can (gives lid), banana, espresso, thrown lid, peels never hurt | game-script-writer | PlayMode | Not run | | |
| COL-04 | One hit per obstacle | Passing through an obstacle costs at most 1 banana | game-script-writer | PlayMode | Not run | | |
| COL-05 | Invisible blockers | Ray sweep along the run path: no collider without a visual | game-script-writer | PlayMode | Not run | | |
| COL-06 | Hitbox vs art | Hurt boxes 5-10% smaller than art, pickups 10-20% larger (when art lands) | art-director / game-script-writer | Manual | Not built | | |
| COL-07 | Cleared obstacles | Lid-cleared obstacle hides and never hurts | game-script-writer | PlayMode | Not run | | |

## Health, hits, mob (HLT, MOB)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| HLT-01 FP | Hit | -1 banana, red flash, slow-down, then blinking with no second hit while blinking | game-script-writer | PlayMode + Manual | Not run | | |
| HLT-02 FP | Game over by hits | 3 hits = game over | game-script-writer | PlayMode | Not run | | |
| HLT-03 | Banana pickup | +1 banana (max 3), +1 peel, +1 currency; at full health still +1 peel | game-script-writer | EditMode + PlayMode | Not run | | |
| MOB-01 FP | Mob bar | Marker slides right after hits, back left while running clean | game-script-writer | Manual (editor) | Not run | | |
| MOB-02 | Regrow late | Regrowth slower late in a run (debug.startDistanceM 6000) | game-script-writer | PlayMode | Not run | | |
| MOB-03 FP | Catch with 2-3 bananas | Mash screen; 12 taps in 3 s = escape with 1 banana, mob knocked back, 1 s invulnerable | game-script-writer | PlayMode + Manual | Not run | | |
| MOB-04 | Mash fail | Not enough taps = game over | game-script-writer | PlayMode | Not run | | |
| MOB-05 | Catch with 1 banana | Game over at once | game-script-writer | EditMode + PlayMode | Not run | | |
| MOB-06 | Peels | PEEL button appears with a peel; the mob keeps its speed until it reaches the peel, on or off screen, then slips (marker turns yellow and moves back); max 2 on the ground | game-script-writer | PlayMode | Not run | | |

## Pickups, tools, espresso, pigeons (TLS)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| TLS-01 FP | Lid pickup | Passing an upright grey can adds trashLid x1 and shows THROW | game-script-writer | PlayMode + Manual | Not run | | |
| TLS-02 FP | Throw | Lid flies right about 11 m and back; THROW hidden while it flies; 3 throws then it breaks | game-script-writer | PlayMode + Manual | Not run | | |
| TLS-03 | Lid clears | Clears cans, piles, signs, riders, clotheslines, flying pigeons; not manholes | game-script-writer | PlayMode | Not run | | |
| TLS-04 | Discard / overflow | DROP discards; 4th lid with 3 stacked = overflow score, no new slot | game-script-writer | EditMode + PlayMode | Not run | | |
| TLS-05 | Rider bell | Bell shows at the right edge before the rider enters | game-script-writer | PlayMode | Not run | | |
| TLS-06 | Pigeons | From 1800 m: marker tracks Gerald's height, flashes on lock, bird flies straight at that height | game-script-writer | PlayMode | Not run | | |
| TLS-07 FP | Espresso | Brown box in the air: about 1 s freeze (Gerald white), then fast + invincible, meter under mob bar, then a short dip | game-script-writer | PlayMode + Manual | Not run | | |

## Run loop and UI (RUN)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| RUN-01 FP | Title | Title screen shows; tap / Space starts the run | game-script-writer | Manual (editor) | Not run | | |
| RUN-02 FP | Pause | Pause freezes everything; Resume continues; Restart starts fresh | game-script-writer | Manual (editor) | Not run | | |
| RUN-03 FP | Game over | Shows distance, best, bananas; best persists after stopping and replaying | game-script-writer | Manual (editor) | Not run | | |
| RUN-04 FP | Retry x10 | 10 retries in a row: no errors, no "[Pool] ... ran dry" warnings | game-script-writer | Manual + PlayMode | Not run | | |
| RUN-05 FP | Safe area | HUD inside the notch area on iPhone 15 (Remote 5 and Device Simulator) | game-script-writer / ui-designer | Manual (Remote 5) | Not run | | |
| RUN-06 | App pause | Leaving the app pauses the run | game-script-writer | Manual (device build) | Not run | | |

## Spawning and fairness (SPN), automated sweeps

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| SPN-01 | Beatability | Bot clears every chunk at min and max section speeds over 200 seeds | algorithm-designer / game-script-writer | Bot sweep | Not built (bot is QA step 5) | | |
| SPN-02 | Grace window | No obstacle or pigeon reaches Gerald inside the post-hit / post-espresso recovery window | game-script-writer | PlayMode | Not run | | |
| SPN-03 | Pickup placement | Pickups only in seams / breathers, spaced by spawn.pickupMinSpacingM | game-script-writer | PlayMode | Not run | | |
| SPN-04 | Pigeon clearance | fairness.pigeonClearanceTime between pigeon and ground obstacle | game-script-writer | PlayMode | Not built (not enforced yet) | | |

## Performance (PRF)

| ID | Element | Check | Owner | Type | Status | Last run | Bug |
|---|---|---|---|---|---|---|---|
| PRF-01 | GC per frame | Profiler: 0 B GC Alloc per frame while running (set debug.showReadout false first; OnGUI allocates) | game-script-writer | Manual (editor) | Not run | | |
| PRF-02 | 60 fps | Busiest chunk holds 60 fps on iPhone 15 | game-script-writer | Manual (device build) | Blocked (no Apple dev account / TestFlight) | | |

## Later (not in first playable)

Revive / second-chance caps (decisions: ad max 1 per run), Crazy Ape chapters and checkpoints, Primate Extreme tracking, save and quit, easter-egg trigger zones, achievements, art / sound / VFX "QA passed" checks.

## Static review notes (2026-12-13, before first Play)

Checked by reading code: builder field names match every [SerializeField]; JSON keys and types match BalanceData; asmdef names (UnityEngine.UI, Unity.TextMeshPro, Unity.InputSystem; tests with UNITY_INCLUDE_TESTS + nunit) are right; EnhancedTouch enabled in OnEnable, disabled in OnDisable; EventSystem uses InputSystemUIInputModule; Active Input Handling is already "Input System Package (New)"; StreamingAssets copy runs in the builder and before every Play; statics reset on play (domain reload is off). Things to watch on the first Play:
1. Never run yet: JsonUtility parsing of balance.json (BOOT-03), sprites under the URP 2D renderer with no 2D light (BOOT-06), GL overlay inside URP (COL-01).
2. Editor only: the mouse plus touch simulation may give the UI two pointers per click, so THROW / PEEL could fire twice. Not a phone issue.
3. The builder calls InputSystemUIInputModule.AssignDefaultActions() in edit mode, which saves runtime-made action objects into the scene. If buttons stop responding after reopening the scene, that line is the suspect.
4. Unity will create missing .meta files (for example Assets/_Project/Tests); commit them after the first open.
5. Decisions A7 wins over the QA brief: upright trash cans are lid pickups (pass-through); spilled cans hurt.
