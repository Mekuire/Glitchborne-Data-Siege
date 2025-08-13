using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Glitchborne
{
    public class EnemyHealthBarUI : MonoBehaviour, IEnemyUI
    {
        [SerializeField] private Image _bossHealthBar;
        [SerializeField] private Image _bossHealthBackground;
        [SerializeField] private TextMeshProUGUI _bossName;
        [SerializeField] private LocalizeStringEvent _localizeStringEvent;
        [SerializeField] private float _showHideDuration = 1f;

        private IHealthInfo _bossHealthInfo;
        private Tween _visibilityTween;
        
        public void ShowBossBar(string bossName, IHealthInfo bossHealthInfo)
        {
            _bossHealthInfo = bossHealthInfo;
            _bossHealthBar.fillAmount = 1f;
            SetLocalizedTextKey(bossName);

            _bossHealthInfo?.OnHealthChanged.AddListener(OnBossHealthChanged);
            
            FadeBar(1f, _showHideDuration);
        }
        
        public void SetLocalizedTextKey(string bossName)
        {
            _localizeStringEvent.StringReference.SetReference("BossItems", bossName);
            _localizeStringEvent.RefreshString(); // Обновляем отображение текста
        }
        
        public void HideBossBar(bool instant = false)
        {
            FadeBar(0f, instant ? 0f : _showHideDuration, DisposeBossBar);
        }
        
        public void ChangeBossName(string bossName)
        {
            _bossName.text = bossName;
        }

        private void DisposeBossBar()
        {
            _bossHealthInfo?.OnHealthChanged.RemoveListener(OnBossHealthChanged);

            _bossHealthInfo = null;
            _bossName.text = "";
        }

        private void FadeBar(float targetValue, float duration, Action onComplete = null)
        {
            _visibilityTween?.Kill(true);

            _visibilityTween = DOTween.Sequence()
                .Append(_bossHealthBar.DOFade(targetValue, duration).SetLink(_bossHealthBar.gameObject))
                .Join(_bossHealthBackground.DOFade(targetValue, duration).SetLink(_bossHealthBackground.gameObject))
                .Join(_bossName.DOFade(targetValue, duration).SetLink(_bossName.gameObject)
                    .OnComplete(() => onComplete?.Invoke()));
        }

        private void OnBossHealthChanged(int current)
        {
            _bossHealthBar.fillAmount = (float)current / _bossHealthInfo.MaxHealth;
        }

        private void OnDestroy()
        {
            _visibilityTween?.Kill();
        }
    }
}