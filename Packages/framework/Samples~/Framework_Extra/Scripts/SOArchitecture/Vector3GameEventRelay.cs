using UnityEngine;
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif

namespace Framework.VR.WithDependencies.SOArchitecture
{

    public class Vector3GameEventRelay : MonoBehaviour
    {
        [SerializeField] Vector3 _v3ToRelay = Vector3.zero;
        [SerializeField] Transform _referenceTransform;

        [Header("Settings")]
        [SerializeField] bool _useReferenceWorldPosition = true;

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private Vector3GameEvent _event;
#endif

        public void Raise()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if(_event != null)
            {
                if (_referenceTransform != null)
                {
                    _event.Raise(_useReferenceWorldPosition ? _referenceTransform.position : _referenceTransform.localPosition);
                }
                else
                    _event.Raise(_v3ToRelay);
            }
            
#endif
        }
    }
}