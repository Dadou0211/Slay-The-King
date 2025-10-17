using Framework.Area;
using Framework.Core.Tools;
using Framework.Pool;
using Framework.PropertyAttributes;
using Framework.SerializableDic;
using Framework.Utils;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using static Framework.Area.Area;

namespace Framework.Spawn
{
    [AddComponentMenu("Framework/Spawn/SpawnManager")]
    public class SpawnManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField]
        [RequireInterface(typeof(IPoolManager))]
        private Object _poolManager;
        public IPoolManager PoolManager
        {
            get
            {
                return _poolManager as IPoolManager;
            }
            set
            {
                if (value != null)
                {
                    _poolManager = (Object)value;
                }
            }
        }

        [SerializeField]
        [RequireInterface(typeof(IAreaManager))]
        private Object _areaManager;
        public IAreaManager AreaManager
        {
            get
            {
                return _areaManager as IAreaManager;
            }
            set
            {
                if (value != null)
                {
                    _areaManager = (Object)value;
                }
            }
        }

        [Header("Limits")]
        [SerializeField]
        private SerializableDic<string, int> _limits = new();
        private readonly Dictionary<string, int> _overridedLimits = new();

        [Header("Events")]
        [SerializeField]
        private UnityEvent<GameObject> OnSpawned;


        [Header("Run in editor")]
        [SerializeField]
        private float _durationBeforeDestroyingGizmoVersion = 0.5f;
        [SerializeField]
        private Color _gizmosColor = Color.red;
        [SerializeField]
        private float _gizmosRadius = 0.5f;

        public GameObject Spawn(SpawnRequest request)
        {
            return InternalSpawnAction(request, false);
        }

        public GameObject SpawnTempGizmo(SpawnRequest request)
        {
            return InternalSpawnAction(request, true);
        }

        public void SetLimit(string type, int numberOfMaxIstances)
        {
            _limits[type] = numberOfMaxIstances;
        }

        public void OverrideLimit(string type, int value)
        {
            _overridedLimits[type] = value;
        }

        public int GetLimit(string type)
        {
            if (_overridedLimits.ContainsKey(type))
                return _overridedLimits[type];
            return _limits.ContainsKey(type) ? _limits[type] : -1;
        }

        public void ClearLimits()
        {
            _limits.Clear();
        }

        public void ClearOverridedLimits(List<string> types)
        {
            foreach (var type in types.Where(type => _overridedLimits.ContainsKey(type)))
            {
                _overridedLimits.Remove(type);
            }
        }

        public void ClearOverridedLimits()
        {
            _overridedLimits.Clear();
        }

        public List<string> GetTypeLimits()
        {
            return _limits.Keys.ToList();
        }

        private GameObject InternalSpawnAction(SpawnRequest request, bool gizmoVersion = false)
        {
            if (null == PoolManager)
            {
                Debug.LogError("[SpawnManager] Spawn - PoolManager is null");
                return null;
            }
            if (null == AreaManager)
            {
                Debug.LogError("[SpawnManager] Spawn - AreaManager is null");
                return null;
            }
            int nbOfMaxInstances = GetLimit(request.TypeName);
            if (nbOfMaxInstances >= 0)
            {
                int nbCurrentInstance = PoolManager.GetOutsideThePoolObjectsByType(request.TypeName).Count;
                if (nbCurrentInstance >= nbOfMaxInstances)
                {
                    Debug.Log($"[SpawnManager] Spawn - Can't spawn, the max number of instances ({nbCurrentInstance}/{nbOfMaxInstances}) was reached.");
                    return null;
                }
            }

            Area.Area area = AreaManager.GetArea(request.AreaName);
            if (null == area)
            {
                Debug.LogError($"[SpawnManager] Spawn - no Area of name<{request.AreaName}>");
                return null;
            }

            Location loc = area.GetRandomLocation();

            GameObject gameObject = null;
            Poolable poolable = null;
            if (gizmoVersion)
            {
#if UNITY_EDITOR
                gameObject = new GameObject(request.TypeName + "#GIZMO");
                TempGizmo gizmoVerion = gameObject.AddComponent<TempGizmo>();
                gizmoVerion.DurationBeforeDestroying = _durationBeforeDestroyingGizmoVersion;
                gizmoVerion.GizmosColor = _gizmosColor;
                gizmoVerion.GizmosRadius = _gizmosRadius;
#endif
            }
            else
            {
                poolable = PoolManager.Get(request.TypeName);
                if (null == poolable)
                {
                    Debug.LogError($"[SpawnManager] Spawn - no GameObject of type<{request.TypeName}>");
                }
                else
                {
                    gameObject = poolable.gameObject;
                }
            }

            if (null != gameObject)
            {
                if (null != request.DefaultParent)
                {
                    gameObject.transform.parent = request.DefaultParent;
                }
                else
                {
                    gameObject.transform.parent = area.transform;
                }
                gameObject.transform.SetPositionAndRotation(loc.Position, loc.Rotation);

                // this is not the same timing as being GetFromPool or the poolable's own OnEnable calls
                // at this point, the poolable local context has been set up
                if (poolable != null)
                {
                    poolable.RaiseOnSetUp();
                }

                OnSpawned?.Invoke(gameObject);
            }

            return gameObject;
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Managers/SpawnManager", false, 0)]
        public static GameObject CreateSpawnManager()
        {
            GameObject newObj = CreateGameObject();
            newObj.name = "SpawnManager";
            newObj.AddComponent<SpawnManager>();
            return newObj;
        }

        [UnityEditor.MenuItem("GameObject/Framework/Managers/Spawn+Pool+Area_Manager", false, -1)]
        public static void CreateSpawnPoolAreaManager()
        {
            Object currentSelection = UnityEditor.Selection.activeObject;
            GameObject spawnManager = CreateSpawnManager();
            UnityEditor.Selection.activeObject = currentSelection;
            GameObject poolManager = Pool.PoolManager.CreatePoolManager();
            UnityEditor.Selection.activeObject = currentSelection;
            GameObject areaManager = Area.AreaManager.CreateAreaManager();
            spawnManager.GetComponent<SpawnManager>().AreaManager = areaManager.GetComponent<AreaManager>();
            spawnManager.GetComponent<SpawnManager>().PoolManager = poolManager.GetComponent<PoolManager>();
            UnityEditor.Selection.activeObject = spawnManager;
        }

        private static GameObject CreateGameObject()
        {
            Transform parent = null;
            if (UnityEditor.Selection.activeObject != null && UnityEditor.Selection.activeObject as GameObject)
            {
                parent = ((GameObject)UnityEditor.Selection.activeObject).transform;
            }
            GameObject newObj = new();
            UnityEditor.Selection.activeObject = newObj;
            newObj.transform.parent = parent;
            newObj.transform.localPosition = Vector3.zero;
            return newObj;
        }
#endif
    }
}