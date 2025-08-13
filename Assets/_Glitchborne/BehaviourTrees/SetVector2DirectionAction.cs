using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Vector2 Direction", story: "Set [Vector2] direction to [Target]", category: "Action", id: "0a4decf779067796b3b7f6fd18433c45")]
public partial class SetVector2DirectionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2> Vector2;
    [SerializeReference] public BlackboardVariable<Transform> SelfPosition;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    protected override Status OnStart()
    {
        if (Target.Value == null || SelfPosition.Value == null)
        {
            LogFailure("Variable not assigned");
            return Status.Failure;
        }

        Vector2.Value = (Target.Value.position - SelfPosition.Value.position).normalized;

        return Status.Success;
    }
}

