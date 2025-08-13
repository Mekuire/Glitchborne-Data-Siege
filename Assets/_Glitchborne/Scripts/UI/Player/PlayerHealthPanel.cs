using System;
using System.Collections.Generic;
using UnityEngine;

namespace Glitchborne
{
    public class PlayerHealthPanel : MonoBehaviour
    {
        [SerializeField] private HealthPoint _healthPointPrefab;
        [SerializeField] private Transform _healthPointsContainer;

        private IHealthInfo _healthInfo;

        private readonly List<HealthPoint> _activePoints = new();         // �������� ������
        private readonly Queue<HealthPoint> _inactivePoints = new();      // �������������� ������ � ����

        public void Initialize(IHealthInfo healthInfo)
        {
            if (_healthPointsContainer == null || _healthPointPrefab == null)
            {
                Debug.LogError("PlayerHealth: ��������� ��� ������ �� ���������!", this);
                return;
            }

            foreach (Transform child in _healthPointsContainer)
            {
                if (child.TryGetComponent<HealthPoint>(out var point))
                {
                    _activePoints.Add(point);
                }
            }

            _healthInfo = healthInfo ?? throw new ArgumentNullException(nameof(healthInfo));

            _healthInfo.OnHealthChanged.AddListener(OnHealthChanged);
            _healthInfo.OnDead.AddListener(HideHealth);
            _healthInfo.OnGainFull.AddListener(ShowHealth);

            OnHealthChanged(_healthInfo.CurrentHealth);
        }

        public void ShowHealth()
        {
            gameObject.SetActive(true);
        }

        public void HideHealth()
        {
            gameObject.SetActive(false);
        }

        private void OnHealthChanged(int newAmount)
        {
            int current = _activePoints.Count;

            // ���� ������ ������ ��� ����
            if (current < newAmount)
            {
                int toAdd = newAmount - current;
                for (int i = 0; i < toAdd; i++)
                {
                    var point = GetHealthPoint();
                    point.Show();
                    _activePoints.Add(point);
                }
            }
            // ���� ������ ��� ����
            else if (current > newAmount)
            {
                int toRemove = current - newAmount;
                for (int i = 0; i < toRemove; i++)
                {
                    var point = _activePoints[_activePoints.Count - 1];
                    _activePoints.RemoveAt(_activePoints.Count - 1);
                    point.Hide();
                    _inactivePoints.Enqueue(point);
                }
            }
        }

        private HealthPoint GetHealthPoint()
        {
            if (_inactivePoints.Count > 0)
            {
                return _inactivePoints.Dequeue();
            }

            var newPoint = Instantiate(_healthPointPrefab, _healthPointsContainer);
            return newPoint;
        }

        private void OnDestroy()
        {
            if (_healthInfo != null)
            {
                _healthInfo.OnHealthChanged.RemoveListener(OnHealthChanged);
                _healthInfo.OnDead.RemoveListener(HideHealth);
                _healthInfo.OnGainFull.RemoveListener(ShowHealth);
            }
        }
    }
}
