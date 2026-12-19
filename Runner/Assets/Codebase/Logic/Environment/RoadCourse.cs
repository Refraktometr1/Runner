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
        private Mesh _coin, _barricade, _arch, _car, _truck;
        private readonly List<(Transform prop, Vector3 target)> _traffic = new List<(Transform, Vector3)>();
        private Collider _finish;
        private int _first, _next;

        public int Level { get; private set; }
        public float Progress => !_finish ? 1f : Mathf.Clamp01(_body.position.z / _finish.transform.position.z);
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
            _root.gameObject.AddComponent<RouteLandmarks>().Create(transform,level,_material);
            _coin = CourseMeshes.Coin();
            _barricade = CourseMeshes.Barricade();
            _arch = CourseMeshes.Finish();
            if (level >= 5) _car = TrafficModel.Build(false);
            if (level >= 9) _truck = TrafficModel.Build(true);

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
                        _finish.transform.localScale = new Vector3(RoadDimensions.WidthScale, 1, 1);
                        break;
                    case TestCourse.Kind.Traffic:
                    case TestCourse.Kind.Truck:
                        bool truck = item.Type == TestCourse.Kind.Truck;
                        var body = Place(item, truck ? _truck : _car,
                            new Vector3(2.15f, 2f, truck ? 6.6f : 4.2f), 1f);
                        body.gameObject.AddComponent<RoadObstacle>();
                        _traffic.Add((body.transform, body.transform.position));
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
            prop.transform.localPosition = new Vector3(item.Lane * RoadDimensions.LaneWidth, 0, item.Distance);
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
            foreach (var (prop, target) in _traffic)
            {
                if (!prop.gameObject.activeSelf) continue;
                // Meet the car at the marked gate, already settled in the blocked lane.
                float gap = target.z - z;
                float slide = Level >= 9 ? Mathf.SmoothStep(0, 1, (gap - 32) / 38f) : 0;
                float side = target.x == 0 ? 1 : -Mathf.Sign(target.x);
                prop.position = target + new Vector3(side * RoadDimensions.LaneWidth * slide, 0, gap * .26f);
            }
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
            Destroy(_car);
            Destroy(_truck);
        }
    }
}
