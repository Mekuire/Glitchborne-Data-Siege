using Heroicsolo.DI;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Glitchborne.GameInput
{
    [RequireComponent(typeof(PlayerInput))]
    public class UserInput : SystemBase, IUserInput, IPauseInput, IUserInputController
    {
        public Vector2 MoveInput => _moveAction.ReadValue<Vector2>();
        public Vector2 AimInput => _aimAction.ReadValue<Vector2>();
        public bool AttackPressed => _attackAction.IsPressed();
        public bool InteractPressed => _interactAction.IsPressed();
        public bool DashPressed => _dashAction.IsPressed();
        public bool AttackWasPressed => _attackAction.WasPressedThisFrame();
        public bool AttackWasReleased => _attackAction.WasReleasedThisFrame();
        public bool DashWasPressed => _dashAction.WasPressedThisFrame();

        public event Action PauseWasPressed;
        public event Action InteractWasReleased;

        public event Action<ControlScheme> OnControlsChanged;

        private const string INTERACT_ACTION_NAME = "Interact";
        private const string ATTACK_ACTION_NAME = "Attack";
        private const string MOVE_ACTION_NAME = "Move";
        private const string AIM_ACTION_NAME = "Aim";
        private const string DASH_ACTION_NAME = "Dash";
        private const string EXIT_ACTION_NAME = "Exit";

        private const string GAMEPAD_SCHEME_NAME = "Gamepad";
        private const string KEYBOARD_SCHEME_NAME = "Keyboard&Mouse";

        private PlayerInput _playerInput;

        private InputAction _moveAction;
        private InputAction _aimAction;
        private InputAction _attackAction;
        private InputAction _interactAction;
        private InputAction _dashAction;
        private InputAction _pauseAction;

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();

            SetupActions();
            SubscribeToActions();
            SubscribeToDeviceChanged();
        }

        private void OnEnable()
        {
            EnableInput();
        }

        private void OnDisable()
        {
            DisableInput();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            UnsubscribeToActions();
            UnsubscribeFromDeviceChanged();
        }

        private void SetupActions()
        {
            _moveAction = _playerInput.actions[MOVE_ACTION_NAME];
            _aimAction = _playerInput.actions[AIM_ACTION_NAME];
            _attackAction = _playerInput.actions[ATTACK_ACTION_NAME];
            _interactAction = _playerInput.actions[INTERACT_ACTION_NAME];
            _dashAction = _playerInput.actions[DASH_ACTION_NAME];
            _pauseAction = _playerInput.actions[EXIT_ACTION_NAME];
        }

        public void EnableInput()
        {
            if (!_playerInput) return;
            
            _playerInput.actions.Enable();
        }

        public void DisableInput()
        {
            if (!_playerInput) return;
   
            _playerInput.actions.Disable();
        }

        public void EnableAction(UserActions action)
        {
            GetInputAction(action)?.Enable();
        }

        public void DisableAction(UserActions action)
        {
            GetInputAction(action)?.Disable();
        }

        private InputAction GetInputAction(UserActions action)
        {
            return action switch
            {
                UserActions.Move => _moveAction,
                UserActions.Aim => _aimAction,
                UserActions.Attack => _attackAction,
                UserActions.Interact => _interactAction,
                UserActions.Dash => _dashAction,
                UserActions.Exit => _pauseAction,
                _ => null
            };
        }

        private void SubscribeToActions()
        {
            _interactAction.canceled += InteractAction_canceled;
            _pauseAction.performed += PauseAction_performed;
        }

        private void UnsubscribeToActions()
        {
            _interactAction.canceled -= InteractAction_canceled;
            _pauseAction.performed -= PauseAction_performed;
        }

        private void SubscribeToDeviceChanged()
        {
            _playerInput.onControlsChanged += OnInputDeviceChanged;
        }

        private void UnsubscribeFromDeviceChanged()
        {
            _playerInput.onControlsChanged -= OnInputDeviceChanged;
        }

        private void OnInputDeviceChanged(PlayerInput _)
        {
            switch (_playerInput.currentControlScheme)
            {
                case KEYBOARD_SCHEME_NAME:
                    OnControlsChanged?.Invoke(ControlScheme.KeyboardMouse);
                    Cursor.visible = true;
                    break;
                case GAMEPAD_SCHEME_NAME:
                    OnControlsChanged?.Invoke(ControlScheme.Gamepad);
                    Cursor.visible = false;
                    break;
            }
        }

        private void PauseAction_performed(InputAction.CallbackContext context) => PauseWasPressed?.Invoke();
        private void InteractAction_canceled(InputAction.CallbackContext context) => InteractWasReleased?.Invoke();
    }
}


