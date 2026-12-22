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

    /// <summary>Per-frame data the spawner hands every active obstacle (no allocation).</summary>
    public struct ObstacleTickContext
    {
        public float Dt;
        public double RunDistance;
        /// <summary>Gerald's actual speed this frame (m/s): how fast the world scrolls.</summary>
        public float RunSpeed;
        /// <summary>World x of the right screen edge (Gerald's centre is x = 0).</summary>
        public float RightEdgeX;
    }

    /// <summary>
    /// A greybox obstacle: a trigger box sized from balance.json, tagged with its id and
    /// action. Pooled per obstacle id by the ChunkSpawner, which calls Tick each frame
    /// (no Update per obstacle).
    ///
    /// Behaviour hooks: subclass and override OnSpawn / Tick / OnDespawn, then register the
    /// subclass template for its id on the spawner (DeliveryRider does this).
    /// Collision: the RunDirector tests HitRect against Gerald's box each frame (plain
    /// rectangle maths, no physics callbacks). A hit or a lid clears IsActiveHazard.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Obstacle : MonoBehaviour, IPoolable
    {
        [SerializeField] protected BoxCollider2D box;
        [SerializeField] protected VisualSlot visual;
        [Tooltip("Cosmetic: flat obstacles (manhole) are drawn at least this tall, down into the ground (m). The hit box is unchanged.")]
        [SerializeField] private float minVisualHeight = 0.3f;

        public ObstacleDef Def { get; private set; }
        public string Id => Def != null ? Def.id : "";
        public ObstacleAction Action { get; private set; }

        /// <summary>See ObstacleSpawnContext.TrackPosition.</summary>
        public double TrackPosition { get; set; }

        /// <summary>World x of the front edge relative to Gerald's centre (x = 0).</summary>
        public float LocalX { get; protected set; }

        /// <summary>False once it has hit Gerald, been passed through, or been cleared by a lid.</summary>
        public bool IsActiveHazard { get; set; } = true;

        /// <summary>True after a lid knocked it out (it is hidden).</summary>
        public bool IsCleared { get; private set; }

        /// <summary>Hit box in Gerald-relative world space (x from Gerald's centre, y from the ground).</summary>
        public Rect HitRect => Def == null ? default
            : new Rect(LocalX, transform.localPosition.y + Def.bottomM, Def.widthM, Def.topM - Def.bottomM);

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
                float drawnH = Mathf.Max(h, minVisualHeight);
                visual.SetBox(new Vector2(def.widthM, drawnH), new Vector2(centre.x, def.topM - drawnH * 0.5f));
            }
            gameObject.name = "Obstacle_" + def.id;
        }

        /// <summary>Hook: placed ahead of Gerald. Base sets the position.</summary>
        public virtual void OnSpawn(in ObstacleSpawnContext ctx)
        {
            TrackPosition = ctx.TrackPosition;
            IsActiveHazard = true;
            IsCleared = false;
            if (visual != null) visual.SetVisible(true);
            Place(ctx.RunDistance);
        }

        /// <summary>Hook: every frame while active. Base just scrolls with the world.</summary>
        public virtual void Tick(in ObstacleTickContext ctx)
        {
            Place(ctx.RunDistance);
        }

        /// <summary>Knocked out by a lid: stops being a hazard and hides. Stays pooled until it scrolls off.</summary>
        public virtual void Clear()
        {
            IsActiveHazard = false;
            IsCleared = true;
            if (visual != null) visual.SetVisible(false);
        }

        /// <summary>Hook: going back to the pool.</summary>
        public virtual void OnDespawn() { }

        /// <summary>Static placement: x = trackPosition - run distance (Gerald's centre is x = 0).</summary>
        protected void Place(double runDistance) => SetLocalX((float)(TrackPosition - runDistance));

        /// <summary>Moves the front edge to x (Gerald-relative). Moving obstacles call this directly.</summary>
        protected void SetLocalX(float x)
        {
            LocalX = x;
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
