namespace Glitchborne
{
    public interface IHealthChanger
    {
        void ChangeMaxHealth(int maxHealth);

        void ApplyHeal(int amount);

        void GainFull();

        void Die();
    }
}

