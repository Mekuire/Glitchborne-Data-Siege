using DG.Tweening;
using System;
using UnityEngine;

namespace Glitchborne
{
    [Serializable]
    public class DeathStateConfig
    {
        [field: SerializeField] public float Duration { get; private set; } = 2f;
        [field: SerializeField] public float EyeShakeDuration { get; private set; } = 1f;
        [field: SerializeField] public Ease CameraTransitionCurve { get; private set; }
        [field: SerializeField] public AudioClip DeathDamageClip { get; private set; }
    }
}
