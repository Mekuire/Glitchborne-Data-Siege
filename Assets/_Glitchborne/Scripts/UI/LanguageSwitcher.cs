using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace Glitchborne
{
    public class LanguageSwitcher : MonoBehaviour
    {
        [SerializeField] private Button _changeLanguageButton;
        [SerializeField] private TextMeshProUGUI _currentlanguageText;
        
        private int _currentIndex;

        private void Start()
        {
            SetLanguageText();

            _currentIndex = LocalizationSettings.AvailableLocales.Locales.IndexOf(LocalizationSettings.SelectedLocale);
        }

        private void OnEnable()
        {
            SetLanguageText();

            _changeLanguageButton.onClick.AddListener(SwitchLanguage);
        }

        private void OnDisable()
        {
            _changeLanguageButton.onClick.RemoveListener(SwitchLanguage);
        }

        private void SwitchLanguage()
        {
            int localeCount = LocalizationSettings.AvailableLocales.Locales.Count;

            _currentIndex = (_currentIndex + 1) % localeCount;
            
            Locale newLocale = LocalizationSettings.AvailableLocales.Locales[_currentIndex];
            LocalizationSettings.SelectedLocale = newLocale;

            SetLanguageText();
        }

        private void SetLanguageText()
        {
            _currentlanguageText.text = LocalizationSettings.SelectedLocale.LocaleName;
        }
    }
}
