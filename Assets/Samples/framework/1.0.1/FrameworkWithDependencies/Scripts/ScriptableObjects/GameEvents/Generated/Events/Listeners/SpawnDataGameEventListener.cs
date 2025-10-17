using UnityEngine;

namespace ScriptableObjectArchitecture
{
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
	[AddComponentMenu(SOArchitecture_Utility.EVENT_LISTENER_SUBMENU + "SpawnData")]
	public sealed class SpawnDataGameEventListener : BaseGameEventListener<SpawnData, SpawnDataGameEvent, SpawnDataUnityEvent>
	{
	}
#endif
}