using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Toggle Trail", story: "Toggle [Trail] to [Value]", category: "Action", id: "b41db1530fe999c16658c6bd33f9e01c")]
public partial class ToggleTrailAction : Action
{
    [SerializeReference] public BlackboardVariable<TrailRenderer> Trail;
    [SerializeReference] public BlackboardVariable<bool> Value;

    protected override Status OnStart()
    {
        if (Trail.Value == null)
        {
            LogFailure("No trail assigned.");
            return Status.Failure;
        }

        Trail.Value.emitting = Value.Value;

        return Status.Success;
    }
}

