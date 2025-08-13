using UnityEngine;

namespace Glitchborne
{
    public interface IImpulseProvider
    {
        void ApplyImpulse(Vector2 direction, float force);
    }
}

