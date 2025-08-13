using System;
using UnityEngine;

namespace Glitchborne
{
    [Serializable]
    public class IdlingStateConfig
    {
        [Header("Tentacles")]
        [field: SerializeField] public float WaveFrequency { get; private set; } = 4f;
        [field: SerializeField] public float WaveAmplitude { get; private set; } = 30f;
    }
}
