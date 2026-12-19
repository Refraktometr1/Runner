namespace CodeBase.UI
{
    internal static class JournalDetails
    {
        private const int Ink = 0x191c35, Steel = 0x555178, Light = 0xffe29a, Amber = 0xff9656;

        public static void Draw(PosterInk p, int level, bool inside)
        {
            int x = inside ? 1260 : 295;
            switch (level)
            {
                case 1: case 15: Lamps(p,x); break;
                case 2: Orchard(p,x); break;
                case 3: case 12: Signs(p,x); break;
                case 4: case 5: Fence(p,x); break;
                case 6: Birds(p,x); break;
                case 7: Lake(p,x); break;
                case 8: case 9: Bridge(p,x); break;
                case 10: case 11: Lorry(p,x); break;
                case 13: case 16: Spire(p,x); break;
                case 14: Signals(p,x); break;
            }
            if (inside) Dashboard(p);
        }

        private static void Dashboard(PosterInk p)
        {
            p.Shape(Ink,0,890,0,900,1600,900,1600,866,1050,854,300,865);
            p.Shape(Ink,0,860,0,240,56,240,194,880);
            p.Shape(Ink,1600,850,1600,220,1543,230,1410,870);
            p.Block(Ink,774,745,35,140);
            p.Shape(Ink,614,708,627,776,956,776,971,711,954,687,630,687);
            p.Shape(Steel,634,709,640,759,942,759,949,709);
            p.Shape(0xf67563,640,710,705,743,794,715,879,748,943,710);
            p.Shape(Ink,0,220,0,344,560,336,980,330,1600,356,1600,220);
            p.Oval(Ink,537,257,209,155);
            p.Oval(Steel,537,257,179,128);
            p.Oval(Ink,537,257,164,113);
            p.Shape(Amber,504,261,533,236,622,348);
            p.Block(Steel,1015,285,289,43);
            for (int i=0; i<9; i++) p.Block(i<6 ? Light : Ink,1033+29*i,296,21,22);
        }

        private static void Lamps(PosterInk p, int x)
        {
            for (int i=0; i<3; i++)
            {
                int dx = x+114*i, h = 715-i*78;
                p.Block(Ink,dx,347,14,h-347);
                p.Block(Ink,dx-74,h-8,88,11);
                p.Block(Amber,dx-75,h-27,63,19);
                p.Block(Light,dx-69,h-27,53,13);
            }
        }

        private static void Orchard(PosterInk p, int x)
        {
            p.Block(Ink,x-22,303,44,289);
            p.Oval(Ink,x,586,158,131);
            p.Oval(0x293b4d,x+23,628,124,82);
            for (int i=0; i<7; i++) p.Oval(Amber,x-89+i*29,568+i*53%95,13,15);
        }

        private static void Signs(PosterInk p, int x)
        {
            p.Block(Ink,x-9,286,18,308);
            p.Shape(Ink,x-134,510,x-134,664,x+134,664,x+134,510);
            p.Block(0x257575,x-125,520,250,134);
            p.Block(Light,x-78,573,122,22);
            p.Shape(Light,x+13,538,x+84,584,x+13,632);
        }

        private static void Fence(PosterInk p, int x)
        {
            for (int i=-3; i<=3; i++) p.Block(Ink,x+i*94,288,22,170);
            p.Block(Ink,x-282,366,583,19);
            p.Block(Amber,x-282,385,583,4);
            Birds(p,x);
        }

        private static void Birds(PosterInk p, int x)
        {
            for (int i=0; i<4; i++)
            {
                int u = x+i*84-146, v = 700+(i*41)%69;
                p.Shape(Ink,u-32,v+15,u,v,u+32,v+16,u,v-12);
            }
        }

        private static void Lake(PosterInk p, int x)
        {
            p.Block(0x397f8a,x-340,268,680,130);
            for (int i=0; i<10; i++) p.Block(Light,x-280+i*63,302+i*37%88,72,6);
            Birds(p,x);
        }

        private static void Bridge(PosterInk p, int x)
        {
            p.Block(Ink,x-28,300,56,452);
            p.Shape(Ink,x,738,x,752,x+316,465,x+316,448);
            p.Shape(Ink,x,738,x,752,x-316,465,x-316,448);
            for (int i=-4; i<=4; i++) p.Block(Ink,x+64*i,428,7,310-System.Math.Abs(i)*58);
            p.Block(Ink,x-320,394,640,59);
            p.Block(Amber,x-320,450,640,6);
        }

        private static void Lorry(PosterInk p, int x)
        {
            p.Block(Ink,x-211,331,421,53);
            p.Block(0xf9c895,x-210,383,291,166);
            p.Block(Amber,x-210,405,291,28);
            p.Shape(0xe15349,x+90,368,x+90,517,x+166,517,x+210,421,x+210,368);
            p.Shape(Ink,x+110,431,x+110,497,x+159,497,x+188,431);
            for (int i=0; i<3; i++) p.Oval(Ink,x-166+i*158,341,39,39);
        }

        private static void Spire(PosterInk p, int x)
        {
            p.Block(Ink,x-58,367,116,264);
            p.Block(Ink,x-39,630,78,53);
            p.Block(Ink,x-4,680,8,88);
            p.Oval(Amber,x,768,10,10);
            for (int i=0; i<7; i++) p.Block(Light,x-37,443+i*27,74,6);
        }

        private static void Signals(PosterInk p, int x)
        {
            p.Block(Ink,x-12,322,24,215);
            p.Block(Ink,x-52,474,104,239);
            for (int i=0; i<3; i++) p.Oval(i==2 ? 0x6decba : Steel,x,661-i*68,24,24);
        }
    }
}
