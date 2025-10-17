#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    public class TimelineStringGameEventBehavior : PlayableBehaviour
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        public StringGameEvent Event { get => _event; set => _event = value; }
        public string StringValue { get => _stringValue; set => _stringValue = value; }

        [SerializeField] StringGameEvent _event;
        [SerializeField] string _stringValue;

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
                Event.Raise(StringValue);
                _eventRaised = true;
            }

        }
#endif
    }
}