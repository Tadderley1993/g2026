using Gerald.Config;
using Gerald.Core;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>What a spawned obstacle is told when it leaves the pool.</summary>
    public struct ObstacleSpawnContext
    {
        /// <summary>
        /// Track position of the front edge. A static obstacle's world x (relative to
        /// Gerald's centre at x = 0) is TrackPosition - RunDistance. For a moving obstacle
        /// this is where it WOULD be if static; its behaviour moves it so that it reaches
        /// Gerald at the same moment.
        /// </summary>
        public double TrackPosition;
        public double RunDistance;
        /// <summary>Target run speed at the placement point (m/s).</summary>
        public float ExpectedSpeed;
        public int SectionIndex;
    }

    /// <summary>
    /// A greybox obstacle: a trigger box sized from balance.json, tagged with its id and
    /// action. Pooled per obstacle id by the ChunkSpawner, which calls Tick each frame
    /// (no Update per obstacle).
    ///
    /// Behaviour hooks for the next task: subclass and override OnSpawn / Tick /
    /// OnDespawn, then register the subclass template for its id on the spawner
    /// (e.g. DeliveryRider moving at ownSpeed with a bell warning, Pigeon tracking).
    /// Collision/damage is step 3 (the player queries obstacle boxes).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Obstacle : MonoBehaviour, IPoolable
    {
        [SerializeField] protected BoxCollider2D box;
        [SerializeField] protected VisualSlot visual;

        public ObstacleDef Def { get; private set; }
        public string Id => Def != null ? Def.id : "";
        public ObstacleAction Action { get; private set; }

        /// <summary>See ObstacleSpawnContext.TrackPosition.</summary>
        public double TrackPosition { get; set; }

        /// <summary>World x of the front edge relative to Gerald's centre (x = 0).</summary>
        public float LocalX { get; protected set; }

        /// <summary>Spawner sets this false after a lid clears it, a hit, etc. (later steps).</summary>
        public bool IsActiveHazard { get; set; } = true;

        public BoxCollider2D Box => box;
        public float Width => Def != null ? Def.widthM : 0f;

        /// <summary>Called once when the pool creates this clone: size the box and visual from config.</summary>
        public virtual void Configure(ObstacleDef def, Color tint)
        {
            Def = def;
            ObstacleActions.TryParse(def.action, out ObstacleAction a);
            Action = a;
            if (box == null) box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;

            // Pivot at the front-bottom corner on the ground line.
            float h = def.topM - def.bottomM;
            Vector2 size = new Vector2(def.widthM, h);
            Vector2 centre = new Vector2(def.widthM * 0.5f, def.bottomM + h * 0.5f);
            box.size = size;
            box.offset = centre;
            if (visual != null)
            {
                visual.SetBaseTint(tint);
                visual.SetBox(size, centre);
            }
            gameObject.name = "Obstacle_" + def.id;
        }

        /// <summary>Hook: placed ahead of Gerald. Base sets the position.</summary>
        public virtual void OnSpawn(in ObstacleSpawnContext ctx)
        {
            TrackPosition = ctx.TrackPosition;
            IsActiveHazard = true;
            Place(ctx.RunDistance);
        }

        /// <summary>Hook: every frame while active. Base just scrolls with the world.</summary>
        public virtual void Tick(float dt, double runDistance)
        {
            Place(runDistance);
        }

        /// <summary>Hook: going back to the pool.</summary>
        public virtual void OnDespawn() { }

        /// <summary>Static placement: x = trackPosition - run distance (Gerald's centre is x = 0).</summary>
        protected void Place(double runDistance)
        {
            LocalX = (float)(TrackPosition - runDistance);
            Transform t = transform;
            Vector3 p = t.localPosition;
            p.x = LocalX;
            p.y = 0f;
            t.localPosition = p;
        }

        /// <summary>Back edge x; the spawner despawns once this is past the left screen edge.</summary>
        public virtual float BackEdgeX => LocalX + Width;

        void IPoolable.OnTakenFromPool() => ColliderRegistry.Add(box);

        void IPoolable.OnReturnedToPool()
        {
            ColliderRegistry.Remove(box);
            OnDespawn();
        }
    }
}
