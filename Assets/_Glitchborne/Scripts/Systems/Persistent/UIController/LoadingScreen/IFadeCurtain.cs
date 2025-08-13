using Cysharp.Threading.Tasks;
using Heroicsolo.DI;
using System.Threading;

namespace Glitchborne.UI
{
    public interface IFadeCurtain : IInjectable
    {
        UniTask FadeIn();
        UniTask FadeOut();
    }
}

