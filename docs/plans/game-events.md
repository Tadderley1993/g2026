# Game events (for sound, VFX, UI, analytics)

Owner: game-script-writer. Code: `Assets/_Project/Scripts/Runtime/Events/GameEvents.cs` (namespace `Gerald.Events`).
2026-12-13 · first version, Endless greybox (plan steps 0-2).
2026-12-13 · steps 3-5: health, mob, items, pigeons, espresso, run loop. All declared events now fire; new: `ObstacleWarning`, `ThrowableCleared`, `ThrowableReturned`, `ItemDiscarded`, `InventoryOverflow`, `InvulnerableChanged`; `GameOver` payload extended.

## How to hook in

Each subscriber is its own component in its own file, so sound and VFX never edit gameplay code. Subscribe in `OnEnable`, unsubscribe in `OnDisable`:

```csharp
using Gerald.Events;
using UnityEngine;

public sealed class JumpSounds : MonoBehaviour
{
    void OnEnable()  => GameEvents.Jumped += OnJumped;
    void OnDisable() => GameEvents.Jumped -= OnJumped;
    void OnJumped(JumpedEvent e) { /* play sound at e.Position */ }
}
```

- Payloads are structs, so raising an event allocates nothing. Handlers should also avoid allocating (pool audio sources and particle systems).
- Positions are world space in metres. Gerald's feet are at x = 0, ground top at y = 0; the world scrolls left past him.
- Ids (`ObstacleId`, `ItemId`, `ChunkId`) are the exact ids from `config/balance.json`.
- A sound and its effect should fire from the same event, so they always line up.

## Live now (steps 0-5, Endless greybox)

| Event | Payload | When it fires | Suggested sound / VFX |
|---|---|---|---|
| `RunStarted` | `Seed`, `StartDistance` | Run starts or restarts (no scene reload) | Music start, whistle, mob roar |
| `SectionStarted` | `Index`, `Id` (e.g. `warmUp`, `rushHour`), `Distance` | Gerald enters a new endless section | Music intensity step, ambience change |
| `DistanceMilestone` | `Metres` | Every `endless.milestoneEveryM` m (placeholder 500) | Gerald milestone line (C8), small sting |
| `Jumped` | `Position` | Ground jump | Grunt, push-off dust |
| `DoubleJumped` | `Position` | Air jump | Higher grunt, air puff |
| `Landed` | `Position`, `FallSpeed` (m/s), `FromFastDrop` | Feet touch the ground | Thud scaled by `FallSpeed`; bigger slam if `FromFastDrop` |
| `SlideStarted` | `Position`, `FromFastDrop` | Slide begins (from a swipe, or after a fast drop) | Scrape loop start, dust trail |
| `SlideEnded` | `Position` | Slide finishes or a jump cancels it | Scrape loop stop |
| `FastDropStarted` | `Position` | Swipe down in the air | Whoosh down |
| `Throw` | `Position`, `ItemId`, `Accepted` | Throw pressed. `Accepted` = a lid actually left his hand | Throw whoosh when `Accepted`; dry click otherwise if wanted |
| `ThrowableCleared` | `Position`, `ItemId`, `TargetId` (obstacle id or `pigeon`) | A thrown lid knocks out an obstacle or a flying pigeon | Clang, debris puff / feathers |
| `ThrowableReturned` | `Position`, `ItemId`, `Destroyed` | Lid comes back. `Destroyed` = that was its 3rd throw, it breaks | Catch slap; crunch + bits when `Destroyed` |
| `ItemDiscarded` | `ItemId` | Player pressed DROP on the current throwable | Lid clatter |
| `InventoryOverflow` | `ItemId`, `ScoreTotal` | Pickup with no room in the 3 slots (counts toward run-end score) | Small "+score" ping |
| `ObstacleSpawned` | `ObstacleId`, `TrackPosition`, `WarningTime` | An obstacle is placed off-screen right | Debug / logs |
| `ObstacleWarning` | `ObstacleId`, `Height`, `LeadTime` | A delivery rider's bell marker appears at the right edge (`warningTime` before it enters) | Bike bell ring |
| `ChunkSpawned` | `ChunkId`, `SectionIndex`, `TrackPosition` | A chunk is chosen | Debug / run logs only |
| `Hit` | `Position`, `ObstacleId` (or `pigeon`), `BananasLeft` | Obstacle or pigeon hit that cost bananas (not fired while invulnerable) | Oof, impact flash, banana pop |
| `BananasChanged` | `Bananas`, `Max` | Health changes (hit, pickup, escape, run start) | HUD banana bounce |
| `InvulnerableChanged` | `Invulnerable` | Post-hit / post-escape / post-espresso blinking starts or stops | Shimmer loop on/off |
| `Pickup` | `Position`, `ItemId` (`banana`, `espresso`, `trashLid`) | Item collected (`trashLid` = passing an upright can) | Banana munch, espresso slurp, lid lift |
| `Espresso` | `Phase`: `Pause`, `Boost`, `Dip`, `End` | `Pause` = world frozen ~1 s for the chest beat; `Boost` = upright fast run, invincible; `Dip` = boost over, slow dip; `End` = back to normal speed | Chest-beat drum + slurp, boost whoosh loop, wind-down, normal |
| `PeelDropped` | `Position`, `PeelsLeft` | Peel dropped behind Gerald | Squelch |
| `MobSlipped` | `Position` (x relative to Gerald) | Mob reaches a peel | Crowd yelp, thud pile-up |
| `MobClose` | `IsClose`, `Gap` | Mob crosses `mob.closeWarningGap` either way | Crowd swell, "mob getting close" line (C8) |
| `Caught` | `MashEscape`, `BananasLeft` | Mob reaches Gerald. `MashEscape` = he has at least `health.mashEscapeMinBananasAtCatch` (2) bananas, the mash screen follows; otherwise game over follows | Grab sound, crowd roar |
| `MashTap` | `Taps`, `Required` | Each tap during the mash | Struggle grunt, rising pitch |
| `Escaped` | `Success` | Mash result. Success: bananas set to 1, mob knocked back, brief invulnerability | Shove + crowd tumble / defeat sting |
| `PigeonWarning` | `Phase`: `Tracking`, `Locked`, `Launched`; `Height` | Edge marker appears and follows Gerald's height, locks (flashes), pigeon flies | Coo / warning beep loop, lock beep, flap whoosh |
| `GameOver` | `Distance`, `Bananas`, `Seed`, `BananasCollected`, `Score`, `NewBest`, `ByMob` | Run over (last banana to a hit, failed mash, or caught with 1) | Game-over sting, Gerald's deadpan line |
| `PauseChanged` | `Paused` | Pause menu on/off (not the espresso freeze or mash) | Duck music, pause loops |

The espresso freeze and the mash stop the world without `PauseChanged` and without touching `Time.timeScale`: the UI, audio and VFX keep running. If a loop should stop during the chest beat, use `Espresso` `Pause` / `Boost`.

## Asking for a new event

Ask the game-script-writer (status board or handoff log) with the name, when it should fire and what data you need. Don't add events in your own files.
