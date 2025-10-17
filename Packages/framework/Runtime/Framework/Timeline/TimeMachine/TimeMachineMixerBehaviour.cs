using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Timeline.TimeMachine
{
	public class TimeMachineMixerBehaviour : PlayableBehaviour
	{
        [SerializeField]
        private Dictionary<string, double> _markerClips;

        public Dictionary<string, double> MarkerClips { get { return _markerClips;  } set { _markerClips = value; } }


        private PlayableDirector _director;

		public override void OnPlayableCreate(Playable playable)
		{
			_director = (playable.GetGraph().GetResolver() as PlayableDirector);
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			int inputCount = playable.GetInputCount();

			for (int i = 0; i < inputCount; i++)
			{
				float inputWeight = playable.GetInputWeight(i);
				ScriptPlayable<TimeMachineBehaviour> inputPlayable = (ScriptPlayable<TimeMachineBehaviour>)playable.GetInput(i);
				TimeMachineBehaviour input = inputPlayable.GetBehaviour();

                if (inputWeight > 0f && !input.ClipExecuted)
                {
                    switch (input.Action)
                    {
                        case TimeMachineBehaviour.TimeMachineAction.Pause:
                            if (input.ConditionMet())
                            {
                                _director.Pause();
                                input.ClipExecuted = true; //this prevents the command to be executed every frame of this clip
                            }
                            break;

                        case TimeMachineBehaviour.TimeMachineAction.JumpToTime:
                        case TimeMachineBehaviour.TimeMachineAction.JumpToMarker:
                            if (input.ConditionMet())
                            {
                                //Rewind
                                if (input.Action == TimeMachineBehaviour.TimeMachineAction.JumpToTime)
                                {
                                    //Jump to time
                                    (playable.GetGraph().GetResolver() as PlayableDirector).time = (double)input.TimeToJumpTo;
                                }
                                else
                                {
                                    //Jump to marker
                                    double t = _markerClips[input.MarkerToJumpTo];
                                    (playable.GetGraph().GetResolver() as PlayableDirector).time = t;
                                }
                                input.ClipExecuted = false; //we want the jump to happen again!
                            }
                            break;

                    }

                }
            }
		}
	}
}