using Glitchborne.Events;
using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Events;

namespace Glitchborne
{
    public class GameLevel : MonoBehaviour
    {
        [field: SerializeField] public Transform StartSpawnPoint { get; private set; }
        //[SerializeField] private AudioClip _music;
        
        public UnityEvent OnStartLevel;
        public UnityEvent OnPlayerDead;
        public UnityEvent OnResetLevel;

        [Inject] private IEventsManager _eventsManager;
        [Inject] private Player _player;
        [Inject] private GameManager _gameManager;
        [Inject] private IMusicManager _musicManager;
        [Inject] private LocalizationManager _localizationManager;
        
        private string _congratulationText;
        private string _congratulationTitleText;
        
        public void Initialize()
        {
            InjectionManager.InjectTo(this);
            
            _localizationManager.FindLocalizedString("Notifications", "notification.bossdefeat", (s => _congratulationText = s));
            _localizationManager.FindLocalizedString("Notifications", "notification.congratulations", (s => _congratulationTitleText = s));
            
            _eventsManager?.RegisterListener(EventType.PlayerDead, OnPlayerDeadEvent);
            _eventsManager?.RegisterListener(EventType.ResetLevel, OnResetLevelEvent);
        }

        public void StartLevel()
        {
            OnStartLevel?.Invoke();

            //_musicManager?.PlayMusic(_music, 0.5f, 0f);

            if (_player) _player.transform.position = StartSpawnPoint.position;
        }

        public void ToMainMenu()
        {
            if (_gameManager) _gameManager.GoToMainMenu();
        }

        public void ShowNotification()
        {
            _gameManager.ShowNotification(new Notification(_congratulationTitleText, _congratulationText, 500));
        }
        
        public void ShowNotificationAndReturnToMainMenu()
        {
            _gameManager.ShowNotification(new Notification(_congratulationTitleText, _congratulationText, 500), ToMainMenu);
        }

        public void StartPlayMusicClip(AudioClip clip)
        {
            _musicManager.PlayMusic(clip, 0.5f, 0f);
        }

        public void StopPlayMusic()
        {
            _musicManager.StopAllMusic(0.5f);
        }
        
        private void OnPlayerDeadEvent()
        {
            OnPlayerDead?.Invoke();
        }

        private void OnResetLevelEvent()
        {
            if (_player) _player.Rigidbody.position = StartSpawnPoint.position;

            //StartPlayMusicClip(_music);
            OnResetLevel?.Invoke();
        }

        private void OnDestroy()
        {
            _eventsManager?.UnregisterListener(EventType.PlayerDead, OnPlayerDeadEvent);
            _eventsManager?.UnregisterListener(EventType.ResetLevel, OnResetLevelEvent);
        }
    }
}
