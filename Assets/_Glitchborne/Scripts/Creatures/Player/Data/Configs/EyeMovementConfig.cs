using DG.Tweening;
using System;
using UnityEngine;

namespace Glitchborne
{
    [Serializable]
    public class EyeMovementConfig
    {
        [field: SerializeField, Min(0f)] public float MaxRadius { get; private set; } = 0.7f;
        [field: SerializeField, Min(0f)] public float Duration { get; private set; } = 0.5f;
        [field: SerializeField, Min(0f)] public float AllignToDirectionDuration { get; private set; } = 0.2f;
        [field: SerializeField, Min(0f)] public float PauseBetweenRandom { get; private set; } = 0.4f;
        [field: SerializeField] public Ease RandomPointsCurve { get; private set; } = Ease.InOutSine;
        [field: SerializeField] public Ease AllignToDirectionCurve { get; private set; } = Ease.OutQuad;
        [field: SerializeField] public Ease ShakeCurve { get; private set; } = Ease.InOutElastic;
    }
}
