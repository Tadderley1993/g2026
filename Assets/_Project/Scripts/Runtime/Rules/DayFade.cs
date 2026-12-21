using System;

namespace Gerald.Rules
{
    /// <summary>
    /// Which two lightings show at a run distance, and how far the blend between them is.
    /// Three lightings (0 dawn, 1 sunrise, 2 morning), two slow fades. Depends on distance
    /// only, so a restart or a jump to any distance is always right.
    /// </summary>
    public readonly struct DayFade
    {
        /// <summary>Lighting being faded out: 0 (dawn) or 1 (sunrise). The next one is From + 1.</summary>
        public readonly int From;
        /// <summary>0 = all From, 1 = all From + 1. Eased, so a fade never starts or stops suddenly.</summary>
        public readonly float Blend;

        public DayFade(int from, float blend)
        {
            From = from;
            Blend = blend;
        }

        public static DayFade At(double distance, float dawnEndsM, float sunriseFullM, float morningFullM)
        {
            return distance < sunriseFullM
                ? new DayFade(0, Ease(distance, dawnEndsM, sunriseFullM))
                : new DayFade(1, Ease(distance, sunriseFullM, morningFullM));
        }

        private static float Ease(double d, float start, float end)
        {
            if (end <= start) return d >= end ? 1f : 0f;
            double t = Math.Min(1.0, Math.Max(0.0, (d - start) / (end - start)));
            return (float)(t * t * (3.0 - 2.0 * t));
        }
    }
}
