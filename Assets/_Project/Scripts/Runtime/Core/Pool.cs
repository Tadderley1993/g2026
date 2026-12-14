using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gerald.Core
{
    /// <summary>Optional hooks for pooled items. Pool calls these on Get and Release.</summary>
    public interface IPoolable
    {
        void OnTakenFromPool();
        void OnReturnedToPool();
    }

    /// <summary>
    /// Generic object pool. Pre-warm at boot so nothing is created mid-run.
    /// If the pool runs dry it grows (and warns once), so a bad prewarm count
    /// shows up in the log instead of as a missing obstacle.
    /// Named Pool to avoid clashing with UnityEngine.Pool.ObjectPool.
    /// </summary>
    public sealed class Pool<T> where T : class
    {
        private readonly Stack<T> _free;
        private readonly Func<T> _create;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;
        private bool _warnedGrow;

        /// <summary>Label used in the grow warning.</summary>
        public string Name { get; set; } = typeof(T).Name;

        /// <summary>Everything this pool has created.</summary>
        public int CountAll { get; private set; }
        public int CountFree => _free.Count;
        public int CountActive => CountAll - _free.Count;

        /// <summary>True once the pool had to create an item after prewarm.</summary>
        public bool HasGrown { get; private set; }

        public Pool(Func<T> create, Action<T> onGet = null, Action<T> onRelease = null, int prewarm = 0)
        {
            _create = create ?? throw new ArgumentNullException(nameof(create));
            _onGet = onGet;
            _onRelease = onRelease;
            _free = new Stack<T>(Math.Max(prewarm, 4));
            Prewarm(prewarm);
        }

        /// <summary>Creates items up to a total of count. Call at boot, not mid-run.</summary>
        public void Prewarm(int count)
        {
            while (CountAll < count)
            {
                T item = _create();
                CountAll++;
                _onRelease?.Invoke(item);
                _free.Push(item);
            }
        }

        public T Get()
        {
            T item;
            if (_free.Count > 0)
            {
                item = _free.Pop();
            }
            else
            {
                item = _create();
                CountAll++;
                HasGrown = true;
                if (!_warnedGrow)
                {
                    _warnedGrow = true;
                    Debug.LogWarning("[Pool] '" + Name + "' ran dry and grew to " + CountAll + ". Raise its prewarm count.");
                }
            }
            _onGet?.Invoke(item);
            (item as IPoolable)?.OnTakenFromPool();
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            (item as IPoolable)?.OnReturnedToPool();
            _onRelease?.Invoke(item);
            _free.Push(item);
        }
    }

    /// <summary>Helpers for pooling component clones of a template.</summary>
    public static class ComponentPool
    {
        /// <summary>
        /// Pool of clones of an (inactive) template. Items are deactivated on release
        /// and activated on get.
        /// </summary>
        public static Pool<T> Create<T>(T template, Transform parent, int prewarm, Action<T> onCreate = null)
            where T : Component
        {
            var pool = new Pool<T>(
                () =>
                {
                    T clone = Object.Instantiate(template, parent);
                    clone.gameObject.name = template.gameObject.name;
                    onCreate?.Invoke(clone);
                    return clone;
                },
                c => c.gameObject.SetActive(true),
                c => c.gameObject.SetActive(false),
                prewarm);
            pool.Name = template.gameObject.name;
            return pool;
        }
    }
}
