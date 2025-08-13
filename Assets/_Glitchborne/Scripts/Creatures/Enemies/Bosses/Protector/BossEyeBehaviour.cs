using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using UnityEngine;

namespace Glitchborne
{
    public class BossEyeBehaviour : MonoBehaviour
    {
        [SerializeField] private Transform _eyeTransform;
        [SerializeField] private float _maxRadius = 1f;
        [SerializeField] private float _duration = 0.5f;
        [SerializeField] private float _pauseBetweenRandom = 0.2f;

        private Transform _target;
        private Tween _currentTween;
        private CancellationTokenSource _cts;

        private void OnDestroy()
        {
            _currentTween?.Kill();
            _cts?.Cancel();
            _cts?.Dispose();
        }

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        public void ChangeEyeBehaviour(EnemyEyeBehaviour eyeBehaviour)
        {
            _currentTween?.Kill();
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();

            switch (eyeBehaviour)
            {
                case EnemyEyeBehaviour.CenterStatic:
                    _eyeTransform.DOLocalMove(Vector3.zero, _duration).SetEase(Ease.OutSine).SetLink(gameObject);
                    break;

                case EnemyEyeBehaviour.AlignToPlayerDirection:
                    AlignToPlayerDirectionLoop(_cts.Token).Forget();
                    break;

                case EnemyEyeBehaviour.RandomPoints:
                    RandomMovementLoop(_cts.Token).Forget();
                    break;

                case EnemyEyeBehaviour.Shake:
                    ShakeLoop(_cts.Token).Forget();
                    break;

                default:
                    throw new ArgumentException(eyeBehaviour.ToString());
            }
        }

        private async UniTaskVoid AlignToPlayerDirectionLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Vector2 dir = _target.position - transform.position;
                Vector3 targetPos = new Vector3(dir.x, dir.y, 0) * _maxRadius;

                _currentTween = _eyeTransform.DOLocalMove(targetPos, _duration).SetEase(Ease.Flash);
                await _currentTween.AwaitForComplete(cancellationToken: _cts.Token);
            }
        }

        private async UniTaskVoid RandomMovementLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                Vector3 randomTarget = new Vector3(
                    UnityEngine.Random.Range(-1f, 1f),
                    UnityEngine.Random.Range(-1f, 1f),
                    0
                ).normalized * _maxRadius;

                _currentTween = _eyeTransform.DOLocalMove(randomTarget, _duration).SetEase(Ease.InOutBounce);
                await _currentTween.AwaitForComplete(cancellationToken: _cts.Token);

                await UniTask.Delay(TimeSpan.FromSeconds(_pauseBetweenRandom), cancellationToken: token);
            }
        }

        private async UniTaskVoid ShakeLoop(CancellationToken token)
        {
            Vector3 originalPos = _eyeTransform.localPosition;

            while (!token.IsCancellationRequested)
            {
                Vector3 offset = UnityEngine.Random.insideUnitCircle * (_maxRadius);
                Vector3 target = originalPos + offset;

                _currentTween = _eyeTransform.DOLocalMove(target, 0.05f).SetEase(Ease.InOutBounce);
                await _currentTween.AwaitForComplete(cancellationToken: _cts.Token);
            }
        }
    }

    public enum EnemyEyeBehaviour
    {
        CenterStatic,
        AlignToPlayerDirection,
        RandomPoints,
        Shake
    }
}
