using Gerald.Config;
using Gerald.Controls;
using Gerald.Core;
using Gerald.Events;
using Gerald.Player;
using Gerald.Rules;
using Gerald.World;
using UnityEngine;

namespace Gerald.RunLoop
{
    public enum RunState
    {
        /// <summary>Start screen: tap to run.</summary>
        Title,
        Running,
        /// <summary>Espresso chest-beat: world frozen for espresso.pauseTime, UI live.</summary>
        EspressoPause,
        /// <summary>Caught: button-mash screen, world frozen.</summary>
        Mash,
        Paused,
        GameOver,
    }

    /// <summary>
    /// The Endless run loop (plan steps 3-5). Owns the pure rule models (HealthModel,
    /// SpeedModel, MobModel, Inventory, MashModel) and steps every world system in a fixed
    /// order, so pausing, the espresso freeze and the mash simply stop calling them; no
    /// Time.timeScale tricks, and the UI keeps running.
    ///
    /// Input: the GestureReader sends intents here; they go to Gerald while running, to the
    /// mash while caught, and start the run on the title screen. UI buttons call the public
    /// methods. Restart is an in-place pooled reset (no scene reload).
    ///
    /// Frame order while running: speed timeline, world scroll + obstacles, Gerald, pickups,
    /// pigeons, lids, hazard hits, mob. Collision is plain rectangle maths on Gerald's box.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public sealed class RunDirector : MonoBehaviour, IPlayerIntentSink, IThrowHandler, IPickupCollector
    {
        public const string BestDistanceKey = "gerald.endless.bestDistanceM";
        public const string BananaWalletKey = "gerald.wallet.bananas";

        [SerializeField] private RunController run;
        [SerializeField] private GeraldController gerald;
        [SerializeField] private ChunkSpawner spawner;
        [SerializeField] private PickupSpawner pickups;
        [SerializeField] private PigeonSpawner pigeons;
        [SerializeField] private LidThrower lids;
        [SerializeField] private MobView mobView;
        [Tooltip("Cosmetic: invulnerability blink interval (s).")]
        [SerializeField] private float blinkInterval = 0.08f;
        [Tooltip("Start-of-run items (store / loadout). Empty for the first playable.")]
        [SerializeField] private LoadoutEntry[] startLoadout = new LoadoutEntry[0];

        private BalanceData _b;
        private RunState _stateBeforePause;
        private float _invulnTimer;
        private float _espressoTimer;
        private float _peelCooldown;
        private float _simTime;
        private float _graceUntilTime;
        private float _blinkClock;
        private bool _wasInvulnerable;
        private bool _mobClose;

        public RunState State { get; private set; } = RunState.Title;
        public HealthModel Health { get; private set; }
        public SpeedModel Speed { get; private set; }
        public MobModel Mob { get; private set; }
        /// <summary>Successful mash escapes this run; each one makes the next mash harder.</summary>
        public int EscapesThisRun { get; private set; }
        public Inventory Inventory { get; private set; }
        public MashModel Mash { get; } = new MashModel();
        public RunController Run => run;
        public int BestDistance { get; private set; }
        public int LastScore { get; private set; }
        public bool LastWasNewBest { get; private set; }
        public int Metres => run != null ? run.Metres : 0;

        public bool IsInvulnerable => _invulnTimer > 0f || (Speed != null && Speed.IsBoosting) || _b.debug.godMode;
        public bool CanThrowNow => State == RunState.Running && HasThrowable;
        public bool CanDropPeelNow => State == RunState.Running && Health.Peels > 0 && Mob.CanDropPeel;

        // ------------------------------------------------------------------
        // Setup
        // ------------------------------------------------------------------

        private void Awake()
        {
            _b = Balance.Data;
            Health = new HealthModel(_b.health, _b.peels);
            Speed = new SpeedModel(_b.hit, _b.espresso);
            Mob = new MobModel(_b.mob, _b.peels);
            Inventory = new Inventory(_b.inventory, _b.lid);
            BestDistance = PlayerPrefs.GetInt(BestDistanceKey, 0);

            if (run != null) run.DrivenExternally = true;
            if (gerald != null)
            {
                gerald.DrivenExternally = true;
                gerald.ThrowHandler = this;
            }
            if (spawner != null && pickups != null) spawner.SeamListener = pickups;
            if (pickups != null) pickups.Collector = this;
            if (mobView != null) mobView.Init(_b.peels.maxPeelsOnGround);
        }

        private void Start()
        {
            State = RunState.Title;
            if (gerald != null)
            {
                gerald.ResetForRun();
                gerald.Hold(VisualState.Idle);
            }
            SyncMobView();
        }

        // ------------------------------------------------------------------
        // Commands (UI buttons, keyboard, tests)
        // ------------------------------------------------------------------

        /// <summary>Start or restart a run in place: every system resets through its pool.</summary>
        public void StartRun()
        {
            Health.Reset();
            Speed.Reset();
            Mob.Reset();
            Inventory.Reset(startLoadout);
            Mash.Cancel();
            EscapesThisRun = 0;
            _invulnTimer = 0f;
            _espressoTimer = 0f;
            _peelCooldown = 0f;
            _simTime = 0f;
            _graceUntilTime = 0f;
            _wasInvulnerable = false;
            _mobClose = false;

            if (lids != null) lids.ResetAll();
            if (gerald != null)
            {
                gerald.ReleaseHold();
                gerald.ResetForRun();
            }

            // Seed first so pickups and pigeons share it; pickups reset before any chunk is placed.
            int seed = _b.debug.forceSeed != 0 ? _b.debug.forceSeed : RunRandom.NewSeed();
            double start = _b.endless.startDistanceM + _b.debug.startDistanceM;
            if (pickups != null) pickups.ResetRun(start, seed);
            if (pigeons != null) pigeons.ResetRun(seed);
            run.StartRun(seed);
            run.SpeedMultiplier = 1f;

            State = RunState.Running;
            GameEvents.Raise(new BananasChangedEvent { Bananas = Health.Bananas, Max = Health.MaxBananas });
            SyncMobView();
        }

        public void Pause()
        {
            if (State != RunState.Running && State != RunState.EspressoPause) return;
            _stateBeforePause = State;
            State = RunState.Paused;
            run.SetPaused(true);
        }

        public void Resume()
        {
            if (State != RunState.Paused) return;
            State = _stateBeforePause;
            run.SetPaused(false);
        }

        /// <summary>Pause menu restart and game-over retry.</summary>
        public void Restart()
        {
            if (State == RunState.Paused) run.SetPaused(false);
            StartRun();
        }

        public void ThrowPressed() => OnIntent(PlayerIntent.Throw);
        public void PeelPressed() => OnIntent(PlayerIntent.DropPeel);

        public void DiscardPressed()
        {
            if (State != RunState.Running || !_b.lid.canDiscard) return;
            if (Inventory.DiscardCurrentThrowable(out string id))
                GameEvents.Raise(new ItemDiscardedEvent { ItemId = id });
        }

        /// <summary>A tap during the mash (the big prompt has no button: taps anywhere count).</summary>
        public void MashTap()
        {
            if (State != RunState.Mash) return;
            MashState s = Mash.Tap();
            GameEvents.Raise(new MashTapEvent { Taps = Mash.Taps, Required = Mash.Required });
            if (s == MashState.Success) EndMash(true);
        }

        public void OnIntent(PlayerIntent intent)
        {
            switch (State)
            {
                case RunState.Title:
                    if (intent == PlayerIntent.Jump) StartRun();
                    break;
                case RunState.Running:
                    if (intent == PlayerIntent.DropPeel) TryDropPeel();
                    else if (gerald != null) gerald.OnIntent(intent);
                    break;
                case RunState.Mash:
                    if (intent == PlayerIntent.Jump) MashTap();
                    break;
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Pause();
        }

        // ------------------------------------------------------------------
        // Frame
        // ------------------------------------------------------------------

        private void Update()
        {
            float dt = Time.deltaTime;
            switch (State)
            {
                case RunState.Running:
                    StepRunning(dt);
                    break;
                case RunState.EspressoPause:
                    _espressoTimer -= dt;
                    if (_espressoTimer <= 0f) BeginBoost();
                    break;
                case RunState.Mash:
                    if (Mash.Tick(dt) == MashState.Fail) EndMash(false);
                    break;
            }
            UpdateBlink(dt);
        }

        /// <summary>One simulation step while running. Public so PlayMode tests and bots can drive it.</summary>
        public void StepRunning(float dt)
        {
            if (State != RunState.Running || dt <= 0f) return;
            _simTime += dt;
            if (_peelCooldown > 0f) _peelCooldown -= dt;
            if (_invulnTimer > 0f) _invulnTimer -= dt;

            // Speed timeline (hit slow-down, espresso boost and dip).
            SpeedPhase before = Speed.Phase;
            SpeedPhase after = Speed.Tick(dt);
            if (before == SpeedPhase.Boost && after != SpeedPhase.Boost) OnBoostEnded();
            if ((before == SpeedPhase.DipHold || before == SpeedPhase.DipRamp) && after == SpeedPhase.Normal)
                GameEvents.Raise(new EspressoEvent { Phase = EspressoPhase.End });
            run.SpeedMultiplier = Speed.Multiplier;

            run.Step(dt);
            gerald.Tick(dt);
            float d = (float)run.Distance;
            Rect g = gerald.HitRect;

            if (pickups != null) pickups.Tick(run.Distance, g);
            if (State != RunState.Running) return; // espresso pause started

            if (pigeons != null) pigeons.Tick(dt, d, run.Speed, gerald.CentreY, _simTime < _graceUntilTime);
            if (lids != null && spawner != null && pigeons != null) lids.Tick(dt, spawner.Active, pigeons.Active);

            CheckHazards(g);
            if (State != RunState.Running) return;

            StepMob(dt, d);
            SyncMobView();
        }

        private void CheckHazards(Rect g)
        {
            if (spawner != null)
            {
                var obstacles = spawner.Active;
                for (int i = 0; i < obstacles.Count; i++)
                {
                    Obstacle o = obstacles[i];
                    if (!o.IsActiveHazard || !o.HitRect.Overlaps(g)) continue;
                    o.IsActiveHazard = false; // one hit per obstacle, even when passed through
                    OnHazard(o.Id, o.Def.damage, new Vector2(o.LocalX, g.center.y));
                    if (State != RunState.Running) return;
                }
            }
            if (pigeons != null)
            {
                var birds = pigeons.Active;
                for (int i = 0; i < birds.Count; i++)
                {
                    Pigeon p = birds[i];
                    if (!p.IsFlying || !p.IsActiveHazard || !p.HitRect.Overlaps(g)) continue;
                    p.IsActiveHazard = false;
                    OnHazard(LidThrower.PigeonId, _b.pigeon.damage, new Vector2(p.X, p.Height));
                    if (State != RunState.Running) return;
                }
            }
        }

        private void OnHazard(string id, int damage, Vector2 pos)
        {
            if (IsInvulnerable) return; // pass-through (post-hit, escape, espresso)

            HitResult r = Health.ApplyObstacleHit(damage);
            GameEvents.Raise(new HitEvent { Position = pos, ObstacleId = id, BananasLeft = Health.Bananas });
            GameEvents.Raise(new BananasChangedEvent { Bananas = Health.Bananas, Max = Health.MaxBananas });
            if (r == HitResult.GameOver)
            {
                gerald.Hold(VisualState.Hit);
                EndRun(false);
                return;
            }

            float d = (float)run.Distance;
            Speed.ApplyHit();
            Mob.OnGeraldHit();
            _invulnTimer = Mathf.Max(_invulnTimer, _b.endless.curves.postHitInvulnTime.Evaluate(d));
            StartGrace(_b.endless.curves.postHitRecoveryTime.Evaluate(d));
            gerald.ShowOverride(VisualState.Hit, _b.hit.slowHoldTime);
        }

        /// <summary>Recovery window: no new obstacle or pigeon may reach Gerald within seconds.</summary>
        private void StartGrace(float seconds)
        {
            if (seconds <= 0f) return;
            _graceUntilTime = Mathf.Max(_graceUntilTime, _simTime + seconds);
            // Track position he reaches in that time at full target speed (an upper bound while slowed).
            if (spawner != null) spawner.SetGrace(run.Distance + seconds * run.TargetSpeed);
        }

        private void StepMob(float dt, float d)
        {
            float regrow = _b.endless.curves.mobRegrowRate.Evaluate(d);
            double geraldBack = run.Distance - _b.player.colliderWidth * 0.5f;
            MobStepResult r = Mob.Step(dt, run.Speed, run.TargetSpeed, Speed.IsRecovered, regrow, geraldBack);
            if (r.Slipped)
                GameEvents.Raise(new MobSlippedEvent { Position = new Vector2((float)(r.SlipTrackPosition - run.Distance), 0f) });

            bool close = Mob.Gap < _b.mob.closeWarningGap;
            if (close != _mobClose)
            {
                _mobClose = close;
                GameEvents.Raise(new MobCloseEvent { IsClose = close, Gap = Mob.Gap });
            }

            if (r.AtCatchGap && !IsInvulnerable) OnCaught();
        }

        // ------------------------------------------------------------------
        // Catch and mash (decisions log "Mob catch escape")
        // ------------------------------------------------------------------

        /// <summary>
        /// Debug only (debug.allowLiveEdit): the mob catches Gerald right now, so the catch and the
        /// button-mash escape can be tested without playing until it happens. Key M or the TEST CATCH button.
        /// </summary>
        public void DebugForceCatch()
        {
            if (_b == null || _b.debug == null || !_b.debug.allowLiveEdit) return;
            if (State != RunState.Running) return;
            Mob.SetGap(0f);
            OnCaught();
        }

        private void OnCaught()
        {
            CatchOutcome outcome = Health.ResolveCatch();
            bool mash = outcome == CatchOutcome.MashEscape;
            GameEvents.Raise(new CaughtEvent { MashEscape = mash, BananasLeft = Health.Bananas });
            gerald.Hold(VisualState.Caught);
            if (!mash)
            {
                EndRun(true);
                return;
            }
            MashSpec spec = MashModel.SpecFor(_b.endless.curves, _b.mob.mash, (float)run.Distance, EscapesThisRun);
            Mash.Begin(spec, _b.mob.mash.decayPerSecond);
            State = RunState.Mash;
        }

        private void EndMash(bool success)
        {
            GameEvents.Raise(new EscapedEvent { Success = success });
            if (!success)
            {
                EndRun(true);
                return;
            }
            EscapesThisRun++;
            Health.ApplyEscapeSuccess();
            GameEvents.Raise(new BananasChangedEvent { Bananas = Health.Bananas, Max = Health.MaxBananas });
            Mob.SetGap(_b.mob.escapeGap);
            _invulnTimer = Mathf.Max(_invulnTimer, _b.mob.mash.successInvulnTime);
            gerald.ReleaseHold();
            State = RunState.Running;
            SyncMobView();
        }

        // ------------------------------------------------------------------
        // Pickups, espresso, peels, throws
        // ------------------------------------------------------------------

        public void OnPickupCollected(PickupType type, Vector2 position)
        {
            switch (type)
            {
                case PickupType.Banana:
                    Health.ApplyBananaPickup();
                    GameEvents.Raise(new PickupEvent { Position = position, ItemId = "banana" });
                    GameEvents.Raise(new BananasChangedEvent { Bananas = Health.Bananas, Max = Health.MaxBananas });
                    break;
                case PickupType.Espresso:
                    GameEvents.Raise(new PickupEvent { Position = position, ItemId = "espresso" });
                    StartEspresso();
                    break;
                case PickupType.LidCan:
                    GameEvents.Raise(new PickupEvent { Position = position, ItemId = Inventory.TrashLidId });
                    if (Inventory.Add(Inventory.TrashLidId) == AddResult.Overflow)
                        GameEvents.Raise(new InventoryOverflowEvent { ItemId = Inventory.TrashLidId, ScoreTotal = Inventory.OverflowScore });
                    break;
            }
        }

        private void StartEspresso()
        {
            if (Speed.IsBoosting)
            {
                // Second espresso mid-boost: refresh the boost, no second chest beat.
                Speed.StartBoost();
                GameEvents.Raise(new EspressoEvent { Phase = EspressoPhase.Boost });
                return;
            }
            _espressoTimer = _b.espresso.pauseTime;
            State = RunState.EspressoPause;
            gerald.Hold(VisualState.EspressoChestBeat);
            GameEvents.Raise(new EspressoEvent { Phase = EspressoPhase.Pause });
            if (_espressoTimer <= 0f) BeginBoost();
        }

        private void BeginBoost()
        {
            State = RunState.Running;
            Speed.StartBoost();
            Mob.PushBackTo(_b.espresso.mobGapOnStart);
            gerald.ReleaseHold();
            gerald.SetEspressoStyle(true);
            GameEvents.Raise(new EspressoEvent { Phase = EspressoPhase.Boost });
        }

        private void OnBoostEnded()
        {
            gerald.SetEspressoStyle(false);
            _invulnTimer = Mathf.Max(_invulnTimer, _b.espresso.postEspressoInvulnTime);
            StartGrace(_b.espresso.postEspressoGraceTime);
            GameEvents.Raise(new EspressoEvent { Phase = EspressoPhase.Dip });
        }

        private void TryDropPeel()
        {
            if (_peelCooldown > 0f || !CanDropPeelNow) return;
            // Lands just behind Gerald's back edge.
            double at = run.Distance - _b.player.colliderWidth;
            if (!Mob.TryDropPeel(at)) return;
            Health.TryUsePeel();
            _peelCooldown = _b.peels.dropCooldown;
            gerald.ShowOverride(VisualState.DropPeel, _b.peels.dropCooldown * 0.5f);
            GameEvents.Raise(new PeelDroppedEvent
            {
                Position = new Vector2(-_b.player.colliderWidth, 0f),
                PeelsLeft = Health.Peels,
            });
        }

        // IThrowHandler (GeraldController.DoThrow calls these)
        public bool HasThrowable => Inventory.HasThrowable && (_b.lid.canThrowWhileInFlight || lids == null || !lids.AnyInFlight);
        public string ItemId => Inventory.CurrentThrowableId;

        public bool TryThrow(Vector2 origin)
        {
            if (!HasThrowable || lids == null) return false;
            if (!Inventory.TryUseThrowable(out ThrowUse use)) return false;
            // Every throwable flies like the lid until the GDD writer's list adds mug / stapler.
            return lids.Launch(use.ItemId, origin.y, use.IsLastUse);
        }

        // ------------------------------------------------------------------
        // Game over
        // ------------------------------------------------------------------

        private void EndRun(bool byMob)
        {
            State = RunState.GameOver;
            run.StopRun();
            int metres = run.Metres;
            LastScore = Mathf.RoundToInt(metres * _b.score.pointsPerMetre) + Inventory.OverflowScore;
            LastWasNewBest = metres > BestDistance;
            if (LastWasNewBest)
            {
                BestDistance = metres;
                PlayerPrefs.SetInt(BestDistanceKey, metres);
            }
            PlayerPrefs.SetInt(BananaWalletKey, PlayerPrefs.GetInt(BananaWalletKey, 0) + Health.BananasCollected);
            PlayerPrefs.Save();

            GameEvents.Raise(new GameOverEvent
            {
                Distance = (float)run.Distance,
                Bananas = Health.Bananas,
                Seed = run.Seed,
                BananasCollected = Health.BananasCollected,
                Score = LastScore,
                NewBest = LastWasNewBest,
                ByMob = byMob,
            });
            if (_b.debug.logRuns)
                Debug.Log("[Run] Game over at " + metres + " m (" + (byMob ? "mob" : "obstacle") + "), seed " + run.Seed +
                          ", bananas collected " + Health.BananasCollected + ", score " + LastScore + ".");
        }

        // ------------------------------------------------------------------
        // Visual helpers
        // ------------------------------------------------------------------

        private void SyncMobView()
        {
            if (mobView != null && run != null)
                mobView.Sync(Mob, run.Distance, -_b.player.colliderWidth * 0.5f);
        }

        private void UpdateBlink(float dt)
        {
            if (gerald == null || gerald.Visual == null) return;
            bool blink = _invulnTimer > 0f && State == RunState.Running && !Speed.IsBoosting;
            if (blink != _wasInvulnerable)
            {
                _wasInvulnerable = blink;
                GameEvents.Raise(new InvulnerableChangedEvent { Invulnerable = blink });
                if (!blink) gerald.Visual.SetVisible(true);
                _blinkClock = 0f;
            }
            if (!blink) return;
            _blinkClock += dt;
            bool on = blinkInterval <= 0f || ((int)(_blinkClock / blinkInterval) & 1) == 0;
            gerald.Visual.SetVisible(on);
        }
    }
}
