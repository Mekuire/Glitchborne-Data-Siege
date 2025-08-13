using UnityEngine;

namespace Glitchborne
{
    public class DashingState : MovementState
    {
        private readonly DashingStateConfig _config;
        private float _timer;
        private Vector2 _dashDirection;

        public DashingState(IStateSwitcher stateSwitcher, Player player, StateMachineData data) : base(stateSwitcher, player, data)
        {
            _config = _player.Config.DashingStateConfig;
        }

        public override void Enter()
        {
            base.Enter();
            Data.IsDashing = true;
            Data.Speed = _config.Speed;
            Data.CanDashTimer = MinimalTimer.Start(_config.Duration + _config.DashResetTime);

            _timer = _config.Duration;
            _dashDirection = Data.MoveInput != Vector2.zero ? Data.MoveInput : _player.Direction;

            _player.VisualsHandler.TentaclesHandler?.SetWaveFrequency(_config.WaveFrequency);
            _player.VisualsHandler.TentaclesHandler?.SetWaveAmplitude(_config.WaveAmplitude);
            _player.VisualsHandler.DashEffectHandler?.PlayDash(_dashDirection);
            _player.VisualsHandler.EyeMovementHandler?.ChangeEyeBehaviour(EyeBehaviour.AlignToPlayerDirection);

            _player.SoundsManager.PlayClip(_config.DashClip, Vector2.zero, _player.transform);

            _player.Mover.ChangeSmoothTime(_config.SmoothTime);
        }

        public override void FixedUpdate()
        {
            if (_timer > 0 && Data.IsDashing)
            {
                _timer -= Time.deltaTime;

                _player.Mover.Move(_config.DashCurve.Evaluate(_timer / _config.Duration) * Data.Speed * _dashDirection);

                return;
            }

            if (Data.MoveInput != Vector2.zero) 
            {
                StateSwitcher.SwitchState<IdlingState>();
            }
            else
            {
                StateSwitcher.SwitchState<MovingState>();
            }
        }

        public override void Exit()
        {
            base.Exit();

            Data.IsDashing = false;
            _player.VisualsHandler.DashEffectHandler.StopDash();
            _player.Mover.ChangeSmoothTime(_player.Config.SmoothSpeed);
        }
    }
}
