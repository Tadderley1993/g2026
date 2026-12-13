using Gerald.Config;
using Gerald.Core;
using Gerald.Events;
using Gerald.Player;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Endless run loop: Gerald stays at x = 0 and the run distance grows; the spawner
    /// and parallax bands turn distance into scrolling. Speed follows
    /// endless.curves.speed by distance, times SpeedMultiplier (the hook for hit
    /// slow-downs and espresso in step 3).
    ///
    /// Distance is a double so placement stays exact on very long runs.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class RunController : MonoBehaviour
    {
        [SerializeField] private ChunkSpawner spawner;
        [SerializeField] private GeraldController gerald;
        [SerializeField] private bool startOnPlay = true;
        [Tooltip("On: the RunDirector calls Step itself (pause, espresso freeze, mash). Off: steps in Update.")]
        [SerializeField] private bool drivenExternally;

        private BalanceData _b;
        private double _nextMilestone;

        public bool IsRunning { get; private set; }
        public bool IsPaused { get; private set; }
        public double Distance { get; private set; }
        /// <summary>Current speed in m/s (target x multiplier).</summary>
        public float Speed { get; private set; }
        public float TargetSpeed { get; private set; }
        public int SectionIndex { get; private set; } = -1;
        public int Seed { get; private set; }

        /// <summary>Hits and espresso scale the target speed through this (set by the RunDirector).</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>Whole metres run (distance counter).</summary>
        public int Metres => (int)Distance;

        private void Awake() => _b = Balance.Data;

        private void Start()
        {
            if (startOnPlay) StartRun();
        }

        /// <summary>
        /// Start or restart in place (no scene reload). seed 0 = debug.forceSeed if set,
        /// otherwise a new random seed.
        /// </summary>
        public void StartRun(int seed = 0)
        {
            if (seed == 0) seed = _b.debug.forceSeed != 0 ? _b.debug.forceSeed : RunRandom.NewSeed();
            Seed = seed;
            Distance = _b.endless.startDistanceM + _b.debug.startDistanceM;
            SpeedMultiplier = 1f;
            SectionIndex = -1;
            float every = _b.endless.milestoneEveryM;
            _nextMilestone = every > 0f ? (System.Math.Floor(Distance / every) + 1) * every : double.MaxValue;

            if (gerald != null) gerald.ResetForRun();
            if (spawner != null) spawner.ResetRun(Distance, seed);

            IsRunning = true;
            SetPaused(false);
            UpdateSection();
            GameEvents.Raise(new RunStartedEvent { Seed = seed, StartDistance = (float)Distance });
            Debug.Log("[Run] Started endless run, seed " + seed + " at " + Distance + " m.");
        }

        /// <summary>Stops the world (game over). Gerald's controller keeps its own state.</summary>
        public void StopRun() => IsRunning = false;

        public void SetPaused(bool paused)
        {
            if (IsPaused == paused) return;
            IsPaused = paused;
            GameEvents.Raise(new PauseChangedEvent { Paused = paused });
        }

        public bool DrivenExternally { get => drivenExternally; set => drivenExternally = value; }

        private void Update()
        {
            if (drivenExternally || !IsRunning || IsPaused) return;
            Step(Time.deltaTime);
        }

        /// <summary>Advance by dt seconds. Public so tests and bots can step it.</summary>
        public void Step(float dt)
        {
            TargetSpeed = EndlessRules.TargetSpeed(_b, (float)Distance);
            Speed = TargetSpeed * SpeedMultiplier;
            Distance += Speed * dt;

            UpdateSection();
            while (Distance >= _nextMilestone)
            {
                GameEvents.Raise(new DistanceMilestoneEvent { Metres = (int)_nextMilestone });
                _nextMilestone += _b.endless.milestoneEveryM;
            }

            if (spawner != null) spawner.Tick(Distance, dt, Speed);
        }

        private void UpdateSection()
        {
            SectionDef[] sections = _b.endless.sections;
            int idx = EndlessRules.SectionIndexAt(sections, (float)Distance);
            if (idx == SectionIndex || idx < 0) return;
            SectionIndex = idx;
            GameEvents.Raise(new SectionStartedEvent { Index = idx, Id = sections[idx].id, Distance = (float)Distance });
        }
    }
}
