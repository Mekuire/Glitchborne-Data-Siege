using UnityEngine;
using UnityEngine.Events;

namespace Glitchborne
{
    public class Health : MonoBehaviour, IHealthInfo
    {
        public UnityEvent<int> OnHealthChanged;
        public UnityEvent OnTakeDamage;
        public UnityEvent OnDead;
        public UnityEvent OnHeal;
        public UnityEvent OnGainFull;
        
        private int _currentHealth;

        public int CurrentHealth
        {
            get => _currentHealth;
            private set
            {
                _currentHealth = Mathf.Clamp(value, 0, MaxHealth);

                OnHealthChanged?.Invoke(_currentHealth);
            }
        }

        public bool IsDead => CurrentHealth <= 0;
        public bool IsFull => CurrentHealth == MaxHealth;
        public int MaxHealth { get; private set; }

        UnityEvent<int> IHealthInfo.OnHealthChanged => OnHealthChanged;
        UnityEvent IHealthInfo.OnTakeDamage => OnTakeDamage;
        UnityEvent IHealthInfo.OnDead => OnDead;
        UnityEvent IHealthInfo.OnHeal => OnHeal;
        UnityEvent IHealthInfo.OnGainFull => OnGainFull;

        public void Initialize(int maxHealth)
        {
            MaxHealth = maxHealth;
            GainFull();
        }

        public void ChangeMaxHealth(int maxHealth)
        {
            MaxHealth = maxHealth;
        }

        public void ApplyDamage(int damage)
        {
            CurrentHealth -= damage;

            if (CurrentHealth > 0)
                OnTakeDamage?.Invoke();
            else
                OnDead?.Invoke();
        }

        public void ApplyHeal(int amount)
        {
            CurrentHealth += amount;

            OnHeal?.Invoke();
        }

        public void GainFull()
        {
            CurrentHealth = MaxHealth;

            OnGainFull?.Invoke();
        }

        public void Die()
        {
            CurrentHealth = 0;

            OnDead?.Invoke();
        }
    }
}