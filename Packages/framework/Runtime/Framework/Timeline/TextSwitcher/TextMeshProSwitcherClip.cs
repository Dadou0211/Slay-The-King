using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.TextSwitcher
{
    [Serializable]
    public class TextMeshProSwitcherClip : PlayableAsset, ITimelineClipAsset
    {
        [SerializeField]
        private TextMeshProSwitcherBehaviour _template = new();

        public ClipCaps clipCaps
        {
            get { return ClipCaps.Blending; }
        }

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<TextMeshProSwitcherBehaviour>.Create(graph, _template);
            return playable;
        }
    }
}