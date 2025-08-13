using System;
using UnityEngine;

namespace Glitchborne
{
    [Serializable]
    public class MovingStateConfig
    {
        [field: SerializeField] public float Speed { get; private set; } = 20f;
        [Header("Tentacles")]
        [field: SerializeField] public float WaveFrequency { get; private set; } = 4f;
        [field: SerializeField] public float WaveAmplitude { get; private set; } = 30f;
    }
}
