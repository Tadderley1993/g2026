using Gerald.Config;
using Gerald.Core;
using Gerald.Events;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// One pigeon: edge warning marker, then the bird (decisions A8). Logic lives in
    /// PigeonTracker; this places the marker and bird and raises PigeonWarning events.
    /// Pooled by PigeonSpawner. Bird art goes in the VisualSlot; the marker is a separate
    /// greybox sprite (UI designer / art can replace it).
    /// </summary>
    public sealed class Pigeon : MonoBehaviour, IPoolable, ColliderRegistry.IDebugRectSource
    {
        [SerializeField] private VisualSlot bird;
        [SerializeField] private SpriteRenderer marker;
        [Tooltip("Cosmetic: marker distance inside the right screen edge (m).")]
        [SerializeField] private float markerInset = 0.6f;
        [Tooltip("Cosmetic: locked marker flash rate (flashes per second).")]
        [SerializeField] private float lockFlashRate = 8f;

        private readonly PigeonTracker _tracker = new PigeonTracker();
        private PigeonConfig _cfg;
        private float _lockClock;

        public PigeonState State => _tracker.State;
        public bool IsActiveHazard { get; set; }
        public bool IsFlying => _tracker.State == PigeonState.Flying;
        public float X => _tracker.X;
        public float Height => _tracker.Height;
        public Rect HitRect => new Rect(_tracker.X - _cfg.hitboxWidth * 0.5f, _tracker.Height - _cfg.hitboxHeight * 0.5f,
                                        _cfg.hitboxWidth, _cfg.hitboxHeight);

        public void Configure(PigeonConfig cfg)
        {
            _cfg = cfg;
            if (bird != null) bird.SetBox(new Vector2(cfg.hitboxWidth, cfg.hitboxHeight), Vector2.zero);
        }

        public void Begin(float trackingTime, float geraldCentreY)
        {
            _tracker.Begin(trackingTime, geraldCentreY, _cfg);
            IsActiveHazard = true;
            _lockClock = 0f;
            if (bird != null) bird.SetVisible(false);
            if (marker != null) marker.enabled = true;
            GameEvents.Raise(new PigeonWarningEvent { Phase = PigeonPhase.Tracking, Height = _tracker.Height });
        }

        public void Tick(float dt, float geraldCentreY, float runSpeed, float rightEdgeX)
        {
            float startX = rightEdgeX + _cfg.spawnOffsetM;
            if (_tracker.Tick(dt, geraldCentreY, runSpeed, startX, _cfg))
            {
                if (_tracker.State == PigeonState.Locked)
                    GameEvents.Raise(new PigeonWarningEvent { Phase = PigeonPhase.Locked, Height = _tracker.Height });
                else if (_tracker.State == PigeonState.Flying)
                {
                    GameEvents.Raise(new PigeonWarningEvent { Phase = PigeonPhase.Launched, Height = _tracker.Height });
                    if (marker != null) marker.enabled = false;
                    if (bird != null) bird.SetVisible(IsActiveHazard);
                }
            }

            if (_tracker.State == PigeonState.Flying)
            {
                transform.localPosition = new Vector3(_tracker.X, _tracker.Height, 0f);
            }
            else
            {
                // Marker sits at the right edge at the tracked height; the root follows it.
                transform.localPosition = new Vector3(rightEdgeX - markerInset, _tracker.Height, 0f);
                if (marker != null && _tracker.State == PigeonState.Locked)
                {
                    _lockClock += dt;
                    marker.enabled = ((int)(_lockClock * lockFlashRate * 2f) & 1) == 0;
                }
            }
        }

        /// <summary>Knocked out by a lid.</summary>
        public void Clear()
        {
            IsActiveHazard = false;
            if (bird != null) bird.SetVisible(false);
        }

        void IPoolable.OnTakenFromPool() => ColliderRegistry.AddSource(this);

        bool ColliderRegistry.IDebugRectSource.TryGetDebugRect(out Rect rect)
        {
            rect = HitRect;
            return IsFlying && IsActiveHazard;
        }

        void IPoolable.OnReturnedToPool()
        {
            ColliderRegistry.RemoveSource(this);
            _tracker.Stop();
            IsActiveHazard = false;
            if (marker != null) marker.enabled = false;
        }
    }
}
