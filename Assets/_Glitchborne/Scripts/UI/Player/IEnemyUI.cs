namespace Glitchborne
{
    public interface IEnemyUI
    {
        public void ShowBossBar(string bossName, IHealthInfo bossHealthInfo);

        public void HideBossBar(bool instant = false);

        public void ChangeBossName(string bossName);

    }
}

