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

    /// <summary>
    /// Button-mash escape (decisions A4). Pure C#. Taps needed = endless.curves.mashTapsRequired
    /// at the catch distance, rounded up; time limit mob.mash.timeLimit; progress decays at
    /// mob.mash.decayPerSecond (0 in v1). Reaching the taps = Success; running out of time = Fail.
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

        public void Begin(int required, float timeLimit, float decayPerSecond)
        {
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
            if (Progress >= Required) State = MashState.Success;
            return State;
        }

        public MashState Tick(float dt)
        {
            if (State != MashState.Running || dt <= 0f) return State;
            Elapsed += dt;
            Progress = Math.Max(0f, Progress - _decay * dt);
            if (Elapsed >= TimeLimit) State = MashState.Fail;
            return State;
        }

        public void Cancel() => State = MashState.Idle;
    }
}
