using UnityEngine;

namespace Framework.Register
{
    [AddComponentMenu("Framework/Register/AutoRegister")]
    public class AutoRegister : MonoBehaviour
    {
        [SerializeField]
        private Register _register;

        private void Awake()
        {
            if (null == _register)
            {
                _register = FindObjectOfType<Register>();
            }
            if (null == _register)
            {
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (null != _register)
            {
                _register.Add(gameObject);
            }
        }

        private void OnDisable()
        {
            if (null != _register)
            {
                _register.Remove(gameObject);
            }
        }
    }
}