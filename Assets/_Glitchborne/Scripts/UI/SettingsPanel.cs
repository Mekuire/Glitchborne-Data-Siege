using System;
using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.UI;

namespace Glitchborne
{
    public class SettingsPanel : Panel
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Slider _ambientSlider;
        
        public event Action<float> OnMusicVolumeChanged;
        public event Action<float> OnSFXVolumeChanged;
        public event Action<float> OnAmbientVolumeChanged;
        public event Action OnCloseButtonPressed;
        
        public void Initialize(float currentMusicVolume, float currentSFXVolume)
        {
            _musicSlider.value = currentMusicVolume;
            _sfxSlider.value = currentSFXVolume;
        }
        
        protected void OnEnable()
        {
            _musicSlider.onValueChanged.AddListener(OnMusicValueChanged);
            _sfxSlider.onValueChanged.AddListener(OnSFXValueChanged);
            _ambientSlider.onValueChanged.AddListener(OnAmbientValueChanged);
            _closeButton.onClick.AddListener(OnCloseButton);
        }

        protected void OnDisable()
        {
            _musicSlider.onValueChanged.RemoveListener(OnMusicValueChanged);
            _sfxSlider.onValueChanged.RemoveListener(OnSFXValueChanged);
            _ambientSlider.onValueChanged.RemoveListener(OnAmbientValueChanged);
            _closeButton.onClick.RemoveListener(OnCloseButton);
        }
        
        public override void Show(Action onCompleted = null)
        {
            gameObject.SetActive(true);
            
            base.Show(onCompleted);
            
            _closeButton.interactable = true;
            _musicSlider.interactable = true;
            _sfxSlider.interactable = true;
            _ambientSlider.interactable = true;
            
            _closeButton.Select();
        }

        public override void Hide(Action onCompleted = null)
        {
            _closeButton.interactable = false;
            _musicSlider.interactable = false;
            _sfxSlider.interactable = false;
            _ambientSlider.interactable = false;
            
            base.Hide(onCompleted);
            
            gameObject.SetActive(false);
        }

        public void HideImmediately()
        {
            _closeButton.interactable = false;
            _musicSlider.interactable = false;
            _sfxSlider.interactable = false;
            
            gameObject.SetActive(false);
        }
        
        private void OnMusicValueChanged(float value)
        {
            OnMusicVolumeChanged?.Invoke(value);
        }
        
        private void OnSFXValueChanged(float value)
        {
            OnSFXVolumeChanged?.Invoke(value);
        }
        
        private void OnAmbientValueChanged(float value)
        {
            OnAmbientVolumeChanged?.Invoke(value);
        }

        private void OnCloseButton()
        {
            OnCloseButtonPressed?.Invoke();
        }
    }
}