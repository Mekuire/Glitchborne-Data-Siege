using System;
using UnityEngine;

namespace Glitchborne
{
    public abstract class Weapon : MonoBehaviour
    {
        [field: SerializeField] public WeaponDamageProvider WeaponDamageProvider { get; private set; }
        [SerializeField] protected Transform _rotateTransform;
        [SerializeField] protected Tentacle _weaponTentacle;
        [SerializeField] protected DamageTrigger _attackTrigger;

        public Action<Vector2, float> OnAttackPerformed;
        public Transform RotateTransform => _rotateTransform;

        protected int _damageAmount;

        protected bool CastDamageTrigger(out Vector2 targetPosition)
        {
            bool targetDamaged = false;
            targetPosition = Vector2.zero;

            var result = _attackTrigger.GetEnemiesInTrigger();

            foreach (var target in result)
            {
                if (!target.TryGetComponent(out IDamageable damageable)) continue;
                
                ApplyDamage(damageable, _damageAmount);
                targetDamaged = true;
                targetPosition = target.transform.position;
            }

            return targetDamaged;
        }

        protected virtual void ApplyDamage(IDamageable damageable, int amount)
        {
            damageable.ApplyDamage(amount, transform.position);
        }

        public abstract void Show(bool showSmoothly = true);
        public abstract void Hide(bool hideSmoothly = true);
    }
}
