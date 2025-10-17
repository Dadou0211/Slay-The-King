#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    [Serializable]
    public class TimelineGameObjectGameEventClip : PlayableAsset
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] ExposedReference<GameObject> _gameObjectValue;
        [SerializeField] GameObjectGameEvent _gameEvent;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<TimelineGameObjectGameEventBehavior> playable =
                ScriptPlayable<TimelineGameObjectGameEventBehavior>.Create(graph);
            playable.GetBehaviour().GameObjectValue = _gameObjectValue.Resolve(graph.GetResolver());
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