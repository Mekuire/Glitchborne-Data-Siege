using Cysharp.Threading.Tasks;
using Glitchborne;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "LasersRotateAttack", story: "[Lasers] rotate around", category: "Action", id: "29759b8fc67470120b2e261fec4280ce")]
public partial class LasersRotateAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<LaserRingManager> Lasers;

    private Status _currentStatus;

    protected override Status OnStart()
    {
        if (Lasers.Value == null) return Status.Failure;

        AwaitAttack().Forget();

        _currentStatus = Status.Running;

        return _currentStatus;
    }

    protected override Status OnUpdate()
    {
        return _currentStatus;
    }

    protected override void OnEnd()
    {
    }

    private async UniTaskVoid AwaitAttack()
    {
        await Lasers.Value.PerformRotateAttack();

        _currentStatus = Status.Success;
    }
}

