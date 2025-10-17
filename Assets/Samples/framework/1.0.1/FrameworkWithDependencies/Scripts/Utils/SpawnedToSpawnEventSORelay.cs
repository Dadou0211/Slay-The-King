using Framework.Pool;
using UnityEngine;

namespace Framework.WithDependencies.Utils
{
    public class SpawnedToSpawnEventSORelay : MonoBehaviour
    {

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private ScriptableObjectArchitecture.SpawnDataGameEvent _eventToCall;
#endif

        public void RelayEvent(GameObject spawnedObject)
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if (null == _eventToCall)
            {
                return;
            }
            Poolable poolable = spawnedObject.GetComponent<Poolable>();
            if (null == poolable)
            {
                return;
            }
            ScriptableObjectArchitecture.SpawnData spawnData = new();
            spawnData.FullName = poolable.GetFullname();
            spawnData.Position = spawnedObject.transform.position;
            _eventToCall.Raise(spawnData);
#endif
        }
    }
}