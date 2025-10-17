using Framework.SerializableDic;
using System.Collections.Generic;
using UnityEngine.Playables;
using Framework.Spawn;

namespace Framework.Timeline.Spawn
{
    public class SpawnPopulationLimitBehaviour : SpawnBehaviourBase
    {
        public SerializableDic<string, int> Limits { get; internal set; }
        public bool ResetAtClipEnd { get; internal set; }

        private bool _limitSet = false;
        private SpawnManager _spawnManager;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            _limitSet = false;
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            if (ResetAtClipEnd && _spawnManager != null)
                _spawnManager.ClearOverridedLimits(new List<string>(Limits.Keys));
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (_limitSet)
                return;
            _spawnManager = playerData as SpawnManager;
            foreach (KeyValuePair<string, int> limit in Limits)
            {
                _spawnManager.OverrideLimit(limit.Key, limit.Value);
            }
            _limitSet = true;
        }
    }
}

