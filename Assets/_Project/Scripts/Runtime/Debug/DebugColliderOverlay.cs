using Gerald.Config;
using Gerald.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Gerald.DebugTools
{
    /// <summary>
    /// Draws every registered BoxCollider2D (ColliderRegistry) as a coloured outline in
    /// the Game view and on device. Starts from balance debug.showColliders; toggle with
    /// the C key (editor) or call Toggle() from a debug button later.
    ///
    /// Drawn with GL lines after each camera renders (URP endCameraRendering), so it
    /// needs no LineRenderers and allocates nothing per frame.
    /// Colours: green = Gerald, orange = obstacle trigger, cyan = solid ground,
    /// magenta = pickups, pigeons and thrown lids (ColliderRegistry.RectSources).
    /// </summary>
    public sealed class DebugColliderOverlay : MonoBehaviour
    {
        [Tooltip("Unlit vertex-colour material (the scene builder makes debug_lines.mat).")]
        [SerializeField] private Material lineMaterial;
        [SerializeField] private Color playerColor = new Color(0.2f, 1f, 0.3f, 1f);
        [SerializeField] private Color triggerColor = new Color(1f, 0.6f, 0.1f, 1f);
        [SerializeField] private Color solidColor = new Color(0.2f, 0.9f, 1f, 1f);
        [Tooltip("Pickups, pigeons and thrown lids (rectangle hit boxes).")]
        [SerializeField] private Color rectColor = new Color(1f, 0.2f, 0.9f, 1f);
        [Tooltip("Object whose box is drawn in playerColor.")]
        [SerializeField] private BoxCollider2D playerBox;

        public bool Visible { get; set; }

        private void Awake()
        {
            Visible = Balance.Data.debug.showColliders;
            if (lineMaterial == null)
            {
                Shader s = Shader.Find("Hidden/Internal-Colored");
                if (s != null) lineMaterial = new Material(s) { hideFlags = HideFlags.HideAndDontSave };
            }
        }

        private void OnEnable() => RenderPipelineManager.endCameraRendering += OnEndCamera;
        private void OnDisable() => RenderPipelineManager.endCameraRendering -= OnEndCamera;

        public void Toggle() => Visible = !Visible;

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.cKey.wasPressedThisFrame) Toggle();
        }

        private void OnEndCamera(ScriptableRenderContext ctx, Camera cam)
        {
            if (!Visible || lineMaterial == null || cam.cameraType != CameraType.Game) return;

            lineMaterial.SetPass(0);
            GL.PushMatrix();
            GL.LoadProjectionMatrix(cam.projectionMatrix);
            GL.modelview = cam.worldToCameraMatrix;
            GL.Begin(GL.LINES);

            var boxes = ColliderRegistry.Boxes;
            for (int i = 0; i < boxes.Count; i++)
            {
                BoxCollider2D b = boxes[i];
                if (b == null || !b.enabled || !b.gameObject.activeInHierarchy) continue;
                GL.Color(b == playerBox ? playerColor : (b.isTrigger ? triggerColor : solidColor));
                DrawBox(b);
            }

            GL.Color(rectColor);
            var sources = ColliderRegistry.RectSources;
            for (int i = 0; i < sources.Count; i++)
            {
                if (!sources[i].TryGetDebugRect(out Rect r)) continue;
                Vector3 p0 = new Vector3(r.xMin, r.yMin, 0f), p1 = new Vector3(r.xMax, r.yMin, 0f);
                Vector3 p2 = new Vector3(r.xMax, r.yMax, 0f), p3 = new Vector3(r.xMin, r.yMax, 0f);
                GL.Vertex(p0); GL.Vertex(p1);
                GL.Vertex(p1); GL.Vertex(p2);
                GL.Vertex(p2); GL.Vertex(p3);
                GL.Vertex(p3); GL.Vertex(p0);
            }

            GL.End();
            GL.PopMatrix();
        }

        /// <summary>World-space outline from transform + offset/size (no physics sync needed).</summary>
        private static void DrawBox(BoxCollider2D b)
        {
            Transform t = b.transform;
            Vector2 half = b.size * 0.5f;
            Vector2 o = b.offset;
            Vector3 p0 = t.TransformPoint(new Vector3(o.x - half.x, o.y - half.y, 0f));
            Vector3 p1 = t.TransformPoint(new Vector3(o.x + half.x, o.y - half.y, 0f));
            Vector3 p2 = t.TransformPoint(new Vector3(o.x + half.x, o.y + half.y, 0f));
            Vector3 p3 = t.TransformPoint(new Vector3(o.x - half.x, o.y + half.y, 0f));
            GL.Vertex(p0); GL.Vertex(p1);
            GL.Vertex(p1); GL.Vertex(p2);
            GL.Vertex(p2); GL.Vertex(p3);
            GL.Vertex(p3); GL.Vertex(p0);
        }
    }
}
