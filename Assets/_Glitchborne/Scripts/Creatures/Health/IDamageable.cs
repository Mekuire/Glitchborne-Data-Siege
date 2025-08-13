using UnityEngine;

namespace Glitchborne
{
    public interface IDamageable
    {
        void ApplyDamage(int amount, Vector3 from);
    }
}

