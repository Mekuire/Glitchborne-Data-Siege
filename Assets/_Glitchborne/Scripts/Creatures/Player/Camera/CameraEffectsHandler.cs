using System;
using DG.Tweening;
using Unity.Cinemachine;
using Unity.VisualScripting;

namespace Glitchborne
{
    public class CameraEffectsHandler
    {
        private CinemachineCamera _currentCamera;
        private Tween _currentTween;

        public void SetNewCamera(CinemachineCamera camera)
        {
            _currentTween?.Kill();
            _currentCamera = camera;
        }

        public void PerformResize(float target, float duration, Ease curve, Action OnComplete)
        {
            if (!_currentCamera) return;

            var startSize = _currentCamera.Lens.OrthographicSize;

            _currentTween = DOTween.To(() => startSize, x =>
                    {
                        startSize = x;
                        _currentCamera.Lens.OrthographicSize = x;
                    },
                    target, duration).SetEase(curve).SetLink(_currentCamera.gameObject)
                .OnComplete(() => OnComplete?.Invoke());
        }

        public void SetSize(float size)
        {
            if (_currentCamera.IsUnityNull()) return;

            _currentTween?.Kill();
            _currentCamera.Lens.OrthographicSize = size;
        }
    }
}