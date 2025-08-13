using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace Glitchborne
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class Laser : MonoBehaviour
    {
        [SerializeField, Min(0)] private int _damage = 1;
        [SerializeField, Min(0)] private float _damageInterval = 0.2f;
        [SerializeField, Min(0f)] private float _maxLength = 30f;

        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private Transform _laserTip;

        private SpriteRenderer _spriteRenderer;
        private Tween _visibilityTween;
        private Tween _swingTween;
        private float _baseWidth;
        private bool _canShootRay = false;
        private Vector3 _initialEuler;
        private MinimalTimer _timer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _baseWidth = _spriteRenderer.size.x;
            _timer = MinimalTimer.Start(0);
            if (_laserTip != null) _laserTip.gameObject.SetActive(false);

            gameObject.SetActive(false);
        }

        private void Update()
        {
            Vector2 origin = transform.position;
            Vector2 dir = -transform.up;

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, _maxLength, _layerMask);
            Debug.DrawLine(origin, origin + dir * _maxLength, Color.yellow);

            float length = hit.collider != null ? hit.distance : _maxLength;
            _spriteRenderer.size = new Vector2(_baseWidth, length);

            if (hit.collider != null)
            {
                if (!_laserTip.gameObject.activeSelf)
                {
                    _laserTip.gameObject.SetActive(true);
                }

                _laserTip.position = hit.point;

                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                _laserTip.rotation = Quaternion.Euler(0, 0, angle + 90f);

                if (_canShootRay == false) return;

                if (hit.collider.TryGetComponent<IDamageable>(out var d))
                {
                    if (_timer.IsCompleted)
                    {
                        d.ApplyDamage(_damage, hit.point);

                        _timer = MinimalTimer.Start(_damageInterval);
                    }
                }
            }
            else
            {
                if (_laserTip.gameObject.activeSelf)
                {
                    _laserTip.gameObject.SetActive(false);
                }
            }
        }

        public void Show(float duration)
        {
            _visibilityTween?.Kill(true);
            _visibilityTween = transform.DOScaleX(1f, duration).SetEase(Ease.OutQuad)
                .OnStart(() => gameObject.SetActive(true))
                .OnComplete(() => _canShootRay = true)
                .SetLink(gameObject);
        }

        public void Hide(float duration)
        {
            _visibilityTween?.Kill(true);
            _visibilityTween = transform.DOScaleX(0f, duration).SetEase(Ease.OutQuad)
                .OnStart(() => _canShootRay = false)
                .OnComplete(() => gameObject.SetActive(false))
                .SetLink(gameObject);
        }

        public void PerformLocalRotation(float swingAngle, float segmentDuration, Ease curve)
        {
            _swingTween?.Kill(true);

            _initialEuler = transform.localEulerAngles;

            // Собираем sequence: вправо → влево → обратно
            _swingTween = DOTween.Sequence()
                // 1) к +swingAngle
                .Append(transform.DOLocalRotate(
                    _initialEuler + new Vector3(0, 0, swingAngle),
                    segmentDuration
                )).SetEase(curve)
                // 2) к –swingAngle
                .Append(transform.DOLocalRotate(
                    _initialEuler + new Vector3(0, 0, -swingAngle),
                    segmentDuration * 2f  // возможно чуть дольше, чтобы пройти от + до – 
                )).SetEase(curve)
                // 3) назад в 0
                .Append(transform.DOLocalRotate(
                    _initialEuler,
                    segmentDuration
                )).SetEase(curve)
                .SetLink(gameObject);
        }
    }
}
