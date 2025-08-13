using UnityEngine;
using UnityEngine.UI;

namespace Glitchborne
{
    public class WeaponUI : MonoBehaviour
    {
        [SerializeField] private Image _weaponImage;
        [SerializeField] private Image _weaponConditionSlider;

        private IHealthInfo _weaponHealthInfo;

        public void Initialize(IHealthInfo weaponHealthInfo, Sprite weaponImage)
        {
            _weaponHealthInfo = weaponHealthInfo;
            _weaponHealthInfo?.OnHealthChanged.AddListener(OnWeaponConditionChanged);
            SetWeaponImage(weaponImage);
        }

        public void Dispose()
        {
            _weaponHealthInfo?.OnHealthChanged.RemoveListener(OnWeaponConditionChanged);
        }
        
        public void SetWeaponImage(Sprite sprite)
        {
            _weaponImage.sprite = sprite;
        }

        private void OnWeaponConditionChanged(int current)
        {
            _weaponConditionSlider.fillAmount = (float)current / _weaponHealthInfo.MaxHealth;

            //UnityEngine.Debug.Log(_weaponConditionSlider.fillAmount);
        }
    }
}
