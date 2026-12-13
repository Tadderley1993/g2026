using UnityEngine;

namespace Gerald.UI
{
    /// <summary>
    /// Fits this RectTransform to Screen.safeArea (notch, home indicator, rounded corners).
    /// Put every HUD / menu element under one of these; full-screen dim backgrounds can sit
    /// outside it. Re-fits only when the safe area or screen size changes.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rt;
        private Rect _lastSafe;
        private int _lastW, _lastH;

        private void Awake()
        {
            _rt = (RectTransform)transform;
            Apply();
        }

        private void Update()
        {
            if (Screen.safeArea != _lastSafe || Screen.width != _lastW || Screen.height != _lastH) Apply();
        }

        private void Apply()
        {
            Rect safe = Screen.safeArea;
            _lastSafe = safe;
            _lastW = Screen.width;
            _lastH = Screen.height;
            if (_lastW <= 0 || _lastH <= 0) return;
            Vector2 min = new Vector2(safe.xMin / _lastW, safe.yMin / _lastH);
            Vector2 max = new Vector2(safe.xMax / _lastW, safe.yMax / _lastH);
            _rt.anchorMin = min;
            _rt.anchorMax = max;
            _rt.offsetMin = Vector2.zero;
            _rt.offsetMax = Vector2.zero;
        }
    }
}
