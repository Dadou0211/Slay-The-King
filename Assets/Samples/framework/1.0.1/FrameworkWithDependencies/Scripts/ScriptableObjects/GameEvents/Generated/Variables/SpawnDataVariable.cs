using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
	[System.Serializable]
	public class SpawnDataEvent : UnityEvent<SpawnData> { }

	[CreateAssetMenu(
	    fileName = "SpawnDataVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "Spawn",
	    order = 120)]
	public class SpawnDataVariable : BaseVariable<SpawnData, SpawnDataEvent>
	{
	}
#endif
}