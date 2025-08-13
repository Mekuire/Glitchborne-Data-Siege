using UnityEngine;

namespace Glitchborne
{
    public class HammerWeapon : Weapon
    {
        [SerializeField] private ParticleSystem _slashParticles;

        private HammerWeaponConfig _config;
        private IMovingInfo _playerMovingInfo;
        private IDashingInfo _playerDashingInfo;

        private MinimalTimer _timer;
        private Coroutine _healCoroutine;
        private float _lastAngle;

        public void Initialize
        (
            HammerWeaponConfig config,
            IMovingInfo playerMovingInfo,
            IDashingInfo playerDashingInfo
        )
        {
            _config = config;
            _playerMovingInfo = playerMovingInfo;
            _playerDashingInfo = playerDashingInfo;
            _damageAmount = _config.HammerDamage;

            _attackTrigger.Initialize();

            _timer = MinimalTimer.Start(0f);
        }

        public void FixedUpdate()
        {
            float currentAngle = _rotateTransform.eulerAngles.z;
            float angularSpeed = Mathf.Abs(Mathf.DeltaAngle(_lastAngle, currentAngle) / Time.fixedDeltaTime);
            _lastAngle = currentAngle;

            if (gameObject.activeInHierarchy == false) return;
            if (_timer.IsCompleted == false) return;

            bool isWeaponRotatingFastEnough = angularSpeed >= _config.AngularSpeedToAttack;

            if (!isWeaponRotatingFastEnough && !_playerMovingInfo.IsMoving) return;

            bool targetDamaged = CastDamageTrigger(out Vector2 targetPosition);

            if (!targetDamaged) return;

            float impulseForce = SetImpulseForce(isWeaponRotatingFastEnough);

            OnAttackPerformed?.Invoke(targetPosition, impulseForce);

            _timer = MinimalTimer.Start(_config.HammerResetDuration);
        }

        private float SetImpulseForce(bool isWeaponRotatingFastEnough)
        {
            if (_playerDashingInfo.IsDashing)
            {
                return _config.ImpulseForceHard;
            }

            if (isWeaponRotatingFastEnough && _playerMovingInfo.IsMoving)
            {
                return _config.ImpulseForceMedium;
            }

            return _config.ImpulseForceLight;
        }


        protected override void ApplyDamage(IDamageable damageable, int amount)
        {
            if (_playerDashingInfo.IsDashing)
            {
                amount += _config.AdditiveDamageWhenDashing;
            }
            
            base.ApplyDamage(damageable, amount);
        }

        public override void Show(bool hideSmoothly = true)
        {
            gameObject.SetActive(true);
            _slashParticles.Play();
        }

        public override void Hide(bool hideSmoothly = true)
        {
            _slashParticles.Stop();
            gameObject.SetActive(false);
        }
    }
}