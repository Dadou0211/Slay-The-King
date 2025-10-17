using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Events;

namespace Framework.Animations
{
    public class RaiseEventOnAnimationState : StateMachineBehaviour
    {
        public UnityEvent StateEnter;
        public UnityEvent StateExited;

        public UnityEvent StateMachineEnter;
        public UnityEvent StateMachineExited;

        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            StateEnter?.Invoke();
        }

        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            StateExited?.Invoke();
        }

        override public void OnStateMachineEnter(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller)
        {
            StateMachineEnter?.Invoke();
        }

        override public void OnStateMachineExit(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller)
        {
            StateMachineExited?.Invoke();
        }

    }
}
