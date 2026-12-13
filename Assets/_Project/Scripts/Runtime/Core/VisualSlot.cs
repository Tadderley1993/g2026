using UnityEngine;

namespace Gerald.Core
{
    /// <summary>Animation states the game asks a visual for. Add new states at the end only.</summary>
    public enum VisualState
    {
        Idle,
        Run,
        Jump,
        DoubleJump,
        Fall,
        FastDrop,
        Slide,
        Hit,
        Caught,
        Throw,
        /// <summary>Espresso pickup gag: world frozen ~1 s, Gerald stands and beats his chest (decisions C7).</summary>
        EspressoChestBeat,
        /// <summary>Upright espresso run cycle (separate cycle per C7).</summary>
        EspressoRun,
        /// <summary>Peel drop (short).</summary>
        DropPeel,
    }

    /// <summary>
    /// The one place an entity's art lives. Gameplay code only calls SetState / SetBox;
    /// it never touches a SpriteRenderer or Animator directly.
    ///
    /// Today (greybox): a white 1x1 sprite, scaled to the collider box and tinted per
    /// state. Later: drop the Gerald rig or sprite Animator under this object and assign
    /// it; states then play Animator states with the same names as VisualState
    /// ("Run", "Jump", "DoubleJump", "Slide", "Hit", "Caught", ...). No code change.
    ///
    /// Costumes (later): extra SpriteRenderer layers under this slot, loaded by asset
    /// name from docs/art-tracker.md. Hook: costumeLayers.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VisualSlot : MonoBehaviour
    {
        [Tooltip("Greybox or final sprite. Optional when an Animator drives a rig.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Tooltip("Optional. When it has a controller, states play by name instead of tinting.")]
        [SerializeField] private Animator animator;

        [Tooltip("Greybox only: scale/move the sprite to match the collider box.")]
        [SerializeField] private bool fitSpriteToBox = true;

        [Tooltip("Greybox only: tint per VisualState (index = enum value). Empty = keep baseTint.")]
        [SerializeField] private Color[] stateTints = new Color[0];

        [SerializeField] private Color baseTint = Color.white;

        [Tooltip("Costume layers stacked on the base sprite (later, loaded by asset name).")]
        [SerializeField] private SpriteRenderer[] costumeLayers = new SpriteRenderer[0];

        // Animator state hashes, built once for all slots (no per-call allocation).
        private static int[] _stateHashes;

        public VisualState State { get; private set; } = VisualState.Idle;
        public SpriteRenderer SpriteRenderer => spriteRenderer;
        public SpriteRenderer[] CostumeLayers => costumeLayers;

        private void Awake()
        {
            if (_stateHashes == null)
            {
                var names = System.Enum.GetNames(typeof(VisualState));
                _stateHashes = new int[names.Length];
                for (int i = 0; i < names.Length; i++) _stateHashes[i] = Animator.StringToHash(names[i]);
            }
            ApplyTint();
        }

        /// <summary>Change state. Cheap when unchanged, so callers may call every frame.</summary>
        public void SetState(VisualState state)
        {
            if (state == State) return;
            State = state;

            if (animator != null && animator.runtimeAnimatorController != null && _stateHashes != null)
            {
                int hash = _stateHashes[(int)state];
                if (animator.HasState(0, hash)) animator.Play(hash, 0, 0f);
                return;
            }
            ApplyTint();
        }

        /// <summary>Greybox base colour (e.g. per obstacle type).</summary>
        public void SetBaseTint(Color c)
        {
            baseTint = c;
            ApplyTint();
        }

        /// <summary>Hide/show (e.g. hit flashing later). No allocation.</summary>
        public void SetVisible(bool visible)
        {
            if (spriteRenderer != null) spriteRenderer.enabled = visible;
        }

        /// <summary>
        /// Greybox: make the 1x1 sprite cover a box (size and centre in the parent's local
        /// space, metres). Ignored when fitSpriteToBox is off (final art keeps its own size).
        /// </summary>
        public void SetBox(Vector2 size, Vector2 centre)
        {
            if (!fitSpriteToBox || spriteRenderer == null) return;
            Transform t = spriteRenderer.transform;
            t.localScale = new Vector3(size.x, size.y, 1f);
            t.localPosition = new Vector3(centre.x, centre.y, 0f);
        }

        private void ApplyTint()
        {
            if (spriteRenderer == null) return;
            int i = (int)State;
            spriteRenderer.color = (stateTints != null && i < stateTints.Length && stateTints[i].a > 0f)
                ? stateTints[i]
                : baseTint;
        }
    }
}
