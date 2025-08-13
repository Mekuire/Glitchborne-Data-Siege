using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Glitchborne
{
    [Serializable]
    public class DamageTakenStateConfig
    {
        [field: SerializeField, Min(0f)] public float Duration { get; private set; }
        [field: SerializeField, Min(0f)] public float Speed { get; private set; }
        [field: SerializeField] public LayerMask EnemyLayer { get; private set; }
        [field: SerializeField] public AudioResource DamagedClips { get; private set; }
    }
}
