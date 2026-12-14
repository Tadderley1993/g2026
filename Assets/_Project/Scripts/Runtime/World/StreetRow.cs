using System.Collections.Generic;
using Gerald.Config;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// The row of buildings across the street: buildings, alleys, crossings and elevated
    /// stations, chosen by <see cref="StreetSequencer"/> and drawn from the <see cref="EndlessKit"/>.
    /// Scrolls at <c>speedFactor</c> of run speed. When Gerald passes under a station or viaduct
    /// that changes the time of day, the sky, skyline and sidewalk bands crossfade.
    ///
    /// Pieces come from a fixed pool made in Start; restart rebuilds the street in place.
    /// </summary>
    public sealed class StreetRow : MonoBehaviour
    {
        [SerializeField] private RunController run;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private EndlessKit kit;
        [SerializeField] private float speedFactor = 0.5f;
        [SerializeField] private int sortingOrder = -30;
        [SerializeField] private int poolSize = 24;
        [Tooltip("Bands told to change time of day when Gerald passes a transition.")]
        [SerializeField] private SpriteLoopBand[] timeBands = new SpriteLoopBand[0];

        private struct Live
        {
            public SpriteRenderer Renderer;
            public float RowX;      // left edge, row units
            public float Width;
            public StreetPiece Piece;
            public bool Passed;
        }

        private readonly List<Live> _live = new List<Live>();
        private readonly Stack<SpriteRenderer> _free = new Stack<SpriteRenderer>();
        private StreetSequencer _seq;
        private double _lastDistance = double.MinValue;
        private int _lastSeed = int.MinValue;
        private int _shownTime;

        public int ShownTime => _shownTime;

        private void Start()
        {
            for (int i = 0; i < poolSize; i++)
            {
                var go = new GameObject("Piece" + i);
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sortingOrder = sortingOrder;
                go.SetActive(false);
                _free.Push(sr);
            }
            _seq = new StreetSequencer(Balance.Data.scenery, speedFactor);
            Rebuild();
        }

        private float Travel => run != null ? (float)(run.Distance * speedFactor) : 0f;
        private float LeftEdge => cameraRig != null ? cameraRig.LeftEdgeX : -10f;
        private float RightEdge => cameraRig != null ? cameraRig.RightEdgeX : 20f;

        private void Rebuild()
        {
            for (int i = 0; i < _live.Count; i++) Release(_live[i].Renderer);
            _live.Clear();
            int seed = run != null ? run.Seed : 0;
            _lastSeed = seed;
            _seq.Reset(seed, Travel + LeftEdge - 4f);
            _shownTime = _seq.CurrentTime;
            for (int i = 0; i < timeBands.Length; i++)
                if (timeBands[i] != null) timeBands[i].SetTime(_shownTime, true);
            Fill();
        }

        private void Fill()
        {
            if (kit == null) return;
            float limit = Travel + RightEdge + 4f;
            int guard = 0;
            while (_seq.Cursor < limit && _free.Count > 0 && guard++ < 64)
            {
                EndlessKit.TimeSet set0 = kit.Get(_seq.CurrentTime);
                int buildings = set0 != null && set0.buildings != null ? set0.buildings.Length : 0;
                int transitions = set0 != null && set0.transitions != null ? set0.transitions.Length : 0;
                StreetPiece p = _seq.Next(buildings, transitions);
                EndlessKit.TimeSet set = kit.Get(p.TimeIndex);
                Sprite s = SpriteFor(set, p, out float h);
                if (s == null) { _seq.Advance(1f); continue; }
                SpriteRenderer sr = _free.Pop();
                float scale = h / Mathf.Max(0.001f, s.bounds.size.y);
                float w = s.bounds.size.x * scale;
                sr.sprite = s;
                sr.transform.localScale = new Vector3(scale, scale, 1f);
                sr.transform.localPosition = new Vector3(_seq.Cursor - Travel + w * 0.5f, kit.rowBaseY, 0f);
                sr.gameObject.SetActive(true);
                _live.Add(new Live { Renderer = sr, RowX = _seq.Cursor, Width = w, Piece = p });
                _seq.Advance(w - 0.02f); // tiny overlap hides hairline seams
            }
        }

        private Sprite SpriteFor(EndlessKit.TimeSet set, StreetPiece p, out float height)
        {
            height = kit.buildingHeightM;
            if (set == null) return null;
            switch (p.Kind)
            {
                case StreetPieceKind.Alley:
                    height = kit.alleyHeightM;
                    return set.alley != null ? set.alley : Pick(set.buildings, p.Variant);
                case StreetPieceKind.Crossing:
                    height = kit.crossingHeightM;
                    return set.crossing != null ? set.crossing : Pick(set.buildings, p.Variant);
                case StreetPieceKind.Transition:
                    height = kit.transitionHeightM;
                    Sprite t = Pick(set.transitions, p.Variant);
                    return t != null ? t : Pick(set.buildings, p.Variant);
                default:
                    return Pick(set.buildings, p.Variant);
            }
        }

        private static Sprite Pick(Sprite[] arr, int i)
        {
            if (arr == null || arr.Length == 0) return null;
            return arr[((i % arr.Length) + arr.Length) % arr.Length];
        }

        private void Release(SpriteRenderer sr)
        {
            sr.gameObject.SetActive(false);
            _free.Push(sr);
        }

        private void LateUpdate()
        {
            if (_seq == null) return;
            double d = run != null ? run.Distance : 0.0;
            int seed = run != null ? run.Seed : 0;
            if (d < _lastDistance - 0.5 || seed != _lastSeed) Rebuild(); // restart
            _lastDistance = d;

            float travel = Travel;
            float left = LeftEdge - 2f;
            float baseY = kit != null ? kit.rowBaseY : 0f;
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                Live l = _live[i];
                float x = l.RowX - travel; // left edge in world
                if (x + l.Width < left)
                {
                    Release(l.Renderer);
                    _live.RemoveAt(i);
                    continue;
                }
                l.Renderer.transform.localPosition = new Vector3(x + l.Width * 0.5f, baseY, 0f);
                if (!l.Passed && x + l.Width * 0.5f <= 0f)
                {
                    l.Passed = true;
                    if (l.Piece.Kind == StreetPieceKind.Transition && l.Piece.TimeAfter != _shownTime)
                    {
                        _shownTime = l.Piece.TimeAfter;
                        for (int b = 0; b < timeBands.Length; b++)
                            if (timeBands[b] != null) timeBands[b].SetTime(_shownTime);
                    }
                }
                _live[i] = l;
            }
            Fill();
        }
    }
}
