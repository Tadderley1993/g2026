using System.Collections.Generic;
using Gerald.Core;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Draws a <see cref="FarBackgroundSet"/>: sky, stars, random clouds, skyline, a one-off
    /// bridge tower and rooftops, each scrolling slower the farther away it is, while the light
    /// fades slowly from dawn to sunrise to morning with run distance.
    ///
    /// Everything is worked out from the run's distance and seed, so a restart just works.
    /// All renderers are made in Start. With no RunController it scrolls by itself (preview scene).
    /// </summary>
    public sealed class FarBackground : MonoBehaviour
    {
        // Sorting orders, back to front. All behind the street art (-40 and up).
        private const int SortSky = -100, SortStars = -99, SortClouds = -98, SortSkyline = -80, SortBridge = -75, SortWalls = -71, SortRooftops = -70;
        private const int CloudsPerLane = 16;
        private const float MaxAspect = 2.4f;
        private const float WallsM = 1.1875f;   // 152 px: a little over MaxRaiseM
        private const float SkyBottomM = -1f;
        private const float SkyTopM = 6.75f;    // cloud heights are set for this much sky above the ground
        private const float TileOverlap = 1.001f; // hides hairline gaps between strips

        private static readonly int NextTexId = Shader.PropertyToID("_NextTex");
        private static readonly int FadeId = Shader.PropertyToID("_Fade");

        [SerializeField] private RunController run;
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private FarBackgroundSet set;
        [Tooltip("Only used when there is no run: metres per second, and where it loops back to dawn.")]
        [SerializeField] private float previewSpeed = 9.5f;
        [SerializeField] private float previewLengthM = 650f;

        /// <summary>A renderer showing one picture in whichever two lightings are blending.</summary>
        private sealed class Piece
        {
            public SpriteRenderer Renderer;
            public FarBackgroundSet.DaySprite Art;
            public float X, Width, BaseY; // clouds only: left edge and width in lane metres, height
        }

        private sealed class Strip
        {
            public FarBackgroundSet.DaySprite[] Art;
            public Piece[] Tiles;
            public float Speed, TileWidth;
        }

        private sealed class Lane
        {
            public CloudLaneSettings Settings;
            public CloudLane Picker;
            public FarBackgroundSet.DaySprite[] Art;
            public readonly List<Piece> Live = new List<Piece>();
            public readonly Stack<Piece> Free = new Stack<Piece>();
            public float Cursor; // left edge of the next cloud, lane metres
        }

        private readonly List<Piece> _all = new List<Piece>();
        private readonly List<Sprite> _slices = new List<Sprite>();
        private readonly List<Lane> _lanes = new List<Lane>();
        private Strip _skyline, _walls, _rooftops;
        private Piece _sky, _bridge;
        private SpriteRenderer _stars;
        private Material _material;
        private MaterialPropertyBlock _block;
        private DayFade _fade;
        private int _shownFrom = -1;
        private double _lastDistance;
        private int _lastSeed;
        private double _previewDistance;
        private bool _built;

        private void Start()
        {
            if (set == null || !set.HasArt || cameraRig == null)
            {
                Debug.LogError("[Gerald] Far background has no art. Run Gerald > Build Brooklyn Scene.");
                enabled = false;
                return;
            }
            _block = new MaterialPropertyBlock();
            if (set.fadeMaterial != null) _material = new Material(set.fadeMaterial); // own copy, so Play never edits the asset
            else Debug.LogWarning("[Gerald] Far background has no fade material; the light will change in one step.");

            float maxWidth = cameraRig.MaxViewWidth(MaxAspect);
            _sky = NewPiece("Sky", SortSky);
            _sky.Art = set.sky;
            if (set.stars != null)
            {
                _stars = NewRenderer("Stars", SortStars);
                _stars.sprite = set.stars;
            }

            int order = SortClouds;
            AddLanes(set.wispyLanes, set.wispyClouds, ref order);
            AddLanes(set.puffyLanes, set.puffyClouds, ref order);

            _skyline = NewStrip("Skyline", set.skylines, SortSkyline, set.skylineSpeed, maxWidth);
            if (set.bridge != null && set.bridge.Complete)
            {
                _bridge = NewPiece("Bridge", SortBridge);
                _bridge.Art = set.bridge;
            }
            _walls = NewStrip("RooftopWalls", BottomSlices(set.rooftops, WallsM), SortWalls, set.rooftopSpeed, maxWidth);
            _rooftops = NewStrip("Rooftops", set.rooftops, SortRooftops, set.rooftopSpeed, maxWidth);

            _built = true;
            ResetClouds();
            Draw();
        }

        private void OnDestroy()
        {
            if (_material != null) Destroy(_material);
            for (int i = 0; i < _slices.Count; i++) Destroy(_slices[i]);
        }

        private double Distance => run != null ? run.Distance : _previewDistance;
        private int Seed => run != null ? run.Seed : 1;

        private void LateUpdate()
        {
            if (!_built) return;
            if (run == null)
            {
                _previewDistance += previewSpeed * Time.deltaTime;
                if (_previewDistance > previewLengthM) _previewDistance = 0;
            }
            if (Distance < _lastDistance - 0.5 || Seed != _lastSeed) ResetClouds(); // new run
            Draw();
        }

        // ---- Building ----

        private SpriteRenderer NewRenderer(string objectName, int order)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            return sr;
        }

        private Piece NewPiece(string objectName, int order)
        {
            var p = new Piece { Renderer = NewRenderer(objectName, order) };
            if (_material != null) p.Renderer.sharedMaterial = _material;
            _all.Add(p);
            return p;
        }

        private Strip NewStrip(string objectName, FarBackgroundSet.DaySprite[] art, int order, float speed, float maxWidth)
        {
            float w = art[0].dawn.bounds.size.x; // every picture in a strip has the same width
            var tiles = new Piece[Mathf.CeilToInt(maxWidth / w) + 1];
            for (int i = 0; i < tiles.Length; i++) tiles[i] = NewPiece(objectName + i, order);
            return new Strip { Art = art, Tiles = tiles, Speed = speed, TileWidth = w };
        }

        /// <summary>The bottom part of each picture as its own sprite (same texture, nothing copied).</summary>
        private FarBackgroundSet.DaySprite[] BottomSlices(FarBackgroundSet.DaySprite[] art, float heightM)
        {
            var slices = new FarBackgroundSet.DaySprite[art.Length];
            for (int i = 0; i < art.Length; i++)
                slices[i] = new FarBackgroundSet.DaySprite
                {
                    dawn = BottomSlice(art[i].dawn, heightM),
                    sunrise = BottomSlice(art[i].sunrise, heightM),
                    morning = BottomSlice(art[i].morning, heightM),
                };
            return slices;
        }

        private Sprite BottomSlice(Sprite s, float heightM)
        {
            Rect r = s.rect;
            var slice = Sprite.Create(s.texture, new Rect(r.x, r.y, r.width, heightM * s.pixelsPerUnit),
                                      new Vector2(0.5f, 0f), s.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            _slices.Add(slice);
            return slice;
        }

        private void AddLanes(CloudLaneSettings[] lanes, FarBackgroundSet.DaySprite[] art, ref int order)
        {
            for (int i = 0; i < lanes.Length; i++, order++)
            {
                if (art.Length == 0 || lanes[i].shapes.Length == 0) continue;
                var lane = new Lane
                {
                    Settings = lanes[i],
                    Art = art,
                    Picker = new CloudLane(lanes[i], RunRandom.StreamFarClouds + _lanes.Count),
                };
                for (int c = 0; c < CloudsPerLane; c++)
                {
                    Piece p = NewPiece("Cloud_" + lanes[i].name + "_" + c, order);
                    p.Renderer.color = new Color(1f, 1f, 1f, lanes[i].opacity);
                    p.Renderer.enabled = false;
                    lane.Free.Push(p);
                }
                _lanes.Add(lane);
            }
        }

        // ---- Every frame ----

        private void Draw()
        {
            double d = Distance;
            _lastDistance = d;

            _fade = DayFade.At(d, set.dawnEndsM, set.sunriseFullM, set.morningFullM);
            if (_material != null) _material.SetFloat(FadeId, _fade.Blend);
            // Without the fade material, step to the next lighting halfway through.
            int from = _material != null || _fade.Blend < 0.5f ? _fade.From : _fade.From + 1;
            if (from != _shownFrom)
            {
                _shownFrom = from;
                for (int i = 0; i < _all.Count; i++) Show(_all[i], _all[i].Art);
            }

            DrawSky();
            for (int i = 0; i < _lanes.Count; i++) DrawLane(_lanes[i], d);
            float raise = Mathf.Clamp(set.raiseM, 0f, FarBackgroundSet.MaxRaiseM);
            DrawStrip(_skyline, d, set.skylineBaseY + raise);
            DrawBridge(d, set.skylineBaseY + raise);
            // The same walls again under the raised rooftops. What is left over hides behind the sidewalk.
            for (int i = 0; i < _walls.Tiles.Length; i++) _walls.Tiles[i].Renderer.enabled = raise > 0f;
            if (raise > 0f) DrawStrip(_walls, d, set.rooftopBaseY + raise - WallsM);
            DrawStrip(_rooftops, d, set.rooftopBaseY + raise);
        }

        private void Show(Piece p, FarBackgroundSet.DaySprite art)
        {
            p.Art = art;
            if (art == null) return;
            p.Renderer.sprite = art.Get(_shownFrom);
            if (_material == null) return;
            _block.SetTexture(NextTexId, art.Get(_shownFrom + 1).texture);
            p.Renderer.SetPropertyBlock(_block);
        }

        private void DrawSky()
        {
            FramingMath.Result f = cameraRig.Frame;
            // Stop behind the sidewalk, so the camera's road colour shows below the curb, not sky.
            float bottom = Mathf.Max(f.CameraPos.y - f.OrthoSize - 0.1f, SkyBottomM);
            float top = f.CameraPos.y + f.OrthoSize;
            Vector2 size = _sky.Renderer.sprite.bounds.size;
            _sky.Renderer.transform.localScale = new Vector3((f.Width + 0.2f) / size.x, (top + 0.1f - bottom) / size.y, 1f);
            _sky.Renderer.transform.localPosition = new Vector3(f.CameraPos.x, bottom, 0f);

            if (_stars == null) return;
            float night = _fade.From == 0 ? 1f - _fade.Blend : 0f;
            _stars.enabled = night > 0f;
            _stars.color = new Color(1f, 1f, 1f, night);
            Vector2 st = _stars.sprite.bounds.size;
            float scale = Mathf.Max(1f, f.Width / st.x);
            _stars.transform.localScale = new Vector3(scale, scale, 1f);
            _stars.transform.localPosition = new Vector3(f.CameraPos.x, top - st.y * scale, 0f);
        }

        private void DrawStrip(Strip s, double distance, float baseY)
        {
            // Tile n of the endless strip has its left edge at n * width, minus how far it scrolled.
            double left = distance * s.Speed + cameraRig.LeftEdgeX;
            long first = (long)System.Math.Floor(left / s.TileWidth);
            for (int i = 0; i < s.Tiles.Length; i++)
            {
                long n = first + i;
                int pick = (int)(((n % s.Art.Length) + s.Art.Length) % s.Art.Length);
                Piece p = s.Tiles[i];
                if (p.Art != s.Art[pick]) Show(p, s.Art[pick]);
                float x = (float)((n + 0.5) * s.TileWidth - distance * s.Speed);
                p.Renderer.transform.localPosition = new Vector3(x, baseY, 0f);
                p.Renderer.transform.localScale = new Vector3(TileOverlap, 1f, 1f);
            }
        }

        private void DrawBridge(double distance, float baseY)
        {
            if (_bridge == null) return;
            FramingMath.Result f = cameraRig.Frame;
            float x = f.CameraPos.x + (float)((set.bridgeAtM - distance) * set.bridgeSpeed);
            float reach = (f.Width + _bridge.Renderer.sprite.bounds.size.x) * 0.5f;
            _bridge.Renderer.enabled = Mathf.Abs(x - f.CameraPos.x) < reach;
            _bridge.Renderer.transform.localPosition = new Vector3(x, baseY, 0f);
        }

        private void ResetClouds()
        {
            _lastSeed = Seed;
            for (int i = 0; i < _lanes.Count; i++)
            {
                Lane lane = _lanes[i];
                for (int c = 0; c < lane.Live.Count; c++) Release(lane, lane.Live[c]);
                lane.Live.Clear();
                lane.Picker.Reset(_lastSeed);
                lane.Cursor = (float)(Distance * set.cloudSpeed) + cameraRig.LeftEdgeX - lane.Picker.FirstOffset();
            }
        }

        private static void Release(Lane lane, Piece p)
        {
            p.Renderer.enabled = false;
            lane.Free.Push(p);
        }

        private void DrawLane(Lane lane, double distance)
        {
            // Taller views (zoomed out, iPad) have more sky: spread the clouds up into it.
            FramingMath.Result f = cameraRig.Frame;
            float spread = Mathf.Max(1f, (f.CameraPos.y + f.OrthoSize) / SkyTopM);
            float travel = (float)(distance * set.cloudSpeed);
            for (int i = lane.Live.Count - 1; i >= 0; i--)
            {
                Piece p = lane.Live[i];
                if (p.X + p.Width - travel >= cameraRig.LeftEdgeX - 3f) continue;
                Release(lane, p);
                lane.Live.RemoveAt(i);
            }
            while (lane.Cursor - travel < cameraRig.RightEdgeX + 0.5f && lane.Free.Count > 0)
            {
                CloudPick pick = lane.Picker.Next();
                FarBackgroundSet.DaySprite art = lane.Art[Mathf.Min(pick.Shape, lane.Art.Length - 1)];
                Piece p = lane.Free.Pop();
                Show(p, art);
                p.X = lane.Cursor;
                p.Width = art.dawn.bounds.size.x * pick.Size;
                p.Renderer.transform.localScale = new Vector3(pick.Size, pick.Size, 1f);
                p.BaseY = pick.BaseY;
                p.Renderer.enabled = true;
                lane.Live.Add(p);
                lane.Cursor += p.Width + pick.GapAfter;
            }
            for (int i = 0; i < lane.Live.Count; i++)
            {
                Piece p = lane.Live[i];
                p.Renderer.transform.localPosition = new Vector3(p.X - travel + p.Width * 0.5f, p.BaseY * spread, 0f);
            }
        }
    }
}
