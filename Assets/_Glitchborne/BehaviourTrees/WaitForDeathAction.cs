using Glitchborne;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait for Death", story: "Wait [Target] is dead", category: "Action",
    id: "c856d9e0e25b55e23e65f81beac77d8d")]
public partial class WaitForDeathAction : Action
{
    [SerializeReference] public BlackboardVariable<Health> Target;

    private Status _currentStatus;

    protected override Status OnStart()
    {
        if (!Target.Value) return Status.Uninitialized;

        if (Target.Value.IsDead)
        {
            return Status.Success;
        }
        
        Target.Value.OnDead.AddListener(OnTargetDead);

        _currentStatus = Status.Running;

        return _currentStatus;
    }

    protected override Status OnUpdate()
    {
        return _currentStatus;
    }

    protected override void OnEnd()
    {
        Target.Value.OnDead.RemoveListener(OnTargetDead);
    }

    private void OnTargetDead()
    {
        _currentStatus = Status.Success;
    }
}