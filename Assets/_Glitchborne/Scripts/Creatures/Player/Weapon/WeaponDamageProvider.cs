using System;
using UnityEngine;

namespace Glitchborne
{
    public class WeaponDamageProvider : MonoBehaviour, IWeaponDamageable
    {
        public Action<int, Vector3> OnWeaponDamaged;
        
        public void ApplyDamage(int amount, Vector3 from)
        {
            OnWeaponDamaged?.Invoke(amount, from);
        }
    }
}
