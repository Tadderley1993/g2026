using Gerald.Config;

namespace Gerald.Rules
{
    /// <summary>Where Gerald's speed multiplier is in its timeline.</summary>
    public enum SpeedPhase
    {
        /// <summary>Full target speed (x1).</summary>
        Normal,
        /// <summary>Just hit: held at (1 - hit.speedLossFrac) for hit.slowHoldTime.</summary>
        HitHold,
        /// <summary>Ramping back to x1 over hit.speedRecoveryTime.</summary>
        HitRamp,
        /// <summary>Espresso: espresso.speedMult for espresso.duration.</summary>
        Boost,
        /// <summary>After espresso: espresso.dipSpeedMult for espresso.dipHoldTime.</summary>
        DipHold,
        /// <summary>Ramping back to x1 over espresso.fastRecoveryTime.</summary>
        DipRamp,
    }

    /// <summary>
    /// Gerald's speed multiplier on top of the distance speed curve (hits, espresso).
    /// Pure C#, allocation-free. The run speed is targetSpeed(distance) x Multiplier.
    /// "Recovered" (used by the mob's clean-running regrowth) = Normal or Boost.
    /// Hits during Boost are ignored (espresso is invincible).
    /// </summary>
    public sealed class SpeedModel
    {
        private readonly HitConfig _hit;
        private readonly EspressoConfig _esp;
        private float _t;      // time in the current phase
        private float _low;    // multiplier at the start of a ramp

        public SpeedPhase Phase { get; private set; }
        public float Multiplier { get; private set; } = 1f;
        public bool IsBoosting => Phase == SpeedPhase.Boost;
        public bool IsRecovered => Phase == SpeedPhase.Normal || Phase == SpeedPhase.Boost;
        public bool IsInDip => Phase == SpeedPhase.DipHold || Phase == SpeedPhase.DipRamp;

        /// <summary>Seconds of boost left (0 when not boosting). Drives the espresso meter.</summary>
        public float BoostRemaining => Phase == SpeedPhase.Boost ? System.Math.Max(0f, _esp.duration - _t) : 0f;
        public float BoostFraction => _esp.duration > 0f ? BoostRemaining / _esp.duration : 0f;

        public SpeedModel(HitConfig hit, EspressoConfig espresso)
        {
            _hit = hit ?? new HitConfig();
            _esp = espresso ?? new EspressoConfig();
            Reset();
        }

        public void Reset()
        {
            Enter(SpeedPhase.Normal);
        }

        /// <summary>Obstacle hit. Returns false (no effect) while boosting.</summary>
        public bool ApplyHit()
        {
            if (Phase == SpeedPhase.Boost) return false;
            Enter(SpeedPhase.HitHold);
            return true;
        }

        /// <summary>Espresso boost starts (or restarts its timer if already boosting).</summary>
        public void StartBoost() => Enter(SpeedPhase.Boost);

        /// <summary>Advance time. Returns the phase after the step.</summary>
        public SpeedPhase Tick(float dt)
        {
            if (dt <= 0f) return Phase;
            _t += dt;
            // Loop so a long frame can pass through several short phases.
            for (int guard = 0; guard < 6; guard++)
            {
                float len = PhaseLength(Phase);
                if (Phase == SpeedPhase.Normal || _t < len) break;
                float over = _t - len;
                Enter(Next(Phase));
                _t = over;
            }
            UpdateMultiplier();
            return Phase;
        }

        private void Enter(SpeedPhase p)
        {
            Phase = p;
            _t = 0f;
            switch (p)
            {
                case SpeedPhase.HitHold: _low = 1f - _hit.speedLossFrac; break;
                case SpeedPhase.DipHold: _low = _esp.dipSpeedMult; break;
                case SpeedPhase.HitRamp:
                case SpeedPhase.DipRamp:
                    break; // _low carries over from the hold
            }
            UpdateMultiplier();
        }

        private void UpdateMultiplier()
        {
            switch (Phase)
            {
                case SpeedPhase.Normal: Multiplier = 1f; break;
                case SpeedPhase.Boost: Multiplier = _esp.speedMult > 0f ? _esp.speedMult : 1f; break;
                case SpeedPhase.HitHold:
                case SpeedPhase.DipHold: Multiplier = _low; break;
                case SpeedPhase.HitRamp:
                case SpeedPhase.DipRamp:
                    float len = PhaseLength(Phase);
                    float k = len > 0f ? _t / len : 1f;
                    if (k > 1f) k = 1f;
                    Multiplier = _low + (1f - _low) * k;
                    break;
            }
        }

        private float PhaseLength(SpeedPhase p)
        {
            switch (p)
            {
                case SpeedPhase.HitHold: return _hit.slowHoldTime;
                case SpeedPhase.HitRamp: return _hit.speedRecoveryTime;
                case SpeedPhase.Boost: return _esp.duration;
                case SpeedPhase.DipHold: return _esp.dipHoldTime;
                case SpeedPhase.DipRamp: return _esp.fastRecoveryTime;
                default: return float.MaxValue;
            }
        }

        private static SpeedPhase Next(SpeedPhase p)
        {
            switch (p)
            {
                case SpeedPhase.HitHold: return SpeedPhase.HitRamp;
                case SpeedPhase.Boost: return SpeedPhase.DipHold;
                case SpeedPhase.DipHold: return SpeedPhase.DipRamp;
                default: return SpeedPhase.Normal;
            }
        }
    }
}
