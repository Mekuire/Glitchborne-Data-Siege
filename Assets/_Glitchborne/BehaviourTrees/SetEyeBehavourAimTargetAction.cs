using Glitchborne;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set EyeBehavour Aim Target", story: "Set [BossEyeBehaviour] target to [Target]", category: "Action", id: "f7abda315815f60173d54a13662c213d")]
public partial class SetEyeBehavourAimTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<BossEyeBehaviour> BossEyeBehaviour;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    protected override Status OnStart()
    {
        if (BossEyeBehaviour.Value == null || Target.Value == null)
        {
            LogFailure("No eye behaviour assigned.");
            return Status.Failure;
        }

        BossEyeBehaviour.Value.SetTarget(Target.Value);

        return Status.Success;
    }
}

