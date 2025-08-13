using Glitchborne.Audio;
using Glitchborne.GameInput;
using Glitchborne.Scenes;
using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Glitchborne
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private AudioResource _buttonClickSound;
        [SerializeField] private AudioResource _buttonSelectSound;
        [SerializeField] private AudioMixerGroup _sfxGroup;
        [SerializeField] private AudioMixerGroup _musicGroup;
        [SerializeField] private AudioMixerGroup _ambientGroup;
        [SerializeField] private SettingsPanel _settingsPanel;
        [SerializeField] private TutorialPanel _tutorialPanel;
        [SerializeField] private Transform _buttonsContainer;
        [SerializeField] private Button _settingsExitSelectButton;
        [SerializeField] private string _sceneName = "BossScene";
        [SerializeField] private AudioClip _menuClip;
        
        [Inject] private ISoundsManager _soundsManager;
        [Inject] private ISceneLoader _sceneManager;
        [Inject] private SettingsManager _settingsManager;
        [Inject] private UserInput _userInput;
        [Inject] private IMusicManager _musicManager;
        
        private void Awake()
        {
            InjectionManager.InjectTo(this);
            
            Time.timeScale = 1f;
            
            if (_userInput) _userInput.EnableInput();
            if (_settingsManager)
            {
                _settingsPanel.Initialize(_settingsManager.VolumeHandler.CurrentMusicVolume, _settingsManager.VolumeHandler.CurrentSFXVolume);
            }

            if (_menuClip) _musicManager?.PlayMusic(_menuClip, 0.5f, 0f);
            
            _settingsPanel.OnMusicVolumeChanged += ChangeMusicVolume;
            _settingsPanel.OnSFXVolumeChanged += ChangeSoundEffecsVolume;
            _settingsPanel.OnAmbientVolumeChanged += ChangeAnbientVolume;
        }
        
        private void OnDestroy()
        {
            _settingsPanel.OnMusicVolumeChanged -= ChangeMusicVolume;
            _settingsPanel.OnSFXVolumeChanged -= ChangeSoundEffecsVolume;
            _settingsPanel.OnAmbientVolumeChanged -= ChangeAnbientVolume;
        }
        
        public void PlayButtonClickSound()
        {
            _soundsManager.PlayClip(_buttonClickSound);
        }
        
        public void PlayButtonSelectSound()
        {
            _soundsManager.PlayClip(_buttonSelectSound);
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

        private void ChangeAnbientVolume(float value)
        {
            _soundsManager.PlayClip(_buttonClickSound, sfxGroup: _ambientGroup);
            _settingsManager?.VolumeHandler.ChangeAmbientVolume(value);
        }

        public void ShowSettingsPanel()
        {
            _settingsPanel.Show();
            _buttonsContainer.gameObject.SetActive(false);
        }
        
        public void HideSettingsPanel()
        {
            _buttonsContainer.gameObject.SetActive(true);
            _settingsExitSelectButton.Select();
            _settingsPanel.Hide();
        }
        
        public void ShowTutorialPanel()
        {
            _tutorialPanel.Show();
            _buttonsContainer.gameObject.SetActive(false);
        }
        
        public void HideTutorialPanel()
        {
            _buttonsContainer.gameObject.SetActive(true);
            _settingsExitSelectButton.Select();
            _tutorialPanel.Hide();
        }
        
        public void LoadGame()
        {
            _musicManager?.StopAllMusic(0.5f);
            _sceneManager.LoadNewScene(_sceneName);
        }
    }
}
