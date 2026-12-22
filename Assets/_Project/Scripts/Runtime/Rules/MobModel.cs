using System;
using Gerald.Config;

namespace Gerald.Rules
{
    /// <summary>What happened in one mob step.</summary>
    public struct MobStepResult
    {
        /// <summary>The mob reached a peel this step and slipped.</summary>
        public bool Slipped;
        /// <summary>Track position of the peel it slipped on.</summary>
        public double SlipTrackPosition;
        /// <summary>Gap is at or below mob.catchGap (the caller decides if it's a catch: invulnerability).</summary>
        public bool AtCatchGap;
    }

    /// <summary>
    /// The mob as a speed gap (decisions A3, balance.json "mob" doc). Pure C#, allocation-free.
    ///
    /// gapRate = geraldSpeed - mobSpeed + (clean ? regrowRate(distance) : 0) + slipRate
    ///   mobSpeed = targetSpeed x (1 + hitSurgeFrac) for hitSurgeTime after a hit, else targetSpeed
    ///   clean    = Gerald's speed fully recovered and no surge active
    ///   slipRate = peels.mobSlipGapGain / peels.mobSlipDuration while slipping
    /// Gap clamps to [0, maxGap] and runs from the mob's front edge to Gerald's back edge, the same
    /// as MobView draws it. Peels lie on the road at a track position. Nothing happens when one is
    /// dropped: the mob keeps its speed until its front has run peels.mobSlipStepInM past the peel,
    /// on or off screen, and only then slips.
    /// </summary>
    public sealed class MobModel
    {
        private readonly MobConfig _m;
        private readonly PeelsConfig _p;
        private readonly double[] _peels;
        private int _peelCount;
        private float _surgeTimer;
        private float _slipTimer;

        public float Gap { get; private set; }
        public float MaxGap => _m.maxGap;
        public bool IsSurging => _surgeTimer > 0f;
        public bool IsSlipping => _slipTimer > 0f;
        public int PeelsOnGround => _peelCount;
        public bool CanDropPeel => _peelCount < _peels.Length;
        /// <summary>0 = caught, 1 = as far back as it gets. For the HUD bar.</summary>
        public float GapFraction => _m.maxGap > 0f ? Gap / _m.maxGap : 0f;

        public MobModel(MobConfig mob, PeelsConfig peels)
        {
            _m = mob ?? new MobConfig();
            _p = peels ?? new PeelsConfig();
            _peels = new double[Math.Max(0, _p.maxPeelsOnGround)];
            Reset();
        }

        public void Reset()
        {
            Gap = Clamp(_m.startGap);
            _surgeTimer = 0f;
            _slipTimer = 0f;
            _peelCount = 0;
        }

        /// <summary>Gerald was hit: the mob lunges for hitSurgeTime.</summary>
        public void OnGeraldHit() => _surgeTimer = _m.hitSurgeTime;

        public void SetGap(float gap) => Gap = Clamp(gap);

        /// <summary>Push the mob back to at least this gap (espresso start).</summary>
        public void PushBackTo(float gap)
        {
            if (Gap < gap) Gap = Clamp(gap);
        }

        /// <summary>Pure gap-rate formula (m/s). Exposed for tests and the HUD.</summary>
        public static float GapRate(float geraldSpeed, float mobSpeed, bool clean, float regrowRate, float slipRate)
            => geraldSpeed - mobSpeed + (clean ? regrowRate : 0f) + slipRate;

        public float MobSpeed(float targetSpeed) => targetSpeed * (1f + (_surgeTimer > 0f ? _m.hitSurgeFrac : 0f));

        /// <summary>
        /// Advance dt seconds. geraldBackTrackPos = track position of Gerald's back edge.
        /// regrowRate = endless.curves.mobRegrowRate at the current distance.
        /// </summary>
        public MobStepResult Step(float dt, float geraldSpeed, float targetSpeed, bool geraldRecovered,
                                  float regrowRate, double geraldBackTrackPos)
        {
            var r = new MobStepResult();
            if (dt <= 0f) { r.AtCatchGap = Gap <= _m.catchGap; return r; }

            bool clean = geraldRecovered && _surgeTimer <= 0f;
            float slipRate = (_slipTimer > 0f && _p.mobSlipDuration > 0f) ? _p.mobSlipGapGain / _p.mobSlipDuration : 0f;
            float rate = GapRate(geraldSpeed, MobSpeed(targetSpeed), clean, regrowRate, slipRate);
            Gap = Clamp(Gap + rate * dt);

            if (_surgeTimer > 0f) _surgeTimer -= dt;
            if (_slipTimer > 0f) _slipTimer -= dt;

            double mobFront = geraldBackTrackPos - Gap;
            double slipLine = mobFront - _p.mobSlipStepInM;
            for (int i = _peelCount - 1; i >= 0; i--)
            {
                if (_peels[i] > slipLine) continue;
                r.Slipped = true;
                r.SlipTrackPosition = _peels[i];
                RemovePeelAt(i);
                _slipTimer = _p.mobSlipDuration;
            }

            r.AtCatchGap = Gap <= _m.catchGap;
            return r;
        }

        /// <summary>Drop a peel at a track position. False if peels.maxPeelsOnGround are already down.</summary>
        public bool TryDropPeel(double trackPos)
        {
            if (_peelCount >= _peels.Length) return false;
            _peels[_peelCount++] = trackPos;
            return true;
        }

        public double PeelAt(int index) => _peels[index];

        private void RemovePeelAt(int i)
        {
            _peelCount--;
            for (int k = i; k < _peelCount; k++) _peels[k] = _peels[k + 1];
        }

        private float Clamp(float g)
        {
            float max = _m.maxGap > 0f ? _m.maxGap : float.MaxValue;
            return g < 0f ? 0f : (g > max ? max : g);
        }
    }
}
