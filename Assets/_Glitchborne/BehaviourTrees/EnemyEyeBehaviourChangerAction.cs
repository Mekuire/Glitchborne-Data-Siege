using Glitchborne;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "EnemyEyeBehaviourChanger", story: "Set [EyeBehaviour] to [Target]", category: "Action", id: "919f6f8da2e722a8712ee12880545736")]
public partial class EnemyEyeBehaviourChangerAction : Action
{
    [SerializeReference] public BlackboardVariable<BossEyeBehaviour> EyeBehaviour;
    [SerializeReference] public BlackboardVariable<EnemyEyeBehaviour> Target;

    protected override Status OnStart()
    {
        if (EyeBehaviour.Value == null)
        {
            LogFailure("No eye behaviour assigned.");
            return Status.Failure;
        }

        EyeBehaviour.Value.ChangeEyeBehaviour(Target.Value);
        return Status.Success;
    }
}

