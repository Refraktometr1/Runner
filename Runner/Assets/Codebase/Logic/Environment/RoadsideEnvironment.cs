using System.Collections.Generic;
using CodeBase.Logic;
using UnityEngine;

namespace Codebase.Logic.Environment
{
    public class RoadsideEnvironment : MonoBehaviour
    {
        [SerializeField]
        private GameObject _environmentPrefab;
        private int _tileSize = 30;
        private int _poolSize = 7;
        public Transform HeroTransform;
        private Queue<GameObject> _poolTiles = new Queue<GameObject>();
        private readonly Dictionary<Material, Material> _curved = new Dictionary<Material, Material>();

        public virtual void Construct(Transform heroTransform)
        {
            HeroTransform = heroTransform;
            // Prepare one tile so the whole pool shares its materials and grounded poses.
            var first = Instantiate(_environmentPrefab, Vector3.zero, Quaternion.identity, transform);
            var shader = Resources.Load<Shader>("Shaders/RoadsideLit");
            foreach (Transform verge in first.transform)
            {
                verge.localPosition += Vector3.right * (Mathf.Sign(verge.localPosition.x) * RoadDimensions.EdgeOffset);
                GroundProps(verge, shader);
            }
            _poolTiles.Enqueue(first);
            for (int i = 1; i < _poolSize; i++)
                _poolTiles.Enqueue(Instantiate(first, Vector3.forward * i * _tileSize, Quaternion.identity, transform));
        }

        private void GroundProps(Transform verge, Shader shader)
        {
            var terrain = verge.Find("Terrain");
            // Sink roots slightly into the surface between the terrain's vertex rows.
            float soil = terrain.GetComponent<Renderer>().bounds.max.y - .05f;
            foreach (Transform prop in verge)
            {
                if (prop == terrain) continue;
                float bottom = float.MaxValue;
                foreach (var part in prop.GetComponentsInChildren<MeshRenderer>())
                {
                    bottom = Mathf.Min(bottom, part.bounds.min.y);
                    var materials = part.sharedMaterials;
                    for (int i = 0; i < materials.Length; i++)
                        materials[i] = BendImportedMaterial(materials[i], shader);
                    part.sharedMaterials = materials;
                }
                if (bottom != float.MaxValue && bottom > soil)
                    prop.position += Vector3.up * (soil - bottom);
            }
        }

        private Material BendImportedMaterial(Material source, Shader shader)
        {
            if (source.shader.name != "Standard") return source;
            if (!_curved.TryGetValue(source, out var curved))
            {
                curved = new Material(source) { shader = shader };
                _curved.Add(source, curved);
            }
            return curved;
        }

        private void OnDestroy()
        {
            foreach (var material in _curved.Values) Destroy(material);
        }

        private void Update()
        {
            RotatePoolByHeroMove();
        }

        private void RotatePoolByHeroMove()
        {
            var firstTile = _poolTiles.Peek();
            if (HeroTransform.position.z > firstTile.transform.position.z + _tileSize)
            {
                firstTile.transform.position = firstTile.transform.position + Vector3.forward * (_poolTiles.Count * _tileSize);
                _poolTiles.Dequeue();
                _poolTiles.Enqueue(firstTile);
            }
        }
    }
}
