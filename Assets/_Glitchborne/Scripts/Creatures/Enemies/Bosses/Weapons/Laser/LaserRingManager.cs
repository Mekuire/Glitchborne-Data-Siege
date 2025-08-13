using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

namespace Glitchborne
{
    public class LaserRingManager : MonoBehaviour
    {
        [SerializeField] private Laser _laserPrefab;
        [SerializeField] private int _laserCount = 8;
        [SerializeField, Min(0)] private float _showDuration = 0.5f;
        [SerializeField, Min(0)] private float _hideDuration = 0.5f;
        [SerializeField] private float _radius = 3f;
        [SerializeField] private float _rotateAttackAngle = 140f;
        [SerializeField] private float _rotateAttackDuration = 2f;
        [SerializeField] private float _swingAngle = 5f;    // ���� ����������
        [SerializeField] private float _segmentDuration = 0.1f;  // ����� ��� ������� ��������       

        [SerializeField] private Ease _rotateAttackCurve = Ease.OutQuad;
        [SerializeField] private Ease _localRotateAttackCurve = Ease.OutQuad;
        [SerializeField] private Transform _laserParent;

        private List<Laser> _laserList = new();
        private Tween _currentAttackTween;

        private void Start()
        {
            CreateLaserCircle();
        }

        //[Button("Create Lazers")]
        public void CreateLaserCircle()
        {
            for (int i = 0; i < _laserCount; i++)
            {
                float angleInDegrees = i * 360f / _laserCount;
                float radAngle = angleInDegrees * Mathf.Deg2Rad;

                Vector3 offset = new Vector3(Mathf.Cos(radAngle), Mathf.Sin(radAngle), 0) * _radius;
                Vector3 spawnPos = transform.position + offset;

                Laser laser = Instantiate(_laserPrefab, spawnPos, Quaternion.identity, _laserParent);

                Vector3 dirToCenter = (transform.position - spawnPos).normalized;
                float rotationZ = Mathf.Atan2(dirToCenter.y, dirToCenter.x) * Mathf.Rad2Deg - 90f;

                laser.transform.rotation = Quaternion.Euler(0, 0, rotationZ);

                _laserList.Add(laser);
            }
        }

        public void DestroyAllLazers()
        {
            for (int i = _laserParent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(_laserParent.GetChild(i).gameObject);
            }

            _laserList.Clear();
        }

        //[Button("Enable Lazers")]
        public void EnableLasers()
        {
            _laserList.ForEach(laser => laser.Show(_showDuration));
        }

        //[Button("Disable Lazers")]
        public void DisableLasers()
        {
            _laserList.ForEach(laser => laser.Hide(_hideDuration));
        }

        //[Button("Attack")]
        public void RotateAttack()
        {
            PerformRotateAttack().Forget();
        }

        //[Button("Attack Rotation")]
        public void LocalRotateLasersAttack()
        {
            PerformLocalRotateAttack().Forget();
        }

        public async UniTask PerformRotateAttack()
        {
            _currentAttackTween?.Kill(true);

            transform.localRotation = Quaternion.identity;

            EnableLasers();

            await UniTask.WaitForSeconds(_showDuration);

            _currentAttackTween = transform.DOLocalRotate(new Vector3(0, 0, _rotateAttackAngle), _rotateAttackDuration, RotateMode.LocalAxisAdd)
                .SetEase(_rotateAttackCurve);
                
            await _currentAttackTween.WithCancellation(destroyCancellationToken);

            DisableLasers();

            await UniTask.WaitForSeconds(_hideDuration);
        }

        public async UniTask PerformLocalRotateAttack()
        {
            _currentAttackTween?.Kill(true);

            transform.localRotation = Quaternion.identity;

            EnableLasers();

            await UniTask.WaitForSeconds(_showDuration);

            _laserList.ForEach(laser => laser.PerformLocalRotation(_swingAngle, _segmentDuration, _localRotateAttackCurve));

            await UniTask.WaitForSeconds(_segmentDuration * 4f);

            DisableLasers();

            await UniTask.WaitForSeconds(_hideDuration);
        }
    }
}
