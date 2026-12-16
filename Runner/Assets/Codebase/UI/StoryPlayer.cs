using System;
using Codebase.Data;
using UnityEngine;
using UnityEngine.UI;
using static CodeBase.UI.SpringKit;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    public sealed class StoryPlayer : MonoBehaviour
    {
        private const float PageSeconds = 6f;
        private int _level, _panel;
        private float _elapsed;
        private Action _close;
        private RectTransform _safe, _art, _paper, _footer;
        private CanvasGroup _title;
        private JournalPicture _first, _second;
        private Rect _insets;
        private float _canvasWidth;
        private Text _caption, _counter, _next;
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
            _art = Fill(transform,"Illustration");
            _art.offsetMin = new Vector2(0,210);
            _first = JournalPicture.Create(_art,level,0);
            _second = JournalPicture.Create(_art,level,1);
            _paper = Fill(transform,"Paper");
            _paper.anchorMax = Vector2.right;
            _paper.offsetMin = new Vector2(-20,-80);
            _paper.offsetMax = new Vector2(20,228);
            Plate(_paper,CandyFace.Style.Tile).raycastTarget = false;
            _safe = Fill(transform,"Safe area");
            Header();
            Footer();
            FitSafeArea();
            _music = gameObject.AddComponent<StoryMusic>();
            _music.Play(StageCatalog.Chapter(level));
            Page();
        }

        private void Header()
        {
            var title = Box(_safe,"Title",0,-97,0,100);
            title.anchorMin = title.anchorMax = Vector2.up;
            _title = title.gameObject.AddComponent<CanvasGroup>();
            var badge = title.gameObject.AddComponent<RouteFace>();
            badge.Look = RouteFace.Style.Replay;
            badge.Chapter = StageCatalog.Chapter(_level);
            badge.raycastTarget = false;
            var name = Caption(title,StageCatalog.Names[_level-1],33,2,49,Cocoa,420);
            float width = name.preferredWidth+133;
            title.sizeDelta = new Vector2(width,100);
            title.anchoredPosition = new Vector2(64+width/2,-97);
            Caption(title,_level.ToString("00"),48-Mathf.RoundToInt(width/2),1,39,White,68);

            var skip = Box(_safe,"Skip",-168,-97,208,98);
            skip.anchorMin = skip.anchorMax = Vector2.one;
            Key(skip,CandyFace.Style.Tile,Finish);
            Caption(skip,"Skip  »",0,3,44,Cocoa,185);
        }

        private void Footer()
        {
            _footer = Box(_safe,"Caption",0,112,1780,190);
            _footer.anchorMin = _footer.anchorMax = new Vector2(.5f,0);
            Icon(_footer,2,-791,0,168);
            _counter = Caption(_footer,"",-153,46,34,0xae471f,1050);
            _counter.alignment = TextAnchor.MiddleLeft;
            _caption = Caption(_footer,"",-137,-26,49,Cocoa,1082);
            _caption.alignment = TextAnchor.MiddleLeft;
            _caption.rectTransform.sizeDelta = new Vector2(1082,76);
            _caption.horizontalOverflow = HorizontalWrapMode.Wrap;
            _caption.resizeTextForBestFit = true;
            _caption.resizeTextMinSize = 34;
            _caption.resizeTextMaxSize = 49;
            var button = Box(_footer,"Continue",674,3,399,140);
            Key(button,CandyFace.Style.Drive,Advance);
            _next = Caption(button,"",0,2,57,White,355);
            var outline = _next.gameObject.AddComponent<Outline>();
            outline.effectDistance = new Vector2(2,-3);
            outline.effectColor = PosterInk.Ink(0xb54017);
        }

        private void FitSafeArea()
        {
            var area = Screen.safeArea;
            var screen = new Vector2(Screen.width,Screen.height);
            var bounds = new Rect(area.position/screen,area.size/screen);
            // A canvas can resize after the screen insets have already been applied.
            float width = ((RectTransform)transform).rect.width;
            if (bounds == _insets && width == _canvasWidth) return;
            _insets = bounds;
            _canvasWidth = width;
            _safe.anchorMin = bounds.min;
            _safe.anchorMax = bounds.max;
            _paper.anchorMax = new Vector2(1,bounds.yMin);
            _art.anchorMin = new Vector2(0,bounds.yMin);
            _footer.localScale = Vector3.one * Mathf.Min(1f,width*bounds.width/_footer.rect.width);
        }

        private void Update()
        {
            FitSafeArea();
            _elapsed += Time.unscaledDeltaTime;
            if (_panel == 1 && _second.color.a < 1f)
            {
                float alpha = Mathf.SmoothStep(0,1,_elapsed/.32f);
                _second.color = new Color(1,1,1,alpha);
                _title.alpha = 1-alpha;
                if (alpha == 1f) _first.gameObject.SetActive(false);
            }
            if (_elapsed >= PageSeconds) Advance();
        }

        private void Page()
        {
            _second.gameObject.SetActive(_panel == 1);
            _elapsed = 0;
            string speaker = TravelJournal.Speaker(_level,_panel);
            _counter.text = $"{speaker}    •    {_panel+1} / 2";
            _counter.color = PosterInk.Ink(speaker == "Milo" ? 0xae471f : 0x147364);
            _caption.text = TravelJournal.Caption(_level,_panel);
            _next.text = _panel == 0 ? "Continue  ›" : "Finish  ›";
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
            Picture(Fill(credits,"Meadow"),"SpringHills");
            Plate(Box(credits,"Paper",0,0,1200,822),CandyFace.Style.Tile);
            Picture(Box(credits,TravelJournal.Title,0,234,644,264),"RunnerTitle");
            Caption(credits,"Milo the corgi   &   Pip the chick",0,42,57,Cocoa,1090);
            Caption(credits,"Thanks for taking the long way with us.",0,-40,46,0x227953,1090);
            Caption(credits,"Made with Unity, Zenject and Flat Kit",0,-126,34,Cocoa,1020);
            Caption(credits,"Lilita One by Juan Montoreano",0,-173,32,Cocoa,1020);
            Pill(credits,"Home","Main menu",0,-292,462,home,true,133);
            Confetti.Drop(credits);
        }
    }
}
