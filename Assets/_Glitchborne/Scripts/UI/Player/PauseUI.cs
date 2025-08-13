using System;
using UnityEngine;
using UnityEngine.UI;

namespace Glitchborne
{
    public class PauseUI : MonoBehaviour
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private GameObject _buttonsContainer;
        [SerializeField] private GameObject _titleObject;
   
        public event Action OnContinueButtonPressed;
        public event Action OnSettingsOpened;
        public event Action OnSettingsClosed;
        public event Action OnExitButtonPressed;
        
        public void Show()
        {
            gameObject.SetActive(true);

            _continueButton.interactable = true;
            _settingsButton.interactable = true;
            _exitButton.interactable = true;

            _continueButton.onClick.AddListener(ContinueButtonPressed);
            _settingsButton.onClick.AddListener(SettingsButtonPressed);
            _exitButton.onClick.AddListener(ExitButtonPressed);

            _continueButton.Select();
        }
        
        public void Hide()
        {
            gameObject.SetActive(false);

            _continueButton.interactable = false;
            _settingsButton.interactable = false;
            _exitButton.interactable = false;
            
            _continueButton.onClick.RemoveListener(ContinueButtonPressed);
            _settingsButton.onClick.RemoveListener(SettingsButtonPressed);
            _exitButton.onClick.RemoveListener(ExitButtonPressed);
        }

        private void ContinueButtonPressed()
        {
            OnContinueButtonPressed?.Invoke();
        }

        private void SettingsButtonPressed()
        {
            _buttonsContainer.SetActive(false);
			_titleObject.SetActive(false);
            
            _settingsPanel.Show();
            _settingsPanel.OnCloseButtonPressed += SettingsPanel_OnCloseButtonPressed;
            
            OnSettingsOpened?.Invoke();
        }

        private void SettingsPanel_OnCloseButtonPressed()
        {
            _buttonsContainer.SetActive(true);
            _titleObject.SetActive(true);
            _settingsButton.Select();
            
            _settingsPanel.Hide();
            _settingsPanel.OnCloseButtonPressed -= SettingsPanel_OnCloseButtonPressed;
            
            OnSettingsClosed?.Invoke();
        }

        private void ExitButtonPressed()
        {
            OnExitButtonPressed?.Invoke();
        }
    }
}