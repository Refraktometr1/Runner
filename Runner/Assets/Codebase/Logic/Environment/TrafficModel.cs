using UnityEngine;

namespace CodeBase.Logic
{
    internal static class TrafficModel
    {
        private static readonly Color32 Tyre = new Color32(50,44,64,255);
        private static readonly Color32 Cream = new Color32(255,245,201,255);
        private static readonly Color32 Glass = new Color32(62,102,138,255);

        internal static Mesh Build(bool truck)
        {
            var m = new CourseMeshes();
            var paint = truck ? new Color32(255,142,38,255) : new Color32(226,63,85,255);
            float length = truck ? 6.6f : 4.2f;
            float z = -length/2;
            m.Box(0,.36f,0,1.88f,.29f,length-.25f,Tyre);
            m.Box(0,.78f,0,2.1f,.75f,length-.19f,paint);
            m.Box(0,.44f,z,2.08f,.18f,.18f,Cream);
            m.Box(0,.79f,z,.94f,.41f,.12f,Tyre);
            // Two broad slats remain readable while approaching the car.
            for (int i=-1; i<=1; i+=2) m.Box(0,.79f+.09f*i,z-.08f,.76f,.085f,.05f,Glass);
            float cab = truck ? z+1.03f : .19f;
            float height = truck ? 2.22f : 1.74f;
            m.Box(0,1.14f,cab,1.97f,.42f,2.27f,paint);
            m.Box(0,(height+1.23f)/2,cab,1.84f,height-1.23f,2.08f,Glass);
            m.Box(0,height,cab,1.97f,.18f,2.22f,Cream);
            m.Box(0,height-.14f,cab-1.055f,1.72f,.09f,.045f,new Color32(142,211,240,255));
            if (truck)
            {
                m.Box(0,1.85f,1.05f,2.13f,2.44f,4.36f,Cream);
                m.Box(0,2.64f,1.05f,2.16f,.42f,4.4f,paint);
                for (int i=-2; i<=2; i++)
                    m.Oval(i*.39f,2.65f,-1.17f,.086f,.086f,.065f,Cream);
            }
            for (int s=-1; s<=1; s+=2) Side(m,s,z,cab,height,paint);
            return m.Build(truck ? "Truck" : "Traffic");
        }

        private static void Side(CourseMeshes m, int s, float z, float cab, float h, Color32 paint)
        {
            m.Box(.89f*s,(h+1.13f)/2,cab-1.03f,.12f,h-1.1f,.13f,paint);
            m.Box(1.02f*s,1.35f,cab-.8f,.32f,.21f,.2f,Tyre);
            m.Oval(.76f*s,.86f,z,.237f,.235f,.095f,Tyre);
            m.Oval(.76f*s,.86f,z-.045f,.184f,.182f,.093f,new Color32(255,214,63,255));
            m.Oval(.76f*s,.9f,z-.09f,.13f,.116f,.068f,Cream);
            for (int end=-1; end<=1; end+=2)
            {
                float axle = end*(z+.76f);
                for (int i=0; i<12; i++)
                {
                    Vector3 Point(int j, float x, float radius)
                    {
                        float a = j*Mathf.PI/6;
                        return new Vector3(x*s,.397f+radius*Mathf.Cos(a),axle+radius*Mathf.Sin(a));
                    }
                    m.Quad(Point(i,.78f,.395f),Point(i+s,.78f,.395f),Point(i+s,1.09f,.395f),Point(i,1.09f,.395f),Tyre);
                    m.Triangle(Point(i,1.09f,0),Point(i,1.09f,.395f),Point(i+s,1.09f,.395f),Tyre);
                    m.Triangle(Point(i,1.1f,0),Point(i,1.1f,.201f),Point(i+s,1.1f,.201f),Cream);
                }
            }
        }
    }
}
