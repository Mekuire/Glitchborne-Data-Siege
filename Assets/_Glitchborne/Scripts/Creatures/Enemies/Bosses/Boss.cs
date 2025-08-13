using Glitchborne.Audio;
using Glitchborne.Events;
using Heroicsolo.DI;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Glitchborne
{
    [RequireComponent(typeof(BehaviorGraphAgent))]
    public class Boss : MonoBehaviour, ICreatureDamageable
    {
        [SerializeField, Min(1)] private int _healthAmount = 100;
        [SerializeField, Min(1)] private string _name = "Protector";
        [SerializeField, Min(1)] private int _contactDamage = 1;
        [SerializeField] private Health _health;
        [SerializeField] private BehaviorGraphAgent _bossGraph;
        [FormerlySerializedAs("_hitClip")] [SerializeField] private AudioResource _hitClipsResource;
        
        public UnityEvent OnPlayerDetected;
        public UnityEvent OnBossDead;
        
        [Inject] private ISoundsManager _soundsManager;
        [Inject] private IEventsManager _eventsManager;
        [Inject] private LocalizationManager _localizationManager;
        
        private const string CONTACT_DAMAGE_VARIABLE_NAME = "ContactDamageEnabled";

        public void Initialize()
        {
            InjectionManager.InjectTo(this);

            _health.Initialize(_healthAmount);
            _bossGraph.Start();
        }

        public void ApplyDamage(int amount, Vector3 attackerPosition)
        {
            if (_health.IsDead) return;
            
            _health.ApplyDamage(amount);
            _soundsManager.PlayClip(_hitClipsResource, Vector2.zero, parent: transform);
        }

        public void RestartBoss()
        {
            if (_health.IsDead) return;
            
            _eventsManager.TriggerEvent(EventType.BossDisappeared);
            _health.GainFull();
            _bossGraph.Restart();
        }

        public void PlayerDetected()
        {
            if (_health.IsDead) return;
            
            _eventsManager.TriggerEvent<string, IHealthInfo>(EventType.BossDetected, _name, _health);

            OnPlayerDetected?.Invoke();
        }

        public void BossDead()
        {
            _eventsManager.TriggerEvent(EventType.BossDisappeared);
            _bossGraph.End();
            OnBossDead?.Invoke();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            _bossGraph.GetVariable(CONTACT_DAMAGE_VARIABLE_NAME, out BlackboardVariable<bool> value);

            if (value == false) return;

            if (collision.transform.TryGetComponent(out IPlayerDamageable damageable))
            {
                damageable.ApplyDamage(_contactDamage, transform.position);
            }
        }
    }
}
