using Gerald.Controls;
using UnityEngine;

namespace Gerald.UI
{
    /// <summary>
    /// While this button is visible, touches that start on it are not gestures (no jump when
    /// pressing throw, peel, pause ...). Registers with GestureReader.UiBlockers.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class UiTouchBlocker : MonoBehaviour
    {
        private void OnEnable()
        {
            var rt = (RectTransform)transform;
            if (!GestureReader.UiBlockers.Contains(rt)) GestureReader.UiBlockers.Add(rt);
        }

        private void OnDisable() => GestureReader.UiBlockers.Remove((RectTransform)transform);
    }
}
