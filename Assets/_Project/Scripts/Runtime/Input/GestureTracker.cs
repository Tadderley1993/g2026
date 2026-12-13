using UnityEngine;

namespace Gerald.Controls
{
    /// <summary>
    /// Pure gesture logic: turns per-touch positions and times into Jump / SlideOrDrop
    /// intents. No Unity input APIs here, so EditMode tests can drive it directly.
    ///
    /// Rules (thresholds from balance.json player block):
    /// - Swipe down: the touch moves down by at least swipeDownMinPixels within
    ///   swipeMaxTime of touching, and mostly downward. Fires as soon as the threshold
    ///   is crossed (doesn't wait for finger-up).
    /// - Tap (jumpOnPress = false, the default): fires on finger-up if it wasn't a swipe,
    ///   or as soon as a still touch is held past swipeMaxTime.
    /// - Tap (jumpOnPress = true): fires on finger-down. A later swipe on the same touch
    ///   still fires SlideOrDrop (which becomes a fast drop in the air).
    /// - Each touch fires at most one tap and one swipe.
    /// </summary>
    public sealed class GestureTracker
    {
        public const int MaxTouches = 10;

        private struct Slot
        {
            public bool InUse;
            public bool Seen;
            public int TouchId;
            public bool TapSent;
            public bool SwipeSent;
            public bool Blocked;
        }

        private readonly Slot[] _slots = new Slot[MaxTouches];

        public float SwipeDownMinPixels { get; set; }
        public float SwipeMaxTime { get; set; }
        public bool JumpOnPress { get; set; }

        public GestureTracker(float swipeDownMinPixels, float swipeMaxTime, bool jumpOnPress)
        {
            SwipeDownMinPixels = swipeDownMinPixels;
            SwipeMaxTime = swipeMaxTime;
            JumpOnPress = jumpOnPress;
        }

        /// <summary>Call before feeding this frame's touches.</summary>
        public void BeginFrame()
        {
            for (int i = 0; i < _slots.Length; i++) _slots[i].Seen = false;
        }

        /// <summary>Call after feeding this frame's touches: forgets touches that vanished without an end.</summary>
        public void EndFrame()
        {
            for (int i = 0; i < _slots.Length; i++)
                if (_slots[i].InUse && !_slots[i].Seen) _slots[i].InUse = false;
        }

        /// <summary>
        /// Feed one touch for this frame. Screen pixels, y up (Input System convention).
        /// blocked = the touch started over a UI button, so it never makes a gesture.
        /// Returns true with an intent when the touch produced one this call.
        /// </summary>
        public bool Process(int touchId, Vector2 startPos, double startTime, Vector2 pos, double time,
                            bool ended, bool blocked, out PlayerIntent intent)
        {
            intent = PlayerIntent.None;
            int s = FindOrAdd(touchId, blocked, out bool isNew);
            if (s < 0) return false; // more than MaxTouches fingers: ignore extras
            ref Slot slot = ref _slots[s];
            slot.Seen = true;

            if (slot.Blocked)
            {
                if (ended) slot.InUse = false;
                return false;
            }

            double held = time - startTime;
            Vector2 delta = pos - startPos;

            if (JumpOnPress && isNew && !slot.TapSent)
            {
                slot.TapSent = true;
                intent = PlayerIntent.Jump;
                if (ended) slot.InUse = false;
                return true;
            }

            // Swipe down: far enough, fast enough, more down than sideways.
            if (!slot.SwipeSent && held <= SwipeMaxTime + 1e-6
                && -delta.y >= SwipeDownMinPixels && -delta.y > Mathf.Abs(delta.x))
            {
                slot.SwipeSent = true;
                slot.TapSent = true; // a swipe is never also a tap
                intent = PlayerIntent.SlideOrDrop;
                if (ended) slot.InUse = false;
                return true;
            }

            if (!JumpOnPress && !slot.TapSent && !slot.SwipeSent)
            {
                // Finger-up: a tap unless it was a slow downward drag.
                // Still held past swipeMaxTime: it can't become a swipe any more, so jump now.
                bool still = delta.sqrMagnitude < SwipeDownMinPixels * SwipeDownMinPixels;
                bool fire = ended ? -delta.y < SwipeDownMinPixels : (held > SwipeMaxTime && still);
                if (fire)
                {
                    slot.TapSent = true;
                    if (ended) slot.InUse = false;
                    intent = PlayerIntent.Jump;
                    return true;
                }
            }

            if (ended) slot.InUse = false;
            return false;
        }

        private int FindOrAdd(int touchId, bool blocked, out bool isNew)
        {
            isNew = false;
            int free = -1;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].InUse)
                {
                    if (_slots[i].TouchId == touchId) return i;
                }
                else if (free < 0)
                {
                    free = i;
                }
            }
            if (free < 0) return -1;
            isNew = true;
            _slots[free] = new Slot { InUse = true, TouchId = touchId, Blocked = blocked };
            return free;
        }
    }
}
