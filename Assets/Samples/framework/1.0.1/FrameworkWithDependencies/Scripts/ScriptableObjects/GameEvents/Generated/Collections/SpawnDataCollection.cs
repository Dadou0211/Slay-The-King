using UnityEngine;

namespace ScriptableObjectArchitecture
{
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
	[CreateAssetMenu(
	    fileName = "SpawnDataCollection.asset",
	    menuName = SOArchitecture_Utility.COLLECTION_SUBMENU + "Spawn",
	    order = 120)]
	public class SpawnDataCollection : Collection<SpawnData>
	{
	}
#endif
}