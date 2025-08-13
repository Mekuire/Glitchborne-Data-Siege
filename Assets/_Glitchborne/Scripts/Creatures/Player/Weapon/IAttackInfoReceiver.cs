using UnityEngine;

namespace Glitchborne
{
    public interface IAttackInfoReceiver
    {
        void AttackPerformed(Vector2 attackedTargetPosition, float force);
    }
}

