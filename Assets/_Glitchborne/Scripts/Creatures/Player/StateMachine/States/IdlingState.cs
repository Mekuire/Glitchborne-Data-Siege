using UnityEngine;

namespace Glitchborne
{
    public class IdlingState : MovementState
    {
        private IdlingStateConfig _idlingConfig;
        public IdlingState(IStateSwitcher stateSwitcher, Player player, StateMachineData data) : base(stateSwitcher, player, data)
        {
            _idlingConfig = _player.Config.IdlingStateConfig;
        }

        public override void Enter()
        {
            base.Enter();
            Data.Speed = 0f;
            Data.IsMoving = false;
            _player.VisualsHandler.TentaclesHandler?.SetWaveFrequency(_idlingConfig.WaveFrequency);
            _player.VisualsHandler.TentaclesHandler?.SetWaveAmplitude(_idlingConfig.WaveAmplitude);
            _player.VisualsHandler.EyeMovementHandler?.ChangeEyeBehaviour(EyeBehaviour.CenterStatic);
        }

        public override void Update()
        {
            base.Update();

            if (_player.UserInput.DashWasPressed && Data.CanDashTimer.IsCompleted)
            {
                StateSwitcher.SwitchState<DashingState>();
                return;
            }

            if (Data.MoveInput != Vector2.zero)
            {
                StateSwitcher.SwitchState<MovingState>();
            }
        }

        public override void Exit()
        {
            base.Exit();
            Data.IsMoving = true;
        }
    }
}
