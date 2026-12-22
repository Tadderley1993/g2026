using Gerald.World;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Gerald.UI
{
    /// <summary>
    /// For comparing camera distances: switches the CameraRig between the normal and the wide
    /// view with the V key or an on-screen button (the button is for phone tests and is optional).
    /// </summary>
    public sealed class ViewToggle : MonoBehaviour
    {
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        private void Start()
        {
            if (button != null) button.onClick.AddListener(Toggle);
            ShowLabel();
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.vKey.wasPressedThisFrame) Toggle();
        }

        private void Toggle()
        {
            if (cameraRig == null) return;
            cameraRig.WideView = !cameraRig.WideView;
            ShowLabel();
        }

        private void ShowLabel()
        {
            if (label != null && cameraRig != null) label.text = cameraRig.WideView ? "VIEW: WIDE" : "VIEW: NORMAL";
        }
    }
}
