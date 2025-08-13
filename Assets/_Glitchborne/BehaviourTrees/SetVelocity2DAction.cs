using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Velocity 2D", story: "Set [Target] `s velocity to [Velocity]", category: "Action", id: "1d3c8e443833e69f48c934f852720692")]
public partial class SetVelocity2DAction : Action
{
    [SerializeReference] public BlackboardVariable<Rigidbody2D> Target;
    [SerializeReference] public BlackboardVariable<Vector2> Velocity;

    protected override Status OnStart()
    {
        if (Target.Value == null)
        {
            LogFailure("No target rigidbody assigned.");
            return Status.Failure;
        }

        Target.Value.linearVelocity = Velocity.Value;
        return Status.Success;
    }
}

