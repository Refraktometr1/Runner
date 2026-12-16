using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Logic.Player
{
    public sealed class VehicleBodyRoll : MonoBehaviour
    {
        private const float MaxDegrees = 2f;
        private const float FullLeanSpeed = 20f;
        private const float ResponseSeconds = 0.045f;
        private static readonly int BodyRoll = Shader.PropertyToID("_BodyRoll");

        private readonly List<MeshRenderer> _renderers = new List<MeshRenderer>();
        private MaterialPropertyBlock _properties;
        private float _previousX;
        private float _degrees;
        private bool _refreshRenderers;

        private void OnEnable()
        {
            _previousX = transform.position.x;
            _refreshRenderers = true;
        }

        private void OnTransformChildrenChanged() => _refreshRenderers = true;

        private void LateUpdate()
        {
            // Sample the interpolated pose without changing the rigidbody or the follow camera.
            float x = transform.position.x;
            float dx = x - _previousX;
            _previousX = x;
            float seconds = Time.deltaTime;
            if (seconds <= 0f || (dx == 0f && _degrees == 0f))
                return;

            float target = MaxDegrees * Mathf.Clamp(dx / seconds / FullLeanSpeed, -1f, 1f);
            float degrees = Mathf.Lerp(target, _degrees, Mathf.Exp(-seconds / ResponseSeconds));
            Apply(target == 0f && Mathf.Abs(degrees) < 0.01f ? 0f : degrees);
        }

        private void OnDisable()
        {
            if (_degrees != 0f)
                Apply(0f);
        }

        private void Apply(float degrees)
        {
            _degrees = degrees;
            if (_refreshRenderers)
            {
                GetComponentsInChildren(true, _renderers);
                _refreshRenderers = false;
            }

            float radians = degrees * Mathf.Deg2Rad;
            var rotation = new Vector4(Mathf.Cos(radians), Mathf.Sin(radians), 0f, 0f);
            _properties ??= new MaterialPropertyBlock();
            foreach (MeshRenderer model in _renderers)
            {
                if (model == null) continue;
                model.GetPropertyBlock(_properties);
                _properties.SetVector(BodyRoll, rotation);
                model.SetPropertyBlock(_properties);
            }
        }
    }
}
