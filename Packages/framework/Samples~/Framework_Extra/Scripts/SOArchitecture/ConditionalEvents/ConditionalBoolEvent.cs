using UnityEngine;
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif

namespace Framework.VR.WithDependencies.SOArchitecture
{
    public class ConditionalBoolEvent : AbstractConditionalEvent
    {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
        [SerializeField]
        private BoolVariable _boolCondition;
#endif

        public override bool EvaluateCondtion()
        {
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
            return _boolCondition.Value;
#else
            Debug.LogWarning("Trying to use ConditionalBoolEvent without SOA imported, result will always be true. " +
                "\nConsider adding ScriptableObjectArchitecture package to your project.");
            return true;
#endif
        }
    }
}