using System;
using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;
using Gerald.Events;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Told about every stretch of empty road the spawner lays down (seams between chunks
    /// and breather chunks), so pickups can go there without overlapping obstacles.
    /// </summary>
    public interface ISeamListener
    {
        void OnSeam(double startTrack, double endTrack, SectionDef section);
    }

    /// <summary>
    /// Endless chunk spawner. Chunk layouts (obstacle order + gaps in seconds), tiers and
    /// distance gates come from balance.json "chunks"; section weights, gapScale and seam
    /// gaps from "endless.sections". The algorithm-designer authors chunks there and
    /// tools/balance/fairness.py checks them, so the layouts have one home.
    ///
    /// Placement works on a track cursor (metres along the road). Gaps in seconds turn
    /// into metres with the target speed at the cursor, so the same seed always gives the
    /// same layout whatever the frame rate. Everything is pooled per obstacle id and
    /// pre-warmed in Awake: nothing is created or destroyed mid-run.
    /// </summary>
    public sealed class ChunkSpawner : MonoBehaviour
    {
        [Serializable]
        public struct TemplateOverride
        {
            [Tooltip("balance.json obstacle id, e.g. deliveryRider.")]
            public string obstacleId;
            [Tooltip("Inactive template with an Obstacle subclass (behaviour hook).")]
            public Obstacle template;
        }

        [Serializable]
        public struct TintOverride
        {
            public string obstacleId;
            public Color tint;
        }

        [SerializeField] private CameraRig cameraRig;
        [Tooltip("Inactive generic obstacle template (BoxCollider2D + Obstacle + VisualSlot child).")]
        [SerializeField] private Obstacle genericTemplate;
        [SerializeField] private TemplateOverride[] templateOverrides = new TemplateOverride[0];
        [SerializeField] private Transform activeRoot;
        [Tooltip("Clones made per obstacle id at boot. Technical, not tuning: raise if the pool warns.")]
        [SerializeField] private int prewarmPerObstacle = 6;

        [Header("Greybox tints")]
        [Tooltip("Keep away from the sidewalk's orange (day) and dark maroon (night).")]
        [SerializeField] private Color jumpTint = new Color(0.1f, 0.8f, 0.9f);
        [SerializeField] private Color slideTint = new Color(0.6f, 0.35f, 0.85f);
        [SerializeField] private TintOverride[] tintOverrides = new TintOverride[0];

        private BalanceData _b;
        private ChunkPicker _picker;
        private readonly RunRandom _rng = new RunRandom(1);
        private readonly Dictionary<string, Pool<Obstacle>> _pools = new Dictionary<string, Pool<Obstacle>>(16);
        private readonly List<Obstacle> _active = new List<Obstacle>(64);
        private double _cursor;
        private double _graceUntil;
        private bool _ready;

        /// <summary>Gets every empty stretch (PickupSpawner). Optional.</summary>
        public ISeamListener SeamListener { get; set; }

        public IReadOnlyList<Obstacle> Active => _active;
        public double Cursor => _cursor;
        public ChunkPicker Picker => _picker;

        private void Awake() => Init();

        /// <summary>Builds the picker and pre-warms one pool per obstacle id. Safe to call twice.</summary>
        public void Init()
        {
            if (_ready) return;
            _b = Balance.Data;
            _picker = new ChunkPicker(_b.chunks, _b.spawn);
            if (activeRoot == null) activeRoot = transform;

            for (int i = 0; i < _b.obstacles.Length; i++)
            {
                ObstacleDef def = _b.obstacles[i];
                if (def == null || string.IsNullOrEmpty(def.id) || _pools.ContainsKey(def.id)) continue;
                Obstacle template = TemplateFor(def.id);
                if (template == null)
                {
                    Debug.LogError("[ChunkSpawner] No obstacle template assigned.", this);
                    return;
                }
                Color tint = TintFor(def);
                ObstacleDef captured = def;
                var pool = ComponentPool.Create(template, activeRoot, 0, o => o.Configure(captured, tint));
                pool.Name = "Obstacle_" + def.id;
                pool.Prewarm(prewarmPerObstacle);
                _pools.Add(def.id, pool);
            }
            _ready = true;
        }

        /// <summary>Clears the road and starts placing from startDistance with a new seed.</summary>
        public void ResetRun(double startDistance, int seed)
        {
            Init();
            for (int i = _active.Count - 1; i >= 0; i--) Despawn(i);
            _picker.Reset();
            _rng.Reset(seed, RunRandom.StreamChunks);
            _graceUntil = 0;
            // First chunk starts just past the right screen edge (plus its seam gap).
            _cursor = startDistance + SpawnAheadM();
        }

        /// <summary>
        /// Recovery window (post-hit, post-espresso): no obstacle placed from now on may sit
        /// before this track position. Obstacles already placed are covered by invulnerability.
        /// </summary>
        public void SetGrace(double untilTrackPosition)
        {
            if (untilTrackPosition > _graceUntil) _graceUntil = untilTrackPosition;
        }

        /// <summary>Called by RunController after it advances the distance. runSpeed = Gerald's actual speed.</summary>
        public void Tick(double runDistance, float dt, float runSpeed)
        {
            if (!_ready) return;

            double horizon = runDistance + SpawnAheadM();
            int guard = 0;
            while (_cursor < horizon && guard++ < 8) PlaceNextChunk(runDistance);

            float leftLimit = (cameraRig != null ? cameraRig.LeftEdgeX : -10f) - _b.camera.despawnMarginM;
            var ctx = new ObstacleTickContext
            {
                Dt = dt,
                RunDistance = runDistance,
                RunSpeed = runSpeed,
                RightEdgeX = cameraRig != null ? cameraRig.RightEdgeX : _b.fairness.visibleAheadM,
            };
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Obstacle o = _active[i];
                o.Tick(ctx);
                if (o.BackEdgeX < leftLimit) Despawn(i);
            }
        }

        private float SpawnAheadM()
        {
            float right = cameraRig != null ? cameraRig.RightEdgeX : _b.fairness.visibleAheadM;
            return right + _b.camera.spawnMarginM;
        }

        private void PlaceNextChunk(double runDistance)
        {
            SectionDef[] sections = _b.endless.sections;
            int sIdx = EndlessRules.SectionIndexAt(sections, (float)_cursor);
            if (sIdx < 0) { _cursor = double.MaxValue; return; } // no sections: validator already logged
            SectionDef section = sections[sIdx];

            ChunkDef chunk = _picker.Pick(section, (float)_cursor, _rng);

            // Seam gap (seconds) between chunks, not scaled by gapScale (balance "spawn" doc).
            double seamStart = _cursor;
            float seam = _rng.Range(section.seamGapMin, section.seamGapMax);
            _cursor += seam * SpeedAt(_cursor);
            // Recovery window after a hit / espresso: push the next chunk past it.
            if (_cursor < _graceUntil) _cursor = _graceUntil;

            if (chunk != null && chunk.obstacles.Length == 0)
            {
                // Breather: empty road for breatherChunkLengthTime.
                _cursor += _b.endless.breatherChunkLengthTime * SpeedAt(_cursor);
            }
            SeamListener?.OnSeam(seamStart, _cursor, section);

            if (chunk == null) return;
            GameEvents.Raise(new ChunkSpawnedEvent { ChunkId = chunk.id, SectionIndex = sIdx, TrackPosition = (float)_cursor });
            if (chunk.obstacles.Length == 0) return;

            for (int i = 0; i < chunk.obstacles.Length; i++)
            {
                ChunkObstacle co = chunk.obstacles[i];
                if (!_pools.TryGetValue(co.obstacleId, out Pool<Obstacle> pool)) continue;

                float v = SpeedAt(_cursor);
                _cursor += co.gapBefore * section.gapScale * v;

                Obstacle o = pool.Get();
                ObstacleDef def = o.Def;
                var ctx = new ObstacleSpawnContext
                {
                    TrackPosition = _cursor,
                    RunDistance = runDistance,
                    ExpectedSpeed = v,
                    SectionIndex = sIdx,
                };
                o.OnSpawn(ctx);
                _active.Add(o);
                GameEvents.Raise(new ObstacleSpawnedEvent
                {
                    ObstacleId = def.id,
                    TrackPosition = (float)_cursor,
                    WarningTime = def.warningTime,
                });

                // Time Gerald spends overlapping it, expressed as static-equivalent metres:
                // a rider closing at v + ownSpeed passes in width / (v + ownSpeed) seconds.
                float closing = v + Mathf.Max(0f, def.ownSpeed);
                _cursor += closing > 0f ? def.widthM * v / closing : def.widthM;
            }
        }

        private float SpeedAt(double trackPos)
        {
            float v = EndlessRules.TargetSpeed(_b, (float)trackPos);
            return v > 0.1f ? v : 0.1f;
        }

        private void Despawn(int activeIndex)
        {
            Obstacle o = _active[activeIndex];
            int last = _active.Count - 1;
            _active[activeIndex] = _active[last];
            _active.RemoveAt(last);
            if (o != null && _pools.TryGetValue(o.Id, out Pool<Obstacle> pool)) pool.Release(o);
        }

        private Obstacle TemplateFor(string id)
        {
            for (int i = 0; i < templateOverrides.Length; i++)
                if (templateOverrides[i].obstacleId == id && templateOverrides[i].template != null)
                    return templateOverrides[i].template;
            return genericTemplate;
        }

        private Color TintFor(ObstacleDef def)
        {
            for (int i = 0; i < tintOverrides.Length; i++)
                if (tintOverrides[i].obstacleId == def.id) return tintOverrides[i].tint;
            ObstacleActions.TryParse(def.action, out ObstacleAction a);
            return a == ObstacleAction.Slide ? slideTint : jumpTint;
        }
    }
}
