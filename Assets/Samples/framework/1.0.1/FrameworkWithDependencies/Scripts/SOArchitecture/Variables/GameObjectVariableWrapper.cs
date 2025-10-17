#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
using ScriptableObjectArchitecture;
#endif
using UnityEngine;

namespace Framework.VR.WithDependencies.SOArchitecture.Variables
{
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
    public class GameObjectVariableWrapper : AbstractVariableWrapper<GameObject, GameObjectEvent>
    {
    }
#endif
}
