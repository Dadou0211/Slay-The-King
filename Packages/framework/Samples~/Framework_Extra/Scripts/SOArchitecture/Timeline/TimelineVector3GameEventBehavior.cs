#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    public class TimelineVector3GameEventBehavior : PlayableBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        public Vector3GameEvent Event { get => _event; set => _event = value; }
        public Vector3 Vector3Value { get => _vectorValue; set => _vectorValue = value; }

        [SerializeField] Vector3GameEvent _event;
        [SerializeField] Vector3 _vectorValue;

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
                Event.Raise(Vector3Value);
                _eventRaised = true;
            }

        }
#endif
    }
}