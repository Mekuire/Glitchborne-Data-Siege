using UnityEngine;

namespace Glitchborne
{
    public class MouseAimHandler : IAimHandler
    {
        private readonly Transform _rotateCenter;

        public MouseAimHandler(Transform rotateCenter)
        {
            _rotateCenter = rotateCenter;
        }

        public Vector2 GetAimDirection(Vector2 rotateTo)
        {
            // new Vector2(Screen.width / 2, Screen.height / 2); Center
            Vector2 rotateCenter = Camera.main.WorldToScreenPoint(_rotateCenter.position);

            Vector2 cursorDirection = (rotateTo - rotateCenter).normalized;

            return cursorDirection;
        }
    }
}
