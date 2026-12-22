using Gerald.Rules;
using Gerald.RunLoop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gerald.UI
{
    /// <summary>
    /// Bare functional uGUI screens for the Endless greybox (the UI designer's layouts replace
    /// the look later; references are set by Gerald > Build Greybox Scene).
    /// Reads RunDirector state each frame and only touches a widget when its value changes;
    /// numbers go through TMP SetText(format, value), which does not allocate.
    ///
    /// Screens: Title (tap to run), HUD, Pause, Mash (big prompt), Game Over.
    /// HUD: bananas (top-left), mob distance bar (top centre, per Terrence), distance (top
    /// right), pause, espresso meter, 3 inventory slots, throw (bottom right) and peel
    /// (bottom left) only when usable, discard next to throw.
    /// </summary>
    public sealed class GameUi : MonoBehaviour
    {
        [SerializeField] private RunDirector director;

        [Header("Screens")]
        [SerializeField] private GameObject titleScreen;
        [SerializeField] private GameObject hudScreen;
        [SerializeField] private GameObject pauseScreen;
        [SerializeField] private GameObject mashScreen;
        [SerializeField] private GameObject gameOverScreen;

        [Header("HUD")]
        [SerializeField] private Image[] bananaIcons = new Image[0];
        [SerializeField] private Color bananaFull = new Color(1f, 0.85f, 0.15f);
        [SerializeField] private Color bananaEmpty = new Color(0.25f, 0.25f, 0.25f, 0.6f);
        [SerializeField] private TMP_Text distanceText;
        [Tooltip("Banana count as a number next to the icons, e.g. \"3 / 3\".")]
        [SerializeField] private TMP_Text bananaCountText;
        [Tooltip("Debug: forces a mob catch (only shown when debug.allowLiveEdit is on).")]
        [SerializeField] private Button debugCatchButton;
        [SerializeField] private RectTransform mobMarker;
        [Tooltip("Mob marker colour while the mob is slipping on a peel, so an off-screen slip still shows.")]
        [SerializeField] private Color mobMarkerSlip = new Color(1f, 0.9f, 0.2f);
        [SerializeField] private Image mobBarBack;
        [SerializeField] private Color mobBarNormal = new Color(0f, 0f, 0f, 0.45f);
        [SerializeField] private Color mobBarClose = new Color(0.8f, 0.1f, 0.1f, 0.7f);
        [SerializeField] private GameObject espressoMeter;
        [SerializeField] private Image espressoFill;
        [SerializeField] private Image[] slotFrames = new Image[0];
        [SerializeField] private TMP_Text[] slotLabels = new TMP_Text[0];
        [SerializeField] private TMP_Text[] slotCounts = new TMP_Text[0];
        [SerializeField] private Color slotNormal = new Color(0f, 0f, 0f, 0.4f);
        [SerializeField] private Color slotSelected = new Color(0.2f, 0.6f, 0.2f, 0.7f);
        [SerializeField] private PressButton throwButton;
        [SerializeField] private TMP_Text throwLabel;
        [SerializeField] private PressButton discardButton;
        [SerializeField] private PressButton peelButton;
        [SerializeField] private TMP_Text peelLabel;
        [SerializeField] private Button pauseButton;

        [Header("Pause")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;

        [Header("Mash")]
        [SerializeField] private TMP_Text mashCount;
        [SerializeField] private Image mashTimeFill;

        [Header("Game over")]
        [SerializeField] private TMP_Text overDistance;
        [SerializeField] private TMP_Text overBest;
        [SerializeField] private TMP_Text overBananas;
        [SerializeField] private GameObject overNewBest;
        [SerializeField] private Button retryButton;

        [Header("Title")]
        [SerializeField] private TMP_Text titleBest;

        private RunState _shownState = (RunState)(-1);
        private int _metres = -1, _bananas = -1, _peels = -1, _invVersion = -1, _mashTaps = -1, _throwUses = -1;
        private bool _throwShown, _peelShown, _espressoShown, _close, _slipShown;
        private Image _mobMarkerImage;
        private Color _mobMarkerNormal;

        private void Awake()
        {
            if (director == null) { Debug.LogError("[GameUi] No RunDirector assigned.", this); enabled = false; return; }
            if (mobMarker != null) _mobMarkerImage = mobMarker.GetComponent<Image>();
            if (_mobMarkerImage != null) _mobMarkerNormal = _mobMarkerImage.color;
            if (pauseButton != null) pauseButton.onClick.AddListener(director.Pause);
            if (resumeButton != null) resumeButton.onClick.AddListener(director.Resume);
            if (restartButton != null) restartButton.onClick.AddListener(director.Restart);
            if (retryButton != null) retryButton.onClick.AddListener(director.Restart);
            if (throwButton != null) throwButton.Pressed += director.ThrowPressed;
            if (peelButton != null) peelButton.Pressed += director.PeelPressed;
            if (discardButton != null) discardButton.Pressed += director.DiscardPressed;
            if (debugCatchButton != null)
            {
                bool allowed = Config.Balance.Data != null && Config.Balance.Data.debug != null && Config.Balance.Data.debug.allowLiveEdit;
                debugCatchButton.gameObject.SetActive(allowed);
                if (allowed) debugCatchButton.onClick.AddListener(director.DebugForceCatch);
            }
        }

        private void LateUpdate()
        {
            // Debug: M forces a mob catch in the editor (DebugForceCatch checks allowLiveEdit itself).
            UnityEngine.InputSystem.Keyboard kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.mKey.wasPressedThisFrame) director.DebugForceCatch();

            RunState s = director.State;
            if (s != _shownState) ShowScreens(s);

            switch (s)
            {
                case RunState.Running:
                case RunState.EspressoPause:
                case RunState.Paused:
                    UpdateHud();
                    break;
                case RunState.Mash:
                    UpdateHud();
                    UpdateMash();
                    break;
            }
        }

        private void ShowScreens(RunState s)
        {
            RunState prev = _shownState;
            _shownState = s;
            bool inRun = s == RunState.Running || s == RunState.EspressoPause || s == RunState.Paused || s == RunState.Mash;
            SetActive(titleScreen, s == RunState.Title);
            SetActive(hudScreen, inRun);
            SetActive(pauseScreen, s == RunState.Paused);
            SetActive(mashScreen, s == RunState.Mash);
            SetActive(gameOverScreen, s == RunState.GameOver);
            if (pauseButton != null) SetActive(pauseButton.gameObject, s == RunState.Running || s == RunState.EspressoPause);

            if (s == RunState.Title && titleBest != null) titleBest.SetText("Best {0:0} m", director.BestDistance);
            if (s == RunState.GameOver) FillGameOver();
            if (s == RunState.Mash) _mashTaps = -1;
            if (prev == RunState.Title || prev == RunState.GameOver || (int)prev < 0) ForceHudRefresh();
        }

        private void ForceHudRefresh()
        {
            _metres = _bananas = _peels = _invVersion = _throwUses = -1;
            _throwShown = _peelShown = _espressoShown = _close = false;
            SetActive(throwButton != null ? throwButton.gameObject : null, false);
            SetActive(discardButton != null ? discardButton.gameObject : null, false);
            SetActive(peelButton != null ? peelButton.gameObject : null, false);
            SetActive(espressoMeter, false);
            if (mobBarBack != null) mobBarBack.color = mobBarNormal;
        }

        private void UpdateHud()
        {
            int metres = director.Metres;
            if (metres != _metres && distanceText != null)
            {
                _metres = metres;
                distanceText.SetText("{0:0} m", metres);
            }

            HealthModel h = director.Health;
            if (h.Bananas != _bananas)
            {
                _bananas = h.Bananas;
                if (bananaCountText != null) bananaCountText.SetText("{0} / {1}", h.Bananas, h.MaxBananas);
                for (int i = 0; i < bananaIcons.Length; i++)
                {
                    if (bananaIcons[i] == null) continue;
                    bananaIcons[i].gameObject.SetActive(i < h.MaxBananas);
                    bananaIcons[i].color = i < h.Bananas ? bananaFull : bananaEmpty;
                }
            }

            // Mob bar: the marker slides right toward Gerald (right end) as the gap closes.
            MobModel mob = director.Mob;
            if (mobMarker != null)
            {
                float x = 1f - mob.GapFraction;
                mobMarker.anchorMin = new Vector2(x, 0f);
                mobMarker.anchorMax = new Vector2(x, 1f);
            }
            if (mob.IsSlipping != _slipShown && _mobMarkerImage != null)
            {
                _slipShown = mob.IsSlipping;
                _mobMarkerImage.color = _slipShown ? mobMarkerSlip : _mobMarkerNormal;
            }
            bool close = mob.Gap < Config.Balance.Data.mob.closeWarningGap;
            if (close != _close && mobBarBack != null)
            {
                _close = close;
                mobBarBack.color = close ? mobBarClose : mobBarNormal;
            }

            bool boosting = director.Speed.IsBoosting;
            if (boosting != _espressoShown)
            {
                _espressoShown = boosting;
                SetActive(espressoMeter, boosting);
            }
            if (boosting && espressoFill != null) espressoFill.fillAmount = director.Speed.BoostFraction;

            Inventory inv = director.Inventory;
            if (inv.Version != _invVersion)
            {
                _invVersion = inv.Version;
                for (int i = 0; i < slotFrames.Length && i < inv.SlotCount; i++)
                {
                    InventorySlot slot = inv.Slot(i);
                    if (slotFrames[i] != null) slotFrames[i].color = i == inv.SelectedThrowable ? slotSelected : slotNormal;
                    if (i < slotLabels.Length && slotLabels[i] != null) slotLabels[i].text = slot.IsEmpty ? "" : slot.ItemId; // changes rarely
                    if (i < slotCounts.Length && slotCounts[i] != null)
                    {
                        if (slot.IsEmpty) slotCounts[i].text = "";
                        else slotCounts[i].SetText("x{0:0}", slot.Count);
                    }
                }
            }

            bool canThrow = director.CanThrowNow;
            if (canThrow != _throwShown)
            {
                _throwShown = canThrow;
                SetActive(throwButton != null ? throwButton.gameObject : null, canThrow);
            }
            bool hasThrowable = director.State == RunState.Running && inv.HasThrowable;
            if (discardButton != null && discardButton.gameObject.activeSelf != hasThrowable)
                discardButton.gameObject.SetActive(hasThrowable);
            if (inv.HasThrowable && throwLabel != null)
            {
                int uses = inv.Slot(inv.SelectedThrowable).UsesLeft;
                if (uses != _throwUses)
                {
                    _throwUses = uses;
                    throwLabel.SetText("THROW\n{0:0}", uses);
                }
            }

            bool canPeel = director.CanDropPeelNow;
            if (canPeel != _peelShown)
            {
                _peelShown = canPeel;
                SetActive(peelButton != null ? peelButton.gameObject : null, canPeel);
            }
            if (h.Peels != _peels && peelLabel != null)
            {
                _peels = h.Peels;
                peelLabel.SetText("PEEL\n{0:0}", h.Peels);
            }
        }

        private void UpdateMash()
        {
            MashModel m = director.Mash;
            if (m.Taps != _mashTaps && mashCount != null)
            {
                _mashTaps = m.Taps;
                mashCount.SetText("{0:0} / {1:0}", m.Taps, m.Required);
            }
            if (mashTimeFill != null) mashTimeFill.fillAmount = m.TimeFraction;
        }

        private void FillGameOver()
        {
            if (overDistance != null) overDistance.SetText("{0:0} m", director.Metres);
            if (overBest != null) overBest.SetText("Best {0:0} m", director.BestDistance);
            if (overBananas != null) overBananas.SetText("Bananas {0:0}", director.Health.BananasCollected);
            SetActive(overNewBest, director.LastWasNewBest);
        }

        private static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
