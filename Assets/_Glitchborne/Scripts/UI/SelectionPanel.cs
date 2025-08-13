using System;
using DG.Tweening;
using UnityEngine;

namespace Glitchborne
{
    public class SelectionPanel : MonoBehaviour
    {
        [SerializeField] private float animationDuration = 0.25f;
        [SerializeField] private Ease animationEase = Ease.Flash;

        private Tween _scaleTween;

        private void Awake()
        {
            // Hide in Awake, because we need to know the size of the panel
            Vector3 startScale = transform.localScale;
            startScale.y = 0f;
            transform.localScale = startScale;
        }

        private void OnDestroy()
        {
            _scaleTween?.Kill();
        }

        public void Show()
        {
            _scaleTween?.Kill();

            _scaleTween = transform.DOScaleY(1f, animationDuration)
                .SetLink(gameObject)
                .SetEase(animationEase)
                .SetUpdate(true);// Обновляется даже на паузе, если нужно
        }

        public void Hide()
        {
            _scaleTween?.Kill();

            _scaleTween = transform.DOScaleY(0f, animationDuration)
                .SetLink(gameObject)
                .SetEase(animationEase)
                .SetUpdate(true); // Обновляется даже на паузе, если нужно
        }
    }
}
