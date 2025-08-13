using UnityEngine;

namespace Glitchborne
{
    public class SmoothMover : IMover, IImpulseProvider
    {
        private readonly Rigidbody2D _rigidbody;
        private float _smoothTime;
        private Vector2 _currentVelocity;

        public SmoothMover(Rigidbody2D rigidbody, float smoothTime)
        {
            _rigidbody = rigidbody;
            _smoothTime = smoothTime;
        }

        public void ChangeSmoothTime(float smoothTime)
        {
            _smoothTime = smoothTime;
        }

        public void Move(Vector2 moveVector)
        {
            Vector2 smoothedVelocity = Vector2.SmoothDamp
            (
                _rigidbody.linearVelocity,
                moveVector,
                ref _currentVelocity,
                _smoothTime
            );

            _rigidbody.linearVelocity = smoothedVelocity;
        }

        public void ApplyImpulse(Vector2 direction, float force)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.AddForce(direction.normalized * force, ForceMode2D.Impulse);
        }
    }
}
