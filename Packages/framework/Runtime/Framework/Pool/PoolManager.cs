using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Pool
{
    [AddComponentMenu("Framework/Pool/PoolManager")]
    public class PoolManager : MonoBehaviour, IPoolManager
    {
        [SerializeField]
        private List<Poolable> _prefabs = new();
        private readonly Dictionary<string, Poolable> _cachedPrefabs = new();

        private readonly Dictionary<string, List<Poolable>> _pooledObjects = new();
        private readonly Dictionary<string, int> _maxInstanceId = new();
        private readonly Dictionary<string, List<Poolable>> _outsideThePoolObjects = new();

        public delegate void OnButtonClick();

        public delegate void OnGettingFromPoolAction();
        public event OnGettingFromPoolAction OnGettingFromPool;

        public delegate void OnSendingBackToPoolAction();
        public event OnSendingBackToPoolAction OnSendingBackToPool;

        private void OnEnable()
        {
#if UNITY_EDITOR
            Debug.Log("OnEnable " + gameObject.name);
#endif
            foreach (var pooledObjectsForOneType in _outsideThePoolObjects)
            {
                foreach (var oneOusideThePoolObject in pooledObjectsForOneType.Value)
                {
                    oneOusideThePoolObject.OnPoolEnable(this, false);
                }
            }
            foreach (var pooledObjectsForOneType in _pooledObjects)
            {
                foreach (var onePooledObject in pooledObjectsForOneType.Value)
                {
                    onePooledObject.OnPoolEnable(this, true);
                }
            }
        }

        private void Start()
        {
            UpdatePrefabsCache();
        }

        private void OnDisable()
        {
#if UNITY_EDITOR
            Debug.Log("OnDisable " + gameObject.name);
#endif
            foreach (var pooledObjectsForOneType in _outsideThePoolObjects)
            {
                foreach (var oneOusideThePoolObject in pooledObjectsForOneType.Value)
                {
                    oneOusideThePoolObject.OnPoolDisable(this, false);
                }
            }
            foreach (var pooledObjectsForOneType in _pooledObjects)
            {
                foreach (var onePooledObject in pooledObjectsForOneType.Value)
                {
                    onePooledObject.OnPoolDisable(this, true);
                }
            }
        }

        private void UpdatePrefabsCache()
        {
            _cachedPrefabs.Clear();
            foreach (var onePrefab in _prefabs)
            {
                string instanceType = onePrefab.GetInstanceType();
                if (!_cachedPrefabs.ContainsKey(instanceType))
                {
                    _cachedPrefabs.Add(onePrefab.GetInstanceType(), onePrefab);
                }
            }
        }

        public Poolable GetPrefab(string instanceType)
        {
            if (_cachedPrefabs.ContainsKey(instanceType))
            {
                return _cachedPrefabs[instanceType];
            }
            else
            {
                Debug.LogError($"[PoolManager] GetPrefab - the Poolable {instanceType} doesn't exist.");
                return null;
            }
        }

        public void AddPrefab(Poolable prefab)
        {
            if (null == prefab)
            {
                Debug.LogError($"[PoolManager] AddPrefab - can't add a null Poolable.");
                return;
            }
            _prefabs.Add(prefab);
            UpdatePrefabsCache();
        }

        public void RemovePrefab(string instanceType)
        {
            Poolable prefab = GetPrefab(instanceType);
            RemovePrefab(prefab);
        }

        public void RemovePrefab(Poolable prefab)
        {
            if (null == prefab)
            {
                Debug.LogError($"[PoolManager] RemovePrefab - can't remove a null Poolable.");
                return;
            }
            _prefabs.Remove(prefab);
            UpdatePrefabsCache();
        }

        public Poolable Get(string instanceType)
        {
            List<Poolable> typedPooledObjects = GetPooledObjectsByType(instanceType);
            Poolable pooledObject;
            if (typedPooledObjects.Count == 0)
            {
                Poolable prefab = GetPrefab(instanceType);
                pooledObject = Instantiate<Poolable>(prefab);
                pooledObject.gameObject.name = instanceType;
            } else
            {
                pooledObject = typedPooledObjects.Last();
                typedPooledObjects.Remove(pooledObject);
            }
            ResetTransform(pooledObject);
            UpdateInstanceId(pooledObject);
            GetOutsideThePoolObjectsByType(instanceType).Add(pooledObject);
            pooledObject.OnGettingFromPool?.Invoke();
            pooledObject.gameObject.SetActive(true);
            OnGettingFromPool?.Invoke();
            return pooledObject;
        }

        public void SendBack(Poolable poolable)
        {
            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                StartCoroutine(SendBackAfterFrame(poolable));
            } else
            {
                SendBackToPoolNow(poolable);
            }            
        }

        private IEnumerator SendBackAfterFrame(Poolable poolable)
        {
            yield return new WaitForEndOfFrame();
            if (poolable.PoolManager == null)
            {
                poolable.MarkToSendBackToPoolLater();
                yield break;
            }
            SendBackToPoolNow(poolable);
        }

        private void SendBackToPoolNow(Poolable poolable)
        {
            if(poolable != null)
            {
                string instanceType = poolable.GetInstanceType();
                // Cleanup
                var poolablesForInstance = GetOutsideThePoolObjectsByType(instanceType);
                for (int i = 0; i < poolablesForInstance.Count; i++)
                {
                    if (poolablesForInstance[i] == null)
                        poolablesForInstance.RemoveAt(i--);
                }

                // make sure poolable is deactivated BEFORE changing parent
                // or it could be reactivated for a frame
                poolable.gameObject.SetActive(false);
                ResetTransform(poolable);

                GetOutsideThePoolObjectsByType(instanceType).Remove(poolable);
                var typedObjects = GetPooledObjectsByType(instanceType);
                typedObjects.Add(poolable);

                poolable.OnSendingBackToPool?.Invoke();
                OnSendingBackToPool?.Invoke();
            }          
        }

        public List<string> GetPooledObjectTypes()
        {
            return _pooledObjects.Keys.ToList();
        }

        public List<Poolable> GetPooledObjectsByType(string instanceType)
        {
            if (!_pooledObjects.ContainsKey(instanceType))
            {
                _pooledObjects.Add(instanceType, new List<Poolable>());
            }
            return _pooledObjects[instanceType];
        }

        public List<Poolable> GetOutsideThePoolObjectsByType(string instanceType)
        {
            if (!_outsideThePoolObjects.ContainsKey(instanceType))
            {
                _outsideThePoolObjects.Add(instanceType, new List<Poolable>());
            }
            return _outsideThePoolObjects[instanceType];
        }

        private void ResetTransform(Poolable poolable)
        {
            if(poolable != null)
            {
                poolable.transform.parent = gameObject.transform;
                poolable.transform.localPosition = Vector3.zero;
                poolable.transform.localRotation = Quaternion.identity;
                poolable.transform.localScale = Vector3.one;
            }
        }

        private void UpdateInstanceId(Poolable pooledObject)
        {
            string instanceType = pooledObject.GetInstanceType();
            int instanceId = _maxInstanceId.ContainsKey(instanceType) ? _maxInstanceId[instanceType] : 0;
            instanceId++;
            _maxInstanceId[instanceType] = instanceId;
            pooledObject.SetFullname(instanceType, instanceId, this);
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Managers/PoolManager", false, 0)]
        public static GameObject CreatePoolManager()
        {
            GameObject newObj = CreateGameObject();
            newObj.name = "PoolManager";
            newObj.AddComponent<PoolManager>();
            return newObj;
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