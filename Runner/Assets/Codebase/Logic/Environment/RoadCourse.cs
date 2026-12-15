using System;
using System.Collections.Generic;
using CodeBase.Logic.Player;
using UnityEngine;

namespace CodeBase.Logic
{
    [RequireComponent(typeof(PlayerVehicle))]
    public sealed class RoadCourse : MonoBehaviour
    {
        private readonly List<GameObject> _items = new List<GameObject>();
        private readonly HashSet<Collider> _coins = new HashSet<Collider>();
        private Rigidbody _body;
        private PlayerVehicle _vehicle;
        private Transform _root;
        private Material _material;
        private Mesh _coin, _barricade, _arch;
        private Collider _finish;
        private int _first, _next;

        public int Level { get; private set; }
        public int TotalCoins { get; private set; }
        public int Coins => TotalCoins - _coins.Count;
        public event Action CoinsChanged;
        public event Action Finished;

        public void Construct(int level)
        {
            Level = level;
            _body = GetComponent<Rigidbody>();
            _vehicle = GetComponent<PlayerVehicle>();
            _root = new GameObject("Road course").transform;
            _material = new Material(Resources.Load<Shader>("Shaders/CurvedUnlit"));
            _coin = CourseMeshes.Coin();
            _barricade = CourseMeshes.Barricade();
            _arch = CourseMeshes.Finish();

            foreach (var item in TestCourse.Layout(level))
            {
                switch (item.Type)
                {
                    case TestCourse.Kind.Coin:
                        _coins.Add(Place(item, _coin, new Vector3(1.2f, 1.4f, 0.4f), 1.3f));
                        break;
                    case TestCourse.Kind.Barricade:
                        Place(item, _barricade, new Vector3(2.3f, 1.7f, 0.8f), 0.85f)
                            .gameObject.AddComponent<RoadObstacle>();
                        break;
                    case TestCourse.Kind.Finish:
                        _finish = Place(item, _arch, new Vector3(10f, 4f, 0.5f), 2f);
                        break;
                }
            }

            TotalCoins = _coins.Count;
            UpdateWindow();
        }

        private BoxCollider Place(TestCourse.Placement item, Mesh mesh, Vector3 size, float centerY)
        {
            var prop = new GameObject(mesh.name);
            prop.SetActive(false);
            prop.transform.SetParent(_root, false);
            prop.transform.localPosition = new Vector3(item.Lane * LaneMotion.LaneWidth, 0, item.Distance);
            prop.AddComponent<MeshFilter>().sharedMesh = mesh;
            prop.AddComponent<MeshRenderer>().sharedMaterial = _material;
            var trigger = prop.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = Vector3.up * centerY;
            trigger.size = size;
            _items.Add(prop);
            return trigger;
        }

        private void FixedUpdate() => UpdateWindow();

        private void UpdateWindow()
        {
            float z = _body.position.z;
            while (_next < _items.Count && _items[_next].transform.position.z <= z + 110f)
                _items[_next++].SetActive(true);
            while (_first < _next && _items[_first].transform.position.z < z - 12f)
                _items[_first++].SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_vehicle.Current <= 0 || _finish == null)
                return;

            if (_coins.Remove(other))
            {
                other.gameObject.SetActive(false);
                CoinsChanged?.Invoke();
            }
            else if (other == _finish)
            {
                _finish = null;
                GetComponent<HeroMove>().enabled = false;
                Finished?.Invoke();
            }
        }

        private void OnDestroy()
        {
            if (_root != null)
                Destroy(_root.gameObject);
            Destroy(_material);
            Destroy(_coin);
            Destroy(_barricade);
            Destroy(_arch);
        }
    }
}
