using DG.Tweening;
using UnityEngine;

namespace Glitchborne
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _speed = 10f;
        [SerializeField] private float _reflectedSpeed = 13f;
        [SerializeField] private float _maxDistance = 20f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private LayerMask _obstaclesMask;
        [SerializeField] private LayerMask _damageMask;
        [SerializeField] private LayerMask _reflectedDamageMask;

        private Tween _tween;
        private Vector2 _direction;
        private LayerMask _currentDamageMask;
        private ObjectPool<Bullet> _pool;

        public void Fire(Vector2 direction, ObjectPool<Bullet> pool)
        {
            _pool = pool;

            _direction = direction.normalized;
            _currentDamageMask = _damageMask;

            RotateToDirection(_direction);
            
            Shoot((Vector3)_direction * _maxDistance + transform.position, _maxDistance / _speed);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if ((_currentDamageMask & (1 << other.gameObject.layer)) != 0)
            {
                if (other.gameObject.TryGetComponent(out IDamageable damageable))
                {
                    if (damageable is ICreatureDamageable)
                    {
                        damageable.ApplyDamage(_damage, transform.position);

                        _tween?.Kill();
                        _pool.Return(this);
                    }
                    else if (damageable is IWeaponDamageable)
                    {
                        Reflect(other);

                        damageable.ApplyDamage(_damage, transform.position);
                    }
                }
                else
                {
                    Reflect(other);
                }
            }
            else if ((_obstaclesMask & (1 << other.gameObject.layer)) != 0)
            {
                _tween?.Kill();
                _pool.Return(this);
            }
        }

        private void Shoot(Vector3 endValue, float duration)
        {
            _tween?.Kill();

            _tween = transform.DOMove(endValue, duration)
                .SetEase(Ease.Linear)
                .OnComplete(() => _pool.Return(this))
                .SetLink(gameObject);
        }
        
        private void Reflect(Collider2D collision)
        {
            Vector2 reflectedDirection = GetReflectVector(collision);
            
            _currentDamageMask = _reflectedDamageMask;

            RotateToDirection(reflectedDirection);
            
            Shoot((Vector3)reflectedDirection * _maxDistance + transform.position, _maxDistance / _reflectedSpeed);
        }

        private Vector2 GetReflectVector(Collider2D collision)
        {
            Vector2 position = transform.position;
            
            Vector2 contactPoint = collision.ClosestPoint(position);
            
            if (position != contactPoint)
            {
                return (position - contactPoint).normalized;
            }
            
            return -_direction;
        }

        private void RotateToDirection(Vector2 direction)
        {
            float rotZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, rotZ + 90f);
        }
    }
}