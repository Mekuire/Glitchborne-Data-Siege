using System;
using Glitchborne.Audio;
using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne
{
    [RequireComponent (typeof(Canvas))]
    public class GameplayCanvas : MonoBehaviour
    {
        [field: SerializeField] public PlayerHealthPanel HealthUI { get; private set; }
        [field: SerializeField] public WeaponUI WeaponUI { get; private set; }
        [field: SerializeField] public EnemyHealthBarUI EnemyUI { get; private set; }
        [field: SerializeField] public PauseUI PauseUI { get; private set; }
        [field: SerializeField] public SettingsPanel SettingsUI { get; private set; }
        [field: SerializeField] public NotificationPanel NotificationUI { get; private set; }
        public Canvas Canvas { get; private set; }
        
        [SerializeField] private AudioResource _buttonClickSound;
        [SerializeField] private AudioResource _buttonSelectSound;
        [SerializeField] private AudioMixerGroup _sfxGroup;
        [SerializeField] private AudioMixerGroup _musicGroup;
        [SerializeField] private AudioMixerGroup _ambientGroup;

        [Inject] private ISoundsManager _soundsManager;
        [Inject] private SettingsManager _settingsManager;
        
        public void Initialize(IHealthInfo playerHealthInfo)
        {
            InjectionManager.InjectTo(this);
            
            Canvas = GetComponent<Canvas>();
            
            HealthUI.Initialize(playerHealthInfo);
            EnemyUI.HideBossBar(true);
            PauseUI.Hide();
            
            SettingsUI.Initialize(_settingsManager.VolumeHandler.CurrentMusicVolume, _settingsManager.VolumeHandler.CurrentSFXVolume);
            SettingsUI.HideImmediately();
        }

        private void OnEnable()
        {
            SettingsUI.OnMusicVolumeChanged += ChangeMusicVolume;
            SettingsUI.OnSFXVolumeChanged += ChangeSoundEffecsVolume;
            SettingsUI.OnAmbientVolumeChanged += AmbientVolumeChanged;
        }
        
        private void OnDisable()
        {
            SettingsUI.OnMusicVolumeChanged -= ChangeMusicVolume;
            SettingsUI.OnSFXVolumeChanged -= ChangeSoundEffecsVolume;
            SettingsUI.OnAmbientVolumeChanged -= AmbientVolumeChanged;
        }

        public void PlayButtonClickSound()
        {
            _soundsManager.PlayClip(_buttonClickSound);
        }
        
        public void PlayButtonSelectSound()
        {
            _soundsManager.PlayClip(_buttonSelectSound);
        }

        private void AmbientVolumeChanged(float volume)
        {
            _soundsManager.PlayClip(_buttonClickSound, sfxGroup: _ambientGroup);

            _settingsManager?.VolumeHandler.ChangeAmbientVolume(volume);
        }

        private void ChangeMusicVolume(float volume)
        {
            _soundsManager.PlayClip(_buttonClickSound, sfxGroup: _musicGroup);
            
            _settingsManager?.VolumeHandler.ChangeMusicVolume(volume);
        }
        
        private void ChangeSoundEffecsVolume(float volume)
        {
            _soundsManager.PlayClip(_buttonClickSound, sfxGroup: _sfxGroup);
            
            _settingsManager?.VolumeHandler.ChangeSFXVolume(volume);
        }
    }
}
