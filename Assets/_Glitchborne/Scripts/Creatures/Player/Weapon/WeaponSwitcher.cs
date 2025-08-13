using System.Collections.Generic;
using UnityEngine;

namespace Glitchborne
{
    public class WeaponSwitcher : IWeaponChanger
    {
        public Weapon Current { get; private set; }
        
        private readonly Dictionary<WeaponType, Weapon> _weapons;

        public WeaponSwitcher(Dictionary<WeaponType, Weapon> weapons)
        {
            _weapons = weapons;
        }

        public void ChangeTo(WeaponType type)
        {
            if (_weapons.TryGetValue(type, out Weapon newWeapon))
            {
                Current.Hide();
                SetNewWeapon(newWeapon);
            }
            else Debug.LogError($"Unknown weapon: {type}");
        }

        private void SetNewWeapon(Weapon weapon, bool showSmoothly = true)
        {
            Current = weapon;
            Current.Show(showSmoothly);
        }
    }
}
