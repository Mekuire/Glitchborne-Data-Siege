#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

namespace Glitchborne
{
    [InitializeOnLoad]
    public static class AutoInitialSceneLoader
    {
        private const string EnterSceneKey = "AutoInitialSceneLoader_LastScene";
        public const string IsEnabledKey = "AutoInitialSceneLoader_IsEnabled";

        static AutoInitialSceneLoader()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                string sceneBeforePlayMode = EditorSceneManager.GetActiveScene().path;
                EditorPrefs.SetString(EnterSceneKey, sceneBeforePlayMode);

                if (EditorBuildSettings.scenes.Length == 0)
                {
                    Debug.LogError("No scenes found in Build Settings.");
                    return;
                }

                string initialScenePath = EditorBuildSettings.scenes[0].path;

                if (sceneBeforePlayMode == initialScenePath || !EditorPrefs.GetBool(IsEnabledKey, false)) 
                    return;

                if (!File.Exists(initialScenePath))
                {
                    Debug.LogError("Initial scene not found: " + initialScenePath);
                    return;
                }

                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene(initialScenePath);
                }
                else
                {
                    EditorApplication.isPlaying = false;
                }
            }
            else if (state == PlayModeStateChange.EnteredEditMode)
            {
                string lastScene = EditorPrefs.GetString(EnterSceneKey, string.Empty);

                if (!string.IsNullOrEmpty(lastScene) && File.Exists(lastScene))
                {
                    EditorSceneManager.OpenScene(lastScene);
                }
            }
        }
    }

    public static class AutoInitialSceneLoaderMenu
    {
        [MenuItem("Tools/Initial Scene Loader/Toggle", priority = 0)]
        private static void ToggleAutoLoad()
        {
            bool isEnabled = EditorPrefs.GetBool(AutoInitialSceneLoader.IsEnabledKey, false);
            EditorPrefs.SetBool(AutoInitialSceneLoader.IsEnabledKey, !isEnabled);
            Debug.Log("Auto Initial Scene Load " + (!isEnabled ? "Enabled" : "Disabled"));
        }

        [MenuItem("Tools/Initial Scene Loader/Toggle", true)]
        private static bool ToggleAutoLoadValidate()
        {
            Menu.SetChecked("Tools/Initial Scene Loader/Toggle", EditorPrefs.GetBool(AutoInitialSceneLoader.IsEnabledKey, false));
            return true;
        }
    }
}
#endif
