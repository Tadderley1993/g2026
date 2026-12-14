using Gerald.Config;
using Gerald.Controls;
using Gerald.Core;
using Gerald.Events;
using UnityEngine;

namespace Gerald.Player
{
    /// <summary>
    /// Something Gerald can throw (the RunDirector, backed by the inventory). Return true if a throw happened.
    /// ItemId is the inventory id from balance.json (e.g. "trashLid").
    /// </summary>
    public interface IThrowHandler
    {
        bool HasThrowable { get; }
        string ItemId { get; }
        bool TryThrow(Vector2 origin);
    }

    /// <summary>
    /// Gerald's running moves: jump, double jump, slide, fast drop, throw intent.
    /// Reads PlayerIntents (from GestureReader, tests or bots) and drives the
    /// KinematicMover2D. Every number comes from balance.json "player".
    ///
    /// Move rules (decisions A9 and plan step 1):
    /// - Jump on the ground (or within coyoteTime of leaving it): full jump.
    /// - Jump in the air: double jump, once per airtime; it resets vertical speed.
    /// - Jump with nothing left: buffered for jumpBufferTime, fires on landing.
    /// - Swipe down on the ground: slide for slideDuration (collider drops to
    ///   slideColliderHeight after slideEnterTime). Swipe again restarts the slide.
    /// - Swipe down in the air: fast drop at fastDropSpeed, then slide on landing.
    /// - Jump during a slide: the slide ends and he jumps.
    /// </summary>
    [RequireComponent(typeof(KinematicMover2D))]
    public sealed class GeraldController : MonoBehaviour, IPlayerIntentSink
    {
        [SerializeField] private KinematicMover2D mover;
        [SerializeField] private VisualSlot visual;

        private PlayerConfig _cfg;
        private float _jumpSpeed;
        private float _doubleJumpSpeed;

        private bool _usedDoubleJump;
        private bool _jumpedSinceGrounded;
        private float _coyoteTimer;
        private float _jumpBufferTimer;

        private bool _sliding;
        private bool _slideLow;
        private float _slideTimer;
        private bool _fastDropping;

        private float _overrideTimer;          // Hit / Throw visuals show for a while
        private VisualState _overrideState;
        private bool _holding;                 // Caught / chest beat: held until released
        private VisualState _holdState;
        private bool _espressoStyle;           // upright espresso run cycle

        /// <summary>Set by the inventory later. Null = nothing to throw.</summary>
        public IThrowHandler ThrowHandler { get; set; }

        /// <summary>False while menus, the mash screen or cutscenes own the input.</summary>
        public bool AcceptsInput { get; set; } = true;

        /// <summary>On: the RunDirector calls Tick (so pause / espresso freeze / mash stop Gerald too).</summary>
        public bool DrivenExternally { get; set; }

        /// <summary>Hit box in world space (Gerald's centre is x = 0, ground y = 0). Shrinks while sliding.</summary>
        public Rect HitRect
        {
            get
            {
                BoxCollider2D b = mover.Box;
                Vector2 size = b.size;
                Vector3 p = transform.position;
                return new Rect(p.x + b.offset.x - size.x * 0.5f, p.y + b.offset.y - size.y * 0.5f, size.x, size.y);
            }
        }

        /// <summary>Centre height of the box (pigeons track this).</summary>
        public float CentreY => transform.position.y + mover.Box.offset.y;

        public bool IsGrounded => mover.IsGrounded;
        public bool IsSliding => _sliding;
        public bool IsFastDropping => _fastDropping;
        public bool HasDoubleJumped => _usedDoubleJump;
        public float FeetHeight => transform.position.y;
        public KinematicMover2D Mover => mover;
        public VisualSlot Visual => visual;

        private void Awake()
        {
            if (mover == null) mover = GetComponent<KinematicMover2D>();
            ApplyConfig(Balance.Data.player);
        }

        private void OnEnable()
        {
            if (mover != null) ColliderRegistry.Add(mover.Box);
        }

        private void OnDisable()
        {
            if (mover != null) ColliderRegistry.Remove(mover.Box);
        }

        private void Start()
        {
            if (!DrivenExternally) ResetForRun(); // the RunDirector resets Gerald itself
        }

        /// <summary>Reads movement values. Call again after a live balance edit.</summary>
        public void ApplyConfig(PlayerConfig cfg)
        {
            _cfg = cfg;
            _jumpSpeed = JumpMath.TakeOffSpeed(cfg.gravity, cfg.jumpHeight);
            _doubleJumpSpeed = JumpMath.TakeOffSpeed(cfg.gravity, cfg.doubleJumpHeight);
            if (mover != null) SetStanding();
        }

        /// <summary>Back to a standing run on the ground (run start / restart).</summary>
        public void ResetForRun()
        {
            _usedDoubleJump = false;
            _jumpedSinceGrounded = false;
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
            _sliding = false;
            _slideLow = false;
            _fastDropping = false;
            _overrideTimer = 0f;
            _holding = false;
            _espressoStyle = false;
            AcceptsInput = true;
            if (visual != null) visual.SetVisible(true);
            SetStanding();
            mover.SnapToGround();
            UpdateVisual();
        }

        // ------------------------------------------------------------------
        // Intents
        // ------------------------------------------------------------------

        public void OnIntent(PlayerIntent intent)
        {
            if (!AcceptsInput) return;
            switch (intent)
            {
                case PlayerIntent.Jump:
                    if (!TryJump()) _jumpBufferTimer = _cfg.jumpBufferTime;
                    break;
                case PlayerIntent.SlideOrDrop:
                    if (mover.IsGrounded) StartSlide(false);
                    else StartFastDrop();
                    break;
                case PlayerIntent.Throw:
                    DoThrow();
                    break;
                case PlayerIntent.DropPeel:
                    // Handled by the RunDirector (peels belong to health and the mob).
                    break;
            }
        }

        private bool TryJump()
        {
            bool canGroundJump = mover.IsGrounded || (_coyoteTimer > 0f && !_jumpedSinceGrounded);
            if (canGroundJump)
            {
                EndSlide();
                _fastDropping = false;
                _usedDoubleJump = false;
                _jumpedSinceGrounded = true;
                _coyoteTimer = 0f;
                mover.Launch(_jumpSpeed);
                GameEvents.Raise(new JumpedEvent { Position = transform.position });
                return true;
            }
            if (!_usedDoubleJump)
            {
                _usedDoubleJump = true;
                _fastDropping = false;
                mover.Launch(_doubleJumpSpeed);
                GameEvents.Raise(new DoubleJumpedEvent { Position = transform.position });
                return true;
            }
            return false;
        }

        private void StartSlide(bool fromFastDrop)
        {
            bool wasSliding = _sliding;
            _sliding = true;
            _slideTimer = 0f;
            if (!wasSliding)
                GameEvents.Raise(new SlideStartedEvent { Position = transform.position, FromFastDrop = fromFastDrop });
        }

        private void EndSlide()
        {
            if (!_sliding) return;
            _sliding = false;
            _slideLow = false;
            SetStanding();
            GameEvents.Raise(new SlideEndedEvent { Position = transform.position });
        }

        private void StartFastDrop()
        {
            if (_fastDropping) return;
            _fastDropping = true;
            _jumpBufferTimer = 0f;
            if (mover.VerticalVelocity > -_cfg.fastDropSpeed) mover.VerticalVelocity = -_cfg.fastDropSpeed;
            GameEvents.Raise(new FastDropStartedEvent { Position = transform.position });
        }

        private void DoThrow()
        {
            IThrowHandler h = ThrowHandler;
            bool accepted = h != null && h.HasThrowable && h.TryThrow(transform.position);
            GameEvents.Raise(new ThrowEvent
            {
                Position = transform.position,
                ItemId = h != null ? h.ItemId : null,
                Accepted = accepted,
            });
            if (accepted) ShowOverride(VisualState.Throw, 0.2f);
        }

        // ------------------------------------------------------------------
        // Visual hooks used by the RunDirector
        // ------------------------------------------------------------------

        /// <summary>Show a state for a while (Hit, Throw, DropPeel).</summary>
        public void ShowOverride(VisualState state, float seconds)
        {
            _overrideState = state;
            _overrideTimer = seconds;
            UpdateVisual();
        }

        /// <summary>Hold a state until ReleaseHold (Caught during the mash, EspressoChestBeat). Works while not ticking.</summary>
        public void Hold(VisualState state)
        {
            _holding = true;
            _holdState = state;
            UpdateVisual();
        }

        public void ReleaseHold()
        {
            _holding = false;
            UpdateVisual();
        }

        /// <summary>On = the upright espresso run cycle replaces Run.</summary>
        public void SetEspressoStyle(bool on)
        {
            _espressoStyle = on;
            UpdateVisual();
        }

        // ------------------------------------------------------------------
        // Simulation
        // ------------------------------------------------------------------

        private void Update()
        {
            if (!DrivenExternally) Tick(Time.deltaTime);
        }

        /// <summary>One simulation step. Public so PlayMode tests can step it by hand.</summary>
        public void Tick(float dt)
        {
            if (dt <= 0f) return;

            if (_fastDropping && mover.VerticalVelocity > -_cfg.fastDropSpeed)
                mover.VerticalVelocity = -_cfg.fastDropSpeed;

            bool wasGrounded = mover.IsGrounded;
            mover.Step(_cfg.gravity, dt);

            if (mover.JustLanded)
            {
                bool fromDrop = _fastDropping;
                _fastDropping = false;
                _usedDoubleJump = false;
                _jumpedSinceGrounded = false;
                GameEvents.Raise(new LandedEvent
                {
                    Position = transform.position,
                    FallSpeed = mover.LastImpactSpeed,
                    FromFastDrop = fromDrop,
                });
                if (fromDrop) StartSlide(true);
            }
            else if (wasGrounded && !mover.IsGrounded && !_jumpedSinceGrounded)
            {
                _coyoteTimer = _cfg.coyoteTime; // walked off an edge
            }

            if (_coyoteTimer > 0f) _coyoteTimer -= dt;

            // Buffered jump fires the moment it becomes possible.
            if (_jumpBufferTimer > 0f)
            {
                _jumpBufferTimer -= dt;
                if (TryJump()) _jumpBufferTimer = 0f;
            }

            if (_sliding)
            {
                _slideTimer += dt;
                if (!_slideLow && _slideTimer >= _cfg.slideEnterTime)
                {
                    _slideLow = true;
                    mover.SetSize(_cfg.colliderWidth, _cfg.slideColliderHeight);
                    FitVisual();
                }
                if (_slideTimer >= _cfg.slideDuration) EndSlide();
            }

            if (_overrideTimer > 0f) _overrideTimer -= dt;
            UpdateVisual();
        }

        private void SetStanding()
        {
            mover.SetSize(_cfg.colliderWidth, _cfg.colliderHeight);
            FitVisual();
        }

        private void FitVisual()
        {
            if (visual == null) return;
            Vector2 size = mover.Box.size;
            visual.SetBox(size, mover.Box.offset);
        }

        private void UpdateVisual()
        {
            if (visual == null) return;
            VisualState s;
            if (_holding) s = _holdState;
            else if (_overrideTimer > 0f) s = _overrideState;
            else if (mover.IsGrounded) s = _sliding ? VisualState.Slide : (_espressoStyle ? VisualState.EspressoRun : VisualState.Run);
            else if (_fastDropping) s = VisualState.FastDrop;
            else if (mover.VerticalVelocity > 0f) s = _usedDoubleJump ? VisualState.DoubleJump : VisualState.Jump;
            else s = VisualState.Fall;
            visual.SetState(s);
        }
    }
}
