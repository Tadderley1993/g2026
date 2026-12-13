using Gerald.Config;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Fixed orthographic camera framed from balance.json (see FramingMath). Re-frames
    /// only when the screen size changes (rotation, Unity Remote, Game view resize).
    /// Other systems read the visible extents from here instead of the Camera.
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Camera cam;

        private int _lastW, _lastH;

        public FramingMath.Result Frame { get; private set; }
        public Camera Camera => cam;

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
            if (Screen.width != _lastW || Screen.height != _lastH) Apply();
        }

        public void Apply()
        {
            _lastW = Screen.width;
            _lastH = Screen.height;
            BalanceData b = Balance.Data;
            float aspect = cam != null ? cam.aspect : b.camera.referenceAspect;
            Frame = FramingMath.Compute(b.fairness.visibleAheadM, b.player.colliderWidth, b.player.screenXFraction,
                                        b.camera.referenceAspect, aspect, b.camera.groundScreenYFraction);
            if (cam == null) return;
            cam.orthographic = true;
            cam.orthographicSize = Frame.OrthoSize;
            Vector3 p = cam.transform.position;
            cam.transform.position = new Vector3(Frame.CameraPos.x, Frame.CameraPos.y, p.z);
        }
    }
}
