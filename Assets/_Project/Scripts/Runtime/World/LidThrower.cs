using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;
using Gerald.Events;
using Gerald.Rules;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// Thrown trash lids in flight (decisions A7, balance.json "lid"). Flight maths in
    /// LidFlight; this pools the greybox lids, moves them, and clears every obstacle with
    /// lidClears and every flying pigeon they touch (pigeon.lidClears). Piercing lids keep
    /// going; non-piercing ones turn back on the first hit. A lid thrown on its last use
    /// breaks when it comes back (ThrowableReturned.Destroyed).
    /// </summary>
    public sealed class LidThrower : MonoBehaviour
    {
        private sealed class Flight : ColliderRegistry.IDebugRectSource
        {
            public LidConfig Cfg;
            public bool TryGetDebugRect(out Rect r)
            {
                r = new Rect(Motion.X - Cfg.hitboxWidth * 0.5f, Motion.Y - Cfg.hitboxHeight * 0.5f, Cfg.hitboxWidth, Cfg.hitboxHeight);
                return Motion.InFlight;
            }

            public LidFlight Motion = new LidFlight();
            public Transform View;
            public VisualSlot Visual;
            public string ItemId;
            public bool LastUse;
        }

        [Tooltip("Inactive template: VisualSlot for the lid art.")]
        [SerializeField] private VisualSlot template;
        [SerializeField] private Transform activeRoot;
        [Tooltip("Lids that can be in the air at once. Technical, not tuning.")]
        [SerializeField] private int capacity = 3;

        private BalanceData _b;
        private Flight[] _flights = new Flight[0];

        public bool AnyInFlight
        {
            get
            {
                for (int i = 0; i < _flights.Length; i++) if (_flights[i].Motion.InFlight) return true;
                return false;
            }
        }

        private void Awake() => Init();

        public void Init()
        {
            if (_flights.Length > 0) return;
            _b = Balance.Data;
            if (activeRoot == null) activeRoot = transform;
            _flights = new Flight[Mathf.Max(1, capacity)];
            Vector2 size = new Vector2(_b.lid.hitboxWidth, _b.lid.hitboxHeight);
            for (int i = 0; i < _flights.Length; i++)
            {
                var f = new Flight { Cfg = _b.lid };
                ColliderRegistry.AddSource(f);
                if (template != null)
                {
                    VisualSlot v = Instantiate(template, activeRoot);
                    v.name = "Lid_" + i;
                    v.SetBox(size, Vector2.zero);
                    v.gameObject.SetActive(false);
                    f.View = v.transform;
                    f.Visual = v;
                }
                _flights[i] = f;
            }
        }

        public void ResetAll()
        {
            Init();
            for (int i = 0; i < _flights.Length; i++)
            {
                _flights[i].Motion.Stop();
                if (_flights[i].View != null) _flights[i].View.gameObject.SetActive(false);
            }
        }

        /// <summary>Launch from Gerald (feet height given). False if all lids are busy.</summary>
        public bool Launch(string itemId, float feetY, bool lastUse)
        {
            Init();
            for (int i = 0; i < _flights.Length; i++)
            {
                Flight f = _flights[i];
                if (f.Motion.InFlight) continue;
                f.ItemId = itemId;
                f.LastUse = lastUse;
                f.Motion.Launch(0f, feetY + _b.lid.throwHeight);
                if (f.View != null)
                {
                    f.View.gameObject.SetActive(true);
                    f.View.localPosition = new Vector3(f.Motion.X, f.Motion.Y, 0f);
                }
                return true;
            }
            return false;
        }

        /// <summary>Move lids and clear what they touch.</summary>
        public void Tick(float dt, IReadOnlyList<Obstacle> obstacles, IReadOnlyList<Pigeon> pigeons)
        {
            LidConfig c = _b.lid;
            for (int i = 0; i < _flights.Length; i++)
            {
                Flight f = _flights[i];
                if (!f.Motion.InFlight) continue;
                LidPhase phase = f.Motion.Tick(dt, c);
                Rect r = new Rect(f.Motion.X - c.hitboxWidth * 0.5f, f.Motion.Y - c.hitboxHeight * 0.5f, c.hitboxWidth, c.hitboxHeight);

                for (int k = 0; k < obstacles.Count; k++)
                {
                    Obstacle o = obstacles[k];
                    if (!o.IsActiveHazard || o.Def == null || !o.Def.lidClears || !r.Overlaps(o.HitRect)) continue;
                    o.Clear();
                    Cleared(f, o.Id, r.center);
                }
                if (c.clearsProjectiles && _b.pigeon.lidClears)
                {
                    for (int k = 0; k < pigeons.Count; k++)
                    {
                        Pigeon p = pigeons[k];
                        if (!p.IsFlying || !p.IsActiveHazard || !r.Overlaps(p.HitRect)) continue;
                        p.Clear();
                        Cleared(f, PigeonId, r.center);
                    }
                }

                if (phase == LidPhase.Done)
                {
                    if (f.View != null) f.View.gameObject.SetActive(false);
                    GameEvents.Raise(new ThrowableReturnedEvent { Position = r.center, ItemId = f.ItemId, Destroyed = f.LastUse });
                }
                else if (f.View != null)
                {
                    f.View.localPosition = new Vector3(f.Motion.X, f.Motion.Y, 0f);
                }
            }
        }

        /// <summary>Id used for pigeons in events (they are not in the obstacles list).</summary>
        public const string PigeonId = "pigeon";

        private void Cleared(Flight f, string targetId, Vector2 pos)
        {
            GameEvents.Raise(new ThrowableClearedEvent { Position = pos, ItemId = f.ItemId, TargetId = targetId });
            if (!_b.lid.piercing) f.Motion.TurnBack();
        }
    }
}
