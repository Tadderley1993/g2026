using Gerald.Controls;
using NUnit.Framework;
using UnityEngine;

namespace Gerald.Tests
{
    public class GestureTrackerTests
    {
        private const float MinPx = 60f;
        private const float MaxTime = 0.25f;
        private static readonly Vector2 Start = new Vector2(500f, 500f);

        private static PlayerIntent Feed(GestureTracker g, int id, Vector2 pos, double t, bool ended, bool blocked = false)
        {
            g.BeginFrame();
            g.Process(id, Start, 0.0, pos, t, ended, blocked, out PlayerIntent intent);
            g.EndFrame();
            return intent;
        }

        [Test]
        public void QuickTapJumpsOnRelease()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start, 0.0, false));
            Assert.AreEqual(PlayerIntent.Jump, Feed(g, 1, Start + new Vector2(3f, -5f), 0.08, true));
        }

        [Test]
        public void SwipeDownSlidesBeforeRelease()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Feed(g, 1, Start, 0.0, false);
            Assert.AreEqual(PlayerIntent.SlideOrDrop, Feed(g, 1, Start + new Vector2(5f, -70f), 0.1, false));
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start + new Vector2(5f, -90f), 0.15, true), "no jump after a swipe");
        }

        [Test]
        public void FlickThatEndsInOneFrameStillSlides()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Assert.AreEqual(PlayerIntent.SlideOrDrop, Feed(g, 1, Start + new Vector2(0f, -120f), 0.05, true));
        }

        [Test]
        public void SlowDragDownIsNeitherSwipeNorTap()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Feed(g, 1, Start, 0.0, false);
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start + new Vector2(0f, -100f), 0.6, true));
        }

        [Test]
        public void HeldStillTouchJumpsAfterSwipeWindow()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Feed(g, 1, Start, 0.0, false);
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start, 0.2, false));
            Assert.AreEqual(PlayerIntent.Jump, Feed(g, 1, Start, 0.3, false));
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start, 0.5, true), "only one jump per touch");
        }

        [Test]
        public void SidewaysSwipeIsNotASlide()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Feed(g, 1, Start, 0.0, false);
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start + new Vector2(120f, -70f), 0.1, false));
        }

        [Test]
        public void JumpOnPressFiresImmediately()
        {
            var g = new GestureTracker(MinPx, MaxTime, true);
            Assert.AreEqual(PlayerIntent.Jump, Feed(g, 1, Start, 0.0, false));
            Assert.AreEqual(PlayerIntent.SlideOrDrop, Feed(g, 1, Start + new Vector2(0f, -80f), 0.1, false));
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start + new Vector2(0f, -80f), 0.12, true));
        }

        [Test]
        public void BlockedTouchesNeverFire()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            Feed(g, 1, Start, 0.0, false, true);
            Assert.AreEqual(PlayerIntent.None, Feed(g, 1, Start, 0.05, true, true));
        }

        [Test]
        public void TwoFingersAreTrackedSeparately()
        {
            var g = new GestureTracker(MinPx, MaxTime, false);
            g.BeginFrame();
            g.Process(1, Start, 0.0, Start, 0.0, false, false, out _);
            g.Process(2, Start, 0.0, Start, 0.0, false, false, out _);
            g.EndFrame();
            g.BeginFrame();
            g.Process(1, Start, 0.0, Start, 0.05, true, false, out PlayerIntent a);
            g.Process(2, Start, 0.0, Start, 0.06, true, false, out PlayerIntent b);
            g.EndFrame();
            Assert.AreEqual(PlayerIntent.Jump, a);
            Assert.AreEqual(PlayerIntent.Jump, b);
        }
    }
}
