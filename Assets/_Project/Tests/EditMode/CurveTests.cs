using Gerald.Config;
using NUnit.Framework;

namespace Gerald.Tests
{
    public class CurveTests
    {
        private static readonly CurvePoint[] Speed =
        {
            new CurvePoint(0f, 9f),
            new CurvePoint(300f, 9.5f),
            new CurvePoint(1000f, 10.5f),
        };

        [Test]
        public void ClampsBeforeFirstAndAfterLastPoint()
        {
            Assert.AreEqual(9f, Curve.Evaluate(Speed, -50f), 1e-5f);
            Assert.AreEqual(10.5f, Curve.Evaluate(Speed, 5000f), 1e-5f);
        }

        [Test]
        public void HitsPointsExactly()
        {
            Assert.AreEqual(9f, Curve.Evaluate(Speed, 0f), 1e-5f);
            Assert.AreEqual(9.5f, Curve.Evaluate(Speed, 300f), 1e-5f);
            Assert.AreEqual(10.5f, Curve.Evaluate(Speed, 1000f), 1e-5f);
        }

        [Test]
        public void InterpolatesLinearlyBetweenPoints()
        {
            Assert.AreEqual(9.25f, Curve.Evaluate(Speed, 150f), 1e-5f);
            Assert.AreEqual(10f, Curve.Evaluate(Speed, 650f), 1e-5f);
        }

        [Test]
        public void EmptyOrNullReturnsFallback()
        {
            Assert.AreEqual(3f, Curve.Evaluate((CurvePoint[])null, 10f, 3f));
            Assert.AreEqual(3f, Curve.Evaluate(new CurvePoint[0], 10f, 3f));
        }

        [Test]
        public void SinglePointIsConstant()
        {
            var one = new[] { new CurvePoint(100f, 2f) };
            Assert.AreEqual(2f, Curve.Evaluate(one, 0f));
            Assert.AreEqual(2f, Curve.Evaluate(one, 1000f));
        }

        [Test]
        public void SpeedIndexedTableInterpolates()
        {
            var pts = new[] { new SpeedPoint(7f, 0.9f), new SpeedPoint(8f, 0.95f) };
            Assert.AreEqual(0.925f, Curve.Evaluate(pts, 7.5f), 1e-5f);
            Assert.AreEqual(0.95f, Curve.Evaluate(pts, 20f), 1e-5f);
        }

        [Test]
        public void IntegerCurvesRoundUp()
        {
            var taps = new CurveData { points = new[] { new CurvePoint(0f, 12f), new CurvePoint(3000f, 13f) } };
            Assert.AreEqual(12, taps.EvaluateCeil(0f));
            Assert.AreEqual(13, taps.EvaluateCeil(1500f)); // 12.5 -> 13
            Assert.AreEqual(13, taps.EvaluateCeil(3000f));
        }

        [Test]
        public void SortCheck()
        {
            Assert.IsTrue(Curve.IsSorted(Speed));
            Assert.IsFalse(Curve.IsSorted(new[] { new CurvePoint(10f, 1f), new CurvePoint(5f, 1f) }));
        }
    }
}
