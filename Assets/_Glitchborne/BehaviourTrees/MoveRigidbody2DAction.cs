using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using DG.Tweening;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Move Rigidbody2D", story: "Move [Target] to [Position]", category: "Action", id: "c15b740ae12775f6ac12ee0a62700a0d")]
public partial class MoveRigidbody2DAction : Action
{
    [SerializeReference] public BlackboardVariable<Rigidbody2D> Target;
    [SerializeReference] public BlackboardVariable<Transform> Position;
    [SerializeReference] public BlackboardVariable<float> Duration;
    [SerializeReference] public BlackboardVariable<Ease> Curve;

    private Tween _tween;

    protected override Status OnStart()
    {
        if (!Target.Value)
        {
            LogFailure("No target rigidbody assigned.");
            return Status.Failure;
        }

        _tween?.Kill();

        _tween = Target.Value.DOMove(Position.Value.position, Duration.Value)
            .SetEase(Curve)
            .SetLink(GameObject)
            .SetAutoKill(false);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return _tween.IsComplete() ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
        _tween?.Kill();
    }
}

