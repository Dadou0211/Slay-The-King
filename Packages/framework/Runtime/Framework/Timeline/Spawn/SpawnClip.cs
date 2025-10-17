using Framework.Tools;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Timeline.Spawn
{
    public class SpawnClip : SpawnClipBase
    {
        [SerializeField]
        private List<string> _types = new();

        [SerializeField]
        private List<string> _areas = new();

        [SerializeField]
        private AmountType _amountType = AmountType.fixedNumber;

        [SerializeField]
        private Vector2 _amountMinMax = new(1f, 1f);

        [SerializeField]
        private SpawnInterval _spawnInterval = SpawnInterval.random;

        private int _seed = -1;
        private Randomizer _randomizer;

        public int Seed
        {
            set
            {
                _seed = value;
                if (_seed <= 0)
                {
                    _randomizer = new Randomizer();
                }
                else
                {
                    _randomizer = new Randomizer(_seed);
                }
            }
            get
            {
                return _seed;
            }
        }

        protected Randomizer Randomizer
        {
            get
            {
                if (null == _randomizer)
                {
                    Seed = _seed;
                }
                return _randomizer;
            }
        }

        public string DisplayName { get; set; }
        public double ClipStart { get; set; }
        public double ClipEnd { get; set; }

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            ScriptPlayable<SpawnBehaviour> playable = ScriptPlayable<SpawnBehaviour>.Create(graph);
            var spawnBehaviour = playable.GetBehaviour();
            spawnBehaviour.DisplayName = DisplayName;
            spawnBehaviour.ClipStart = ClipStart;
            spawnBehaviour.ClipEnd = ClipEnd;
            spawnBehaviour.Types = _types;
            spawnBehaviour.Areas = _areas;
            spawnBehaviour.AmountType = _amountType;
            spawnBehaviour.AmountMinMax = _amountMinMax;
            spawnBehaviour.SpawnInterval = _spawnInterval;
            spawnBehaviour.Randomizer = Randomizer;
            Debug.Log($"[SpawnClip] > CreatePlayable ({DisplayName})");
            return playable;
        }

        public enum AmountType
        {
            fixedNumber,
            numberPerSecond
        }

        public enum SpawnInterval
        {
            random,
            equal
        }
    }

}
