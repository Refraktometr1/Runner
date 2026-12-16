using CodeBase.Infrastructure;
using CodeBase.Infrastructure.Services.SaveLoad;
using CodeBase.Logic.Player;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.SpringKit;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    public sealed class SettingsPanel : MonoBehaviour
    {
        private RectTransform _panel;
        private HeroMove _driver;
        private float _previousSpeed;
        private bool _previousPause;
        private Text _music, _effects, _fps;

        internal static void Add(Transform root, HeroMove driver = null)
        {
            bool driving = driver != null;
            var view = root.gameObject.AddComponent<SettingsPanel>();
            view._driver = driver;
            var button = Pill(root,driving ? "Pause" : "Settings",driving ? "Pause" : "Settings",
                driving ? 706 : -192,driving ? -91 : -224,242,view.Open,false,96);
            SafeAnchor.Attach(button,driving ? .5f : 1,1);
        }

        private void Open()
        {
            if (_panel || (_driver && !_driver.enabled)) return;
            _previousSpeed = Time.timeScale;
            _previousPause = AudioListener.pause;
            if (_driver)
            {
                Time.timeScale = 0;
                AudioListener.pause = true;
            }
            _panel = Overlay(transform,"Sound and display",160);
            Plate(Box(_panel,"Paper",0,0,896,798),CandyFace.Style.Tile);
            Caption(_panel,_driver ? "Drive paused" : "Settings",0,290,78,Cocoa,765);
            _music = Row("Music",124,step=>Change(step,0));
            _effects = Row("Effects",-8,step=>Change(0,step));
            _fps = Row("Frame rate",-140,_=>Change(0,0));
            Pill(_panel,"Close settings",_driver ? "Resume" : "Done",0,-292,425,Close,true,128);
            Refresh();
        }

        private Text Row(string title, int y, System.Action<int> adjust)
        {
            var row = Box(_panel,title,0,y,735,109);
            Caption(row,title,-223,0,48,Cocoa,280);
            Pill(row,title+" down","<",-8,0,110,()=>adjust(-1),false,98);
            Pill(row,title+" up",">",305,0,110,()=>adjust(1),false,98);
            return Caption(row,"",148,0,45,0x187763,180);
        }

        private void Change(int music, int effects)
        {
            int fps = DriveOptions.FrameRate;
            DriveOptions.Set(DriveOptions.Music+music,DriveOptions.Effects+effects,
                music == 0 && effects == 0 ? 90-fps : fps);
            DriveAudio.Current.ApplyVolume();
            Refresh();
        }

        private void Refresh()
        {
            string Volume(int value) => value == 0 ? "Off" : $"{25*value}%";
            _music.text = Volume(DriveOptions.Music);
            _effects.text = Volume(DriveOptions.Effects);
            _fps.text = $"{DriveOptions.FrameRate} FPS";
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && _driver) Open();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (Application.isMobilePlatform && !focused && _driver) Open();
        }

        private void OnDisable() => Close();

        private void Close()
        {
            if (!_panel) return;
            Time.timeScale = _previousSpeed;
            AudioListener.pause = _previousPause;
            Clear(_panel);
            _panel = null;
        }
    }
}
