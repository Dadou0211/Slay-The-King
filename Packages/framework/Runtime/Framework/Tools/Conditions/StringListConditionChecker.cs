using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.Conditions
{
    public class StringListConditionChecker : ConditionChecker
    {
        [Header("String Conditions")]
        [SerializeField] List<string> _requiredValues;

        private HashSet<string> _receivedValues = new HashSet<string>();

        public override bool CheckConditions()
        {
            if (_requiredValues.Count > _receivedValues.Count)
                return false;

            int presentConditions = 0;
            for (int i = 0; i< _requiredValues.Count; i++)
            {
                if (_receivedValues.Contains(_requiredValues[i]))
                    presentConditions++;
            }

            return presentConditions == _requiredValues.Count;
        }

        public void SetValue (string value)
        {
            if(!_receivedValues.Contains(value))
            {
                _receivedValues.Add(value);
            }

            OnModification();
        }

        public void RemoveValue (string value)
        {
            if(_receivedValues.Contains(value))
            {
                _receivedValues.Remove(value);
            }

            OnModification();
        }
    }
}