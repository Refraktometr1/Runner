using System.Collections;
using ModestTree;
using UnityEngine;
using UnityEngine.TestTools;
using Zenject.Tests.Factories.BindFactoryOne;

namespace Zenject.Tests.Factories
{
    public class TestCubeFactory : ZenjectIntegrationTestFixture
    {
        [UnityTest]
        public IEnumerator CubeReceivesItsFactoryArgument()
        {
            PreInstall();
            Container.BindFactory<string, Foo, Foo.Factory>()
                .FromComponentInNewPrefabResource("TestGameObjectFactoryOne/Cube");
            PostInstall();

            var cube = Container.Resolve<Foo.Factory>().Create("cube");
            Assert.IsEqual(cube.Value, "cube");
            Assert.IsNotNull(cube.GetComponent<BoxCollider>());
            yield break;
        }
    }
}
