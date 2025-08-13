using System;
using Cysharp.Threading.Tasks;
using Glitchborne.Events;
using Glitchborne.GameInput;
using Glitchborne.Scenes;
using Glitchborne.UI;
using UnityEngine;

namespace Glitchborne
{
    public class PlayerDeathHandler
    {
        private readonly IEventsManager _eventsManager;

        private readonly Player _player;
        private readonly PlayerConfigSO _playerConfigSO;
        private readonly CameraEffectsHandler _cameraEffectsHandler;
        private readonly ISceneLoader _sceneLoader;
        private readonly IFadeCurtain _fadeCurtain;
        private readonly IUserInputController _userInputController;

        public PlayerDeathHandler
        (
            Player player,
            PlayerConfigSO playerConfigSO,
            CameraEffectsHandler cameraEffectsHandler,
            IEventsManager eventsManager,
            ISceneLoader sceneLoader,
            IFadeCurtain fadeCurtain,
            IUserInputController userInputController
        )
        {
            _player = player;
            _playerConfigSO = playerConfigSO;
            _cameraEffectsHandler = cameraEffectsHandler;
            _userInputController = userInputController;
            _eventsManager = eventsManager;
            _sceneLoader = sceneLoader;
            _fadeCurtain = fadeCurtain;
        }

        public void HandlePlayerDeath()
        {
            HandlePlayerDeathInternal().Forget();
        }

        private async UniTaskVoid HandlePlayerDeathInternal()
        {
            // If Player Dead on another scene, then download it
            // else fade in, reset level, set player to savePoint, and fade out

            //await _splashScreen.FadeIn();

            _userInputController?.DisableInput();

            _eventsManager?.TriggerEvent(EventType.ResetLevel);

            _player?.Health.GainFull();

            _cameraEffectsHandler.SetSize(_playerConfigSO.DefaultCameraOrthoSize);

            await UniTask.WaitForSeconds(0.7f);

            //await _splashScreen.FadeOut();

            _userInputController?.EnableInput();
        }
    }
}