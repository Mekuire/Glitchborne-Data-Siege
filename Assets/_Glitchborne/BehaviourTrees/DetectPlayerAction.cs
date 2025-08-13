using Glitchborne;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DetectPlayer", story: "[PlayerDetector] detects [Player]", category: "Action", id: "80b9164673a4e996d6bc7482dc8a7b9c")]
public partial class DetectPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<PlayerDetector> PlayerDetector;
    [SerializeReference] public BlackboardVariable<Player> Player;

    protected override Status OnStart()
    {
        if (PlayerDetector.Value == null) return Status.Uninitialized;

        PlayerDetector.Value.OnDetected.AddListener(OnPlayerDetected);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Player.Value == null) return Status.Running;

        return Status.Success;
    }

    protected override void OnEnd()
    {
        PlayerDetector.Value.OnDetected.RemoveListener(OnPlayerDetected);
    }

    private void OnPlayerDetected(Player player)
    {
        Player.Value = player;
    }
}

