using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Glitchborne
{
    public class WeaponRecoveryHandler
    {
        public bool IsWeaponBroken { get; private set; }
        
        private readonly HammerWeaponConfig _config;
        private readonly Health _health;
        private readonly WeaponsManager _weaponsManager;
        
        private CancellationTokenSource _cts;
        
        public WeaponRecoveryHandler(HammerWeaponConfig config, Health weaponHealth, WeaponsManager weaponsManager)
        {
            _config = config;
            _health = weaponHealth;
            _weaponsManager = weaponsManager;
            
            _health.OnTakeDamage.AddListener(OnWeaponTakeDamage);
            _health.OnDead.AddListener(OnWeaponBroken);
        }

        public void Dispose()
        {
            DisposeOperation();
            
            _health.OnTakeDamage.RemoveListener(OnWeaponTakeDamage);
            _health.OnDead.RemoveListener(OnWeaponBroken);
        }
        
        private void OnWeaponBroken()
        {
            DisposeOperation();

            RecoverBrokenWeapon().Forget();
        }

        private void OnWeaponTakeDamage()
        {
            DisposeOperation();

            RecoverWeapon().Forget();   
        }


        private void DisposeOperation()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
            }

            _cts = new CancellationTokenSource();
        }
        
        private async UniTaskVoid RecoverBrokenWeapon()
        {
            IsWeaponBroken = true;
            _weaponsManager.CurrentWeapon.Hide();
            
            await UniTask.WaitForSeconds(_config.FullRecoveryTime, cancellationToken: _cts.Token);

            _health.GainFull();
            
            _weaponsManager.CurrentWeapon.Show();
            IsWeaponBroken = false;
        }

        private async UniTaskVoid RecoverWeapon()
        {
            await UniTask.WaitForSeconds(_config.WaitBeforeHeal, cancellationToken: _cts.Token);

            while (_health.CurrentHealth < _health.MaxHealth)
            {
                _health.ApplyHeal(1);
                
                await UniTask.WaitForSeconds(_config.HealInterval, cancellationToken: _weaponsManager.destroyCancellationToken);;
            }
        }
    }
}
