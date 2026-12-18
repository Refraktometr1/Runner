using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runner.PlayModeTests
{
    public class RoadsideViewTests
    {
        [UnityTest]
        public IEnumerator BothVergesShareCurvedMaterialsAndTouchTheSoilAcrossRecycling()
        {
            var road = Object.Instantiate(Resources.Load<GameObject>("Environment/RoadsideEnvironment"));
            var hero = new GameObject("Driver");
            try
            {
                road.SendMessage("Construct", hero.transform);
                var first = road.transform.GetChild(0);
                var palette = first.GetComponentsInChildren<MeshRenderer>()
                    .SelectMany(part => part.sharedMaterials).Distinct().ToArray();
                Assert.IsTrue(palette.Any(m => m.shader.name == "Runner/RoadsideLit"));
                Assert.IsFalse(palette.Any(m => m.shader.name == "Standard" || !m.shader.isSupported));
                hero.transform.position = Vector3.forward * 35f;
                yield return null;
                Assert.Greater(first.position.z, hero.transform.position.z);
                foreach (Transform tile in road.transform)
                {
                    Assert.AreEqual(2, tile.childCount);
                    foreach (Transform verge in tile) CheckGround(verge, palette);
                }
            }
            finally
            {
                Object.Destroy(road);
                Object.Destroy(hero);
            }
        }

        private static void CheckGround(Transform verge, Material[] palette)
        {
            var terrain = verge.Find("Terrain");
            float ground = terrain.GetComponent<MeshRenderer>().bounds.max.y;
            foreach (Transform prop in verge)
            {
                if (prop == terrain) continue;
                var parts = prop.GetComponentsInChildren<MeshRenderer>();
                Assert.LessOrEqual(parts.Min(r => r.bounds.min.y), ground, prop.name);
                foreach (var part in parts)
                    foreach (var material in part.sharedMaterials) Assert.Contains(material, palette);
            }
        }
    }
}
