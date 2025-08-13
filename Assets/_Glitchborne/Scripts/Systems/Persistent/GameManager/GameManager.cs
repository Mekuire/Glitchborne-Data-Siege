using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Glitchborne.Audio;
using Glitchborne.Events;
using Glitchborne.GameInput;
using Glitchborne.Scenes;
using Glitchborne.UI;
using Heroicsolo.DI;
using Unity.Cinemachine;
using UnityEngine;

namespace Glitchborne
{
    public class GameManager : MonoBehaviour, ISystem
    {
        private PlayerConfigSO _playerConfig;
        private GameplayCanvas _gameplayCanvas;
        private PauseHandler _pauseHandler;
        private PlayerDeathHandler _playerDeathHandler;
        private CameraEffectsHandler _cameraEffectsHandler;
        private CinemachineBrain _cmBrain;
        
        [Inject] private Player _player;
        [Inject] private UserInput _userInput;
        [Inject] private EventsManager _eventsManager;
        [Inject] private PersistentUIController _persistentUIController;
		[Inject] private SettingsManager _settingsManager;
        [Inject] private ISoundsManager _soundsManager;
        [Inject] private IMusicManager _musicManager;
        [Inject] private ISceneLoader _sceneLoader;

        private Action _onCurrentNotificationClosed;
        private CancellationToken _cts;
        
        public void Initialize
        (
            PlayerConfigSO playerConfig,
            GameplayCanvas gameplayCanvas,
            CinemachineBrain cmBrain
        )
        {
            InjectionManager.RegisterSystem(this);

            _cts = destroyCancellationToken;
            _userInput.EnableInput();
            _cmBrain = cmBrain;
            _gameplayCanvas = gameplayCanvas;
            _playerConfig = playerConfig;
            _cameraEffectsHandler = new CameraEffectsHandler();
            _pauseHandler = new PauseHandler(_userInput);
            _pauseHandler.SubscribeToInput();
            
            _pauseHandler.OnGamePaused += PauseHandler_OnGamePaused;
            _pauseHandler.OnGameUnPaused += PauseHandler_OnGameUnPaused;
            
            _player.Health.OnDead.AddListener(OnPlayerDead);
            
            _eventsManager.RegisterListener(EventType.BossDetected, (string name, IHealthInfo bossHealth) => OnBossDetected(name, bossHealth));
            _eventsManager.RegisterListener(EventType.BossDisappeared, OnBossDisappeared);
            
            DontDestroyOnLoad(gameObject);
        }
        
        private void OnDestroy()
        {
            InjectionManager.UnregisterSystem(this);

            _pauseHandler.OnGamePaused -= PauseHandler_OnGamePaused;
            _pauseHandler.OnGameUnPaused -= PauseHandler_OnGameUnPaused;
            _pauseHandler.Dispose();
            
            if(_player) _player.Health.OnDead.RemoveListener(OnPlayerDead);

            if (_eventsManager)
            {
                _eventsManager?.UnregisterListener(EventType.BossDetected,(string bossName, IHealthInfo bossHealth) => OnBossDetected(bossName, bossHealth));
                _eventsManager?.UnregisterListener(EventType.BossDisappeared, OnBossDisappeared);
            }
        }

        public void SetNewMainCamera(CinemachineCamera newCamera)
        {
            _cameraEffectsHandler.SetNewCamera(newCamera);
        }

        public void ShowNotification(Notification notification, Action onClose = null)
        {
            if (_sceneLoader.IsSceneLoading || _persistentUIController.FadeCurtain.IsFading || _player.Health.IsDead)
            { 
                onClose?.Invoke();
                return;
            }
            
            _onCurrentNotificationClosed = onClose;
            _pauseHandler.Pause(false);
            _pauseHandler.UnsubscribeFromInput();
            _gameplayCanvas.NotificationUI.Show(notification);
            _gameplayCanvas.NotificationUI.OnCloseButtonPressed += NotificationUIOnOnCloseButtonPressed;
        }

        private void NotificationUIOnOnCloseButtonPressed()
        {
            _gameplayCanvas.NotificationUI.Hide(() =>
            {
                _pauseHandler.UnPause(false);
                _pauseHandler.SubscribeToInput();
                
                if (_onCurrentNotificationClosed != null)
                {
                    _onCurrentNotificationClosed?.Invoke();
                    _onCurrentNotificationClosed = null;
                }
            });
        }

        private void PauseHandler_OnGamePaused()
        {
            _gameplayCanvas.PauseUI.Show();
            _musicManager.PauseMusic(0.2f);
            _soundsManager.PauseAllSounds();
            _gameplayCanvas.PauseUI.OnContinueButtonPressed += PauseUI_OnContinueButtonPressed;
            _gameplayCanvas.PauseUI.OnExitButtonPressed += PauseUI_OnExitButtonPressed;
            _gameplayCanvas.PauseUI.OnSettingsOpened += PauseUIOnOnSettingsOpened;
            _gameplayCanvas.PauseUI.OnSettingsClosed += PauseUIOnOnSettingsClosed;
        }

        private void PauseHandler_OnGameUnPaused()
        {
            _gameplayCanvas.PauseUI.Hide();
            _musicManager.UnPauseMusic(0.2f);
            _soundsManager.UnPauseAllSounds();
            _gameplayCanvas.PauseUI.OnContinueButtonPressed -= PauseUI_OnContinueButtonPressed;
            _gameplayCanvas.PauseUI.OnExitButtonPressed -= PauseUI_OnExitButtonPressed;
            _gameplayCanvas.PauseUI.OnSettingsOpened -= PauseUIOnOnSettingsOpened;
            _gameplayCanvas.PauseUI.OnSettingsClosed -= PauseUIOnOnSettingsClosed;
        }

        private void PauseUIOnOnSettingsOpened()
        {
            _pauseHandler.UnsubscribeFromInput();
        }
        
        private void PauseUIOnOnSettingsClosed()
        {
            _pauseHandler.SubscribeToInput();
        }

        private void PauseUI_OnContinueButtonPressed()
        {
            _pauseHandler.UnPause();
        }
        
        private void PauseUI_OnExitButtonPressed()
        {
            GoToMainMenu();
        }

        private void OnBossDetected(string bossName, IHealthInfo healthInfo)
        {
            _gameplayCanvas.EnemyUI.ShowBossBar(bossName, healthInfo);
        }

        private void OnBossDisappeared()
        {
            _gameplayCanvas.EnemyUI.HideBossBar();
        }

        private void OnPlayerDead()
        {
            _eventsManager.TriggerEvent(EventType.PlayerDead);
            _pauseHandler.UnsubscribeFromInput();
            _musicManager.StopAllMusic(0.2f);
            
            _cameraEffectsHandler.PerformResize(0.05f,
                _playerConfig.DeathStateConfig.Duration, _playerConfig.DeathStateConfig.CameraTransitionCurve, 
                () => HandlePlayerDeath().Forget());
        }
        
        private async UniTaskVoid HandlePlayerDeath()
        {
            // If Player Dead on another scene, then download it
            // else fade in, reset level, set player to savePoint, and fade out

            if (_sceneLoader.IsSceneLoading)
            {
                return;
            }

            try
            {
                if (_persistentUIController.FadeCurtain)
                {
                    await _persistentUIController.FadeCurtain.FadeIn();
                }

                _eventsManager?.TriggerEvent(EventType.ResetLevel);

                _player?.Health.GainFull();

                _cameraEffectsHandler.SetSize(_playerConfig.DefaultCameraOrthoSize);

                await UniTask.WaitForSeconds(0.7f,  cancellationToken: _cts);

                if (_persistentUIController.FadeCurtain)
                {
                    await _persistentUIController.FadeCurtain.FadeOut();
                }

                _pauseHandler.SubscribeToInput();
                
                _userInput?.EnableInput();
            }
            catch (Exception)
            {
                Debug.Log("Player death canceled");
                _userInput?.EnableInput();
            }
        }

        public void GoToMainMenu()
        {
            if (_player.gameObject)
            {
                _player.Health.OnDead.RemoveListener(OnPlayerDead);
                Destroy(_player.gameObject);
            }
            
            if (_gameplayCanvas.gameObject) Destroy(_gameplayCanvas.gameObject);
            if (_cmBrain.gameObject) Destroy(_cmBrain.gameObject);

            _sceneLoader?.ToMainMenu();

            Destroy(this.gameObject);
        }
    }
}