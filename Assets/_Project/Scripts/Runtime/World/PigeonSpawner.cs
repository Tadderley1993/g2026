using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Starts pigeons in sections with pigeonsEnabled, every [pigeonIntervalMin, pigeonIntervalMax]
    /// seconds of run time (seeded, RunRandom.StreamPigeons), with at most
    /// min(section.maxPigeonsInFlight, fairness.maxPigeonsInFlight) at once (warnings count).
    /// No new pigeon starts during a recovery window (post-hit / post-espresso).
    ///
    /// NOT YET: fairness.pigeonClearanceTime (spacing a pigeon's arrival from ground obstacles).
    /// </summary>
    public sealed class PigeonSpawner : MonoBehaviour
    {
        [SerializeField] private CameraRig cameraRig;
        [Tooltip("Inactive template: Pigeon + bird VisualSlot + marker sprite.")]
        [SerializeField] private Pigeon template;
        [SerializeField] private Transform activeRoot;
        [Tooltip("Clones made at boot. Technical, not tuning.")]
        [SerializeField] private int prewarm = 3;

        private BalanceData _b;
        private Pool<Pigeon> _pool;
        private readonly List<Pigeon> _active = new List<Pigeon>(4);
        private readonly RunRandom _rng = new RunRandom(1, RunRandom.StreamPigeons);
        private float _nextIn = -1f; // < 0 = not scheduled
        private bool _ready;

        public IReadOnlyList<Pigeon> Active => _active;

        private void Awake() => Init();

        public void Init()
        {
            if (_ready) return;
            _b = Balance.Data;
            if (activeRoot == null) activeRoot = transform;
            if (template == null)
            {
                Debug.LogError("[PigeonSpawner] No pigeon template assigned.", this);
                return;
            }
            PigeonConfig cfg = _b.pigeon;
            _pool = ComponentPool.Create(template, activeRoot, 0, p => p.Configure(cfg));
            _pool.Name = "Pigeon";
            _pool.Prewarm(prewarm);
            _ready = true;
        }

        public void ResetRun(int seed)
        {
            Init();
            for (int i = _active.Count - 1; i >= 0; i--) Despawn(i);
            _rng.Reset(seed, RunRandom.StreamPigeons);
            _nextIn = -1f;
        }

        /// <summary>One step. graceActive = inside a recovery window (no new pigeons).</summary>
        public void Tick(float dt, float distance, float runSpeed, float geraldCentreY, bool graceActive)
        {
            if (!_ready) return;
            float right = cameraRig != null ? cameraRig.RightEdgeX : _b.fairness.visibleAheadM;
            float leftLimit = (cameraRig != null ? cameraRig.LeftEdgeX : -10f) - _b.camera.despawnMarginM;

            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Pigeon p = _active[i];
                p.Tick(dt, geraldCentreY, runSpeed, right);
                if (p.IsFlying && p.X + _b.pigeon.hitboxWidth < leftLimit) Despawn(i);
            }

            SectionDef[] sections = _b.endless.sections;
            int idx = EndlessRules.SectionIndexAt(sections, distance);
            if (idx < 0 || !sections[idx].pigeonsEnabled) { _nextIn = -1f; return; }
            SectionDef s = sections[idx];

            if (_nextIn < 0f) _nextIn = _rng.Range(s.pigeonIntervalMin, s.pigeonIntervalMax);
            _nextIn -= dt;
            if (_nextIn > 0f) return;

            int cap = Mathf.Min(s.maxPigeonsInFlight, _b.fairness.maxPigeonsInFlight > 0 ? _b.fairness.maxPigeonsInFlight : int.MaxValue);
            if (graceActive || _active.Count >= cap) return; // try again next frame

            Pigeon np = _pool.Get();
            np.Begin(_b.endless.curves.pigeonTrackingTime.Evaluate(distance), geraldCentreY);
            np.Tick(0f, geraldCentreY, runSpeed, right);
            _active.Add(np);
            _nextIn = _rng.Range(s.pigeonIntervalMin, s.pigeonIntervalMax);
        }

        private void Despawn(int i)
        {
            Pigeon p = _active[i];
            int last = _active.Count - 1;
            _active[i] = _active[last];
            _active.RemoveAt(last);
            _pool.Release(p);
        }
    }
}
