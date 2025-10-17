#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    [Serializable]
    public class TimelineVector3GameEventClip : PlayableAsset
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] Vector3 _vector3Value;
        [SerializeField] Vector3GameEvent _gameEvent;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<TimelineVector3GameEventBehavior> playable =
                ScriptPlayable<TimelineVector3GameEventBehavior>.Create(graph);
            playable.GetBehaviour().Vector3Value = _vector3Value;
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