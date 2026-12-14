using System;
using UnityEngine;

namespace Gerald.Events
{
    // ------------------------------------------------------------------------
    // Payloads. All structs: raising an event allocates nothing.
    // Strings in payloads point at config strings that already exist (no new strings).
    // The full list with "live since" status is in docs/plans/game-events.md.
    // ------------------------------------------------------------------------

    /// <summary>A run began (first start or restart).</summary>
    public struct RunStartedEvent { public int Seed; public float StartDistance; }

    /// <summary>Gerald entered an endless section (difficulty step).</summary>
    public struct SectionStartedEvent { public int Index; public string Id; public float Distance; }

    /// <summary>Every endless.milestoneEveryM metres.</summary>
    public struct DistanceMilestoneEvent { public int Metres; }

    /// <summary>Ground jump. Position is Gerald's feet.</summary>
    public struct JumpedEvent { public Vector2 Position; }

    /// <summary>Air (second) jump.</summary>
    public struct DoubleJumpedEvent { public Vector2 Position; }

    /// <summary>Feet touched the ground. FallSpeed is m/s downward at impact (for dust size / thud volume).</summary>
    public struct LandedEvent { public Vector2 Position; public float FallSpeed; public bool FromFastDrop; }

    /// <summary>Slide began. FromFastDrop = he slammed down from the air into it.</summary>
    public struct SlideStartedEvent { public Vector2 Position; public bool FromFastDrop; }

    public struct SlideEndedEvent { public Vector2 Position; }

    /// <summary>Swipe down in the air: Gerald drops fast toward the ground.</summary>
    public struct FastDropStartedEvent { public Vector2 Position; }

    /// <summary>Throw button / F pressed. Accepted = Gerald had something to throw and threw it.</summary>
    public struct ThrowEvent { public Vector2 Position; public string ItemId; public bool Accepted; }

    /// <summary>An obstacle left the pool and was placed ahead (for warning markers, e.g. rider bell).</summary>
    public struct ObstacleSpawnedEvent { public string ObstacleId; public float TrackPosition; public float WarningTime; }

    /// <summary>A chunk was chosen. Useful for run logs and debugging seeds.</summary>
    public struct ChunkSpawnedEvent { public string ChunkId; public int SectionIndex; public float TrackPosition; }

    // ---- Steps 3-5: health, items, mob, run loop ----

    /// <summary>Step 3. Obstacle or pigeon hit.</summary>
    public struct HitEvent { public Vector2 Position; public string ObstacleId; public int BananasLeft; }

    /// <summary>Step 3. Bananas changed (HUD).</summary>
    public struct BananasChangedEvent { public int Bananas; public int Max; }

    /// <summary>Step 4. Something picked up (banana, espresso, trashLid ...).</summary>
    public struct PickupEvent { public Vector2 Position; public string ItemId; }

    /// <summary>Step 5. Mob gap changed bands (close warning on/off).</summary>
    public struct MobCloseEvent { public bool IsClose; public float Gap; }

    /// <summary>Step 5. Mob caught Gerald. MashEscape = he gets the button-mash.</summary>
    public struct CaughtEvent { public bool MashEscape; public int BananasLeft; }

    /// <summary>Step 5. One mash tap during the escape.</summary>
    public struct MashTapEvent { public int Taps; public int Required; }

    /// <summary>Step 5. Mash result.</summary>
    public struct EscapedEvent { public bool Success; }

    /// <summary>Step 3/5. Peel dropped behind Gerald.</summary>
    public struct PeelDroppedEvent { public Vector2 Position; public int PeelsLeft; }

    /// <summary>Step 5. Mob slipped on a peel.</summary>
    public struct MobSlippedEvent { public Vector2 Position; }

    /// <summary>Step 3. Espresso phases: Pause (chest beat), Boost, Dip, End.</summary>
    public struct EspressoEvent { public EspressoPhase Phase; }

    public enum EspressoPhase { Pause, Boost, Dip, End }

    /// <summary>Pigeon warning marker phases (Tracking, Locked) and launch.</summary>
    public struct PigeonWarningEvent { public PigeonPhase Phase; public float Height; }

    public enum PigeonPhase { Tracking, Locked, Launched }

    /// <summary>Run over. Bananas = health left (0 or the count at a failed catch); BananasCollected = currency this run.</summary>
    public struct GameOverEvent
    {
        public float Distance; public int Bananas; public int Seed;
        public int BananasCollected; public int Score; public bool NewBest; public bool ByMob;
    }

    /// <summary>A moving obstacle's edge warning appeared (delivery rider bell). Height = marker centre.</summary>
    public struct ObstacleWarningEvent { public string ObstacleId; public float Height; public float LeadTime; }

    /// <summary>A thrown item knocked out an obstacle or a pigeon. TargetId = obstacle id or "pigeon".</summary>
    public struct ThrowableClearedEvent { public Vector2 Position; public string ItemId; public string TargetId; }

    /// <summary>A boomerang throwable came back. Destroyed = that was its last throw (lid breaks).</summary>
    public struct ThrowableReturnedEvent { public Vector2 Position; public string ItemId; public bool Destroyed; }

    /// <summary>Player dropped the current throwable from the inventory.</summary>
    public struct ItemDiscardedEvent { public string ItemId; }

    /// <summary>Pickup that found no room in the inventory (counts for run-end score).</summary>
    public struct InventoryOverflowEvent { public string ItemId; public int ScoreTotal; }

    /// <summary>Gerald became invulnerable (post-hit, escape, espresso end) or stopped being.</summary>
    public struct InvulnerableChangedEvent { public bool Invulnerable; }

    /// <summary>Paused / resumed (menus, espresso freeze).</summary>
    public struct PauseChangedEvent { public bool Paused; }

    /// <summary>
    /// The game event hub. Gameplay raises; sound, VFX, UI, analytics subscribe in their
    /// own components. Static C# events with struct payloads: Action&lt;T&gt; with a
    /// struct T never boxes, so raising is allocation-free.
    ///
    /// Subscribe in OnEnable, unsubscribe in OnDisable.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<RunStartedEvent> RunStarted;
        public static event Action<SectionStartedEvent> SectionStarted;
        public static event Action<DistanceMilestoneEvent> DistanceMilestone;
        public static event Action<JumpedEvent> Jumped;
        public static event Action<DoubleJumpedEvent> DoubleJumped;
        public static event Action<LandedEvent> Landed;
        public static event Action<SlideStartedEvent> SlideStarted;
        public static event Action<SlideEndedEvent> SlideEnded;
        public static event Action<FastDropStartedEvent> FastDropStarted;
        public static event Action<ThrowEvent> Throw;
        public static event Action<ObstacleSpawnedEvent> ObstacleSpawned;
        public static event Action<ChunkSpawnedEvent> ChunkSpawned;
        public static event Action<HitEvent> Hit;
        public static event Action<BananasChangedEvent> BananasChanged;
        public static event Action<PickupEvent> Pickup;
        public static event Action<MobCloseEvent> MobClose;
        public static event Action<CaughtEvent> Caught;
        public static event Action<MashTapEvent> MashTap;
        public static event Action<EscapedEvent> Escaped;
        public static event Action<PeelDroppedEvent> PeelDropped;
        public static event Action<MobSlippedEvent> MobSlipped;
        public static event Action<EspressoEvent> Espresso;
        public static event Action<PigeonWarningEvent> PigeonWarning;
        public static event Action<GameOverEvent> GameOver;
        public static event Action<PauseChangedEvent> PauseChanged;
        public static event Action<ObstacleWarningEvent> ObstacleWarning;
        public static event Action<ThrowableClearedEvent> ThrowableCleared;
        public static event Action<ThrowableReturnedEvent> ThrowableReturned;
        public static event Action<ItemDiscardedEvent> ItemDiscarded;
        public static event Action<InventoryOverflowEvent> InventoryOverflow;
        public static event Action<InvulnerableChangedEvent> InvulnerableChanged;

        public static void Raise(in RunStartedEvent e) => RunStarted?.Invoke(e);
        public static void Raise(in SectionStartedEvent e) => SectionStarted?.Invoke(e);
        public static void Raise(in DistanceMilestoneEvent e) => DistanceMilestone?.Invoke(e);
        public static void Raise(in JumpedEvent e) => Jumped?.Invoke(e);
        public static void Raise(in DoubleJumpedEvent e) => DoubleJumped?.Invoke(e);
        public static void Raise(in LandedEvent e) => Landed?.Invoke(e);
        public static void Raise(in SlideStartedEvent e) => SlideStarted?.Invoke(e);
        public static void Raise(in SlideEndedEvent e) => SlideEnded?.Invoke(e);
        public static void Raise(in FastDropStartedEvent e) => FastDropStarted?.Invoke(e);
        public static void Raise(in ThrowEvent e) => Throw?.Invoke(e);
        public static void Raise(in ObstacleSpawnedEvent e) => ObstacleSpawned?.Invoke(e);
        public static void Raise(in ChunkSpawnedEvent e) => ChunkSpawned?.Invoke(e);
        public static void Raise(in HitEvent e) => Hit?.Invoke(e);
        public static void Raise(in BananasChangedEvent e) => BananasChanged?.Invoke(e);
        public static void Raise(in PickupEvent e) => Pickup?.Invoke(e);
        public static void Raise(in MobCloseEvent e) => MobClose?.Invoke(e);
        public static void Raise(in CaughtEvent e) => Caught?.Invoke(e);
        public static void Raise(in MashTapEvent e) => MashTap?.Invoke(e);
        public static void Raise(in EscapedEvent e) => Escaped?.Invoke(e);
        public static void Raise(in PeelDroppedEvent e) => PeelDropped?.Invoke(e);
        public static void Raise(in MobSlippedEvent e) => MobSlipped?.Invoke(e);
        public static void Raise(in EspressoEvent e) => Espresso?.Invoke(e);
        public static void Raise(in PigeonWarningEvent e) => PigeonWarning?.Invoke(e);
        public static void Raise(in GameOverEvent e) => GameOver?.Invoke(e);
        public static void Raise(in PauseChangedEvent e) => PauseChanged?.Invoke(e);
        public static void Raise(in ObstacleWarningEvent e) => ObstacleWarning?.Invoke(e);
        public static void Raise(in ThrowableClearedEvent e) => ThrowableCleared?.Invoke(e);
        public static void Raise(in ThrowableReturnedEvent e) => ThrowableReturned?.Invoke(e);
        public static void Raise(in ItemDiscardedEvent e) => ItemDiscarded?.Invoke(e);
        public static void Raise(in InventoryOverflowEvent e) => InventoryOverflow?.Invoke(e);
        public static void Raise(in InvulnerableChangedEvent e) => InvulnerableChanged?.Invoke(e);

        /// <summary>
        /// Drops every subscriber. Runs automatically at play start (domain reload may be
        /// off) and is handy in tests.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ClearAll()
        {
            RunStarted = null; SectionStarted = null; DistanceMilestone = null;
            Jumped = null; DoubleJumped = null; Landed = null;
            SlideStarted = null; SlideEnded = null; FastDropStarted = null;
            Throw = null; ObstacleSpawned = null; ChunkSpawned = null;
            Hit = null; BananasChanged = null; Pickup = null;
            MobClose = null; Caught = null; MashTap = null; Escaped = null;
            PeelDropped = null; MobSlipped = null; Espresso = null;
            PigeonWarning = null; GameOver = null; PauseChanged = null;
            ObstacleWarning = null; ThrowableCleared = null; ThrowableReturned = null;
            ItemDiscarded = null; InventoryOverflow = null; InvulnerableChanged = null;
        }
    }
}
