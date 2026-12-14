using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>Gets collected pickups (the RunDirector).</summary>
    public interface IPickupCollector
    {
        void OnPickupCollected(PickupType type, Vector2 position);
    }

    /// <summary>
    /// Places bananas, espressos and upright lid cans in the empty road the ChunkSpawner lays
    /// down (ISeamListener), using PickupScheduler (seeded, RunRandom.StreamPickups), moves
    /// them with the world and reports collection.
    /// - Banana: box at pickups.bananaHeightM (collected while running).
    /// - Espresso: box at pickups.airHeightM (needs a jump).
    /// - Lid can: upright can on the ground; auto pick-up when Gerald passes it (any height).
    /// Everything is pooled and pre-warmed in Awake.
    /// </summary>
    public sealed class PickupSpawner : MonoBehaviour, ISeamListener
    {
        [SerializeField] private CameraRig cameraRig;
        [Tooltip("Inactive template: Pickup + VisualSlot child.")]
        [SerializeField] private Pickup template;
        [SerializeField] private Transform activeRoot;
        [Tooltip("Clones per type made at boot. Technical, not tuning.")]
        [SerializeField] private int prewarmPerType = 4;

        [Header("Greybox tints")]
        [SerializeField] private Color bananaTint = new Color(1f, 0.9f, 0.2f);
        [SerializeField] private Color espressoTint = new Color(0.35f, 0.2f, 0.1f);
        [SerializeField] private Color lidCanTint = new Color(0.55f, 0.6f, 0.62f);

        private BalanceData _b;
        private PickupScheduler _scheduler;
        private readonly RunRandom _rng = new RunRandom(1, RunRandom.StreamPickups);
        private readonly Pool<Pickup>[] _pools = new Pool<Pickup>[PickupScheduler.TypeCount];
        private readonly List<Pickup> _active = new List<Pickup>(32);
        private readonly List<PlannedPickup> _planned = new List<PlannedPickup>(8);
        private double _runDistance;
        private bool _ready;

        public IPickupCollector Collector { get; set; }
        public IReadOnlyList<Pickup> Active => _active;

        private void Awake() => Init();

        public void Init()
        {
            if (_ready) return;
            _b = Balance.Data;
            _scheduler = new PickupScheduler(_b.spawn);
            if (activeRoot == null) activeRoot = transform;
            if (template == null)
            {
                Debug.LogError("[PickupSpawner] No pickup template assigned.", this);
                return;
            }
            PickupsConfig p = _b.pickups;
            for (int t = 0; t < PickupScheduler.TypeCount; t++)
            {
                var type = (PickupType)t;
                Vector2 size;
                float y;
                Color tint;
                switch (type)
                {
                    case PickupType.Banana: size = new Vector2(p.pickupSizeM, p.pickupSizeM); y = p.bananaHeightM; tint = bananaTint; break;
                    case PickupType.Espresso: size = new Vector2(p.pickupSizeM, p.pickupSizeM); y = p.airHeightM; tint = espressoTint; break;
                    default: size = new Vector2(p.lidCanWidthM, p.lidCanHeightM); y = p.lidCanHeightM * 0.5f; tint = lidCanTint; break;
                }
                var pool = ComponentPool.Create(template, activeRoot, 0, c => c.Configure(type, size, y, tint));
                pool.Name = "Pickup_" + type;
                pool.Prewarm(prewarmPerType);
                _pools[t] = pool;
            }
            _ready = true;
        }

        /// <summary>Clears the road and re-seeds. Call before the ChunkSpawner places anything.</summary>
        public void ResetRun(double startDistance, int seed)
        {
            Init();
            for (int i = _active.Count - 1; i >= 0; i--) Despawn(i);
            _rng.Reset(seed, RunRandom.StreamPickups);
            SectionDef[] sections = _b.endless.sections;
            int idx = EndlessRules.SectionIndexAt(sections, (float)startDistance);
            _scheduler.Reset(_rng, startDistance, idx >= 0 ? sections[idx] : null);
            _runDistance = startDistance;
        }

        void ISeamListener.OnSeam(double startTrack, double endTrack, SectionDef section)
        {
            if (!_ready) return;
            float size = Mathf.Max(_b.pickups.pickupSizeM, _b.pickups.lidCanWidthM);
            _scheduler.PlanSeam(startTrack, endTrack, section, _b.fairness.horizontalBufferM, size, _planned);
            for (int i = 0; i < _planned.Count; i++)
            {
                Pickup p = _pools[(int)_planned[i].Type].Get();
                p.Place(_planned[i].TrackPosition, _runDistance);
                _active.Add(p);
            }
        }

        /// <summary>Scroll, collect against Gerald's box, despawn off-screen ones.</summary>
        public void Tick(double runDistance, Rect gerald)
        {
            _runDistance = runDistance;
            float leftLimit = (cameraRig != null ? cameraRig.LeftEdgeX : -10f) - _b.camera.despawnMarginM;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Pickup p = _active[i];
                p.Tick(runDistance);
                Rect r = p.Rect;
                bool got = p.Type == PickupType.LidCan
                    ? r.xMin < gerald.xMax && r.xMax > gerald.xMin   // passing it is enough
                    : r.Overlaps(gerald);
                if (got)
                {
                    Vector2 pos = p.Position;
                    PickupType type = p.Type;
                    Despawn(i);
                    Collector?.OnPickupCollected(type, pos);
                    continue;
                }
                if (r.xMax < leftLimit) Despawn(i);
            }
        }

        private void Despawn(int i)
        {
            Pickup p = _active[i];
            int last = _active.Count - 1;
            _active[i] = _active[last];
            _active.RemoveAt(last);
            _pools[(int)p.Type].Release(p);
        }
    }
}
