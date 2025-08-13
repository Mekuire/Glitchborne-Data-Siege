using Heroicsolo.DI;
using UnityEngine.InputSystem;

namespace Glitchborne.GameInput
{
    public interface IUserInputController : ISystem
    {
        void EnableAction(UserActions action);
        void DisableAction(UserActions actions);

        public void EnableInput();
        public void DisableInput();
    }
}

