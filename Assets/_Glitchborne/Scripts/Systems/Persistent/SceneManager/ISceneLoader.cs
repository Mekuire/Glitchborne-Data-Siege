using Heroicsolo.DI;

namespace Glitchborne.Scenes
{
    public interface ISceneLoader : ISystem
    {
        void LoadNewScene(string sceneName, bool showLoadScreen = true);
        void LoadAdditiveScene(string sceneName, bool showLoadScreen = false);
        void ToMainMenu();
        bool IsSceneLoading { get; }
    }
}

