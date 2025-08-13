using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using Glitchborne.Audio;
using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne
{
    public class BulletsHail : MonoBehaviour
    {
        [SerializeField] private Bullet _bulletPrefab;
        [SerializeField] private int _poolSize = 20;
        [SerializeField] private float _gap = 4;
        [SerializeField] private float _asideOffset = 4;
        [SerializeField] private float _duration = 6f;
        [SerializeField] private float _baseInterval = 0.2f;
        [SerializeField] private AnimationCurve _bulletsAmountCurve;
        [SerializeField] private AudioResource _bulletShootClips;
        [SerializeField] private float _delayBetweenShotClips = 0.2f;
        [Inject] private ISoundsManager _soundsManager;
        
        private ObjectPool<Bullet> _pool;
        private Vector3 _startPosition;
        private Transform _startPoint;
        private Vector2 _shootDirection;
        private CancellationTokenSource _cts;
        private MinimalTimer _timer;
        
        private void Awake()
        {
            InjectionManager.InjectTo(this);
            _timer = MinimalTimer.Start(0f);
        }

        private void OnDestroy()
        {
            StopBulletHail();
        }

        public void SetBulletHail(Transform startPoint, float gap)
        {
            _pool ??= new ObjectPool<Bullet>(_bulletPrefab, _poolSize);

            _startPosition = startPoint.position - startPoint.up * _asideOffset;
            _startPoint = startPoint;

            _shootDirection = startPoint.up;
            _gap = gap;
        }

        public void StartBulletHail()
        {
            if (_cts is { IsCancellationRequested: false }) return;

            _cts = new CancellationTokenSource();
            HailLoopAsync(_cts.Token).Forget();
        }

        public void StopBulletHail()
        {
            if (_cts == null) return;
            
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }

        private async UniTaskVoid HailLoopAsync(CancellationToken token)
        {
            float elapsed = 0f;
            try
            {
                while (elapsed < _duration && !token.IsCancellationRequested)
                {
                    SpawnBullet();

                    await UniTask.Delay(
                        TimeSpan.FromSeconds
                        (_baseInterval * (1f - _bulletsAmountCurve.Evaluate(elapsed / _duration))),
                        cancellationToken: token);

                    elapsed += _baseInterval;
                }
            }
            catch (OperationCanceledException) { }
            finally { _cts = null; }
        }

        private void SpawnBullet()
        {
            var bullet = _pool.Get();
            bullet.transform.position = _startPosition + (_gap * UnityEngine.Random.Range(-1f, 1f) * _startPoint.right);

            bullet.Fire(_shootDirection, _pool);

            if (_timer.IsCompleted)
            {
                _soundsManager.PlayClip(_bulletShootClips, parent: bullet.transform);
                _timer = MinimalTimer.Start(_delayBetweenShotClips);
            }
        }

        // private void OnDrawGizmosSelected()
        // {
        //     Gizmos.color = Color.green;
        //     Gizmos.DrawLine(transform.position, transform.position + transform.right * _gap);
        //     Gizmos.DrawLine(transform.position, transform.position + transform.right * -_gap);
        // }
    }
}
