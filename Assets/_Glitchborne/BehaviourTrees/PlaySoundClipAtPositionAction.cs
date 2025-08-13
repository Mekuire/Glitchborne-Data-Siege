using System;
using Glitchborne.Audio;
using Heroicsolo.DI;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Audio;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Play SoundClip at Position", story: "Play [SoundClip] at [Position]", category: "Action", id: "40cdc6cb6a5b1c13533b5d69c9b6906a")]
public partial class PlaySoundClipAtPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<AudioResource> SoundClip;
    [SerializeReference] public BlackboardVariable<Transform> Position;

    [Inject] private ISoundsManager _soundsManager;
    
    protected override Status OnStart()
    {
        if (_soundsManager == null)
        {
            InjectionManager.InjectTo(this);
        }
        
        _soundsManager?.PlayClip(SoundClip.Value, parent: Position.Value);
        
        return Status.Success;
    }
}

