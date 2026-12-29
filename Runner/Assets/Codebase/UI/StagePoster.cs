using Codebase.Data;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class StagePoster : MaskableGraphic
    {
        private static readonly int[] Sky = { 0x4779af, 0x19657b, 0x403b78, 0x362653 };
        private static readonly int[] Horizon = { 0xffb982, 0xffdb8b, 0xfc9173, 0xfe664b };
        private static readonly int[] Ridge = { 0x987288, 0x629480, 0x915278, 0xbd455d };
        private static readonly int[] Land = { 0x40446c, 0x235762, 0x4c3861, 0x573155 };
        private static readonly int[] Paint = { 0xef5539, 0xffad32, 0x35a9b2, 0xe84635 };
        private int _level, _panel, _chapter;
        private bool _locked;

        public void Set(int level, int panel, bool locked = false)
        {
            _level = level;
            _chapter = StageCatalog.Chapter(level);
            _panel = panel;
            _locked = locked;
            raycastTarget = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (_level == 0) return;
            var ink = new PosterInk(mesh, rectTransform.rect);
            var random = new System.Random(_level * 171 + _panel);
            bool close = _panel != 0;
            int horizon = _locked ? 0x42455f : Horizon[_chapter];
            int near = _locked ? 0x22253a : Land[_chapter];
            ink.Gradient(horizon, _locked ? 0x181d31 : Sky[_chapter], 390, 510);
            int sun = close ? 420 : 1230 - _level % 4 * 82;
            if (!_locked) Sunset(ink, sun, random);
            RidgeLine(ink, random, _locked ? 0x303349 : Ridge[_chapter], 230);
            RidgeLine(ink, random, near, 115);
            Panorama(ink, random, near);
            ink.Gradient(0x15182d, near, 0, 395);
            float center = close ? 550 : 980;
            Road(ink, center);
            if (_locked) return;
            JournalDetails.Draw(ink,_level,close);
            if (!close) PosterCar.Draw(ink,1140,86,1.55f,Paint[_chapter]);
        }

        private void Sunset(PosterInk ink, int x, System.Random r)
        {
            float y = 583 + (_level % 4) * 40;
            ink.Oval(0xffb15a, x,y,146,146);
            ink.Oval(0xffe09a, x,y+5,136,136);
            for (int j = 0; j < 4; j++)
                ink.Block(Horizon[_chapter], x-141,y-38-j*22,282,j*2+4);
            for (int i = 0; i < 13; i++)
            {
                int a = r.Next(0,1410), b = r.Next(561,876);
                ink.Shape(0xfbae8a, a,b, a+87,b+10, a+147,b+10, a+190,b);
            }
        }

        private static void RidgeLine(PosterInk ink, System.Random r, int color, int height)
        {
            for (int x = -240; x < 1600; x+=174)
                ink.Shape(color, x,390, x+r.Next(60,320),390+r.Next(60,height), x+420,390);
        }

        private void Panorama(PosterInk ink, System.Random r, int color)
        {
            for (int x = 0; x < 1600; x+=80)
            {
                int h = r.Next(57,165);
                if (_chapter == 0)
                {
                    ink.Block(color,x,390,78,h/2);
                    ink.Shape(color,x,390+h/2,x+40,407+h*0.7f,x+80,390+h/2);
                    if (!_locked) ink.Block(0xffbe78,x+25,410,24,15);
                }
                else if (_chapter == 1)
                {
                    ink.Shape(color,x,390,x+40,390+h,x+80,390);
                    if (x % 400 == 0) Mill(ink,x+40,color);
                }
                else if (_chapter == 2)
                {
                    ink.Block(color, x, 390, 18, 124);
                    ink.Block(color, x, 500, 80, 16);
                    if (x % 400 == 0) ink.Block(color, x, 506, 8, 83);
                }
                else Tower(ink,x,h,color);
            }
        }

        private void Tower(PosterInk ink, int x, int h, int color)
        {
            h = x < 400 || x > 1350 ? h * 2 : h - 30;
            ink.Block(color,x,390,75,h);
            ink.Block(color,x+15,390+h,45,14);
            if (_locked) return;
            for (int y = 413; y < 390+h; y+=20)
                for (int i = 8; i < 67; i+=16)
                    if ((x+y+i)%7 < 3) ink.Block(0xffac6c,x+i,y,7,7);
        }

        private static void Mill(PosterInk ink, int x, int c)
        {
            ink.Shape(c,x-17,390,x-4,585,x+4,585,x+17,390);
            for (int s = -1; s <= 1; s+=2)
            {
                ink.Shape(c,x,580,x+s*64,580+s*79,x+s*74,580+s*60);
                ink.Shape(c,x,580,x-s*79,580+s*64,x-s*60,580+s*74);
            }
        }

        private static void Road(PosterInk ink, float x)
        {
            ink.Shape(0x33304a,x-30,395,x+30,395,x+936,0,x-936,0);
            for (int side = -1; side <= 1; side+=2)
            {
                float edge = x+side*30;
                ink.Shape(0xffb675,edge,395,edge+side*5,395,x+side*956,0,x+side*912,0);
                for (float f=0.065f; f<1.15f; f*=1.79f)
                {
                    float g = Mathf.Min(1, f*1.46f);
                    ink.Shape(0xfce0c5,x+side*f*361,395*(1-f),x+side*f*390,395*(1-f),
                        x+side*g*390,395*(1-g),x+side*g*361,395*(1-g));
                }
            }
        }
    }
}
