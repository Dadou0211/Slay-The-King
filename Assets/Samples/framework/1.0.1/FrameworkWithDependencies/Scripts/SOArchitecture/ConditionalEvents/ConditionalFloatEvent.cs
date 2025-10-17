using System;
using UnityEngine;
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif

namespace Framework.VR.WithDependencies.SOArchitecture
{
    public class ConditionalFloatEvent : AbstractConditionalEvent
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField] private FloatVariable _floatVariable;
#endif

        [SerializeField] private FloatCondition _condition;
        [SerializeField] private float _valueToCompare;

        [Serializable]
        public enum FloatCondition
        {
            LessThan,
            LessOrEqualThan,
            MoreThan,
            MoreOrEqualThan
        }

        public override bool EvaluateCondtion()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            switch (_condition)
            {
                case FloatCondition.LessThan:
                    return _floatVariable.Value < _valueToCompare;
                case FloatCondition.LessOrEqualThan:
                    return _floatVariable.Value <= _valueToCompare;
                case FloatCondition.MoreThan:
                    return _floatVariable.Value > _valueToCompare;
                case FloatCondition.MoreOrEqualThan:
                    return _floatVariable.Value >= _valueToCompare;
                default:
                    return true;
            }
#else
            Debug.LogWarning("Trying to use ConditionalFloatEvent without SOA imported, result will always be true. " +
                "\nConsider adding ScriptableObjectArchitecture package to your project.");
            return true;
#endif
        }
    }
}