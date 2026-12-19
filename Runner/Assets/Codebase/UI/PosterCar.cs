namespace CodeBase.UI
{
    internal static class PosterCar
    {
        public static void Draw(PosterInk ink, float x, float y, float scale, int paint)
        {
            const int dark = 0x17192f, shade = 0x4d3047, glass = 0x273752, edge = 0xffc179;
            void Panel(int c, params float[] coords)
            {
                for (int i=0; i<coords.Length; i+=2)
                {
                    coords[i] = x + scale*coords[i];
                    coords[i+1] = y + scale*coords[i+1];
                }
                ink.Shape(c, coords);
            }
            ink.Oval(0x161729, x+8*scale,y+7*scale,245*scale,24*scale);
            Panel(dark,-194,14,-200,103,-126,127,-76,201,72,202,145,141,207,123,214,25);
            Panel(dark,-182,43,-178,5,-129,6,-120,61);
            Panel(dark,91,69,103,0,158,0,161,69);
            Panel(paint,-202,53,-201,104,-98,129,114,122,212,110,213,50,105,32,-128,31);
            Panel(edge,-204,105,-118,134,151,136,211,111,104,101,-95,100);
            Panel(paint,-145,125,-89,207,60,215,114,200,155,128);
            Panel(edge,-89,207,60,215,114,200,-41,198);
            Panel(glass,-86,135,-43,192,105,195,138,137);
            Panel(0x60728a,-77,144,-43,192,99,195,25,177);
            Panel(0xf69a71,-46,191,102,194,68,186,-54,185);
            Panel(dark,-140,132,-86,200,-58,194,-98,132);
            Panel(glass,-133,136,-86,195,-78,192,-115,137);
            Panel(shade,-199,89,-102,96,-102,47,-186,47);
            Panel(edge,-200,99,-98,101,-107,95,-200,91);
            Panel(dark,-95,95,210,105,211,64,-95,60);
            Panel(0xfa4647,-85,91,0,93,2,73,-86,70);
            Panel(0xfa4647,126,97,202,99,202,79,125,76);
            Panel(0xffdf94,-81,89,-10,90,-10,84,-81,82);
            Panel(0xffdf94,132,95,198,97,198,90,132,88);
            Panel(0xfeebbf,32,63,97,65,97,46,32,44);
            Panel(dark,-110,35,-97,52,213,47,211,24,-92,15);
            Panel(0x887184,-103,45,209,43,208,39,-103,38);
            Panel(dark,-154,153,-163,166,-196,165,-185,146,-146,145);
            Panel(dark,143,147,168,164,195,163,186,149,145,141);
            ink.Oval(dark,x-116*scale,y+30*scale,26*scale,40*scale);
            ink.Oval(0x685363,x-119*scale,y+30*scale,13*scale,27*scale);
        }
    }
}
