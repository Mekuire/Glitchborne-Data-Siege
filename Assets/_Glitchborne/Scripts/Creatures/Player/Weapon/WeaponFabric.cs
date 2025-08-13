using UnityEngine;

namespace Glitchborne
{
    public class WeaponFabric
    {
        private readonly HammerWeaponConfig _config;
        private readonly Transform _parent;

        public WeaponFabric(HammerWeaponConfig config, Transform parent)
        {
            _config = config;
            _parent = parent;
        }
        
        public HammerWeapon CreateHammerWeapon(IMovingInfo playerMovingInfo, IDashingInfo playerDashingInfo)
        {
            HammerWeapon hammerWeapon = Object.Instantiate(_config.HammerWeaponPrefab, _parent);
            hammerWeapon.Initialize(_config, playerMovingInfo, playerDashingInfo);
            hammerWeapon.Hide(hideSmoothly: false);
            return hammerWeapon;
        }
    }
}
