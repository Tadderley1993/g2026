using Gerald.Config;
using Gerald.Core;

namespace Gerald.Rules
{
    public enum StreetPieceKind
    {
        Building = 0,
        Alley = 1,
        Crossing = 2,
        /// <summary>Elevated station or viaduct Gerald runs under. Time of day may change here.</summary>
        Transition = 3,
    }

    public struct StreetPiece
    {
        public StreetPieceKind Kind;
        /// <summary>Which art variant (building style, or station vs viaduct). Caller wraps by its own count.</summary>
        public int Variant;
        /// <summary>Time of day this piece is drawn in (0 morning, 1 golden hour, 2 night).</summary>
        public int TimeIndex;
        /// <summary>For a Transition: the time of day that starts once Gerald passes it (same as TimeIndex when no change).</summary>
        public int TimeAfter;
    }

    /// <summary>
    /// Decides the order of the mid-row street pieces (pure C#, no Unity), so the street reads
    /// like a real avenue: blocks of buildings, an alley now and then, a crossing roughly every
    /// crossingEveryM, and an elevated station / viaduct where the time of day steps forward.
    ///
    /// Works in row units: the row scrolls at <c>factor</c> of run speed, so a piece whose left
    /// edge is at row x is passed by Gerald (at x = 0) when run distance = x / factor.
    /// Caller loop: <c>Next()</c> to choose, then <c>Advance(width)</c> with the piece's width.
    /// Seeded from the run seed on its own stream, so the street is the same for a daily seed.
    /// </summary>
    public sealed class StreetSequencer
    {
        public const int StreamScenery = 4;

        private readonly RunRandom _rng = new RunRandom(0, StreamScenery);
        private SceneryConfig _cfg;
        private float _factor = 0.5f;
        private float _cursor;
        private int _time;
        private double _nextCrossingM;
        private double _nextLandmarkM;
        private StreetPieceKind _last = StreetPieceKind.Building;
        private int _lastBuilding = -1;

        /// <summary>Row x of the left edge of the next piece.</summary>
        public float Cursor => _cursor;
        public int CurrentTime => _time;

        public StreetSequencer(SceneryConfig cfg, float factor)
        {
            _cfg = cfg ?? new SceneryConfig();
            _factor = factor > 0f ? factor : 0.5f;
        }

        /// <summary>Start a new street whose first piece's left edge is at row x <paramref name="startX"/>.</summary>
        public void Reset(int seed, float startX)
        {
            _rng.Reset(seed, StreamScenery);
            _cursor = startX;
            double startM = PassDistance(startX);
            _time = TimeIndexFor(_cfg, startM);
            float every = _cfg.crossingEveryM > 0f ? _cfg.crossingEveryM : 400f;
            // First crossing comes within the first block, not instantly.
            _nextCrossingM = startM + every * (0.5f + 0.5f * _rng.NextFloat());
            _nextLandmarkM = _cfg.landmarkEveryM > 0f ? startM + _cfg.landmarkEveryM : double.MaxValue;
            _last = StreetPieceKind.Building;
            _lastBuilding = -1;
        }

        public double PassDistance(float rowX) => rowX / _factor;

        public StreetPiece Next(int buildingVariants, int transitionVariants)
        {
            double atM = PassDistance(_cursor);
            int target = TimeIndexFor(_cfg, atM);
            var p = new StreetPiece { TimeIndex = _time, TimeAfter = _time };

            if (target > _time && _last != StreetPieceKind.Transition)
            {
                p.Kind = StreetPieceKind.Transition;
                p.Variant = PickTransition(transitionVariants);
                p.TimeAfter = target;
                _time = target;
                _nextLandmarkM = _cfg.landmarkEveryM > 0f ? atM + _cfg.landmarkEveryM : double.MaxValue;
            }
            else if (atM >= _nextCrossingM && _last != StreetPieceKind.Crossing)
            {
                p.Kind = StreetPieceKind.Crossing;
                float every = _cfg.crossingEveryM > 0f ? _cfg.crossingEveryM : 400f;
                _nextCrossingM = atM + every * (0.8f + 0.4f * _rng.NextFloat());
            }
            else if (atM >= _nextLandmarkM && _last == StreetPieceKind.Building)
            {
                p.Kind = StreetPieceKind.Transition;
                p.Variant = PickTransition(transitionVariants);
                _nextLandmarkM = atM + _cfg.landmarkEveryM;
            }
            else if (_last == StreetPieceKind.Building && _lastBuilding >= 0 && _rng.NextFloat() < _cfg.alleyChance)
            {
                p.Kind = StreetPieceKind.Alley;
            }
            else
            {
                p.Kind = StreetPieceKind.Building;
                int n = buildingVariants > 0 ? buildingVariants : 1;
                int v = _rng.Range(0, n);
                if (n > 1 && v == _lastBuilding) v = (v + 1 + _rng.Range(0, n - 1)) % n; // no twins side by side
                p.Variant = v;
                _lastBuilding = v;
            }
            _last = p.Kind;
            if (p.Kind != StreetPieceKind.Building) _lastBuilding = p.Kind == StreetPieceKind.Alley ? _lastBuilding : -1;
            return p;
        }

        public void Advance(float width)
        {
            if (width > 0f) _cursor += width;
        }

        private int PickTransition(int variants) => variants > 1 ? _rng.Range(0, variants) : 0;

        /// <summary>Time of day for a run distance: the last start at or below it.</summary>
        public static int TimeIndexFor(SceneryConfig cfg, double runMetres)
        {
            float[] starts = cfg != null ? cfg.timeOfDayStartsM : null;
            if (starts == null || starts.Length == 0) return 0;
            int t = 0;
            for (int i = 1; i < starts.Length; i++)
                if (runMetres >= starts[i]) t = i;
            return t;
        }
    }
}
