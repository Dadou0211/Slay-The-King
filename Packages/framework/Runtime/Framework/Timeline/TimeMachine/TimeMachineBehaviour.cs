using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Timeline.TimeMachine
{
	[Serializable]
	public class TimeMachineBehaviour : PlayableBehaviour
	{
		[SerializeField]
		private TimeMachineAction _action;
		public TimeMachineAction Action { set { _action = value;  } get { return _action;  } }

		[SerializeField]
		private TimeMachineCondition _condition;
		public TimeMachineCondition Condition { set { _condition = value; } get { return _condition; } }

		[SerializeField]
		private string _markerToJumpTo;
		public string MarkerToJumpTo { set { _markerToJumpTo = value; } get { return _markerToJumpTo; } }

		[SerializeField]
		private string _markerLabel;
		public string MarkerLabel { set { _markerLabel = value; } get { return _markerLabel; } }

		[SerializeField]
		private float _timeToJumpTo;
		public float TimeToJumpTo { set { _timeToJumpTo = value; } get { return _timeToJumpTo; } }

		[SerializeField]
		private Checker _checker;
		public Checker Checker { set { _checker = value; } get { return _checker; } }

		private bool _clipExecuted = false;
		public bool ClipExecuted { set { _clipExecuted = value; } get { return _clipExecuted; } }

		public bool ConditionMet()
		{
            return _condition switch
            {
                TimeMachineCondition.Always => true,
                TimeMachineCondition.CheckerReturnsTrue => _checker.Check(),
                TimeMachineCondition.CheckerReturnsFalse => !_checker.Check(),
                _ => false,
            };
        }

		public enum TimeMachineAction
		{
			Marker,
			JumpToTime,
			JumpToMarker,
			Pause,
		}

		public enum TimeMachineCondition
		{
			Always,
			Never,
			CheckerReturnsTrue,
			CheckerReturnsFalse
		}
	}
}