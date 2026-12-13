using Gerald.Config;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// One horizontal background band built from repeating tiles that scroll left at
    /// a fraction of run speed. Greybox: alternating two-tone tiles so motion is
    /// visible. Final art: swap the template's sprite (tileWidth must match it).
    ///
    /// Speed factor: speedFactorIndex into balance parallax.bandSpeedFactors (far to
    /// near), or -1 for 1.0 (the ground, which must move exactly with obstacles).
    /// Tiles are created once in Start (never mid-run).
    /// </summary>
    public sealed class ParallaxBand : MonoBehaviour
    {
        [SerializeField] private RunController run;
        [SerializeField] private CameraRig cameraRig;
        [Tooltip("Index into parallax.bandSpeedFactors; -1 = moves with the ground (1.0).")]
        [SerializeField] private int speedFactorIndex = -1;
        [Tooltip("Inactive SpriteRenderer cloned for each tile.")]
        [SerializeField] private SpriteRenderer tileTemplate;
        [SerializeField] private float tileWidth = 4f;
        [Tooltip("World y of the band's bottom and its height (metres).")]
        [SerializeField] private float bottomY;
        [SerializeField] private float height = 1f;
        [SerializeField] private Color colorA = Color.gray;
        [SerializeField] private Color colorB = Color.gray;
        [Tooltip("Widest aspect we build tiles for (phones up to ~2.4:1).")]
        [SerializeField] private float maxAspect = 2.4f;

        private Transform[] _tiles = new Transform[0];
        private float _factor = 1f;

        private void Start()
        {
            BalanceData b = Balance.Data;
            float[] factors = b.parallax.bandSpeedFactors;
            _factor = speedFactorIndex < 0 ? 1f
                : (speedFactorIndex < factors.Length ? factors[speedFactorIndex] : factors[factors.Length - 1]);
            BuildTiles();
        }

        private void BuildTiles()
        {
            if (tileTemplate == null || tileWidth <= 0f) return;
            float maxWidth = cameraRig != null ? cameraRig.Frame.OrthoSize * 2f * maxAspect : 40f;
            maxWidth = Mathf.Max(maxWidth, cameraRig != null ? cameraRig.Frame.Width : 0f);
            // Even count so the two-tone pattern wraps seamlessly (period = 2 tiles).
            // Worst case the strip starts 4 tiles left of the screen edge (offset + margin).
            int count = Mathf.CeilToInt(maxWidth / tileWidth) + 5;
            if (count % 2 == 1) count++;
            _tiles = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                SpriteRenderer sr = Instantiate(tileTemplate, transform);
                sr.gameObject.SetActive(true);
                sr.gameObject.name = "Tile" + i;
                sr.color = (i % 2 == 0) ? colorA : colorB;
                Transform t = sr.transform;
                t.localScale = new Vector3(tileWidth, height, 1f);
                _tiles[i] = t;
            }
        }

        private void LateUpdate()
        {
            if (_tiles.Length == 0) return;
            double travelled = run != null ? run.Distance * _factor : 0.0;
            float period = tileWidth * 2f;
            float offset = (float)(travelled % period);
            float left = (cameraRig != null ? cameraRig.LeftEdgeX : -10f) - period;
            float y = bottomY + height * 0.5f;
            for (int i = 0; i < _tiles.Length; i++)
            {
                float x = left - offset + (i + 0.5f) * tileWidth;
                _tiles[i].localPosition = new Vector3(x, y, 0f);
            }
        }
    }
}
