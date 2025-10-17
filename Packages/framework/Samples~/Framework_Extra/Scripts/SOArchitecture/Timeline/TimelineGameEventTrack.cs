using UnityEngine.Timeline;
using System.ComponentModel;

namespace Framework.VR.WithDependencies.SOArchitecture.Timeline
{
    [TrackColor(1f, 0f, 0f)]
    [TrackClipType(typeof(TimelineGameEventClip))]
    [TrackClipType(typeof(TimelineBoolGameEventClip))]
    [TrackClipType(typeof(TimelineFloatGameEventClip))]
    [TrackClipType(typeof(TimelineIntGameEventClip))]
    [TrackClipType(typeof(TimelineVector3GameEventClip))]
    [TrackClipType(typeof(TimelineVector2GameEventClip))]
    [TrackClipType(typeof(TimelineGameObjectGameEventClip))]
    [TrackClipType(typeof(TimelineStringGameEventClip))]
    [DisplayName("Framework/Game Event Track")]
    public class TimelineGameEventTrack : TrackAsset
    {

    }
}