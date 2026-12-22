using Gerald.RunLoop;
using Gerald.UI;
using Gerald.World;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Gerald.EditorTools
{
    /// <summary>
    /// Builds the bare uGUI screens for the greybox scene (called by GreyboxSceneBuilder.Build):
    /// EventSystem (Input System UI module), a Screen Space Overlay canvas scaled from
    /// 1920x1080 (match height), and Title / HUD / Pause / Mash / Game Over screens wired to a
    /// GameUi component. Every screen's content sits under a SafeAreaFitter.
    /// Layout is functional only; the UI designer's layouts replace it.
    /// </summary>
    internal static class GreyboxUiBuilder
    {
        private static readonly Color Dim = new Color(0f, 0f, 0f, 0.6f);
        private static readonly Color ButtonColor = new Color(1f, 1f, 1f, 0.85f);
        private static readonly Color ButtonText = new Color(0.1f, 0.1f, 0.1f);
        private static Sprite _white;

        public static void Build(RunDirector director, Sprite white, CameraRig viewRig = null)
        {
            _white = white;
            if (Resources.Load<ScriptableObject>("TMP Settings") == null)
                Debug.LogWarning("[Gerald] TextMeshPro essentials are not imported, so UI text will be blank. " +
                                 "Run Window > TextMeshPro > Import TMP Essential Resources once, then rebuild the scene.");

            // ---- Event system (uGUI buttons through the Input System) ----
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            var module = esGo.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();

            // ---- Canvas ----
            var canvasGo = new GameObject("UI", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f; // landscape: scale with height
            canvasGo.AddComponent<GraphicRaycaster>();
            var ui = canvasGo.AddComponent<GameUi>();
            GreyboxSceneBuilder.Set(ui, "director", director);
            Transform root = canvasGo.transform;

            // ---- Title ----
            GameObject title = ScreenPanel(root, "Title", Dim, out RectTransform titleSafe);
            Txt(titleSafe, "Name", "GERALD", 140, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.62f), new Vector2(1400, 200));
            Txt(titleSafe, "Prompt", "Tap to run", 64, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.42f), new Vector2(1000, 100));
            TMP_Text titleBest = Txt(titleSafe, "Best", "Best 0 m", 44, TextAlignmentOptions.Center, new Color(1f, 0.9f, 0.4f),
                new Vector2(0.5f, 0.3f), new Vector2(1000, 80));

            // ---- HUD ----
            GameObject hud = ScreenPanel(root, "Hud", Color.clear, out RectTransform hudSafe);

            // Bananas, top-left.
            var bananas = new Image[3];
            for (int i = 0; i < bananas.Length; i++)
                bananas[i] = Img(hudSafe, "Banana_" + i, new Color(1f, 0.85f, 0.15f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(30 + i * 90, -30), new Vector2(70, 70), false);
            // Banana count as a number, right of the icons ("3 / 3").
            TMP_Text bananaCount = Txt(hudSafe, "BananaCount", "3 / 3", 56, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.15f),
                new Vector2(0f, 1f), new Vector2(220, 80));
            bananaCount.rectTransform.pivot = new Vector2(0f, 1f);
            bananaCount.rectTransform.anchoredPosition = new Vector2(30 + 3 * 90 + 10, -25);

            // Mob distance bar, top centre (Terrence: at the TOP). Gerald at the right end; the mob marker slides toward him.
            Image mobBack = Img(hudSafe, "MobBar", new Color(0f, 0f, 0f, 0.45f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0, -40), new Vector2(640, 40), false);
            Img(mobBack.rectTransform, "GeraldMark", new Color(0.45f, 0.3f, 0.2f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                Vector2.zero, new Vector2(30, 52), false);
            Image mobMarker = Img(mobBack.rectTransform, "MobMarker", new Color(0.85f, 0.15f, 0.15f), new Vector2(0f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 52), false);
            mobMarker.rectTransform.anchorMin = new Vector2(0f, 0f);
            mobMarker.rectTransform.anchorMax = new Vector2(0f, 1f);
            mobMarker.rectTransform.sizeDelta = new Vector2(30, 12);
            Txt(mobBack.rectTransform, "Label", "MOB", 26, TextAlignmentOptions.Left, Color.white, new Vector2(0f, 0.5f), new Vector2(120, 40))
                .rectTransform.anchoredPosition = new Vector2(-70, 0);

            // Espresso meter under the mob bar (only while boosting).
            Image espBack = Img(hudSafe, "EspressoMeter", new Color(0f, 0f, 0f, 0.45f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0, -95), new Vector2(400, 22), false);
            Image espFill = Img(espBack.rectTransform, "Fill", new Color(0.55f, 0.3f, 0.1f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, false);
            Stretch(espFill.rectTransform);
            espFill.type = Image.Type.Filled;
            espFill.fillMethod = Image.FillMethod.Horizontal;
            espFill.fillOrigin = 0;
            espFill.fillAmount = 1f;

            // Distance, top-right (left of pause).
            TMP_Text distance = Txt(hudSafe, "Distance", "0 m", 72, TextAlignmentOptions.Right, Color.white,
                new Vector2(1f, 1f), new Vector2(400, 80));
            distance.rectTransform.pivot = new Vector2(1f, 1f);
            distance.rectTransform.anchoredPosition = new Vector2(-150, -25);

            // Pause button, top-right corner.
            // Debug: TEST CATCH (hidden unless debug.allowLiveEdit). Forces a mob catch to try the mash escape.
            Button debugCatch = Btn(hudSafe, "DebugCatch", "TEST CATCH", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0, 30), new Vector2(260, 70));

            Button pause = Btn(hudSafe, "Pause", "II", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30, -25), new Vector2(90, 90));

            // Camera comparison (V key does the same). Under the pause button.
            if (viewRig != null)
            {
                Button view = Btn(hudSafe, "View", "VIEW: NORMAL", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-30, -135), new Vector2(300, 70));
                var toggle = canvasGo.AddComponent<ViewToggle>();
                GreyboxSceneBuilder.Set(toggle, "cameraRig", viewRig);
                GreyboxSceneBuilder.Set(toggle, "button", view);
                GreyboxSceneBuilder.Set(toggle, "label", view.GetComponentInChildren<TMP_Text>());
            }

            // Inventory slots, bottom centre.
            var frames = new Image[3];
            var labels = new TMP_Text[3];
            var counts = new TMP_Text[3];
            for (int i = 0; i < 3; i++)
            {
                frames[i] = Img(hudSafe, "Slot_" + i, new Color(0f, 0f, 0f, 0.4f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2((i - 1) * 150, 30), new Vector2(130, 100), false);
                labels[i] = Txt(frames[i].rectTransform, "Item", "", 24, TextAlignmentOptions.Center, Color.white,
                    new Vector2(0.5f, 0.65f), new Vector2(125, 40));
                counts[i] = Txt(frames[i].rectTransform, "Count", "", 30, TextAlignmentOptions.Center, Color.white,
                    new Vector2(0.5f, 0.25f), new Vector2(125, 40));
            }

            // Throw (bottom-right), discard (above it), peel (bottom-left). Fire on finger-down.
            PressButton throwBtn = Press(hudSafe, "Throw", "THROW", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40, 40),
                new Vector2(220, 220), new Color(0.4f, 0.8f, 0.4f, 0.85f), out TMP_Text throwLabel);
            PressButton discardBtn = Press(hudSafe, "Discard", "DROP", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40, 280),
                new Vector2(140, 80), new Color(0.8f, 0.8f, 0.8f, 0.7f), out _);
            PressButton peelBtn = Press(hudSafe, "Peel", "PEEL", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40, 40),
                new Vector2(200, 200), new Color(1f, 0.9f, 0.3f, 0.85f), out TMP_Text peelLabel);

            // ---- Pause ----
            GameObject pauseScreen = ScreenPanel(root, "Pause", Dim, out RectTransform pauseSafe);
            Txt(pauseSafe, "Title", "Paused", 96, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.7f), new Vector2(1000, 140));
            Button resume = Btn(pauseSafe, "Resume", "Resume", new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 120));
            Button restart = Btn(pauseSafe, "Restart", "Restart", new Vector2(0.5f, 0.3f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 120));

            // ---- Mash (big prompt; taps anywhere count through the GestureReader) ----
            GameObject mash = ScreenPanel(root, "Mash", new Color(0.4f, 0f, 0f, 0.45f), out RectTransform mashSafe);
            mash.GetComponent<Image>().raycastTarget = false;
            Txt(mashSafe, "Prompt", "TAP TAP TAP!", 160, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.6f), new Vector2(1600, 240));
            TMP_Text mashCount = Txt(mashSafe, "Count", "0 / 12", 90, TextAlignmentOptions.Center, Color.white,
                new Vector2(0.5f, 0.38f), new Vector2(800, 130));
            Image timeBack = Img(mashSafe, "TimeBar", new Color(0f, 0f, 0f, 0.5f), new Vector2(0.5f, 0.25f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900, 40), false);
            Image timeFill = Img(timeBack.rectTransform, "Fill", new Color(1f, 0.85f, 0.2f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, false);
            Stretch(timeFill.rectTransform);
            timeFill.type = Image.Type.Filled;
            timeFill.fillMethod = Image.FillMethod.Horizontal;
            timeFill.fillAmount = 1f;

            // ---- Game over ----
            GameObject over = ScreenPanel(root, "GameOver", Dim, out RectTransform overSafe);
            Txt(overSafe, "Title", "Caught.", 110, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.8f), new Vector2(1200, 160));
            TMP_Text overDist = Txt(overSafe, "Distance", "0 m", 80, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.63f), new Vector2(1000, 110));
            GameObject newBest = Txt(overSafe, "NewBest", "New best", 48, TextAlignmentOptions.Center, new Color(1f, 0.9f, 0.4f),
                new Vector2(0.5f, 0.53f), new Vector2(800, 70)).gameObject;
            TMP_Text overBest = Txt(overSafe, "Best", "Best 0 m", 48, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.45f), new Vector2(800, 70));
            TMP_Text overBananas = Txt(overSafe, "Bananas", "Bananas 0", 48, TextAlignmentOptions.Center, Color.white, new Vector2(0.5f, 0.37f), new Vector2(800, 70));
            Button retry = Btn(overSafe, "Retry", "Retry", new Vector2(0.5f, 0.2f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 130));

            // ---- Wire GameUi ----
            GreyboxSceneBuilder.Set(ui, "titleScreen", title);
            GreyboxSceneBuilder.Set(ui, "hudScreen", hud);
            GreyboxSceneBuilder.Set(ui, "pauseScreen", pauseScreen);
            GreyboxSceneBuilder.Set(ui, "mashScreen", mash);
            GreyboxSceneBuilder.Set(ui, "gameOverScreen", over);
            SetArray(ui, "bananaIcons", bananas);
            GreyboxSceneBuilder.Set(ui, "distanceText", distance);
            GreyboxSceneBuilder.Set(ui, "bananaCountText", bananaCount);
            GreyboxSceneBuilder.Set(ui, "debugCatchButton", debugCatch);
            GreyboxSceneBuilder.Set(ui, "mobMarker", mobMarker.rectTransform);
            GreyboxSceneBuilder.Set(ui, "mobBarBack", mobBack);
            GreyboxSceneBuilder.Set(ui, "espressoMeter", espBack.gameObject);
            GreyboxSceneBuilder.Set(ui, "espressoFill", espFill);
            SetArray(ui, "slotFrames", frames);
            SetArray(ui, "slotLabels", labels);
            SetArray(ui, "slotCounts", counts);
            GreyboxSceneBuilder.Set(ui, "throwButton", throwBtn);
            GreyboxSceneBuilder.Set(ui, "throwLabel", throwLabel);
            GreyboxSceneBuilder.Set(ui, "discardButton", discardBtn);
            GreyboxSceneBuilder.Set(ui, "peelButton", peelBtn);
            GreyboxSceneBuilder.Set(ui, "peelLabel", peelLabel);
            GreyboxSceneBuilder.Set(ui, "pauseButton", pause);
            GreyboxSceneBuilder.Set(ui, "resumeButton", resume);
            GreyboxSceneBuilder.Set(ui, "restartButton", restart);
            GreyboxSceneBuilder.Set(ui, "mashCount", mashCount);
            GreyboxSceneBuilder.Set(ui, "mashTimeFill", timeFill);
            GreyboxSceneBuilder.Set(ui, "overDistance", overDist);
            GreyboxSceneBuilder.Set(ui, "overBest", overBest);
            GreyboxSceneBuilder.Set(ui, "overBananas", overBananas);
            GreyboxSceneBuilder.Set(ui, "overNewBest", newBest);
            GreyboxSceneBuilder.Set(ui, "retryButton", retry);
            GreyboxSceneBuilder.Set(ui, "titleBest", titleBest);

            // Start on the title screen; GameUi takes over from the first frame.
            hud.SetActive(false);
            pauseScreen.SetActive(false);
            mash.SetActive(false);
            over.SetActive(false);
            throwBtn.gameObject.SetActive(false);
            discardBtn.gameObject.SetActive(false);
            peelBtn.gameObject.SetActive(false);
            espBack.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------

        private static RectTransform NewRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        /// <summary>Full-screen panel (optional dim background) with a SafeArea child for content.</summary>
        private static GameObject ScreenPanel(Transform root, string name, Color background, out RectTransform safe)
        {
            RectTransform rt = NewRect(root, name);
            Stretch(rt);
            var bg = rt.gameObject.AddComponent<Image>();
            bg.sprite = _white;
            bg.color = background;
            bg.raycastTarget = background.a > 0f;
            safe = NewRect(rt, "SafeArea");
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            return rt.gameObject;
        }

        private static Image Img(Transform parent, string name, Color color, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, bool raycast)
        {
            RectTransform rt = NewRect(parent, name);
            Place(rt, anchor, pivot, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = _white;
            img.color = color;
            img.raycastTarget = raycast;
            return img;
        }

        private static TMP_Text Txt(Transform parent, string name, string text, float size, TextAlignmentOptions align, Color color,
                                    Vector2 anchor, Vector2 box)
        {
            RectTransform rt = NewRect(parent, name);
            Place(rt, anchor, new Vector2(0.5f, 0.5f), Vector2.zero, box);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.raycastTarget = false;
            return t;
        }

        private static Button Btn(Transform parent, string name, string label, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            Image img = Img(parent, name, ButtonColor, anchor, pivot, pos, size, true);
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            img.gameObject.AddComponent<UiTouchBlocker>(); // a menu tap is never also a jump
            TMP_Text t = Txt(img.rectTransform, "Label", label, size.y * 0.4f, TextAlignmentOptions.Center, ButtonText, new Vector2(0.5f, 0.5f), size);
            Stretch(t.rectTransform);
            return b;
        }

        private static PressButton Press(Transform parent, string name, string label, Vector2 anchor, Vector2 pivot, Vector2 pos,
                                         Vector2 size, Color color, out TMP_Text labelText)
        {
            Image img = Img(parent, name, color, anchor, pivot, pos, size, true);
            var p = img.gameObject.AddComponent<PressButton>();
            img.gameObject.AddComponent<UiTouchBlocker>();
            labelText = Txt(img.rectTransform, "Label", label, Mathf.Min(size.x, size.y) * 0.22f, TextAlignmentOptions.Center, ButtonText,
                new Vector2(0.5f, 0.5f), size);
            Stretch(labelText.rectTransform);
            return p;
        }

        private static void SetArray(Object target, string prop, Object[] items)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = GreyboxSceneBuilder.Prop(so, prop);
            if (p == null) return;
            p.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
