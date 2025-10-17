#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    public class TimelineFloatGameEventBehavior : PlayableBehaviour
    {
 #if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        public FloatGameEvent Event { get => _event; set => _event = value; }
        public float FloatValue { get => _floatValue; set => _floatValue = value; }

        [SerializeField] FloatGameEvent _event;
        [SerializeField] float _floatValue;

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
                Event.Raise(FloatValue);
                _eventRaised = true;
            }

        }
#endif
    }
}