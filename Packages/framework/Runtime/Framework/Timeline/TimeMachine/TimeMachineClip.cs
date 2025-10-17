using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.TimeMachine
{
    [Serializable]
    public class TimeMachineClip : PlayableAsset, ITimelineClipAsset
    {
        private readonly TimeMachineBehaviour _template = new();

        [SerializeField]
        private TimeMachineBehaviour.TimeMachineAction _action;
        public TimeMachineBehaviour.TimeMachineAction Action => _action;

        [SerializeField]
        private TimeMachineBehaviour.TimeMachineCondition _condition;

        [SerializeField]
        private string _markerToJumpTo = "";
        public string MarkerToJumpTo => _markerToJumpTo;

        [SerializeField]
        private string _markerLabel = "";
        public string MarkerLabel => _markerLabel;

        [SerializeField]
        private float _timeToJumpTo = 0f;
        public float TimeToJumpTo => _timeToJumpTo;

        [SerializeField]
        private ExposedReference<Checker> _checker;

        public ClipCaps clipCaps
        {
            get { return ClipCaps.None; }
        }

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<TimeMachineBehaviour>.Create(graph, _template);
            TimeMachineBehaviour clone = playable.GetBehaviour();
            clone.Checker = _checker.Resolve(graph.GetResolver());
            clone.MarkerToJumpTo = _markerToJumpTo;
            clone.Action = _action;
            clone.Condition = _condition;
            clone.MarkerLabel = _markerLabel;
            clone.TimeToJumpTo = _timeToJumpTo;

            return playable;
        }
    }
}