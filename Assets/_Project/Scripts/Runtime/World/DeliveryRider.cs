using Gerald.Events;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Bike courier riding toward Gerald at ownSpeed (balance.json obstacles "deliveryRider").
    /// Closing speed = Gerald's run speed + ownSpeed.
    ///
    /// The spawner places obstacles as if static (TrackPosition). A static obstacle s metres
    /// ahead reaches Gerald after s / v seconds; the rider starts s x (v + own) / v metres ahead
    /// so it arrives at that same moment, which keeps the chunk's timing gaps true.
    ///
    /// Bell warning: when the rider is warningTime seconds from entering the screen, a bell
    /// marker shows at the right edge (at the rider's height) and ObstacleWarning fires
    /// (sound designer: bell ring).
    /// </summary>
    public sealed class DeliveryRider : Obstacle
    {
        [Tooltip("Bell marker (greybox sprite) shown at the right screen edge during the warning.")]
        [SerializeField] private SpriteRenderer bellMarker;
        [Tooltip("Cosmetic: how far inside the right edge the bell sits (m).")]
        [SerializeField] private float markerInset = 0.6f;

        private bool _warned;

        public override void OnSpawn(in ObstacleSpawnContext ctx)
        {
            base.OnSpawn(ctx);
            float v = ctx.ExpectedSpeed > 0.1f ? ctx.ExpectedSpeed : 0.1f;
            float staticX = (float)(ctx.TrackPosition - ctx.RunDistance);
            SetLocalX(staticX * (v + Mathf.Max(0f, Def.ownSpeed)) / v);
            _warned = false;
            if (bellMarker != null) bellMarker.enabled = false;
        }

        public override void Tick(in ObstacleTickContext ctx)
        {
            float closing = ctx.RunSpeed + Mathf.Max(0f, Def.ownSpeed);
            SetLocalX(LocalX - closing * ctx.Dt);

            // Warning window: from warningTime before entering the screen until it enters.
            float toEdge = LocalX - ctx.RightEdgeX;
            bool warn = Def.warningTime > 0f && toEdge > 0f && closing > 0f && toEdge / closing <= Def.warningTime;
            if (warn && !_warned)
            {
                _warned = true;
                GameEvents.Raise(new ObstacleWarningEvent
                {
                    ObstacleId = Def.id,
                    Height = (Def.bottomM + Def.topM) * 0.5f,
                    LeadTime = toEdge / closing,
                });
            }
            if (bellMarker != null)
            {
                bellMarker.enabled = warn && IsActiveHazard;
                if (warn)
                {
                    Transform m = bellMarker.transform;
                    Vector3 p = m.localPosition;
                    p.x = ctx.RightEdgeX - markerInset - LocalX; // marker is a child: local = world - parent
                    m.localPosition = p;
                }
            }
        }

        public override void Clear()
        {
            base.Clear();
            if (bellMarker != null) bellMarker.enabled = false;
        }

        public override void OnDespawn()
        {
            if (bellMarker != null) bellMarker.enabled = false;
        }
    }
}
