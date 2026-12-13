using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Gerald.UI
{
    /// <summary>
    /// Fires on finger DOWN (uGUI Button fires on release), so throw and peel feel instant.
    /// Needs a raycast-target Graphic (Image) on the same object and an EventSystem.
    /// </summary>
    public sealed class PressButton : MonoBehaviour, IPointerDownHandler
    {
        public event Action Pressed;

        public void OnPointerDown(PointerEventData eventData) => Pressed?.Invoke();
    }
}
