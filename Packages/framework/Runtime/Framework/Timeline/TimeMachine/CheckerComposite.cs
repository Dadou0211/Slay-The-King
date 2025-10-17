using System.Collections.Generic;
using UnityEngine;

namespace Framework.Timeline.TimeMachine
{
    [AddComponentMenu("Framework/Timeline/TimeMachine/CheckerComposite")]
    public class CheckerComposite : Checker, Checker.IValueChangeListener
    {
        private List<Checker> checkers;

        private void Start()
        {
            checkers = new List<Checker>();
            foreach (var oneChecker in GetComponentsInChildren<Checker>())
            {
                if (this == oneChecker)
                    continue;
                checkers.Add(oneChecker);
                oneChecker.AddListener(this);
            }
            UpdateCurrentValue();
        }

        private void OnDestroy()
        {
            foreach (var oneChecker in checkers)
            {
                oneChecker.RemoveListener(this);
            }
        }

        override public bool Check()
        {
            foreach (var oneChecker in checkers)
            {
                if (!oneChecker.Check())
                    return false;
            }
            return true;
        }

        public void OnValueChanged(bool newValue)
        {
            UpdateCurrentValue();
        }

        private void UpdateCurrentValue()
        {
            currentValue = Check();
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/TimeMachine/CheckerComposite", false, 0)]
        public static void CreateCheckerComposite()
        {
            GameObject newObj = new();
            UnityEditor.Selection.activeObject = newObj;
            newObj.transform.position = Vector3.zero;
            newObj.transform.localScale = Vector3.one;
            newObj.transform.rotation = Quaternion.identity;
            newObj.name = "CheckerComposite";
            newObj.AddComponent<CheckerComposite>();
        }
#endif
    }
}