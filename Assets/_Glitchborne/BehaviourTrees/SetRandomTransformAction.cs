using Glitchborne.Extensions;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Random Transform", story: "Set random [Target] from [Transforms]", category: "Action", id: "f77ccd966d2aca33b9bce93c40c1b3f1")]
public partial class SetRandomTransformAction : Action
{
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Transforms;

    protected override Status OnStart()
    {
        if (Transforms.Value == null)
        {
            LogFailure("No eye behaviour assigned.");
            return Status.Failure;
        }

        Target.Value = Transforms.Value.GetRandomElement().transform;

        return Status.Success;
    }
}

