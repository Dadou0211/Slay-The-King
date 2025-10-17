using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
	[System.Serializable]
	public sealed class SpawnDataUnityEvent : UnityEvent<SpawnData>
	{
	}
#endif
}