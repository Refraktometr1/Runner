using UnityEngine;

namespace CodeBase.Logic.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class HeroMove : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _forwardSpeed = 50f;

        private readonly LaneMotion _lanes = new LaneMotion();
        private Rigidbody _body;
        private float _centerX;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _centerX = _body.position.x;
        }

        public void MoveLeft() => _lanes.MoveLeft();
        public void MoveRight() => _lanes.MoveRight();

        private void FixedUpdate()
        {
            float seconds = Time.fixedDeltaTime;
            Vector3 position = _body.position;
            position.x = _centerX + _lanes.Advance(seconds);
            position.z += _forwardSpeed * seconds;
            _body.MovePosition(position);
        }
    }
}
