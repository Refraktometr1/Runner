using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Runner.PlayModeTests
{
    public class VehicleBodyRollTests
    {
        [UnityTest]
        public IEnumerator BodyAndGlassLeanTogetherAndSettleAfterEachModelSwap()
        {
            var hero = Object.Instantiate(Resources.Load<GameObject>("Hero/Hero"));
            try
            {
                int direction = 1;
                foreach (int car in new[] { 1, 2, 3, 4, 5, 1 })
                {
                    hero.SendMessage("BeginAttempt", car);
                    yield return CheckTurn(hero, direction);
                    direction = -direction;
                }
            }
            finally
            {
                Object.Destroy(hero);
            }
        }

        private static IEnumerator CheckTurn(GameObject hero, int direction)
        {
            var models = hero.GetComponentsInChildren<MeshRenderer>();
            Assert.That(models, Has.Length.EqualTo(2), "Expected body and glass.");
            var block = new MaterialPropertyBlock();
            var root = hero.GetComponent<Rigidbody>();
            float start = root.position.x;
            float deadline = Time.realtimeSinceStartup + 3f;
            bool leaned = false;
            hero.SendMessage(direction > 0 ? "MoveRight" : "MoveLeft");
            while (true)
            {
                yield return null;
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "Body did not lean and settle.");
                Assert.That(Quaternion.Angle(root.rotation, Quaternion.identity), Is.LessThan(0.001f));
                models[0].GetPropertyBlock(block);
                Vector4 roll = block.GetVector("_BodyRoll");
                models[1].GetPropertyBlock(block);
                Assert.That(block.GetVector("_BodyRoll"), Is.EqualTo(roll));
                float degrees = Mathf.Atan2(roll.y, roll.x) * Mathf.Rad2Deg * direction;
                Assert.That(degrees, Is.InRange(0f, 2.001f));
                leaned |= degrees > 0.1f;
                if (leaned && degrees == 0f) break;
            }
            Assert.That(root.position.x, Is.EqualTo(start + 3.3f * direction).Within(0.001f));
        }
    }
}
