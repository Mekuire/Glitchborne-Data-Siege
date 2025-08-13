using UnityEngine;

namespace Glitchborne
{
    public class MovingState : MovementState
    {
        private MovingStateConfig _movingConfig;
        public MovingState(IStateSwitcher stateSwitcher, Player player, StateMachineData data) : base(stateSwitcher, player, data)
        {
            _movingConfig = _player.Config.MovingStateConfig;
        }

        public override void Enter()
        {
            base.Enter();

            Data.Speed = _movingConfig.Speed;

            _player.VisualsHandler.TentaclesHandler?.SetWaveFrequency(_movingConfig.WaveFrequency);
            _player.VisualsHandler.TentaclesHandler?.SetWaveAmplitude(_movingConfig.WaveAmplitude);
            _player.VisualsHandler.EyeMovementHandler?.ChangeEyeBehaviour(EyeBehaviour.AlignToPlayerDirection);
        }

        public override void Update()
        {
            base.Update();

            if (_player.UserInput.DashWasPressed && Data.CanDashTimer.IsCompleted)
            {
                StateSwitcher.SwitchState<DashingState>();
                return;
            }

            if (Data.MoveInput == Vector2.zero)
            {
                StateSwitcher.SwitchState<IdlingState>();
            }
        }
    }
}
