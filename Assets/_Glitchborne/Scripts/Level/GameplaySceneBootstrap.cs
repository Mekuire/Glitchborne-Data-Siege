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
    public class GameplaySceneBootstrap : MonoBehaviour
    {
        [SerializeField] private PlayerSetupSO _playerSetupConfig;
        [SerializeField] private PlayerConfigSO _playerConfig;
        [Space]
        [SerializeField] private CinemachineCamera _mainCamera;
        [SerializeField] private GameLevel _gameLevel;

        [Inject] private Player _player;
        [Inject] private GameManager _gameManager;
        [Inject] private UserInput _userInput;
        [Inject] private IEventsManager _eventsManager;
        [Inject] private ISceneLoader _sceneLoader;
        [Inject] private IFadeCurtain _fadeCurtain;
        [Inject] private ISoundsManager _soundsManager;

        private void Start()
        {
            InjectionManager.InjectTo(this);

            if (_gameManager)
            {
                SetupScene();
                return;
            }

            CreatePlayer();

            SetupScene();
        }

        private void CreatePlayer()
        {
            Player player = Instantiate(_playerSetupConfig.PlayerPrefab, _gameLevel.StartSpawnPoint.position, Quaternion.identity);
            GameplayCanvas canvas = Instantiate(_playerSetupConfig.GameplayCanvasPrefab);
            CinemachineBrain cmBrain = Instantiate(_playerSetupConfig.CameraBrainPrefab);

            player.Initialize(_playerConfig, canvas);
            canvas.Canvas.worldCamera = cmBrain.OutputCamera;
            canvas.Canvas.planeDistance = 5;
            
            GameObject gameManagerObject = new GameObject("GameManager");
            _gameManager = gameManagerObject.AddComponent<GameManager>();
            _gameManager.Initialize(_playerConfig, canvas, cmBrain);

            DontDestroyOnLoad(player);
            DontDestroyOnLoad(canvas);
            DontDestroyOnLoad(cmBrain);
            DontDestroyOnLoad(_gameManager);

            _player = player;
        }

        private void SetupScene()
        {
            _mainCamera.Follow = _player.transform;
            _gameManager.SetNewMainCamera(_mainCamera);
            
            _gameLevel.Initialize();
            _gameLevel.StartLevel();
        }
    }
}
