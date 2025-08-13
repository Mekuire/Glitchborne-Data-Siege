using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Increment Variable", story: "Increment [Variable]", category: "Action", id: "00341cf298637aa2d61e19c32f7b6338")]
public partial class IncrementVariableAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Variable;

    protected override Status OnStart()
    {
        Variable.Value += 1;

        return Status.Success;
    }
}

