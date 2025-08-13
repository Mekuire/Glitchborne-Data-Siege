using UnityEngine;
using UnityEngine.Rendering;
using VolFx;

namespace Glitchborne
{
    [RequireComponent(typeof(Volume))]
    public class GlitchEffectHandler : MonoBehaviour
    {
        private Volume _volume;
        private GlitchVol _glitchEffect;

        private void Awake()
        {
            _volume = GetComponent<Volume>();
            _volume.profile.TryGet(out _glitchEffect);
            DisableGlitchEffect();
        }

        public void EnableGlitchEffect()
        {
            _glitchEffect.active = true;
        }

        public void EnableGlitchEffect(float duration)
        {
            _glitchEffect.active = true;

            Invoke(nameof(DisableGlitchEffect), duration);
        }

        public void DisableGlitchEffect()
        {
            _glitchEffect.active = false;
        }
    }
}
