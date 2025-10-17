using UnityEngine;

namespace Framework.Extensions
{
    public class TransformExtensionsWrapper : MonoBehaviour
    {
        [SerializeField]
        private Transform _transform;

        private void Awake()
        {
            if (null == _transform)
            {
                _transform = GetComponent<Transform>();
            }
        }

        public void TranslateX(float x) => _transform.TranslateX(x);
        public void TranslateY(float y) => _transform.TranslateY(y);
        public void TranslateZ(float z) => _transform.TranslateZ(z);
    }
}