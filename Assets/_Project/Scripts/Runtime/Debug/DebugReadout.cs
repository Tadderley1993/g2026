using System.Text;
using Gerald.Config;
using Gerald.World;
using UnityEngine;

namespace Gerald.DebugTools
{
    /// <summary>
    /// Top-left debug text: distance, speed, section, seed, fps. Shown when balance
    /// debug.showReadout is true. Stands in for the distance counter until the bare HUD
    /// (step 4, uGUI + TextMeshPro, UI designer's layout).
    ///
    /// The string is rebuilt only when a shown value changes (about 10-16 times a
    /// second at run speed), never every frame. Debug-only: OnGUI itself has some
    /// editor/runtime overhead, so this is off in release via balance debug.showReadout.
    /// </summary>
    public sealed class DebugReadout : MonoBehaviour
    {
        [SerializeField] private RunController run;
        [SerializeField] private int fontSize = 28;

        private readonly StringBuilder _sb = new StringBuilder(128);
        private string _text = "";
        private int _lastMetres = -1, _lastSpeedTenths = -1, _lastSection = -2, _lastSeed, _lastFps = -1;
        private float _fpsTimer;
        private int _fpsFrames;
        private int _fps;
        private GUIStyle _style;
        private bool _show;

        private void Awake() => _show = Balance.Data.debug.showReadout;

        private void Update()
        {
            if (!_show || run == null) return;

            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.5f)
            {
                _fps = Mathf.RoundToInt(_fpsFrames / _fpsTimer);
                _fpsFrames = 0;
                _fpsTimer = 0f;
            }

            int metres = run.Metres;
            int speedTenths = Mathf.RoundToInt(run.Speed * 10f);
            if (metres == _lastMetres && speedTenths == _lastSpeedTenths && run.SectionIndex == _lastSection
                && run.Seed == _lastSeed && _fps == _lastFps) return;

            _lastMetres = metres; _lastSpeedTenths = speedTenths; _lastSection = run.SectionIndex;
            _lastSeed = run.Seed; _lastFps = _fps;

            SectionDef[] sections = Balance.Data.endless.sections;
            string sectionId = (run.SectionIndex >= 0 && run.SectionIndex < sections.Length) ? sections[run.SectionIndex].id : "-";
            _sb.Clear();
            _sb.Append(metres).Append(" m   ")
               .Append(speedTenths / 10).Append('.').Append(speedTenths % 10).Append(" m/s\n")
               .Append("section ").Append(run.SectionIndex).Append(' ').Append(sectionId)
               .Append("   seed ").Append(run.Seed).Append("   ").Append(_fps).Append(" fps");
            _text = _sb.ToString();
        }

        private void OnGUI()
        {
            if (!_show) return;
            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { fontSize = fontSize };
                _style.normal.textColor = Color.white;
            }
            GUI.Label(new Rect(16, 16, 900, 120), _text, _style);
        }
    }
}
