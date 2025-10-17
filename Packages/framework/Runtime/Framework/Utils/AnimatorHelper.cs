using UnityEngine;

namespace Framework.Utils
{
    public class AnimatorHelper : MonoBehaviour
    {

        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private string _key = string.Empty;

        private void Awake()
        {
            if (null == _animator)
            {
                _animator = GetComponent<Animator>();
            }
        }

        public void SetInteger(int value)
        {
            _animator.SetInteger(_key, value);
        }

        public void SetFloat(float value)
        {
            _animator.SetFloat(_key, value);
        }

        public void SetBool(bool value)
        {
            _animator.SetBool(_key, value);
        }

        public void SetTrigger()
        {
            _animator.SetTrigger(_key);
        }
    }
}