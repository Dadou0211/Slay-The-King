#if IMPORTEDPACKAGE_ULT_EVENTS
using UltEvents;
#endif
using UnityEngine;

namespace Framework.WithDependencies.UltEvents
{
    public class UtlEventUnityEventRelay : MonoBehaviour
    {

#if IMPORTEDPACKAGE_ULT_EVENTS
        [SerializeField]
        private UltEvent OnActionRelay;

        [SerializeField]
        private UltEvent<bool> OnActionBoolRelay;

        [SerializeField]
        private UltEvent<int> OnActionIntRelay;

        [SerializeField]
        private UltEvent<float> OnActionFloatRelay;

        [SerializeField]
        private UltEvent<string> OnActionStringRelay;

        [SerializeField]
        private UltEvent<Object> OnActionObjectRelay;

        [SerializeField]
        private UltEvent<GameObject> OnActionGameObjectRelay;

        [SerializeField]
        private UltEvent<Component> OnActionComponentRelay;

        [SerializeField]
        private UltEvent<Color> OnActionColorRelay;

        [SerializeField]
        private UltEvent<Vector2> OnActionVector2Relay;

        [SerializeField]
        private UltEvent<Vector3> OnActionVector3Relay;

        [SerializeField]
        private UltEvent<Vector4> OnActionVector4Relay;


        public void OnAction()
        {
            OnActionRelay?.Invoke();
        }

        public void OnActionBool(bool value)
        {
            OnActionBoolRelay?.Invoke(value);
        }

        public void OnActionInt(int value)
        {
            OnActionIntRelay?.Invoke(value);
        }

        public void OnActionFloat(float value)
        {
            OnActionFloatRelay?.Invoke(value);
        }

        public void OnActionString(string value)
        {
            OnActionStringRelay?.Invoke(value);
        }

        public void OnActionObject(Object value)
        {
            OnActionObjectRelay?.Invoke(value);
        }

        public void OnActionGameObject(GameObject value)
        {
            OnActionGameObjectRelay?.Invoke(value);
        }

        public void OnActionComponent(Component value)
        {
            OnActionComponentRelay?.Invoke(value);
        }

        public void OnActionColor(Color value)
        {
            OnActionColorRelay?.Invoke(value);
        }

        public void OnActionVector2(Vector2 value)
        {
            OnActionVector2Relay?.Invoke(value);
        }

        public void OnActionVector3(Vector3 value)
        {
            OnActionVector3Relay?.Invoke(value);
        }

        public void OnActionVector4(Vector4 value)
        {
            OnActionVector4Relay?.Invoke(value);
        }
#endif
    }
}