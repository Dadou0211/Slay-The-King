using System.Collections;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.Animator
{
    [TrackColor(1f, 0f, 0f)]
    [TrackClipType(typeof(AnimatorClip))]
    [TrackBindingType(typeof(UnityEngine.Animator))]
    [DisplayName("Framework/Animator")]
    public class AnimatorTrack : TrackAsset
    {

    }
}