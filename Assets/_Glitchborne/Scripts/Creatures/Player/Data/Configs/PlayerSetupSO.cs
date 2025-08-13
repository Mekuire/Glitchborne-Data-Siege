using Unity.Cinemachine;
using UnityEngine;

namespace Glitchborne
{
    [CreateAssetMenu(fileName = "PlayerSetupSO", menuName = "SO/PlayerSetupSO")]
    public class PlayerSetupSO : ScriptableObject
    {
        [field: SerializeField] public Player PlayerPrefab { get; private set; }
        [field: SerializeField] public GameplayCanvas GameplayCanvasPrefab { get; private set; }
        [field: SerializeField] public CinemachineBrain CameraBrainPrefab { get; private set; }
    }
}
