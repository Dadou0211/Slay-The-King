using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

namespace Framework.Timeline.Animator
{
    public class AnimatorBehaviour : PlayableBehaviour
    {
        public string ParameterName { get => _parameterName; set { _parameterName = value; } }
        public AnimatorControllerParameterType ParameterType { get => _parameterType; set { _parameterType = value; } }
        public bool ApplyOnlyOnce { get => _applyOnlyOnce; set { _applyOnlyOnce = value; } }
        public float FloatParameterValue { get => _floatParameterValue; set { _floatParameterValue = value; } }
        public bool BoolParameterValue { get => _boolParameterValue; set { _boolParameterValue = value; } }
        public int IntParameterValue { get => _intParameterValue; set { _intParameterValue = value; } }

        [SerializeField] string _parameterName;
        [SerializeField] AnimatorControllerParameterType _parameterType;
        [SerializeField] bool _applyOnlyOnce;
        [SerializeField] float _floatParameterValue;
        [SerializeField] bool _boolParameterValue;
        [SerializeField] int _intParameterValue;


        private bool _applied;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            _applied = false;
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            if (_applyOnlyOnce && _applied)
                return;

            UnityEngine.Animator animator = (UnityEngine.Animator)playerData;
            if(animator != null)
            {
                ApplyParameter(animator);
            }
        }


        private void ApplyParameter(UnityEngine.Animator animator)
        {
            switch(ParameterType)
            {
                case AnimatorControllerParameterType.Bool:
                    animator.SetBool(_parameterName, _boolParameterValue);
                    break;

                case AnimatorControllerParameterType.Int:
                    animator.SetInteger(_parameterName, _intParameterValue);
                    break;

                case AnimatorControllerParameterType.Trigger:
                    animator.SetTrigger(_parameterName);
                    break;

                case AnimatorControllerParameterType.Float:
                    animator.SetFloat(_parameterName, _floatParameterValue);
                    break;
            }

            _applied = true;
        }
    }
}
