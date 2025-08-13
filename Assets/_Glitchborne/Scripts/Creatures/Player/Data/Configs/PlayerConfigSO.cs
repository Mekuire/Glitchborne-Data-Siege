using UnityEngine;

namespace Glitchborne
{
    [CreateAssetMenu(fileName = "PlayerConfigSO", menuName = "SO/PlayerConfigSO")]
    public class PlayerConfigSO : ScriptableObject
    {
        [field: SerializeField, Min(1)] public int MaxHealth { get; private set; } = 8;
        [field: SerializeField] public float SmoothSpeed { get; private set; } = 0.1f;
        [field: SerializeField, Min(1f)] public float DefaultCameraOrthoSize { get; private set; } = 8f;
        [field: SerializeField] public float DamagedImpulseForce { get; private set; } = 10f;
        [field: Space()]
        [field: SerializeField] public IdlingStateConfig IdlingStateConfig { get; private set; }
        [field: Space()]
        [field: SerializeField] public MovingStateConfig MovingStateConfig { get; private set; }
        [field: Space()]
        [field: SerializeField] public DashingStateConfig DashingStateConfig { get; private set; }
        [field: Space()]
        [field: SerializeField] public DamageTakenStateConfig DamageTakenConfig { get; private set; }
        [field: Space()]
        [field: SerializeField] public DeathStateConfig DeathStateConfig { get; private set; }
        [field: Space()]
        [field: SerializeField] public EyeMovementConfig EyeMovementConfig { get; private set; }
        [field: Space()]
        [field: SerializeField] public HammerWeaponConfig WeaponsConfig { get; private set; }

    }
}
