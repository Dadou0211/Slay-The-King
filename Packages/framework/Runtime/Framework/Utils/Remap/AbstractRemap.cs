using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Remap
{
    public abstract class AbstractRemap<T> : MonoBehaviour
    {
        [SerializeField]
        protected T fromMin;
        [SerializeField]
        protected T fromMax;
        [SerializeField]
        protected T toMin;
        [SerializeField]
        protected T toMax;

        public UnityEvent<T> OnRemap;

        public abstract T Remap(T value);
    }
}