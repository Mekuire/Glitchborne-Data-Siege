using Cysharp.Threading.Tasks;
using Glitchborne.UI;
using Heroicsolo.DI;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

namespace Glitchborne.Scenes
{
    public class SceneLoader : SystemBase, ISceneLoader
    {
        [Inject] private IFadeCurtain _loadingScreen;

        public bool IsSceneLoading => _isSceneLoading;
        private bool _isSceneLoading;
        private CancellationToken _cancellationToken;
        
        private const string _mainMenuSceneName = "MainMenu";
        
        protected override void Start()
        {
            base.Start();
            _cancellationToken = destroyCancellationToken;
            LoadToMainMenu().Forget();
        }

        public void LoadNewScene(string sceneName, bool showLoadScreen = true)
        {
            LoadNewSceneInternal(sceneName, showLoadScreen).Forget();
        }

        public void LoadAdditiveScene(string sceneName, bool showLoadScreen = false)
        {
           LoadAdditiveSceneInternal(sceneName).Forget();
        }

        public void ToMainMenu()
        {
            LoadNewScene(_mainMenuSceneName, true);
        }
        
        private async UniTaskVoid LoadNewSceneInternal(string sceneName, bool showLoadScreen = true)
        {
            if (_isSceneLoading == true) return;

            try
            {
                _isSceneLoading = true;

                await LoadNextSceneAsync(sceneName, LoadSceneMode.Single, _cancellationToken, showLoadScreen);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Scene load canceled");
            }
            finally
            {
                _isSceneLoading = false;
            }
        }

        private async UniTaskVoid LoadAdditiveSceneInternal(string sceneName, bool showLoadScreen = false)
        {
            try
            {
                await LoadNextSceneAsync(sceneName, LoadSceneMode.Additive, _cancellationToken, showLoadScreen);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Additive Scene load canceled");
            }
        }

        private async UniTask LoadNextSceneAsync(string sceneName, LoadSceneMode loadSceneMode, CancellationToken token, bool showLoadScreen = true)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, loadSceneMode);

            asyncLoad.allowSceneActivation = false;
            
            if (showLoadScreen && _loadingScreen != null)
            {
                await _loadingScreen.FadeIn();
            }

            await UniTask.WaitUntil(() => asyncLoad.progress >= 0.9f, cancellationToken: token);
            
            asyncLoad.allowSceneActivation = true;
            Debug.Log("Scene activated");
            token.ThrowIfCancellationRequested();

            if (showLoadScreen && _loadingScreen != null)
            {
                await _loadingScreen.FadeOut();
            }
        }

        private async UniTaskVoid LoadToMainMenu()
        {
            await LocalizationSettings.InitializationOperation;
            
            LoadNewScene(_mainMenuSceneName, false);
        }
    }
}

