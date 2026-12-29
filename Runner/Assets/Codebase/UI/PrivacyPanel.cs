using UnityEngine;
using static CodeBase.UI.SpringKit;
using static CodeBase.UI.UiKit;

namespace CodeBase.UI
{
    internal static class PrivacyPanel
    {
        public static void Show(Transform parent)
        {
            var panel = Overlay(parent,"Privacy",175);
            Plate(Box(panel,"Paper",0,0,1360,938),CandyFace.Style.Tile);
            Caption(panel,"Privacy policy",0,363,74,Cocoa,1120);
            var policy = Resources.Load<TextAsset>("Hud/Privacy").text.Trim();
            var body = Label(panel,policy,0,0,41,Cocoa,1130,TextAnchor.MiddleLeft);
            body.rectTransform.sizeDelta = new Vector2(1130,570);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.fontStyle = FontStyle.Normal;
            body.resizeTextForBestFit = true;
            body.resizeTextMinSize = 32;
            body.resizeTextMaxSize = 41;
            Pill(panel,"Close privacy","Back",0,-362,420,()=>Clear(panel),true);
        }
    }
}
