# Game events (for sound, VFX, UI, analytics)

Owner: game-script-writer. Code: `Assets/_Project/Scripts/Runtime/Events/GameEvents.cs` (namespace `Gerald.Events`).
2026-12-13 · first version, Endless greybox (plan steps 0-2).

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

## Live now (steps 0-2)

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
| `Throw` | `Position`, `ItemId`, `Accepted` | Throw pressed. `Accepted = false` until the inventory exists (step 3/4) | Throw whoosh only when `Accepted`; a dry "nothing" click otherwise if wanted |
| `ObstacleSpawned` | `ObstacleId`, `TrackPosition`, `WarningTime` | An obstacle is placed off-screen right | Delivery rider bell when `WarningTime > 0` (marker UI hooks here too) |
| `ChunkSpawned` | `ChunkId`, `SectionIndex`, `TrackPosition` | A chunk is chosen | Debug / run logs only |
| `PauseChanged` | `Paused` | Pause on/off | Duck music, pause loops |

## Declared now, raised in later steps

They exist in code already so you can write and test handlers now (raise them yourself from a test component).

| Event | Payload | Step | When |
|---|---|---|---|
| `Hit` | `Position`, `ObstacleId`, `BananasLeft` | 3 | Obstacle or pigeon hit (Gerald passes through, flashes) |
| `BananasChanged` | `Bananas`, `Max` | 3 | Health changes (HUD) |
| `Pickup` | `Position`, `ItemId` (`banana`, `espresso`, `trashLid`, ...) | 4 | Item collected |
| `Espresso` | `Phase`: `Pause`, `Boost`, `Dip`, `End` | 3 | Chest-beat pause, boost, speed dip, end |
| `PeelDropped` | `Position`, `PeelsLeft` | 3/5 | Peel dropped behind Gerald |
| `MobClose` | `IsClose`, `Gap` | 5 | Mob crosses `mob.closeWarningGap` either way |
| `MobSlipped` | `Position` | 5 | Mob slips on a peel |
| `Caught` | `MashEscape`, `BananasLeft` | 5 | Mob catches Gerald; `MashEscape` = button-mash screen follows |
| `MashTap` | `Taps`, `Required` | 5 | Each tap during the mash |
| `Escaped` | `Success` | 5 | Mash result |
| `PigeonWarning` | `Phase`: `Tracking`, `Locked`, `Launched`; `Height` | next task | Pigeon edge marker phases (A8) |
| `GameOver` | `Distance`, `Bananas`, `Seed` | 5 | Run over |

## Animation states (VisualSlot)

The animator's states are named after `Gerald.Core.VisualState`: `Idle`, `Run`, `Jump`, `DoubleJump`, `Fall`, `FastDrop`, `Slide`, `Hit`, `Caught`, `Throw`. Put an Animator with a controller under Gerald's `Visual` slot, name the states exactly like that, and they play with no code change.

## Asking for a new event

Ask the game-script-writer (status board or handoff log) with the name, when it should fire and what data you need. Don't add events in your own files.
