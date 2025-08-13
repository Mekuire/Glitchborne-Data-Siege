using System;
using DG.Tweening;
using UnityEngine;

namespace Glitchborne
{
    public class Panel : MonoBehaviour
    {
        private Sequence _sequence;

        protected virtual void Awake()
        {
            transform.localScale = Vector3.zero;
            gameObject.SetActive(false);
        }

        public virtual void Show(Action onCompleted = null)
        {
            _sequence?.Kill(true);
            _sequence = DOTween.Sequence()
                .Append(transform.DOScaleX(1, 0f))
                .Append(transform.DOScale(Vector3.one, 0.25f).OnComplete(() =>
                {
                    onCompleted?.Invoke();
                }))
                .SetUpdate(true).SetLink(gameObject);
        }

        public virtual void Hide(Action onCompleted = null)
        {
            _sequence?.Kill(true);
            _sequence = DOTween.Sequence()
                .Append(transform.DOScaleY(0, 0.25f))
                .Append(transform.DOScale(Vector3.zero, 0f).OnComplete(() => { onCompleted?.Invoke(); }))
                .SetUpdate(true).SetLink(gameObject);
        }

        protected virtual void OnDestroy()
        {
            _sequence?.Kill();
        }
    }
}