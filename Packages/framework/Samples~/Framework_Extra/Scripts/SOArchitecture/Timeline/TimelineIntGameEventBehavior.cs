#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    public class TimelineIntGameEventBehavior : PlayableBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        public IntGameEvent Event { get => _event; set => _event = value; }
        public int IntValue { get => _intValue; set => _intValue = value; }

        [SerializeField] IntGameEvent _event;
        [SerializeField] int _intValue;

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
                Event.Raise(IntValue);
                _eventRaised = true;
            }

        }
#endif
    }
}