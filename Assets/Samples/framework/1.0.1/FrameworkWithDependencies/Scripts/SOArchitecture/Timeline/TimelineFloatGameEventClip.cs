#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    [Serializable]
    public class TimelineFloatGameEventClip : PlayableAsset
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] float _floatValue;
        [SerializeField] FloatGameEvent _gameEvent;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<TimelineFloatGameEventBehavior> playable =
                ScriptPlayable<TimelineFloatGameEventBehavior>.Create(graph);
            playable.GetBehaviour().FloatValue = _floatValue;
            playable.GetBehaviour().Event = _gameEvent;

            return playable;
        }
#else
        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            return default(Playable);
        }
#endif
        }
}