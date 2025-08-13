namespace Glitchborne
{
    public class PlayerVisualsHandler
    {
        private readonly DashEffectHandler _dashEffectHandler;
        private readonly TentaclesHandler _tentaclesHandler;
        private readonly EyeMovementHandler _eyeMovementHandler;
        private readonly GlitchEffectHandler _effectsVolume;
        
        public PlayerVisualsHandler
        (
            TentaclesHandler tentaclesHandler,
            DashEffectHandler dashEffectHandler,
            EyeMovementHandler eyeMovementHandler,
            GlitchEffectHandler playerVolume)
        {
            _tentaclesHandler = tentaclesHandler;
            _dashEffectHandler = dashEffectHandler;
            _eyeMovementHandler = eyeMovementHandler;
            _effectsVolume = playerVolume;
        }

        public TentaclesHandler TentaclesHandler => _tentaclesHandler ? _tentaclesHandler : null;

        public DashEffectHandler DashEffectHandler => _dashEffectHandler ? _dashEffectHandler : null;

        public EyeMovementHandler EyeMovementHandler => _eyeMovementHandler ? _eyeMovementHandler : null;

        public GlitchEffectHandler EffectsVolume => _effectsVolume ? _effectsVolume : null;
    }
}