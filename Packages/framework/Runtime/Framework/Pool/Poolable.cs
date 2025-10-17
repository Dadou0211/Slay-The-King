using UnityEngine;
using UnityEngine.Events;

namespace Framework.Pool
{
    [AddComponentMenu("Framework/Pool/Poolable")]
    public class Poolable : MonoBehaviour
    {
        private const string SEPARATOR_NAME_TYPE_ID = "#";

        public UnityEvent OnGettingFromPool => _onGettingFromPool;
        public UnityEvent OnSendingBackToPool => _onSendingBackToPool;
        public UnityEvent OnSetUp => _onSetUp; // called after being spawned, enabled, etc..
        public bool AutoSendBackToPoolOnDisable { get { return _autoSendBackToPoolOnDisable; } private set { _autoSendBackToPoolOnDisable = value; } }
        public IPoolManager PoolManager { get; set; }

        [Header("Options")]
        [SerializeField] bool _autoSendBackToPoolOnDisable = true;
        [SerializeField] bool _onlyConsiderSelfDeactivation = false;
        [Header("Events")]
        [UnityEngine.Serialization.FormerlySerializedAs("OnGettingFromPool")]
        [SerializeField] UnityEvent _onGettingFromPool;
        [UnityEngine.Serialization.FormerlySerializedAs("OnSendingBackToPool")]
        [SerializeField] UnityEvent _onSendingBackToPool;
        [SerializeField] UnityEvent _onSetUp;

        private bool _shouldSendBackToPool = false;

        
        private void OnDisable()
        {
            if (AutoSendBackToPoolOnDisable)
            {
                if(_onlyConsiderSelfDeactivation && !gameObject.activeSelf
                    || !_onlyConsiderSelfDeactivation)
                {
                    SendBackToPool();
                }
            }
        }

        public void SetFullname(string instanceType, int instanceId, IPoolManager poolManager)
        {
            PoolManager = poolManager;
            name = instanceType + SEPARATOR_NAME_TYPE_ID + instanceId;
        }

        public string GetFullname()
        {
            return name;
        }

        public string GetInstanceType()
        {
            if (!name.Contains(SEPARATOR_NAME_TYPE_ID))
            {
                return name;
            }
            return name[..name.IndexOf(SEPARATOR_NAME_TYPE_ID)];
        }

        public int GetInstanceId()
        {
            if (int.TryParse(name[name.IndexOf(SEPARATOR_NAME_TYPE_ID)..], out int instanceId)) {
                return instanceId;
            } else {
                return -1;
            }
        }

        public void SendBackToPool()
        {
            if (null != PoolManager)
            {
                PoolManager.SendBack(this);
            }
        }

        public void OnPoolDisable(IPoolManager poolManager, bool currentInsideThePool)
        {
#if UNITY_EDITOR
            if(this != null)
                Debug.Log("OnPoolDisable " + gameObject.name);
#endif
            PoolManager = null;
        }

        public void OnPoolEnable(IPoolManager poolManager, bool currentInsideThePool)
        {
#if UNITY_EDITOR
            Debug.Log("OnPoolEnable " + gameObject.name);
#endif
            PoolManager = poolManager;
            if (_shouldSendBackToPool)
            {
                _shouldSendBackToPool = false;
                SendBackToPool();
            }
        }

        public void RaiseOnSetUp ()
        {
            OnSetUp?.Invoke();
        }

        public void MarkToSendBackToPoolLater()
        {
            _shouldSendBackToPool = true;
        }
    }
}