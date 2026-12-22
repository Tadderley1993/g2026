using Gerald.Config;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// A repeating art layer (sky, skyline or sidewalk) that scrolls at a fraction of run
    /// speed and crossfades to another time of day. Every other tile is mirrored, so the
    /// seam between two copies of a non-tiling picture always matches.
    ///
    /// Sprites must have a bottom-centre pivot (the Endless art importer sets this).
    /// Tiles are made once in Start; a time change only swaps sprites and alpha.
    /// </summary>
    public sealed class SpriteLoopBand : MonoBehaviour
    {
        public enum Layer { Sky, Skyline, Sidewalk }

        [SerializeField] private RunController run;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private EndlessKit kit;
        [SerializeField] private Layer layer = Layer.Skyline;
        [Tooltip("Fraction of run speed. 1 = moves with the ground.")]
        [SerializeField] private float speedFactor = 0.15f;
        [Tooltip("World y of the band's bottom edge.")]
        [SerializeField] private float bottomY;
        [Tooltip("Height in metres. 0 = use the kit's height for this layer (sky: fill to the top of the screen).")]
        [SerializeField] private float height;
        [SerializeField] private int sortingOrder = -40;
        [SerializeField] private bool mirrorAlternate = true;
        [SerializeField] private float maxAspect = 2.4f;

        private SpriteRenderer[] _a = new SpriteRenderer[0];
        private SpriteRenderer[] _b = new SpriteRenderer[0];
        private float _tileWidth = 1f;
        private float _scale = 1f;
        private int _time = -1;
        private float _fade = 1f;
        private float _fadeSeconds = 1.5f;

        public int TimeIndex => _time;

        private void Start()
        {
            _fadeSeconds = Balance.Data.scenery != null ? Mathf.Max(0.01f, Balance.Data.scenery.crossfadeSeconds) : 1.5f;
            EnsureBuilt();
            if (_time < 0) SetTime(0, true);
        }

        private bool _built;

        private void EnsureBuilt()
        {
            if (_built) return;
            _built = true;
            Build();
        }

        private Sprite SpriteFor(int t)
        {
            EndlessKit.TimeSet set = kit != null ? kit.Get(t) : null;
            if (set == null) return null;
            switch (layer)
            {
                case Layer.Sky: return set.sky;
                case Layer.Skyline: return set.skyline;
                default: return set.sidewalk;
            }
        }

        private float LayerHeight()
        {
            if (height > 0f) return height;
            if (kit == null) return 1f;
            switch (layer)
            {
                case Layer.Sky:
                    float top = cameraRig != null && cameraRig.Camera != null
                        ? cameraRig.Camera.transform.position.y + cameraRig.Frame.OrthoSize : 10f;
                    return Mathf.Max(1f, top - bottomY + 0.5f);
                case Layer.Skyline: return kit.skylineHeightM;
                default: return kit.sidewalkHeightM;
            }
        }

        private void Build()
        {
            Sprite s = SpriteFor(0);
            if (s == null) return;
            float h = LayerHeight();
            _scale = h / Mathf.Max(0.001f, s.bounds.size.y);
            _tileWidth = s.bounds.size.x * _scale;
            float maxWidth = cameraRig != null ? cameraRig.MaxViewWidth(maxAspect) : 40f;
            int count = Mathf.CeilToInt(maxWidth / _tileWidth) + 3;
            if (count % 2 == 1) count++; // mirrored pairs wrap cleanly
            _a = MakeSet(count, "A", sortingOrder);
            _b = MakeSet(count, "B", sortingOrder + 1);
        }

        private SpriteRenderer[] MakeSet(int count, string tag, int order)
        {
            var set = new SpriteRenderer[count];
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject(tag + i);
                go.transform.SetParent(transform, false);
                go.transform.localScale = new Vector3(_scale, _scale, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = order;
                sr.flipX = mirrorAlternate && (i % 2 == 1);
                set[i] = sr;
            }
            return set;
        }

        /// <summary>Switch to a time of day; crossfades unless <paramref name="instant"/>.</summary>
        public void SetTime(int t, bool instant = false)
        {
            EnsureBuilt();
            if (t == _time && !instant) return;
            Sprite next = SpriteFor(t);
            if (next == null) return;
            if (instant || _time < 0)
            {
                Assign(_a, next, 1f);
                Assign(_b, null, 0f);
                _fade = 1f;
            }
            else
            {
                // A holds what is showing now; B fades in on top with the new art.
                if (_fade < 1f) Assign(_a, _b.Length > 0 ? _b[0].sprite : next, 1f);
                Assign(_b, next, 0f);
                _fade = 0f;
            }
            _time = t;
        }

        private static void Assign(SpriteRenderer[] set, Sprite s, float alpha)
        {
            for (int i = 0; i < set.Length; i++)
            {
                set[i].sprite = s;
                set[i].color = new Color(1f, 1f, 1f, alpha);
                set[i].enabled = s != null && alpha > 0f;
            }
        }

        private void LateUpdate()
        {
            if (_a.Length == 0) return;
            if (_fade < 1f)
            {
                _fade = Mathf.Min(1f, _fade + Time.deltaTime / _fadeSeconds);
                var c = new Color(1f, 1f, 1f, _fade);
                for (int i = 0; i < _b.Length; i++) { _b[i].color = c; _b[i].enabled = true; }
                if (_fade >= 1f)
                {
                    Assign(_a, _b[0].sprite, 1f);
                    Assign(_b, null, 0f);
                }
            }

            double travelled = run != null ? run.Distance * speedFactor : 0.0;
            float period = _tileWidth * 2f;
            float offset = (float)(travelled % period);
            float left = cameraRig != null ? cameraRig.LeftEdgeX : -10f; // offset (0 to one mirrored pair) covers the left side
            for (int i = 0; i < _a.Length; i++)
            {
                var p = new Vector3(left - offset + (i + 0.5f) * _tileWidth, bottomY, 0f);
                _a[i].transform.localPosition = p;
                _b[i].transform.localPosition = p;
            }
        }
    }
}
