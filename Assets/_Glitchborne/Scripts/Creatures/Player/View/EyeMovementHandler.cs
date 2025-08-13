using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using UnityEngine;

namespace Glitchborne
{
    public class EyeMovementHandler : MonoBehaviour
    {
        [SerializeField] private Transform _eyeTransform;

        private EyeMovementConfig _eyeMoveConfig;
        private IDirectionInfo _playerDirection;
        private Tween _currentTween;
        private CancellationTokenSource _cts;

        public void Initialize(EyeMovementConfig eyeMovementConfig, IDirectionInfo playerDirection)
        {
            _eyeMoveConfig = eyeMovementConfig;
            _playerDirection = playerDirection;
        }

        private void OnDestroy()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        public void ChangeEyeBehaviour(EyeBehaviour eyeBehaviour)
        {
            _currentTween?.Kill();
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();

            switch (eyeBehaviour)
            {
                case EyeBehaviour.CenterStatic:
                    _eyeTransform.DOLocalMove(Vector3.zero, _eyeMoveConfig.Duration).SetEase(Ease.OutSine).SetLink(_eyeTransform.gameObject);
                    break;

                case EyeBehaviour.AlignToPlayerDirection:
                    AlignToPlayerDirectionLoop(_cts.Token).Forget();
                    break;

                case EyeBehaviour.RandomPoints:
                    RandomMovementLoop(_cts.Token).Forget();
                    break;

                case EyeBehaviour.Shake:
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
                Vector2 dir = _playerDirection.Direction;
                Vector3 targetPos = new Vector3(dir.x, dir.y, 0) * _eyeMoveConfig.MaxRadius;

                _currentTween = _eyeTransform.DOLocalMove(targetPos, _eyeMoveConfig.AllignToDirectionDuration).SetEase(_eyeMoveConfig.AllignToDirectionCurve).SetLink(_eyeTransform.gameObject);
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
                ).normalized * _eyeMoveConfig.MaxRadius;

                _currentTween = _eyeTransform.DOLocalMove(randomTarget, _eyeMoveConfig.Duration).SetEase(_eyeMoveConfig.RandomPointsCurve).SetLink(_eyeTransform.gameObject);
                await _currentTween.AwaitForComplete(cancellationToken: _cts.Token);

                await UniTask.Delay(TimeSpan.FromSeconds(_eyeMoveConfig.PauseBetweenRandom), cancellationToken: token);
            }
        }

        private async UniTaskVoid ShakeLoop(CancellationToken token)
        {
            Vector3 originalPos = _eyeTransform.localPosition;

            while (!token.IsCancellationRequested)
            {
                Vector3 offset = UnityEngine.Random.insideUnitCircle * (_eyeMoveConfig.MaxRadius);
                Vector3 target = originalPos + offset;

                _currentTween = _eyeTransform.DOLocalMove(target, 0.05f).SetEase(_eyeMoveConfig.ShakeCurve).SetLink(_eyeTransform.gameObject);;
                await _currentTween.AwaitForComplete(cancellationToken: _cts.Token);
            }
        }
    }

    public enum EyeBehaviour
    {
        CenterStatic,
        AlignToPlayerDirection,
        RandomPoints,
        Shake
    }
}
