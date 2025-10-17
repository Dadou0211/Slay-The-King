using UnityEngine;
using UnityEngine.Playables;
using Framework.SerializableDic;
using UnityEngine.Timeline;

namespace Framework.Timeline.Spawn
{
    public class SpawnPopulationLimitClip : SpawnClipBase, ITimelineClipAsset
    {
        [SerializeField]
        private SerializableDic<string, int> _limits;

        [SerializeField]
        private bool _resetAtClipEnd;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<SpawnPopulationLimitBehaviour> playable = ScriptPlayable<SpawnPopulationLimitBehaviour>.Create(graph);
            SpawnPopulationLimitBehaviour populationLimitBehaviour = playable.GetBehaviour();
            populationLimitBehaviour.Limits = _limits;
            populationLimitBehaviour.ResetAtClipEnd = _resetAtClipEnd;
            return playable;
        }
    }
}
