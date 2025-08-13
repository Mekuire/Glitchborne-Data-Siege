using System;
using Glitchborne.GameInput;
using UnityEngine;

namespace Glitchborne
{
    public class PauseHandler
    {
        private readonly IPauseInput _input;
        private bool _isPaused;

        public bool IsGamePaused => _isPaused;
        public event Action OnGamePaused;
        public event Action OnGameUnPaused;
        
        public PauseHandler(IPauseInput input)
        {
            _input = input;
        }

        public void SubscribeToInput()
        {
            _input.PauseWasPressed += InputOnPauseWasPressed;
        }
        
        public void UnsubscribeFromInput()
        {
            _input.PauseWasPressed -= InputOnPauseWasPressed;
        }
        
        private void InputOnPauseWasPressed()
        {
            if (_isPaused)
            {
                UnPause();
            }
            else
            {
                Pause();
            }
        }

        public void Pause(bool invokeEvent = true)
        {
            Time.timeScale = 0f;
            _isPaused = true;
            
            if (invokeEvent) OnGamePaused?.Invoke();
        }

        public void UnPause(bool invokeEvent = true)
        {
            Time.timeScale = 1f;
            _isPaused = false;
            
            if (invokeEvent) OnGameUnPaused?.Invoke();
        }
        
        public void Dispose()
        {
            UnsubscribeFromInput();
        }
    }
}
