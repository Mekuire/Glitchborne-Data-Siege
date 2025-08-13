using System;
using UnityEngine;

namespace Glitchborne
{
    [Serializable]
    public class HammerWeaponConfig
    {
        [field: SerializeField] public HammerWeapon HammerWeaponPrefab {  get; private set; }
        [field: SerializeField] public Sprite HammerWeaponSprite {  get; private set; }
        [field: SerializeField, Min(0)] public int HammerDamage { get; private set; } = 2;
        [field: SerializeField, Min(0)] public int AdditiveDamageWhenDashing { get; private set; } = 1;
        [field: SerializeField, Min(0)] public int Strength { get; private set; } = 4;
        [field: SerializeField, Min(0f)] public float HammerResetDuration { get; private set; } = 0.3f;
        [field: SerializeField, Min(0f)] public float AngularSpeedToAttack { get; private set; } = 0.3f;
        [field: SerializeField, Min(0f)] public float ImpulseForceMedium { get; private set; } = 20f;
        [field: SerializeField, Min(0f)] public float ImpulseForceLight { get; private set; } = 10f;
        [field: SerializeField, Min(0f)] public float ImpulseForceHard { get; private set; } = 30f;
        [field: SerializeField, Min(0f)] public float FullRecoveryTime { get; private set; } = 2f;
        [field: SerializeField, Min(0f)] public float HealInterval { get; private set; } = 0.3f;
        [field: SerializeField, Min(0f)] public float WaitBeforeHeal { get; private set; } = 1f;
    }
}
