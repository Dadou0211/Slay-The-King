using UnityEngine;
using UnityEngine.Events;

namespace Framework.VR.WithDependencies.SOArchitecture
{
    public abstract class AbstractConditionalEvent : MonoBehaviour
    {
        [SerializeField, HideInInspector]
        private UnityEvent _condValidEventToRelay;

        [SerializeField, HideInInspector]
        private UnityEvent _condInvalidEventToRelay;

        public void OnEvent()
        {
            if (EvaluateCondtion())
            {
                _condValidEventToRelay?.Invoke();
            }
            else
            {
                _condInvalidEventToRelay?.Invoke();
            }
        }

        public abstract bool EvaluateCondtion();
    }
}
