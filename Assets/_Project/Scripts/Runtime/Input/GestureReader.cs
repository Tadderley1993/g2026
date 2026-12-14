using System.Collections.Generic;
using Gerald.Config;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using ETouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using ETouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Gerald.Controls
{
    /// <summary>
    /// The only file that reads raw input. Touches (Input System EnhancedTouch) and the
    /// editor keyboard become PlayerIntents sent to one sink (Gerald's controller).
    /// Tests and bots skip this and call the sink's OnIntent directly.
    ///
    /// Keyboard fallback (editor play without Unity Remote):
    ///   Space / Up / W = Jump, Down / S = SlideOrDrop, F = Throw, P = DropPeel.
    /// In the Editor the mouse can also act as a finger (simulateTouchInEditor).
    ///
    /// Needs Player Settings > Active Input Handling = "Input System Package (New)" or "Both".
    /// </summary>
    [DefaultExecutionOrder(-100)] // read input before gameplay updates
    public sealed class GestureReader : MonoBehaviour
    {
        [Tooltip("Component implementing IPlayerIntentSink (Gerald's controller).")]
        [SerializeField] private MonoBehaviour sink;

        [Tooltip("Editor only: mouse clicks/drags act as touches.")]
        [SerializeField] private bool simulateTouchInEditor = true;

        [SerializeField] private bool keyboardFallback = true;

        /// <summary>
        /// On-screen buttons (UiTouchBlocker) register their RectTransforms here so a touch
        /// that starts on a button never also jumps. Screen Space Overlay canvas assumed.
        /// </summary>
        public static readonly List<RectTransform> UiBlockers = new List<RectTransform>(8);

        private IPlayerIntentSink _sink;
        private GestureTracker _tracker;

        public IPlayerIntentSink Sink
        {
            get => _sink;
            set => _sink = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => UiBlockers.Clear();

        private void Awake()
        {
            _sink = sink as IPlayerIntentSink;
            if (sink != null && _sink == null)
                Debug.LogError("[GestureReader] '" + sink.name + "' does not implement IPlayerIntentSink.", this);

            PlayerConfig p = Balance.Data.player;
            _tracker = new GestureTracker(p.swipeDownMinPixels, p.swipeMaxTime, p.jumpOnPress);
        }

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
#if UNITY_EDITOR
            if (simulateTouchInEditor) TouchSimulation.Enable();
#endif
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            if (simulateTouchInEditor) TouchSimulation.Disable();
#endif
            EnhancedTouchSupport.Disable();
        }

        private void Update()
        {
            if (_sink == null) return;
            ReadTouches();
            if (keyboardFallback) ReadKeyboard();
        }

        private void ReadTouches()
        {
            _tracker.BeginFrame();
            var touches = ETouch.activeTouches; // ReadOnlyArray struct: no allocation
            for (int i = 0; i < touches.Count; i++)
            {
                ETouch t = touches[i];
                ETouchPhase phase = t.phase;
                if (phase == ETouchPhase.None) continue;
                bool ended = phase == ETouchPhase.Ended || phase == ETouchPhase.Canceled;
                Vector2 start = t.startScreenPosition;
                bool blocked = IsBlocked(start);

                if (_tracker.Process(t.touchId, start, t.startTime, t.screenPosition, t.time,
                                     ended, blocked, out PlayerIntent intent)
                    && phase != ETouchPhase.Canceled)
                {
                    _sink.OnIntent(intent);
                }
            }
            _tracker.EndFrame();
        }

        private void ReadKeyboard()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            if (kb.spaceKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
                _sink.OnIntent(PlayerIntent.Jump);
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
                _sink.OnIntent(PlayerIntent.SlideOrDrop);
            if (kb.fKey.wasPressedThisFrame)
                _sink.OnIntent(PlayerIntent.Throw);
            if (kb.pKey.wasPressedThisFrame)
                _sink.OnIntent(PlayerIntent.DropPeel);
        }

        private static bool IsBlocked(Vector2 screenPos)
        {
            for (int i = 0; i < UiBlockers.Count; i++)
            {
                RectTransform rt = UiBlockers[i];
                if (rt != null && RectTransformUtility.RectangleContainsScreenPoint(rt, screenPos, null)) return true;
            }
            return false;
        }
    }
}
