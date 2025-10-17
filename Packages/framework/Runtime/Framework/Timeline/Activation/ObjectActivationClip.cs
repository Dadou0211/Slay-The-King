
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.Activation
{
    public class ObjectActivationClip : PlayableAsset, ITimelineClipAsset
    {
        [SerializeField]
        private bool _activationStatusToApply;

        [SerializeField]
        private bool _maintainActivationStatus;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<ObjectActivationBehavior> playable = ScriptPlayable<ObjectActivationBehavior>.Create(graph);
            ObjectActivationBehavior objectActivationBehavior = playable.GetBehaviour();
            objectActivationBehavior.ActivationStatusToApply = _activationStatusToApply;
            objectActivationBehavior.MaintainActivationStatus = _maintainActivationStatus;

            return playable;
        }
    }
}
