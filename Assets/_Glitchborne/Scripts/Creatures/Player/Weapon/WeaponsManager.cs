using Glitchborne.GameInput;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Glitchborne
{
    public class WeaponsManager : MonoBehaviour
    {
        [SerializeField] private Health _health;
        public Weapon CurrentWeapon { get; private set; }
        public Vector2 AimDirection { get; private set; }

        private Dictionary<WeaponType, Weapon> _weapons;
        private Rotator _rotator;
        private WeaponAimControlsHandler _aimControlsHandler;
        private IAimHandler _aimDirector;

        private HammerWeaponConfig _hammerConfig;
        private UserInput _userInput;
        private WeaponUI _weaponUI;
        private WeaponFabric _weaponFabric;
        private WeaponRecoveryHandler _recoveryHandler;
        private IDashingInfo _playerDashingInfo;
        private IHealthInfo _playerHealthInfo;
        private IMovingInfo _playerMovingInfo;
        private IImpulseProvider _playerImpulseProvider;
        private IPositionInfo _playerPositionInfo;
        
        public void Initialize
        (
            HammerWeaponConfig hammerConfig,
            UserInput userInput,
            Transform rotateCenter,
            IDashingInfo dashingInfo,
            IHealthInfo healthInfo,
            IMovingInfo movingInfo,
            IPositionInfo positionInfo,
            IImpulseProvider playerImpulseProvider,
            WeaponUI weaponUI,
            WeaponType startWeaponType
        )
        {
            _weapons = new Dictionary<WeaponType, Weapon>();
            _hammerConfig = hammerConfig;
            _playerDashingInfo = dashingInfo;
            _playerHealthInfo = healthInfo;
            _playerMovingInfo = movingInfo;
            _playerPositionInfo = positionInfo;
            _playerImpulseProvider = playerImpulseProvider;
            _userInput = userInput;
            _weaponUI = weaponUI;
            _health.Initialize(_hammerConfig.Strength);

            // Aim
            _aimControlsHandler = new WeaponAimControlsHandler(new MouseAimHandler(rotateCenter), new GamepadAimHandler());
            SetAimDirector(ControlScheme.KeyboardMouse);

            // Weapons
            _recoveryHandler = new WeaponRecoveryHandler(_hammerConfig, _health, this);
            _weaponFabric = new WeaponFabric(_hammerConfig, transform);

            HammerWeapon hammerWeapon = _weaponFabric.CreateHammerWeapon(_playerMovingInfo, _playerDashingInfo);
            _weapons.Add(WeaponType.Hammer, hammerWeapon);

            ChangeWeapon(WeaponType.Hammer);

            // Rotation
            _rotator = new Rotator(_weapons[startWeaponType].RotateTransform);

            // UI
            _weaponUI.Initialize(_health, hammerConfig.HammerWeaponSprite);
            
            // Events
            _playerHealthInfo.OnDead.AddListener(() => CurrentWeapon.Hide());
            _playerHealthInfo.OnGainFull.AddListener(() => CurrentWeapon.Show());

            _userInput.OnControlsChanged += SetAimDirector;
        }

        private void OnDestroy()
        {
            _weaponUI.Dispose();
            _recoveryHandler.Dispose();

            CurrentWeapon.OnAttackPerformed -= AttackPerformed;

            _playerHealthInfo.OnDead.RemoveListener(() => CurrentWeapon.Hide());
            _playerHealthInfo.OnGainFull.RemoveListener(() => CurrentWeapon.Show());

            _userInput.OnControlsChanged -= SetAimDirector;
        }

        public void RotateWeapon()
        {
            if (_userInput.AimInput == Vector2.zero || _playerHealthInfo.IsDead) return;

            AimDirection = _aimDirector.GetAimDirection(_userInput.AimInput);
            _rotator.Rotate(AimDirection);
        }

        private void ChangeWeapon(WeaponType type)
        {
            if (!_weapons.TryGetValue(type, out Weapon weapon)) return;

            if (CurrentWeapon)
            {
                CurrentWeapon.OnAttackPerformed -= AttackPerformed;

                if (_recoveryHandler.IsWeaponBroken == false)
                {
                    CurrentWeapon.WeaponDamageProvider.OnWeaponDamaged -= OnWeaponTakeDamage;
                    CurrentWeapon.Hide();
                }
            }

            CurrentWeapon = _weapons[type];
            CurrentWeapon.OnAttackPerformed += AttackPerformed;

            if (_recoveryHandler.IsWeaponBroken == false)
            {
                CurrentWeapon.WeaponDamageProvider.OnWeaponDamaged += OnWeaponTakeDamage;
                CurrentWeapon.Show();
            }

            _weaponUI.SetWeaponImage(_hammerConfig.HammerWeaponSprite);
        }

        private void AttackPerformed(Vector2 attackedTargetPosition, float force)
        {
            _playerImpulseProvider.ApplyImpulse((_playerPositionInfo.Position - attackedTargetPosition).normalized, force);
        }

        private void OnWeaponTakeDamage(int amount, Vector3 from)
        {
            _health.ApplyDamage(amount);
            AttackPerformed(from, _hammerConfig.ImpulseForceLight);
        }

        private void SetAimDirector(ControlScheme scheme)
        {
            _aimDirector = _aimControlsHandler.GetAimHandler(scheme);
        }
    }

    public enum WeaponType
    {
        Hammer
    }
}