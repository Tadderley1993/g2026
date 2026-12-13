using System.Collections.Generic;
using UnityEngine;

namespace Gerald.Core
{
    /// <summary>
    /// Boxes the debug overlay draws. Gameplay objects add themselves on enable and
    /// remove themselves on disable, so the overlay never has to search the scene.
    /// </summary>
    public static class ColliderRegistry
    {
        private static readonly List<BoxCollider2D> _boxes = new List<BoxCollider2D>(128);

        public static IReadOnlyList<BoxCollider2D> Boxes => _boxes;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _boxes.Clear();
            _rectSources.Clear();
        }

        public static void Add(BoxCollider2D box)
        {
            if (box != null && !_boxes.Contains(box)) _boxes.Add(box);
        }

        /// <summary>
        /// Things whose hit box is plain rectangle maths (pickups, pigeons, thrown lids). The
        /// overlay draws every registered source that reports a rect this frame.
        /// </summary>
        public interface IDebugRectSource
        {
            /// <summary>World-space hit rect; false = nothing to draw now.</summary>
            bool TryGetDebugRect(out Rect rect);
        }

        private static readonly List<IDebugRectSource> _rectSources = new List<IDebugRectSource>(16);
        public static IReadOnlyList<IDebugRectSource> RectSources => _rectSources;

        public static void AddSource(IDebugRectSource s)
        {
            if (s != null && !_rectSources.Contains(s)) _rectSources.Add(s);
        }

        public static void RemoveSource(IDebugRectSource s) => _rectSources.Remove(s);

        public static void Remove(BoxCollider2D box)
        {
            int i = _boxes.IndexOf(box);
            if (i < 0) return;
            int last = _boxes.Count - 1;
            _boxes[i] = _boxes[last]; // swap-remove: order doesn't matter for drawing
            _boxes.RemoveAt(last);
        }
    }
}
