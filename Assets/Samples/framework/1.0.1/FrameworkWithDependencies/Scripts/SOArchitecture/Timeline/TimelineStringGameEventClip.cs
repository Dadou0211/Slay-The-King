#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    [Serializable]
    public class TimelineStringGameEventClip : PlayableAsset
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] String _stringValue;
        [SerializeField] StringGameEvent _gameEvent;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<TimelineStringGameEventBehavior> playable =
                ScriptPlayable<TimelineStringGameEventBehavior>.Create(graph);
            playable.GetBehaviour().StringValue = _stringValue;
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