using UnityEngine;

namespace Glitchborne
{
    public class Mover : IMover
    {
        protected readonly Rigidbody2D _rigidbody;

        public Mover(Rigidbody2D rigidbody)
        {
            _rigidbody = rigidbody;
        }

        public void Move(Vector2 moveVector)
        {
            _rigidbody.linearVelocity = Time.fixedDeltaTime * moveVector;
        }
    }
}
