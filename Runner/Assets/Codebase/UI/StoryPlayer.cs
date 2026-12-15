using System;
using Codebase.Data;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    public sealed class StoryPlayer : MonoBehaviour
    {
        private const float PageSeconds = 6f;
        private int _level, _panel;
        private float _elapsed;
        private Action _close;
        private CanvasGroup _fade;
        private StagePoster _art;
        private Text _caption, _counter;
        private StoryMusic _music;

        public static void Show(Transform hud, int level, Action close = null)
        {
            var root = Overlay(hud,"Journal",255);
            root.gameObject.AddComponent<StoryPlayer>().Open(level,close);
        }

        private void Open(int level, Action close)
        {
            _level = level;
            _close = close;
            _art = Art(transform,level);
            _fade = _art.gameObject.AddComponent<CanvasGroup>();
            var ribbon = Box(transform,"Caption",0,-390,5200,310);
            Paint(ribbon,Night,241);
            Paint(Box(ribbon,"Rule",0,154,5200,5),Gold);
            var title = Box(transform,"Title",-565,406,570,86);
            Paint(title,Night,235);
            Label(title,$"{level:00}   /   {StageCatalog.Names[level-1].ToUpperInvariant()}",0,0,34);
            ActionKey(transform,"Skip","SKIP  >>",716,406,240,Finish,false,86);
            _counter = Label(ribbon,"",-234,76,28,Gold,1190,TextAnchor.MiddleLeft);
            _caption = Label(ribbon,"",-234,0,39,White,1190,TextAnchor.MiddleLeft);
            _caption.horizontalOverflow = HorizontalWrapMode.Wrap;
            _caption.resizeTextForBestFit = true;
            _caption.resizeTextMinSize = 28;
            _caption.resizeTextMaxSize = 39;
            ActionKey(ribbon,"Continue","CONTINUE",659,19,352,Advance,true);
            _music = gameObject.AddComponent<StoryMusic>();
            _music.Play(StageCatalog.Chapter(level));
            Page();
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            _fade.alpha = Mathf.Clamp01(Mathf.Min(_elapsed,PageSeconds-_elapsed)*2.6f);
            if (_elapsed >= PageSeconds) Advance();
        }

        private void Page()
        {
            _art.Set(_level,_panel);
            _fade.alpha = 0;
            _elapsed = 0;
            _counter.text = $"ROAD JOURNAL     /     {_panel+1} OF 2";
            _caption.text = TravelJournal.Caption(_level,_panel);
        }

        private void Advance()
        {
            if (_panel == 1) { Finish(); return; }
            _panel = 1;
            _music.Chime();
            Page();
        }

        private void Finish()
        {
            if (!isActiveAndEnabled) return;
            Clear((RectTransform)transform);
            _close?.Invoke();
        }

        public static void Credits(Transform parent, Action home)
        {
            var credits = Overlay(parent,"Credits",255);
            Art(credits,16,1);
            Overlay(credits,"Shade",198);
            Label(credits,"RUNNER",0,248,120,Gold).fontStyle = FontStyle.BoldAndItalic;
            Label(credits,"16 / 16     •     JOURNEY COMPLETE",0,116,38);
            Label(credits,"Engine    Unity      /      Dependency injection    Zenject",0,-3,31,Muted);
            Label(credits,"Thank you for driving.",0,-110,50);
            ActionKey(credits,"Home","MAIN MENU",0,-306,430,home,true);
        }
    }
}
