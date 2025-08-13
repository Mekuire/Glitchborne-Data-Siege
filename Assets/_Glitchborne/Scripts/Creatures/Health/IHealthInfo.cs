using UnityEngine.Events;

namespace Glitchborne
{
    public interface IHealthInfo
    {
        public int CurrentHealth { get; }
        public int MaxHealth { get; }
        public bool IsFull { get; }
        public bool IsDead {  get; }
        UnityEvent<int> OnHealthChanged { get; }
        UnityEvent OnTakeDamage { get; }
        UnityEvent OnDead { get; }
        UnityEvent OnHeal { get; }
        UnityEvent OnGainFull { get; }
    }
}

