using System;
using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;

namespace Gerald.Rules
{
    public enum PickupType
    {
        Banana,
        Espresso,
        /// <summary>Upright trash can: auto-gives a trashLid when Gerald passes it.</summary>
        LidCan,
    }

    public struct PlannedPickup
    {
        public PickupType Type;
        /// <summary>Track position (metres along the road) of the pickup's centre.</summary>
        public double TrackPosition;
    }

    /// <summary>
    /// Decides where pickups go (balance.json "pickups" and the per-section bananaPerKm,
    /// espressoPerKm, lidCanPerKm). Pure C#, seeded, allocation-free per call.
    ///
    /// Each type draws its next position by distance from an exponential gap with mean
    /// 1000 / perKm metres (a Poisson process). Pickups are only placed in the empty road
    /// between chunks (seams and breathers), so they never overlap an obstacle, and never
    /// closer than spawn.pickupMinSpacingM to the previous pickup. A due pickup that doesn't
    /// fit waits for the next seam.
    /// </summary>
    public sealed class PickupScheduler
    {
        public const int TypeCount = 3;

        private readonly SpawnConfig _spawn;
        private readonly double[] _nextAt = new double[TypeCount];
        // False = the type had no rate where it was last drawn; its next position is a
        // section boundary and gets a real draw once a section with a rate is reached.
        private readonly bool[] _armed = new bool[TypeCount];
        private double _lastPlaced;
        private RunRandom _rng;

        public PickupScheduler(SpawnConfig spawn)
        {
            _spawn = spawn ?? new SpawnConfig();
        }

        public void Reset(RunRandom rng, double startDistance, SectionDef firstSection)
        {
            _rng = rng;
            _lastPlaced = double.MinValue / 4;
            for (int t = 0; t < TypeCount; t++) Draw(t, startDistance, firstSection);
        }

        public static float PerKm(PickupType type, SectionDef s)
        {
            if (s == null) return 0f;
            switch (type)
            {
                case PickupType.Banana: return s.bananaPerKm;
                case PickupType.Espresso: return s.espressoPerKm;
                default: return s.lidCanPerKm;
            }
        }

        /// <summary>
        /// Empty road from seamStart to seamEnd (track metres). Adds any due pickups that fit
        /// to output (cleared first). edgeBufferM keeps them off the neighbouring obstacles;
        /// sizeM is the pickup's width.
        /// </summary>
        public void PlanSeam(double seamStart, double seamEnd, SectionDef section, float edgeBufferM, float sizeM,
                             List<PlannedPickup> output)
        {
            output.Clear();
            if (_rng == null) return;
            double lo = seamStart + edgeBufferM + sizeM * 0.5;
            double hi = seamEnd - edgeBufferM - sizeM * 0.5;
            if (hi < lo) return;

            // Fill in track order: repeatedly take the earliest due type.
            for (int guard = 0; guard < 8; guard++)
            {
                int best = -1;
                for (int t = 0; t < TypeCount; t++)
                    if (_nextAt[t] <= hi && (best < 0 || _nextAt[t] < _nextAt[best])) best = t;
                if (best < 0) break;

                if (!_armed[best] || PerKm((PickupType)best, section) <= 0f)
                {
                    // Reached a section boundary (or a section without this type): draw again from here.
                    Draw(best, Math.Max(_nextAt[best], seamStart), section);
                    continue;
                }

                double pos = Math.Max(_nextAt[best], Math.Max(lo, _lastPlaced + _spawn.pickupMinSpacingM));
                if (pos > hi) break; // doesn't fit: wait for the next seam

                output.Add(new PlannedPickup { Type = (PickupType)best, TrackPosition = pos });
                _lastPlaced = pos;
                Draw(best, pos, section);
            }
        }

        /// <summary>Track position where a type is next due (tests, debugging).</summary>
        public double NextDue(PickupType type) => _nextAt[(int)type];

        /// <summary>Next position for a type, drawn from 'from' with the section's rate.</summary>
        private void Draw(int type, double from, SectionDef section)
        {
            float perKm = PerKm((PickupType)type, section);
            if (perKm <= 0f)
            {
                // None in this section: wake up at its end (never, if it is the last one).
                _armed[type] = false;
                _nextAt[type] = section == null || section.openEnded ? double.MaxValue : Math.Max(from, section.endM);
                return;
            }
            _armed[type] = true;
            double mean = 1000.0 / perKm; // per km -> metres between pickups
            double u = _rng != null ? _rng.NextFloat() : 0.5;
            _nextAt[type] = from - Math.Log(1.0 - u) * mean;
        }
    }
}
