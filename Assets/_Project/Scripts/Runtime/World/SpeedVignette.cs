using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// "Runner's high": a dark vignette that closes in from the screen edges as run speed
    /// climbs, pulling the eye toward the lane ahead where obstacles appear.
    ///
    /// Drawn as one sprite parented to the camera, above the street art but under the
    /// HUD (the HUD canvas is screen-space overlay, so it always draws on top). The
    /// darkness shape is a small gradient texture made at startup; speed only changes the
    /// sprite's alpha, so it costs almost nothing per frame.
    ///
    /// Adds itself to the camera when a scene with a RunController loads, so no scene
    /// setup is needed. To tune it, select the Main Camera while playing.
    /// </summary>
    public sealed class SpeedVignette : MonoBehaviour
    {
        [SerializeField] private RunController run;

        [Header("When it kicks in (run speed, m/s; runs start at 9 and top out at 16)")]
        [Tooltip("Below this speed there is no vignette.")]
        [SerializeField] private float startSpeed = 9.6f;
        [Tooltip("At or above this speed the vignette is at full strength.")]
        [SerializeField] private float fullSpeed = 14f;

        [Header("Look")]
        [Tooltip("Darkness at the very edge of the screen at full strength (0 = none, 1 = black).")]
        [Range(0f, 1f)] [SerializeField] private float maxDarkness = 0.6f;
        [SerializeField] private Color tint = new Color(0.02f, 0.01f, 0.05f);
        [Tooltip("Size of the clear centre, as a fraction of the screen (bigger = clear area reaches further out).")]
        [Range(0.1f, 0.95f)] [SerializeField] private float clearRadius = 0.55f;
        [Tooltip("Horizontal centre of the clear area (0 = left edge, 1 = right edge). Slightly right of " +
                 "centre keeps both Gerald (at 15%) and the road ahead visible.")]
        [Range(0f, 1f)] [SerializeField] private float focusX = 0.55f;
        [Tooltip("Seconds to ease toward a new strength, so bumps in speed don't make it flicker.")]
        [SerializeField] private float easeSeconds = 0.6f;

        private const int SortingOrder = 1000;
        private const int TexW = 256, TexH = 128;

        private Camera _cam;
        private SpriteRenderer _sr;
        private Texture2D _tex;
        private float _strength;
        private float _builtRadius = -1f, _builtFocus = -1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoAttach()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += (_, __) => TryAttach();
            TryAttach();
        }

        private static void TryAttach()
        {
            Camera cam = Camera.main;
            if (cam == null || cam.GetComponent<SpeedVignette>() != null) return;
            RunController run = FindAnyObjectByType<RunController>();
            if (run == null) return;
            cam.gameObject.AddComponent<SpeedVignette>().run = run;
        }

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            var go = new GameObject("SpeedVignette");
            go.transform.SetParent(transform, false);
            _sr = go.AddComponent<SpriteRenderer>();
            _sr.sortingOrder = SortingOrder;
            _sr.color = new Color(tint.r, tint.g, tint.b, 0f);
            Rebuild();
        }

        private void OnDestroy()
        {
            if (_tex != null) Destroy(_tex);
            if (_sr != null && _sr.sprite != null) Destroy(_sr.sprite);
        }

        private void LateUpdate()
        {
            if (_cam == null) return;
            if (!Mathf.Approximately(_builtRadius, clearRadius) || !Mathf.Approximately(_builtFocus, focusX))
                Rebuild();

            // Target strength from speed; nothing outside a run.
            float target = 0f;
            if (run != null && run.IsRunning)
                target = Mathf.Clamp01(Mathf.InverseLerp(startSpeed, fullSpeed, run.Speed));
            target = target * target * (3f - 2f * target); // ease in/out

            float k = easeSeconds <= 0f ? 1f : 1f - Mathf.Exp(-Time.unscaledDeltaTime / easeSeconds);
            _strength = Mathf.Lerp(_strength, target, k);

            _sr.enabled = _strength > 0.002f;
            _sr.color = new Color(tint.r, tint.g, tint.b, _strength * maxDarkness);

            // Cover the whole view, just in front of the camera.
            float h = _cam.orthographicSize * 2f;
            float w = h * _cam.aspect;
            Transform t = _sr.transform;
            t.localPosition = new Vector3(0f, 0f, _cam.nearClipPlane + 0.5f);
            // The sprite is 1 x (TexH / TexW) units, so stretch y to match.
            t.localScale = new Vector3(w * 1.02f, h * 1.02f * TexW / TexH, 1f);
        }

        /// <summary>Makes the gradient: clear in the middle, fading to opaque at the edges.</summary>
        private void Rebuild()
        {
            _builtRadius = clearRadius;
            _builtFocus = focusX;
            if (_tex == null)
            {
                _tex = new Texture2D(TexW, TexH, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                    name = "SpeedVignetteTex"
                };
            }

            var px = new Color32[TexW * TexH];
            for (int y = 0; y < TexH; y++)
            {
                float v = (y + 0.5f) / TexH;
                for (int x = 0; x < TexW; x++)
                {
                    float u = (x + 0.5f) / TexW;
                    // Distance from the focus point, normalised so the nearest screen edge
                    // on each side is 1. Elliptical, so it follows the screen's shape.
                    float dx = u < focusX ? (focusX - u) / Mathf.Max(0.01f, focusX)
                                          : (u - focusX) / Mathf.Max(0.01f, 1f - focusX);
                    float dy = Mathf.Abs(v - 0.5f) * 2f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.4142f; // corners = 1
                    float a = Mathf.InverseLerp(clearRadius * 0.7f, 1f, d);
                    a = Mathf.Clamp01(a);
                    a = a * a * (3f - 2f * a);
                    px[y * TexW + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            _tex.SetPixels32(px);
            _tex.Apply(false);

            if (_sr.sprite != null) Destroy(_sr.sprite);
            _sr.sprite = Sprite.Create(_tex, new Rect(0, 0, TexW, TexH), new Vector2(0.5f, 0.5f),
                                       TexW, 0, SpriteMeshType.FullRect);
        }
    }
}
