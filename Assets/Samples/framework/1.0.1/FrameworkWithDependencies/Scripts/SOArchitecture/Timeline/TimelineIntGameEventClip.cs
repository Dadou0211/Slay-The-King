#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    [Serializable]
    public class TimelineIntGameEventClip : PlayableAsset
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] int _intValue;
        [SerializeField] IntGameEvent _gameEvent;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<TimelineIntGameEventBehavior> playable =
                ScriptPlayable<TimelineIntGameEventBehavior>.Create(graph);
            playable.GetBehaviour().IntValue = _intValue;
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