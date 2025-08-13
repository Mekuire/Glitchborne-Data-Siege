using System;
using Unity.Behavior;
using Unity.Cinemachine;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Cam Shake", story: "Perform camera shake by [ImpulseSource]", category: "Action", id: "a7d9cd3fd43210c34404e03e2f97ba4b")]
public partial class CamShakeAction : Action
{
    [SerializeReference] public BlackboardVariable<CinemachineImpulseSource> ImpulseSource;
    [SerializeReference] public BlackboardVariable<float> Force;

    protected override Status OnStart()
    {
        if (ImpulseSource.Value == null)
        {
            Debug.LogError("Impulse source not asigned");
            return Status.Failure;
        }

        ImpulseSource.Value.GenerateImpulseWithForce(Force.Value);

        return Status.Success;
    }
}

