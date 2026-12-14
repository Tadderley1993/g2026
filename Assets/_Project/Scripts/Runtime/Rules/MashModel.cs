using System;
using Gerald.Config;

namespace Gerald.Rules
{
    public enum MashState
    {
        Idle,
        Running,
        Success,
        Fail,
    }

    /// <summary>One mash's difficulty, worked out from distance and earlier escapes this run.</summary>
    public struct MashSpec
    {
        public int Taps;
        public float TimeLimit;
        public float MaxTapGap;
        public float FirstTapGrace;
    }

    /// <summary>
    /// Button-mash escape (decisions A4, tightened 2026-12-14). Pure C#.
    /// Reaching the taps = Success. Fail if time runs out OR the player taps too slowly
    /// (more than MaxTapGap seconds between taps; FirstTapGrace before the first tap).
    /// Harder with distance (endless.curves.mash*) and with every earlier escape this run.
    /// </summary>
    public sealed class MashModel
    {
        private float _decay;

        public MashState State { get; private set; } = MashState.Idle;
        public int Required { get; private set; }
        public float TimeLimit { get; private set; }
        public float Elapsed { get; private set; }
        /// <summary>Taps counted toward the goal (after decay).</summary>
        public float Progress { get; private set; }
        /// <summary>Whole taps shown to the player.</summary>
        public int Taps => (int)Progress;
        public float TimeLeft => Math.Max(0f, TimeLimit - Elapsed);
        public float TimeFraction => TimeLimit > 0f ? TimeLeft / TimeLimit : 0f;

        /// <summary>Taps required at a distance: curve value rounded up, at least 1.</summary>
        public static int TapsRequiredAt(CurveData curve, float distance)
        {
            int n = curve != null ? curve.EvaluateCeil(distance) : 1;
            return n < 1 ? 1 : n;
        }

        /// <summary>Difficulty for a catch at this distance after this many escapes in the run.</summary>
        public static MashSpec SpecFor(EndlessCurves curves, MashConfig m, float distance, int escapesSoFar)
        {
            int e = Math.Max(0, escapesSoFar);
            var spec = new MashSpec();
            spec.Taps = TapsRequiredAt(curves != null ? curves.mashTapsRequired : null, distance) + e * Math.Max(0, m.extraTapsPerEscape);

            float time = curves != null && curves.mashTimeLimit != null && curves.mashTimeLimit.points != null && curves.mashTimeLimit.points.Length > 0
                ? curves.mashTimeLimit.Evaluate(distance) : m.timeLimit;
            spec.TimeLimit = Math.Max(m.minTimeLimit, time * Pow(m.timeScalePerEscape, e));

            float gap = curves != null && curves.mashMaxTapGap != null && curves.mashMaxTapGap.points != null && curves.mashMaxTapGap.points.Length > 0
                ? curves.mashMaxTapGap.Evaluate(distance) : 0f; // 0 = no too-slow rule
            spec.MaxTapGap = gap > 0f ? Math.Max(m.minMaxTapGap, gap * Pow(m.tapGapScalePerEscape, e)) : 0f;
            spec.FirstTapGrace = m.firstTapGrace;
            return spec;
        }

        private static float Pow(float b, int e)
        {
            if (b <= 0f) b = 1f;
            float r = 1f;
            for (int i = 0; i < e; i++) r *= b;
            return r;
        }

        private float _maxTapGap, _firstTapGrace;

        /// <summary>Seconds since the last tap (or since the start).</summary>
        public float SinceLastTap { get; private set; }

        /// <summary>True if the last Fail came from tapping too slowly rather than the clock.</summary>
        public bool FailedTooSlow { get; private set; }

        public void Begin(MashSpec spec, float decayPerSecond)
        {
            Begin(spec.Taps, spec.TimeLimit, decayPerSecond);
            _maxTapGap = Math.Max(0f, spec.MaxTapGap);
            _firstTapGrace = Math.Max(0f, spec.FirstTapGrace);
        }

        public void Begin(int required, float timeLimit, float decayPerSecond)
        {
            _maxTapGap = 0f;
            _firstTapGrace = 0f;
            SinceLastTap = 0f;
            FailedTooSlow = false;
            Required = Math.Max(1, required);
            TimeLimit = timeLimit;
            _decay = Math.Max(0f, decayPerSecond);
            Elapsed = 0f;
            Progress = 0f;
            State = MashState.Running;
        }

        public MashState Tap()
        {
            if (State != MashState.Running) return State;
            Progress += 1f;
            SinceLastTap = 0f;
            if (Progress >= Required) State = MashState.Success;
            return State;
        }

        public MashState Tick(float dt)
        {
            if (State != MashState.Running || dt <= 0f) return State;
            Elapsed += dt;
            SinceLastTap += dt;
            Progress = Math.Max(0f, Progress - _decay * dt);
            if (Elapsed >= TimeLimit) { State = MashState.Fail; return State; }
            if (_maxTapGap > 0f)
            {
                float allowed = Progress <= 0f && Taps == 0 ? Math.Max(_firstTapGrace, _maxTapGap) : _maxTapGap;
                if (SinceLastTap > allowed) { State = MashState.Fail; FailedTooSlow = true; }
            }
            return State;
        }

        public void Cancel() => State = MashState.Idle;
    }
}
