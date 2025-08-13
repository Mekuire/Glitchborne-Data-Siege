using Glitchborne.GameInput;
using System;
using UnityEngine;

namespace Glitchborne
{
    public class WeaponAimControlsHandler
    {
        private readonly MouseAimHandler _mouseAimInput;
        private readonly GamepadAimHandler _gamepadAimInput;

        public WeaponAimControlsHandler(MouseAimHandler mouseAimInput, GamepadAimHandler gamepadAimInput)
        {
            _mouseAimInput = mouseAimInput;
            _gamepadAimInput = gamepadAimInput;
        }

        public IAimHandler GetAimHandler(ControlScheme scheme)
        {
            return scheme switch
            {
                ControlScheme.KeyboardMouse => _mouseAimInput,
                ControlScheme.Gamepad => _gamepadAimInput,
                _ => throw new NotImplementedException()
            };
        }
    }
}
