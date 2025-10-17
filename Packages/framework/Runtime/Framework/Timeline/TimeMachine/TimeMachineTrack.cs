using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.TimeMachine
{
	[TrackColor(0.7366781f, 0.3261246f, 0.8529412f)]
	[TrackClipType(typeof(TimeMachineClip))]
	[DisplayName("Framework/TimeMachineTrack")]
	public class TimeMachineTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			var scriptPlayable = ScriptPlayable<TimeMachineMixerBehaviour>.Create(graph, inputCount);

			TimeMachineMixerBehaviour b = scriptPlayable.GetBehaviour();
			b.MarkerClips = new System.Collections.Generic.Dictionary<string, double>();


			//This foreach will rename clips based on what they do, and collect the markers and put them into a dictionary
			//Since this happens when you enter Preview or Play mode, the object holding the Timeline must be enabled or you won't see any change in names
			foreach (var c in GetClips())
			{
				TimeMachineClip clip = (TimeMachineClip)c.asset;
				string clipName = c.displayName;

				switch (clip.Action)
				{
					case TimeMachineBehaviour.TimeMachineAction.Pause:
						clipName = "||";
						break;

					case TimeMachineBehaviour.TimeMachineAction.Marker:
						clipName = "● " + clip.MarkerLabel.ToString();

						//Insert the marker clip into the Dictionary of markers
						if (!b.MarkerClips.ContainsKey(clip.MarkerLabel)) //happens when you duplicate a clip and it has the same markerLabel
						{
							b.MarkerClips.Add(clip.MarkerLabel, c.start);
						}
						break;

					case TimeMachineBehaviour.TimeMachineAction.JumpToMarker:
						clipName = "↩︎  " + clip.MarkerToJumpTo.ToString();
						break;

					case TimeMachineBehaviour.TimeMachineAction.JumpToTime:
						clipName = "↩ " + clip.TimeToJumpTo.ToString();
						break;
				}

				c.displayName = clipName;
			}

			return scriptPlayable;
		}


	}
}