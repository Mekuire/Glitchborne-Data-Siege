using DG.Tweening;

namespace Glitchborne
{
    public class DeathState : MovementState
    {
        private readonly DeathStateConfig _config;
        private MinimalTimer _eyeShakeTimer;
        private bool _damageEffectStoped;

        public DeathState(IStateSwitcher stateSwitcher, Player player, StateMachineData data) : base(stateSwitcher, player, data)
        {
            _config = _player.Config.DeathStateConfig;
        }

        public override void Enter()
        {
            Data.Speed = 0f;
            _player.Health.OnGainFull.AddListener(() => StateSwitcher.SwitchState<IdlingState>());

            _player.VisualsHandler.EyeMovementHandler?.ChangeEyeBehaviour(EyeBehaviour.Shake);
            _player.VisualsHandler.EffectsVolume?.EnableGlitchEffect();
            
            _eyeShakeTimer = MinimalTimer.Start(_config.EyeShakeDuration);
            _damageEffectStoped = false;

            _player.SoundsManager.PlayClip(_config.DeathDamageClip, _player.transform.position);
        }

        public override void Update()
        {
            base.Update();

            if (_eyeShakeTimer.IsCompleted && _damageEffectStoped == false)
            {
                _player.VisualsHandler.EyeMovementHandler?.ChangeEyeBehaviour(EyeBehaviour.CenterStatic);

                _damageEffectStoped = true;
            }
        }

        public override void Exit()
        {
            Data.CanTakeDamage = true;
            _player.VisualsHandler.EffectsVolume?.DisableGlitchEffect();
            _player.Health.OnGainFull.RemoveListener(() => StateSwitcher.SwitchState<IdlingState>());
        }
    }
}
