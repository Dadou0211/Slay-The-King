
using System.ComponentModel;

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.Activation
{
    [TrackColor(0.0f, 0.8f, 0.0f)]
    [TrackClipType(typeof(ObjectActivationClip))]
    [TrackBindingType(typeof(GameObject))]
    [DisplayName("Framework/Activation Track")]
    public class ActivationTrack : TrackAsset
    {
    }
}