using UnityEngine;

namespace Glitchborne
{
    public class DamageTakenState : MovementState
    {
        private DamageTakenStateConfig _config;
        private MinimalTimer _timer;
        public DamageTakenState(IStateSwitcher stateSwitcher, Player player, StateMachineData data) : base(stateSwitcher, player, data)
        {
            _config = _player.Config.DamageTakenConfig;
        }

        public override void Enter()
        {
            _player.VisualsHandler.EyeMovementHandler?.ChangeEyeBehaviour(EyeBehaviour.Shake);
            _player.VisualsHandler.EffectsVolume?.EnableGlitchEffect();

            _player.LayerExcluder.ExcludeLayers(_config.EnemyLayer);
            _player.SoundsManager.PlayClip(_config.DamagedClips);
            Data.Speed = _config.Speed;
            _timer = MinimalTimer.Start(_config.Duration);
        }

        public override void Update()
        {
            base.Update();

            if (_timer.IsCompleted == false)
            {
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
            Data.CanTakeDamage = true;
            _player.VisualsHandler.EffectsVolume.DisableGlitchEffect();
            _player.LayerExcluder.IncludeLayers(_config.EnemyLayer);
        }
    }
}
