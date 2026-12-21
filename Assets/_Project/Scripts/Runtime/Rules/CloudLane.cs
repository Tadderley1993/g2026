using System;
using System.Collections.Generic;
using Gerald.Core;

namespace Gerald.Rules
{
    /// <summary>One row of clouds: which shapes, how big, how high, how far apart.</summary>
    [Serializable]
    public sealed class CloudLaneSettings
    {
        public string name = "";
        /// <summary>Shapes this row may use, as indexes into its sprite list (0 = file 01).</summary>
        public int[] shapes = new int[0];
        public float minSize = 1f, maxSize = 1f;
        public float opacity = 1f;
        /// <summary>Height of the cloud's flat base above the ground, metres.</summary>
        public float minBaseY = 4f, maxBaseY = 5f;
        /// <summary>Empty sky before the next cloud, metres.</summary>
        public float minGap = 1f, maxGap = 6f;
        /// <summary>Don't use any of the last N shapes again.</summary>
        public int noRepeat = 4;
        /// <summary>Shapes that look alike and must not follow each other (03 and 09 share a cloud).</summary>
        public int[] lookAlikes = new int[0];
        /// <summary>Fraction of run speed this row moves at.</summary>
        public float speedFactor = 0.05f;
    }

    public struct CloudPick
    {
        public int Shape;
        public float Size;
        public float BaseY;
        public float GapAfter;
    }

    /// <summary>Picks the endless sequence of clouds for one row. Same seed, same sky. No Unity calls.</summary>
    public sealed class CloudLane
    {
        private readonly CloudLaneSettings _s;
        private readonly RunRandom _rng;
        private readonly int _stream;
        private readonly List<int> _recent = new List<int>();
        private readonly List<int> _options = new List<int>();

        public CloudLane(CloudLaneSettings settings, int stream)
        {
            _s = settings;
            _stream = stream;
            _rng = new RunRandom(0, stream);
        }

        public void Reset(int seed)
        {
            _rng.Reset(seed, _stream);
            _recent.Clear();
        }

        /// <summary>How far to the left of the screen edge the first cloud starts, metres.</summary>
        public float FirstOffset() => _rng.Range(0f, 3f);

        public CloudPick Next()
        {
            CloudPick p;
            p.Shape = PickShape();
            p.Size = _rng.Range(_s.minSize, _s.maxSize);
            p.BaseY = _rng.Range(_s.minBaseY, _s.maxBaseY);
            p.GapAfter = _rng.Range(_s.minGap, _s.maxGap);
            return p;
        }

        private int PickShape()
        {
            // Always leaves at least one shape to pick, however short the list is.
            int keep = Math.Min(_s.noRepeat, _s.shapes.Length - 1);
            while (_recent.Count > 0 && _recent.Count > keep) _recent.RemoveAt(0);

            int last = _recent.Count > 0 ? _recent[_recent.Count - 1] : -1;
            bool avoidAlike = Contains(_s.lookAlikes, last);
            _options.Clear();
            for (int i = 0; i < _s.shapes.Length; i++)
            {
                int shape = _s.shapes[i];
                if (_recent.Contains(shape)) continue;
                if (avoidAlike && Contains(_s.lookAlikes, shape)) continue;
                _options.Add(shape);
            }
            int pick = _options.Count > 0 ? _options[_rng.Range(0, _options.Count)] : _s.shapes[0];
            _recent.Add(pick);
            return pick;
        }

        private static bool Contains(int[] list, int value)
        {
            for (int i = 0; i < list.Length; i++) if (list[i] == value) return true;
            return false;
        }
    }
}
