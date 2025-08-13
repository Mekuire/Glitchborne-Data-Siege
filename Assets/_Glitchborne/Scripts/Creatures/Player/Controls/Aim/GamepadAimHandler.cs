using UnityEngine;

namespace Glitchborne
{
    public class GamepadAimHandler : IAimHandler
    {
        public Vector2 GetAimDirection(Vector2 rotateTo) => rotateTo;
    }
}
