using System;
using UnityEngine;

namespace Gerald.Config
{
    /// <summary>One {distance, value} point of a balance.json curve.</summary>
    [Serializable]
    public class CurvePoint
    {
        public float distance;
        public float value;

        public CurvePoint() { }
        public CurvePoint(float distance, float value) { this.distance = distance; this.value = value; }
    }

    /// <summary>One {speed, value} point (fairness.minGapTimeTable is indexed by speed).</summary>
    [Serializable]
    public class SpeedPoint
    {
        public float speed;
        public float value;

        public SpeedPoint() { }
        public SpeedPoint(float speed, float value) { this.speed = speed; this.value = value; }
    }

    /// <summary>A balance.json curve block: { "_doc", "points": [ {distance, value} ] }.</summary>
    [Serializable]
    public class CurveData
    {
        public CurvePoint[] points = new CurvePoint[0];

        public float Evaluate(float distance) => Curve.Evaluate(points, distance);

        /// <summary>For integer-valued curves (e.g. mashTapsRequired): rounded up, per balance-notes.</summary>
        public int EvaluateCeil(float distance) => Curve.CeilToInt(Curve.Evaluate(points, distance));
    }

    /// <summary>
    /// Piecewise-linear curve helper. Points must be sorted by x ascending
    /// (BalanceValidator checks this at load). Outside the range the first/last
    /// value is held (clamped). Empty or null arrays return the fallback.
    /// Pure and allocation-free, so it is safe to call every frame.
    /// </summary>
    public static class Curve
    {
        public static float Evaluate(CurvePoint[] points, float x, float fallback = 0f)
        {
            if (points == null || points.Length == 0) return fallback;
            if (x <= points[0].distance) return points[0].value;
            int last = points.Length - 1;
            if (x >= points[last].distance) return points[last].value;

            for (int i = 1; i <= last; i++)
            {
                CurvePoint b = points[i];
                if (x <= b.distance)
                {
                    CurvePoint a = points[i - 1];
                    float span = b.distance - a.distance;
                    if (span <= 0f) return b.value; // duplicate x: take the later point
                    return Mathf.Lerp(a.value, b.value, (x - a.distance) / span);
                }
            }
            return points[last].value;
        }

        public static float Evaluate(SpeedPoint[] points, float x, float fallback = 0f)
        {
            if (points == null || points.Length == 0) return fallback;
            if (x <= points[0].speed) return points[0].value;
            int last = points.Length - 1;
            if (x >= points[last].speed) return points[last].value;

            for (int i = 1; i <= last; i++)
            {
                SpeedPoint b = points[i];
                if (x <= b.speed)
                {
                    SpeedPoint a = points[i - 1];
                    float span = b.speed - a.speed;
                    if (span <= 0f) return b.value;
                    return Mathf.Lerp(a.value, b.value, (x - a.speed) / span);
                }
            }
            return points[last].value;
        }

        /// <summary>Round up, tolerating float noise (12.00001 stays 12).</summary>
        public static int CeilToInt(float v) => Mathf.CeilToInt(v - 1e-4f);

        /// <summary>True if x values never decrease. Used by the validator.</summary>
        public static bool IsSorted(CurvePoint[] points)
        {
            if (points == null) return true;
            for (int i = 1; i < points.Length; i++)
                if (points[i].distance < points[i - 1].distance) return false;
            return true;
        }

        public static bool IsSorted(SpeedPoint[] points)
        {
            if (points == null) return true;
            for (int i = 1; i < points.Length; i++)
                if (points[i].speed < points[i - 1].speed) return false;
            return true;
        }
    }
}
