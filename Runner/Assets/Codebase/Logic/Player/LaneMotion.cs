using System;

namespace CodeBase.Logic.Player
{
    internal sealed class LaneMotion
    {
        public const float LaneWidth = 3f;
        private const float Duration = 0.22f;

        private int _lane;
        private int _requestedLane;
        private int _direction;
        private float _elapsed;

        public void MoveLeft() => _requestedLane = Math.Max(-1, _requestedLane - 1);
        public void MoveRight() => _requestedLane = Math.Min(1, _requestedLane + 1);

        public float Advance(float seconds)
        {
            // Finish each adjacent lane change before processing another tap.
            while (_direction != 0 || _lane != _requestedLane)
            {
                if (_direction == 0)
                    _direction = Math.Sign(_requestedLane - _lane);

                _elapsed += seconds;
                if (_elapsed < Duration - 0.000001f)
                {
                    float t = _elapsed / Duration;
                    float eased = t * t * (3f - 2f * t);
                    return (_lane + _direction * eased) * LaneWidth;
                }

                seconds = Math.Max(0f, _elapsed - Duration);
                _lane += _direction;
                _direction = 0;
                _elapsed = 0f;
            }

            return _lane * LaneWidth;
        }
    }
}
