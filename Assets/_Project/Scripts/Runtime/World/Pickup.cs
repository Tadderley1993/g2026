using Gerald.Core;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// A greybox pickup on the road (banana, espresso, upright lid can). Pooled per type by
    /// the PickupSpawner, which moves it and checks collection. Art goes in the VisualSlot.
    /// </summary>
    public sealed class Pickup : MonoBehaviour, IPoolable, ColliderRegistry.IDebugRectSource
    {
        [SerializeField] private VisualSlot visual;

        private Vector2 _size;
        private float _centreY;

        public PickupType Type { get; private set; }
        public double TrackPosition { get; private set; }
        /// <summary>Centre x relative to Gerald's centre.</summary>
        public float LocalX { get; private set; }
        public Rect Rect => new Rect(LocalX - _size.x * 0.5f, _centreY - _size.y * 0.5f, _size.x, _size.y);
        public Vector2 Position => new Vector2(LocalX, _centreY);

        /// <summary>Once per pooled clone: type, box size and centre height come from balance (pickups block).</summary>
        public void Configure(PickupType type, Vector2 size, float centreY, Color tint)
        {
            Type = type;
            _size = size;
            _centreY = centreY;
            if (visual != null)
            {
                visual.SetBaseTint(tint);
                visual.SetBox(size, Vector2.zero);
            }
            gameObject.name = "Pickup_" + type;
        }

        public void Place(double trackPosition, double runDistance)
        {
            TrackPosition = trackPosition;
            Tick(runDistance);
        }

        public void Tick(double runDistance)
        {
            LocalX = (float)(TrackPosition - runDistance);
            transform.localPosition = new Vector3(LocalX, _centreY, 0f);
        }

        void IPoolable.OnTakenFromPool() => ColliderRegistry.AddSource(this);
        void IPoolable.OnReturnedToPool() => ColliderRegistry.RemoveSource(this);

        bool ColliderRegistry.IDebugRectSource.TryGetDebugRect(out Rect rect)
        {
            rect = Rect;
            return true;
        }
    }
}
