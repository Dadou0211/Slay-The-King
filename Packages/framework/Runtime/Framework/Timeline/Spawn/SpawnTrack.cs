using Framework.Spawn;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Framework.Timeline.Spawn
{
	[TrackColor(0.843137f, 0.498039f, 0.160784f)]
	[TrackClipType(typeof(SpawnClipBase))]
	[TrackBindingType(typeof(SpawnManager))]
    [DisplayName("Framework/SpawnTrack")]
    public class SpawnTrack : TrackAsset
	{
        [SerializeField]
        private int _seed = -1;

        private void Awake()
        {
			Debug.Log($"SpawnTrack - Awake ({name})");    
        }

        private void OnEnable()
        {
            Debug.Log($"SpawnTrack - OnEnable ({name})");
        }

        private void OnDisable()
        {
            Debug.Log($"SpawnTrack - OnDisable ({name})");
        }

        private void OnDestroy()
        {
            Debug.Log($"SpawnTrack - OnDestroy ({name})");
        }

        protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
        {             
            var customClip = clip.asset as SpawnClip;
			if (customClip != null)
            {
                Debug.Log($"SpawnTrack - CreatePlayable ({name}/{customClip.DisplayName})");
                customClip.DisplayName = clip.displayName;
				customClip.ClipStart = clip.start;
				customClip.ClipEnd = clip.end;
                if (_seed <= 0)
                {
                    customClip.Seed = _seed;
                } else
                {
                    customClip.Seed = Mathf.Abs(_seed + customClip.DisplayName.GetHashCode());
                }
			}
            return base.CreatePlayable(graph, gameObject, clip);
        }
    }
}