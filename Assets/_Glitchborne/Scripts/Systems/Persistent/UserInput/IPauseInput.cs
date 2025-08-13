using Heroicsolo.DI;
using System;

namespace Glitchborne.GameInput
{
    public interface IPauseInput : ISystem
    {
        event Action PauseWasPressed;
    }
}

