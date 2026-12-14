using Gerald.Config;
using Gerald.Rules;
using NUnit.Framework;

namespace Gerald.Tests
{
    /// <summary>2026-12-14: mash gets harder with distance and with each escape; tapping too slowly fails.</summary>
    public class MashDifficultyTests
    {
        private static CurveData C(params float[] dv)
        {
            var pts = new CurvePoint[dv.Length / 2];
            for (int i = 0; i < pts.Length; i++) pts[i] = new CurvePoint { distance = dv[i * 2], value = dv[i * 2 + 1] };
            return new CurveData { points = pts };
        }

        private static EndlessCurves Curves() => new EndlessCurves
        {
            mashTapsRequired = C(0, 12, 10000, 16),
            mashTimeLimit = C(0, 3f, 10000, 2.3f),
            mashMaxTapGap = C(0, 0.5f, 10000, 0.33f),
        };

        private static MashConfig Cfg() => new MashConfig
        {
            timeLimit = 3f, extraTapsPerEscape = 2, timeScalePerEscape = 0.92f, tapGapScalePerEscape = 0.92f,
            minTimeLimit = 1.8f, minMaxTapGap = 0.25f, firstTapGrace = 0.75f,
        };

        [Test] public void Harder_FurtherIntoTheRun()
        {
            MashSpec a = MashModel.SpecFor(Curves(), Cfg(), 0f, 0);
            MashSpec b = MashModel.SpecFor(Curves(), Cfg(), 10000f, 0);
            Assert.AreEqual(12, a.Taps);
            Assert.AreEqual(16, b.Taps);
            Assert.Less(b.TimeLimit, a.TimeLimit);
            Assert.Less(b.MaxTapGap, a.MaxTapGap);
        }

        [Test] public void Harder_AfterEachEscape()
        {
            MashSpec e0 = MashModel.SpecFor(Curves(), Cfg(), 0f, 0);
            MashSpec e2 = MashModel.SpecFor(Curves(), Cfg(), 0f, 2);
            Assert.AreEqual(e0.Taps + 4, e2.Taps);
            Assert.AreEqual(3f * 0.92f * 0.92f, e2.TimeLimit, 1e-4);
            Assert.Less(e2.MaxTapGap, e0.MaxTapGap);
        }

        [Test] public void Floors_AreRespected()
        {
            MashSpec s = MashModel.SpecFor(Curves(), Cfg(), 10000f, 50);
            Assert.AreEqual(1.8f, s.TimeLimit, 1e-4);
            Assert.AreEqual(0.25f, s.MaxTapGap, 1e-4);
        }

        [Test] public void TappingTooSlowly_Fails()
        {
            var m = new MashModel();
            m.Begin(new MashSpec { Taps = 12, TimeLimit = 3f, MaxTapGap = 0.5f, FirstTapGrace = 0.75f }, 0f);
            Assert.AreEqual(MashState.Running, m.Tick(0.7f), "first-tap grace");
            m.Tap();
            Assert.AreEqual(MashState.Running, m.Tick(0.45f));
            m.Tap();
            Assert.AreEqual(MashState.Fail, m.Tick(0.55f));
            Assert.IsTrue(m.FailedTooSlow);
        }

        [Test] public void SteadyTapping_Succeeds()
        {
            var m = new MashModel();
            m.Begin(new MashSpec { Taps = 12, TimeLimit = 3f, MaxTapGap = 0.5f, FirstTapGrace = 0.75f }, 0f);
            MashState s = MashState.Running;
            for (int i = 0; i < 12 && s == MashState.Running; i++) { m.Tick(0.2f); s = m.Tap(); }
            Assert.AreEqual(MashState.Success, s);
        }
    }
}
