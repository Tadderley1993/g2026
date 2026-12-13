using UnityEngine;

namespace Gerald.Player
{
    /// <summary>
    /// Vertical-only kinematic body for Gerald. The world scrolls past him, so he
    /// never moves in x. Gravity and jumps are applied here by the controller;
    /// landing is found with raycasts against solid (non-trigger) colliders, so no
    /// Rigidbody forces are involved and the arc is exactly what the maths says.
    ///
    /// Pivot convention: transform.position is Gerald's feet (bottom centre).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class KinematicMover2D : MonoBehaviour
    {
        // Engine constants, not tuning: ray inset and probe so floating-point noise
        // never makes Gerald sink into or hover above the ground.
        private const float Skin = 0.02f;
        private const float GroundProbe = 0.05f;
        private const int RayCount = 3;

        [SerializeField] private BoxCollider2D box;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];
        private ContactFilter2D _solidOnly;

        /// <summary>m/s, up is positive.</summary>
        public float VerticalVelocity { get; set; }
        public bool IsGrounded { get; private set; }
        /// <summary>True only on the step he touched down.</summary>
        public bool JustLanded { get; private set; }
        /// <summary>Downward speed at the last touchdown (m/s, positive).</summary>
        public float LastImpactSpeed { get; private set; }
        public float Width => Box.size.x;
        public float Height => Box.size.y;
        public BoxCollider2D Box => box != null ? box : (box = GetComponent<BoxCollider2D>());

        private void Awake()
        {
            if (box == null) box = GetComponent<BoxCollider2D>();
            // Default filter: all layers, triggers ignored (obstacles and Gerald are triggers).
            _solidOnly = new ContactFilter2D();
            _solidOnly.useTriggers = false;
        }

        /// <summary>Resize the box keeping the feet at the pivot.</summary>
        public void SetSize(float width, float height)
        {
            Box.size = new Vector2(width, height);
            Box.offset = new Vector2(0f, height * 0.5f);
        }

        /// <summary>
        /// Integrate one step with the exact constant-gravity formula
        /// (dy = v dt - g dt^2 / 2), so the apex is jumpHeight at any frame rate and
        /// the arc matches the algorithm-designer's fairness maths.
        /// </summary>
        public void Step(float gravity, float dt)
        {
            JustLanded = false;
            if (dt <= 0f) return;

            if (IsGrounded && VerticalVelocity <= 0f)
            {
                VerticalVelocity = 0f;
                // Still on the ground? (Holes are not real gaps in step 2, but keep the check honest.)
                if (!CastDown(GroundProbe, out _))
                    IsGrounded = false;
                return;
            }

            float dy = VerticalVelocity * dt - 0.5f * gravity * dt * dt;
            VerticalVelocity -= gravity * dt;
            Vector3 pos = transform.position;

            if (dy < 0f && CastDown(-dy, out float groundDist))
            {
                pos.y -= groundDist;
                LastImpactSpeed = -VerticalVelocity;
                VerticalVelocity = 0f;
                IsGrounded = true;
                JustLanded = true;
            }
            else
            {
                pos.y += dy;
                IsGrounded = false;
            }
            transform.position = pos;
        }

        /// <summary>Leave the ground with an upward speed (jump / double jump).</summary>
        public void Launch(float upSpeed)
        {
            VerticalVelocity = upSpeed;
            IsGrounded = false;
        }

        /// <summary>Put Gerald on the ground immediately (run start / reset).</summary>
        public void SnapToGround()
        {
            VerticalVelocity = 0f;
            if (CastDown(50f, out float d))
            {
                Vector3 p = transform.position;
                p.y -= d;
                transform.position = p;
                IsGrounded = true;
            }
        }

        /// <summary>
        /// Casts RayCount rays down from just inside the feet. Returns the smallest
        /// distance from the feet to solid ground within maxDistance.
        /// </summary>
        private bool CastDown(float maxDistance, out float distance)
        {
            distance = float.MaxValue;
            Vector2 feet = transform.position;
            float half = box.size.x * 0.5f - Skin;
            bool found = false;
            for (int r = 0; r < RayCount; r++)
            {
                float t = RayCount == 1 ? 0.5f : r / (float)(RayCount - 1);
                Vector2 origin = new Vector2(feet.x - half + 2f * half * t, feet.y + Skin);
                int n = Physics2D.Raycast(origin, Vector2.down, _solidOnly, _hits, maxDistance + Skin);
                for (int i = 0; i < n; i++)
                {
                    if (_hits[i].collider == box) continue;
                    float d = _hits[i].distance - Skin;
                    if (d < distance) { distance = d; found = true; }
                }
            }
            if (found && distance < 0f) distance = 0f;
            return found;
        }
    }
}
