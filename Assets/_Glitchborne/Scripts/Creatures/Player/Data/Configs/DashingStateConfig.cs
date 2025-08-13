using System;
using UnityEngine;

namespace Glitchborne
{
    [Serializable]
    public class DashingStateConfig
    {
        [field: SerializeField] public float Speed { get; private set; } = 20f;
        [field: SerializeField] public float SmoothTime { get; private set; } = 0.1f;
        [field: SerializeField] public float Duration { get; private set; } = 0.3f;
        [field: SerializeField] public float DashResetTime { get; private set; } = 0.4f;
        [field: SerializeField] public AnimationCurve DashCurve { get; private set; }
        [field: SerializeField] public AudioClip DashClip { get; private set; }

        [Header("Tentacles")]
        [field: SerializeField] public float WaveFrequency { get; private set; } = 4f;
        [field: SerializeField] public float WaveAmplitude { get; private set; } = 30f;
    }
}
