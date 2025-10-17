#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    public class TimelineGameObjectGameEventBehavior : PlayableBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        public GameObjectGameEvent Event { get => _event; set => _event = value; }
        public GameObject GameObjectValue { get => _goValue; set => _goValue = value; }

        [SerializeField] GameObjectGameEvent _event;
        [SerializeField] GameObject _goValue;

        private bool _eventRaised;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            base.OnBehaviourPlay(playable, info);

            _eventRaised = false;
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);

            if(!_eventRaised && null != Event)
            {
                Event.Raise(GameObjectValue);
                _eventRaised = true;
            }

        }
#endif
    }
}