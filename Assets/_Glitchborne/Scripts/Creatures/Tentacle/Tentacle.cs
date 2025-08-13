using System;
using NaughtyAttributes;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Tentacle : MonoBehaviour
{
    [Header("Base Settings")]
    [SerializeField] private Transform _targetPosition;
    [SerializeField] private Transform _targetDirection;
    [SerializeField] private int _pointsCount = 7;
    [SerializeField] private float _segmentLength = 0.3f;
    [SerializeField] private float _smoothSpeed = 0.2f;
    [SerializeField] private float _trailSpeed = 200f;
    [SerializeField] private bool _enforceMaxLength;
    [SerializeField] private bool _chainMovement;
    [SerializeField, ShowIf("_enforceMaxLength")] private float _segmentMaxLength = 0.5f;

    [Header("Wave Settings")]
    [SerializeField] private bool _waveMovement;
    [SerializeField, ShowIf("_waveMovement")] private bool _resetWaveDirection;
    [SerializeField, ShowIf("_waveMovement")] private Transform _waveDirection;
    [SerializeField, ShowIf("_waveMovement")] private float _waveFrequency = 1.5f;
    [SerializeField, ShowIf("_waveMovement")] private float _waveAmplitude = 0.2f;
    [SerializeField, ShowIf("_waveMovement")] private bool _perlinNoiceWave;
    [SerializeField, ShowIf("_waveMovement"), Range(0f, 1000f)] private float _randomWaveOffset = 0f;

    [Header("Tail Settings")]
    [SerializeField] private bool _usetail;
    [SerializeField, ShowIf("_usetail")] private Transform _tail;
    [SerializeField, ShowIf("_usetail")] private bool _rotateTail;

    [Header("Debug")]
    [SerializeField] private bool _showGizmos;
    [SerializeField, ShowIf("_showGizmos")] private Transform _mainTarget;

    private LineRenderer _lineRenderer;
    private Vector3[] _segments;
    private Vector3[] _segmentsVelocities;

    private float _currentWaveFrequency;
    private float _currentWaveAmplitude;

    private void OnValidate()
    {
        if (_waveMovement == false && _resetWaveDirection)
        {
            if (_waveDirection == null) return;

            _waveDirection.localRotation = Quaternion.identity;
        }
    }

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.positionCount = _pointsCount;

        _segments = new Vector3[_pointsCount];
        _segmentsVelocities = new Vector3[_pointsCount];

        _currentWaveFrequency = _waveFrequency;
        _currentWaveAmplitude = _waveAmplitude;

        if (_targetPosition == null || _targetDirection == null) return;

        for (int i = 0; i < _pointsCount; i++)
        {
            _segments[i] = _targetPosition.position + i * _segmentLength * _targetDirection.right;
        }
    }

    private void OnEnable()
    {
        ResetLinePositions();  
    }

    private void LateUpdate()
    {
        if (_targetPosition == null || _targetDirection == null) return;

        HandleWaveMovement();

        UpdateTentaclePoints();

        if (_enforceMaxLength)
        {
            EnforceMaxLength();
        }

        HandleTail();

        UpdateLineRenderer();
    }

    public void SetWaveFrequency(float frequency)
    {
        _currentWaveFrequency = frequency;
    }

    public void SetWaveAmplitude(float amplitude)
    {
        _currentWaveAmplitude = amplitude;
    }

    public void RestoreDefaultWaveSettings()
    {
        _currentWaveAmplitude = _waveAmplitude;
        _currentWaveFrequency = _waveFrequency;
    }

    private void UpdateTentaclePoints()
    {
        _segments[0] = _targetPosition.position;

        for (int i = 1; i < _pointsCount; i++)
        {
            Vector3 targetPosition;

            if (_chainMovement)
            {
                // Chained position
                targetPosition = _segments[i - 1] + (_segments[i] - _segments[i - 1]).normalized * _segmentLength;
            }
            else
            {
                // Position in target direction
                targetPosition = _segments[i - 1] + _targetDirection.right * _segmentLength;
            }

            UpdatePosition(i, targetPosition);
        }

        void UpdatePosition(int i, Vector2 targetPosition)
        {
            _segments[i] = Vector3.SmoothDamp(
                _segments[i],
                targetPosition,
                 ref _segmentsVelocities[i],
                _smoothSpeed + i / _trailSpeed
            );
        }
    }

    private void HandleWaveMovement()
    {
        if (_waveMovement && _waveDirection != null)
        {
            // ���������� Perlin Noise ��� �������� ���������� �������� ( * 2 - 1 ����������� �� 0/1 � -1/1)
            float noiseValue = Mathf.PerlinNoise(Time.time * _currentWaveFrequency, _randomWaveOffset) * 2f - 1f;
            float waveValue = noiseValue * _currentWaveAmplitude;

            _waveDirection.localRotation = Quaternion.Euler(0f, 0f, waveValue);
        }
    }

    private void HandleTail()
    {
        if (_usetail && _tail != null)
        {
            MoveTail();

            if (_rotateTail)
            {
                RotateTail();
            }
        }
    }

    private void MoveTail()
    {
        _tail.position = _segments[^1];

        Vector2 direction = (_segments[^2] - _segments[^1]).normalized;
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        _tail.rotation = Quaternion.Euler(0f, 0f, -angle);
    }

    private void RotateTail()
    {
        Vector2 direction = (_segments[^2] - _segments[^1]).normalized;
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        _tail.rotation = Quaternion.Euler(0f, 0f, -angle);
    }

    private void EnforceMaxLength()
    {
        for (int i = 1; i < _pointsCount; i++)
        {
            float segmentDistance = Vector3.Distance(_segments[i], _segments[i - 1]);

            if (segmentDistance > _segmentMaxLength)
            {
                _segments[i] = _segments[i - 1] + (_segments[i] - _segments[i - 1]).normalized * _segmentMaxLength;
            }
        }
    }

    private void UpdateLineRenderer()
    {
        _lineRenderer.SetPositions(_segments);
    }

    [Button("Set Direction")]
    private void SetTentacleDirection()
    {
        if (_mainTarget != null && _targetPosition != null && _targetDirection != null)
        {
            Vector2 direction = (_targetPosition.position - _mainTarget.position).normalized;
            _targetDirection.right = direction;
        }
    }
    
    private void ResetLinePositions()
    {
        Vector3 rootPos = _targetPosition.position;
        
        for (int i = 0; i < _segments.Length; i++)
        {
            _segments[i] = rootPos;
            _lineRenderer.SetPosition(i, rootPos);
        }
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        if (_showGizmos && _targetPosition != null && _targetDirection != null)
        {
            Gizmos.DrawLine(_targetPosition.position, _targetPosition.position + _targetDirection.right * 1f);
        }
    }
}
