using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.Tools.Conditions
{

    public abstract class ConditionChecker : MonoBehaviour
    {
        public UnityEvent OnConditionsFullfilled;
        public UnityEvent OnConditionsFailed;

        [Header("Options")]
        [SerializeField] bool _checkAfterEveryModification = false;

        protected virtual void OnModification ()
        {
            if (_checkAfterEveryModification)
                ExecuteCheck();
        }

        public abstract bool CheckConditions();

        public void ExecuteCheck()
        {
            if(CheckConditions())
                OnConditionsFullfilled?.Invoke();
            else
                OnConditionsFailed?.Invoke();
        }
        
    }
}
