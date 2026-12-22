using Gerald.Config;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Fixed orthographic camera framed from balance.json (see FramingMath). Re-frames
    /// only when the screen size (rotation, Game view resize) or the view (normal / wide) changes.
    /// Other systems read the visible extents from here instead of the Camera.
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Camera cam;

        [Tooltip("How much more the wide view shows (1.25 = 25% more road, everything drawn 20% smaller).")]
        [Range(1f, MaxZoomOut)] [SerializeField] private float wideZoomOut = 1.25f;
        [Tooltip("Start in the wide view (Terrence's pick, 2026-12-21). Off = the closer view.")]
        [SerializeField] private bool startWide = true;

        private const float MaxZoomOut = 1.6f;

        private int _lastW, _lastH;
        private float _zoom = 1f;

        public FramingMath.Result Frame { get; private set; }
        public Camera Camera => cam;

        /// <summary>Switch between the normal and the zoomed-out view. Safe during a run.</summary>
        public bool WideView
        {
            get => startWide;
            set { startWide = value; Apply(); }
        }

        /// <summary>Widest view this rig can show, metres, so scrolling layers can make enough tiles once.</summary>
        public float MaxViewWidth(float maxAspect) =>
            Mathf.Max(Frame.Width, Frame.OrthoSize * 2f * maxAspect) / _zoom * MaxZoomOut;

        /// <summary>World x of the left / right screen edges (Gerald is at x = 0).</summary>
        public float LeftEdgeX => -Frame.BehindCentre;
        public float RightEdgeX => Frame.AheadOfCentre;

        private void Awake()
        {
            if (cam == null) cam = GetComponent<Camera>();
            Apply();
        }

        private void LateUpdate()
        {
            if (Screen.width != _lastW || Screen.height != _lastH || TargetZoom != _zoom) Apply();
        }

        private float TargetZoom => startWide ? wideZoomOut : 1f;

        public void Apply()
        {
            _lastW = Screen.width;
            _lastH = Screen.height;
            _zoom = TargetZoom;
            BalanceData b = Balance.Data;
            float aspect = cam != null ? cam.aspect : b.camera.referenceAspect;
            Frame = FramingMath.Compute(b.fairness.visibleAheadM, b.player.colliderWidth, b.player.screenXFraction,
                                        b.camera.referenceAspect, aspect, b.camera.groundScreenYFraction, _zoom);
            if (cam == null) return;
            cam.orthographic = true;
            cam.orthographicSize = Frame.OrthoSize;
            Vector3 p = cam.transform.position;
            cam.transform.position = new Vector3(Frame.CameraPos.x, Frame.CameraPos.y, p.z);
        }
    }
}
