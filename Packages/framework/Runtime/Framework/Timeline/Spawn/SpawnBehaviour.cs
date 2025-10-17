using Framework.Spawn;
using Framework.Tools;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;


namespace Framework.Timeline.Spawn
{
    public class SpawnBehaviour : SpawnBehaviourBase
    {
        public string DisplayName { get; set; }
        public double ClipStart { get; set; }
        public double ClipEnd { get; set; }
        public SpawnClip.AmountType AmountType { get; set; }
        public Vector2 AmountMinMax { get; set; }
        public SpawnClip.SpawnInterval SpawnInterval { get; set; }
        public Randomizer Randomizer { get; set; }

        [SerializeField]
        private List<string> _types;

        public List<string> Types { get { return _types;  } set { _types = value;  } }

        [SerializeField]
        private List<string> _areas;

        public List<string> Areas { get { return _areas; } set { _areas = value; } }

        private readonly List<float> _spawnTimes = new();
        private readonly List<bool> _toTriggers = new();

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            Debug.Log($"[SpawnBehaviour] > OnBehaviourPlay ({DisplayName})");
            GenerateSpawnTimes(playable);
        }

        public override void OnBehaviourPause(Playable playable, FrameData info)
        {
            Debug.Log($"[SpawnBehaviour] > OnBehaviourPause ({DisplayName})");
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            SpawnManager spawnManager = playerData as SpawnManager;

            if (spawnManager != null)
            {
                UpdateSpawnTimes(info.deltaTime);
                int nbToSpawn = GetNumberToSpawn();
                for (int i = 0; i < nbToSpawn; i++)
                {
                    string type = _types[Randomizer.Range(0, _types.Count)];
                    string area = _areas[Randomizer.Range(0, _areas.Count)];

                    if (Application.isPlaying)
                    {
                        Debug.Log($"[SpawnBehaviour] > ProcessFrame ({DisplayName}) > spawnManager.Spawn({type}, {area})");

                        SpawnRequest request = new SpawnRequest
                        {
                            AreaName = area,
                            TypeName = type
                        };
                        spawnManager.Spawn(request);
                    }
                    else
                    {
                        Debug.Log($"[SpawnBehaviour] > ProcessFrame ({DisplayName}) > spawnManager.SpawnTempGizmo({type}, {area})");
                        SpawnRequest request = new SpawnRequest
                        {
                            AreaName = area,
                            TypeName = type
                        };
                        spawnManager.SpawnTempGizmo(request);
                    }
                }
            }
        }

        private void GenerateSpawnTimes(Playable playable)
        {
            _spawnTimes.Clear();
            _toTriggers.Clear();
            float clipDuration = (float)playable.GetDuration();
            float randomizedAmount = Randomizer.Range(AmountMinMax.x, AmountMinMax.y);
            int nbObjToSpawn = 0;
            switch (AmountType)
            {
                case SpawnClip.AmountType.fixedNumber:
                    nbObjToSpawn = (int)randomizedAmount;
                    break;
                case SpawnClip.AmountType.numberPerSecond:
                    nbObjToSpawn = (int)(clipDuration * randomizedAmount);
                    break;
            }
            switch (SpawnInterval)
            {
                case SpawnClip.SpawnInterval.random:
                    for (int i = 0; i < nbObjToSpawn; i++)
                    {
                        _spawnTimes.Add(Randomizer.Range(0, clipDuration - 0.1f));
                    }
                    break;
                case SpawnClip.SpawnInterval.equal:
                    float time = 0f;
                    float interval = clipDuration / (float)nbObjToSpawn;
                    for (int i = 0; i < nbObjToSpawn; i++)
                    {
                        _spawnTimes.Add(time);
                        time += interval;
                    }
                    break;
            }
            for (int i = 0; i < nbObjToSpawn; i++)
            {
                _toTriggers.Add(false);
            }
        }

        private void UpdateSpawnTimes(float deltaTime)
        {
            for (int i = 0; i < _spawnTimes.Count; i++)
            {
                bool notTriggeredYet = _spawnTimes[i] >= 0;
                _spawnTimes[i] -= deltaTime;
                bool hasToBeTriggered = _spawnTimes[i] < 0;
                if (notTriggeredYet && hasToBeTriggered)
                {
                    _toTriggers[i] = true;
                }
            }
        }

        private int GetNumberToSpawn()
        {
            int nbToSpawn = 0;
            if (_types == null || _types.Count == 0)
            {
                Debug.LogError($"[SpawnBehaviour] > IsRightTimeToSpawn ({DisplayName}) - types is null or empty");
                return nbToSpawn;
            }
            if (_areas == null || _areas.Count == 0)
            {
                Debug.LogError($"[SpawnBehaviour] > IsRightTimeToSpawn ({DisplayName}) - areas is null or empty");
                return nbToSpawn;
            }
            for (int i = 0; i < _toTriggers.Count; i++)
            {
                if (_toTriggers[i])
                {
                    _toTriggers[i] = false;
                    nbToSpawn++;
                }
            }
            return nbToSpawn;
        }
    }

}
