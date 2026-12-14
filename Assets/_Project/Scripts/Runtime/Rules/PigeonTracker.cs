using Gerald.Config;

namespace Gerald.Rules
{
    public enum PigeonState
    {
        Idle,
        /// <summary>Edge marker follows Gerald's height.</summary>
        Tracking,
        /// <summary>Height locked; marker flashes for pigeon.lockTime.</summary>
        Locked,
        /// <summary>Pigeon flying straight through at the locked height.</summary>
        Flying,
    }

    /// <summary>
    /// Jetpack Joyride-style pigeon (decisions A8, balance.json "pigeon"). Pure C#.
    /// 1) Tracking for endless.curves.pigeonTrackingTime(distance at spawn): height follows
    ///    Gerald's centre, clamped to [minHeight, maxHeight].
    /// 2) Locked for lockTime.
    /// 3) Flying: enters at startX (right screen edge + spawnOffsetM) and moves toward Gerald at
    ///    runSpeed + flightSpeed (it flies at flightSpeed over the ground while the world scrolls).
    /// </summary>
    public sealed class PigeonTracker
    {
        private float _t;

        public PigeonState State { get; private set; } = PigeonState.Idle;
        public float Height { get; private set; }
        public float TrackingTime { get; private set; }
        /// <summary>Metres ahead of Gerald's centre while flying.</summary>
        public float X { get; private set; }

        /// <summary>Tracking time at a run distance (3 s early to 1.5 s later in v1).</summary>
        public static float TrackingTimeAt(CurveData curve, float distance) => curve != null ? curve.Evaluate(distance) : 0f;

        public void Begin(float trackingTime, float geraldCentreY, PigeonConfig c)
        {
            TrackingTime = trackingTime > 0f ? trackingTime : 0f;
            _t = 0f;
            Height = ClampHeight(geraldCentreY, c);
            State = PigeonState.Tracking;
        }

        /// <summary>
        /// Advance. Returns true on the step the state changed (for events).
        /// startX is where the pigeon appears when it launches.
        /// </summary>
        public bool Tick(float dt, float geraldCentreY, float runSpeed, float startX, PigeonConfig c)
        {
            if (State == PigeonState.Idle || dt <= 0f) return false;
            PigeonState before = State;
            switch (State)
            {
                case PigeonState.Tracking:
                    _t += dt;
                    Height = ClampHeight(geraldCentreY, c);
                    if (_t >= TrackingTime)
                    {
                        _t -= TrackingTime;
                        State = PigeonState.Locked;
                    }
                    break;
                case PigeonState.Locked:
                    _t += dt;
                    if (_t >= c.lockTime)
                    {
                        float over = _t - c.lockTime;
                        State = PigeonState.Flying;
                        X = startX - (runSpeed + c.flightSpeed) * over;
                    }
                    break;
                case PigeonState.Flying:
                    X -= (runSpeed + c.flightSpeed) * dt;
                    break;
            }
            return State != before;
        }

        public void Stop() => State = PigeonState.Idle;

        private static float ClampHeight(float y, PigeonConfig c)
        {
            if (y < c.minHeight) return c.minHeight;
            if (y > c.maxHeight) return c.maxHeight;
            return y;
        }
    }
}
