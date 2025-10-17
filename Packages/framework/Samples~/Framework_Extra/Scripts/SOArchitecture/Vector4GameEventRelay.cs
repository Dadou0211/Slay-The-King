using UnityEngine;
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif

namespace Framework.VR.WithDependencies.SOArchitecture
{

    public class Vector4GameEventRelay : MonoBehaviour
    {
        [Header("Option 1")]
        [SerializeField] Vector4 _v4ToRelay = Vector4.zero;

        [Header("Option 2")]
        [SerializeField] Transform _referenceTransform;
        [SerializeField] float _w = 5;

        [Header("Settings")]
        [SerializeField] bool _useReferenceWorldPosition = true;

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private Vector4GameEvent _event;
#endif

        public void Raise()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            if(_event != null)
            {
                if (_referenceTransform != null)
                {
                    Vector3 v3 = _useReferenceWorldPosition ? _referenceTransform.position : _referenceTransform.localPosition;
                    Vector4 v4 = new(v3.x, v3.y, v3.z, _w);
                    _event.Raise(v4);
                }
                else
                    _event.Raise(_v4ToRelay);
            }
#endif
        }
    }
}