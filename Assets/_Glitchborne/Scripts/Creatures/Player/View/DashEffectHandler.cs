using UnityEngine;

namespace Glitchborne
{
    [RequireComponent(typeof(ParticleSystem))]
    public class DashEffectHandler : MonoBehaviour
    {
        private ParticleSystem _dashParticles;

        private void Awake()
        {
            _dashParticles = GetComponent<ParticleSystem>();
            StopDash();
        }

        public void PlayDash(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            _dashParticles.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            _dashParticles.Play();
        }

        public void StopDash()
        {
            _dashParticles.Stop();
        }

        private void OnDestroy()
        {
            
        }
    }
}
