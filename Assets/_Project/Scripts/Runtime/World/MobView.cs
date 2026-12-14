using Gerald.Core;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Draws the mob behind Gerald and the peels on the road, from MobModel. No logic.
    /// The mob's front edge sits gap metres behind Gerald's back edge, so it is only on
    /// screen when close (mob.visibleOnScreenGap is about where it shows at 16:9).
    /// Mob art goes in the VisualSlot; peels are pooled greybox sprites (one per
    /// peels.maxPeelsOnGround).
    /// </summary>
    public sealed class MobView : MonoBehaviour
    {
        [SerializeField] private VisualSlot mobVisual;
        [Tooltip("Cosmetic: greybox mob width and height (m).")]
        [SerializeField] private Vector2 mobSize = new Vector2(2.5f, 1.9f);
        [SerializeField] private Color normalTint = new Color(0.2f, 0.2f, 0.25f);
        [SerializeField] private Color slipTint = new Color(0.5f, 0.5f, 0.2f);
        [Tooltip("Inactive peel template (SpriteRenderer).")]
        [SerializeField] private SpriteRenderer peelTemplate;
        [Tooltip("Cosmetic: peel sprite size (m).")]
        [SerializeField] private Vector2 peelSize = new Vector2(0.45f, 0.12f);

        private SpriteRenderer[] _peels = new SpriteRenderer[0];
        private bool _slipShown;

        public void Init(int maxPeels)
        {
            if (mobVisual != null) mobVisual.SetBox(mobSize, new Vector2(-mobSize.x * 0.5f, mobSize.y * 0.5f));
            if (peelTemplate == null || _peels.Length >= maxPeels) return;
            var list = new SpriteRenderer[maxPeels];
            for (int i = 0; i < _peels.Length; i++) list[i] = _peels[i];
            for (int i = _peels.Length; i < maxPeels; i++)
            {
                SpriteRenderer sr = Instantiate(peelTemplate, transform.parent);
                sr.name = "Peel_" + i;
                sr.transform.localScale = new Vector3(peelSize.x, peelSize.y, 1f);
                sr.gameObject.SetActive(true);
                sr.enabled = false;
                list[i] = sr;
            }
            _peels = list;
        }

        /// <summary>geraldBackX = Gerald's back edge x (negative half width).</summary>
        public void Sync(MobModel mob, double runDistance, float geraldBackX)
        {
            transform.localPosition = new Vector3(geraldBackX - mob.Gap, 0f, 0f);
            if (mobVisual != null && mob.IsSlipping != _slipShown)
            {
                _slipShown = mob.IsSlipping;
                mobVisual.SetBaseTint(_slipShown ? slipTint : normalTint);
            }
            for (int i = 0; i < _peels.Length; i++)
            {
                bool on = i < mob.PeelsOnGround;
                if (_peels[i].enabled != on) _peels[i].enabled = on;
                if (on)
                    _peels[i].transform.localPosition =
                        new Vector3((float)(mob.PeelAt(i) - runDistance), peelSize.y * 0.5f, 0f);
            }
        }
    }
}
