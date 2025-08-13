using Glitchborne;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Cysharp.Threading.Tasks;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "LasersLocalRotateAttack", story: "[Lasers] local rotate attack", category: "Action", id: "60cf1f7f141879cb134c0272033e2495")]
public partial class LasersLocalRotateAttackAction : Action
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
        await Lasers.Value.PerformLocalRotateAttack();

        _currentStatus = Status.Success;
    }
}

