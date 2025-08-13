using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Apply Force 2D", story: "Apply force [vector] to [Rigidbody]", category: "Action", id: "c231c5c0f51a2ba1c7dbbbc9f6c2ca62")]
public partial class ApplyForce2DAction : Action
{
    [SerializeReference] public BlackboardVariable<Rigidbody2D> Rigidbody;
    [SerializeReference] public BlackboardVariable<Vector2> Vector;
    [SerializeReference] public BlackboardVariable<float> Force;
    [SerializeReference] public BlackboardVariable<ForceMode2D> ForceMode;

    protected override Status OnStart()
    {
        if (Rigidbody.Value == null)
        {
            LogFailure("No target rigidbody assigned.");
            return Status.Failure;
        }

        Rigidbody.Value.AddForce(Vector.Value * Force.Value, ForceMode.Value);
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

