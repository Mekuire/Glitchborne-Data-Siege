using UnityEngine;

namespace Glitchborne
{
    public class Rotator
    {
        private Transform _rotate;

        public Rotator(Transform rotateTransform)
        {
            _rotate = rotateTransform;
        }

        public void SetNewTransform(Transform newTransform)
        {
            _rotate = newTransform;
        }

        public void Rotate(Vector2 direction)
        {
            float directionAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            _rotate.rotation = Quaternion.Euler(0f, 0f, directionAngle);
        }
    }
}
