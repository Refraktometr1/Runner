using System;
using Codebase.Data;
using UnityEngine;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    internal sealed class RunResults
    {
        private readonly Transform _hud;
        private readonly int _level;
        private readonly Action<int> _go;

        public RunResults(Transform hud, int level, Action<int> go)
        {
            _hud = hud;
            _level = level;
            _go = go;
            var menu = ActionKey(hud,"Exit level","MENU",-730,0,224,Home,false,82);
            var rect = (RectTransform)menu.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f,1);
            rect.anchoredPosition = new Vector2(-730,-88);
        }

        private void Home() => _go(0);

        public void Defeat()
        {
            var panel = Overlay(_hud,"Defeat");
            Label(panel,$"STAGE  {_level:00}     /     {StageCatalog.Names[_level-1].ToUpperInvariant()}",0,226,37,Gold);
            Label(panel,"OUT OF HEARTS",0,72,92).fontStyle = FontStyle.BoldAndItalic;
            ActionKey(panel,"Retry","RETRY",225,-144,405,()=>_go(_level),true);
            ActionKey(panel,"Home","MAIN MENU",-225,-144,405,Home);
        }

        public void Victory(int earned, int best, int stars, int coins, int total, bool first)
        {
            var panel = Overlay(_hud,"Victory",228);
            Label(panel,$"STAGE  {_level:00}   COMPLETE",0,352,84).fontStyle = FontStyle.BoldAndItalic;
            string[] goals = { "FINISH", $"70% COINS    {coins}/{total}", "NO DAMAGE" };
            for (int i=0; i<3; i++)
            {
                int x = (i-1)*492;
                Star(panel,x,152,(earned & (1<<i))!=0,176);
                Label(panel,goals[i],x,10,33);
            }
            Label(panel,$"PERSONAL BEST    {Campaign.Score(best)} / 3       •       TOTAL    {stars} / 48",0,-97,36,Mint);
            ActionKey(panel,"Home","MENU",-613,-288,300,Home);
            ActionKey(panel,"Replay","RETRY",-284,-288,300,()=>_go(_level));
            ActionKey(panel,"Replay story","STORY",45,-288,300,PlayStory);
            if (_level == Campaign.Count)
                ActionKey(panel,"Credits","CREDITS",500,-288,538,Credits,true);
            else
                ActionKey(panel,"Next level","NEXT LEVEL  >>",500,-288,538,()=>_go(_level+1),true);
            if (first) PlayStory();
        }

        private void PlayStory() => StoryPlayer.Show(_hud,_level,_level == Campaign.Count ? Credits : null);

        private void Credits() => StoryPlayer.Credits(_hud,Home);
    }
}
