using Gerald.Core;
using UnityEngine;

namespace Gerald.World
{
    /// <summary>
    /// The solid ground Gerald lands on: one wide static box whose top is y = 0. It never
    /// moves (the ground band's stripes scroll instead). Registers for the debug overlay.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class GroundStrip : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D box;

        private void Awake()
        {
            if (box == null) box = GetComponent<BoxCollider2D>();
            box.isTrigger = false;
        }

        private void OnEnable() => ColliderRegistry.Add(box);
        private void OnDisable() => ColliderRegistry.Remove(box);
    }
}
