using UnityEngine;

namespace ScriptableObjectArchitecture
{
#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
	[System.Serializable]
	public sealed class SpawnDataReference : BaseReference<SpawnData, SpawnDataVariable>
	{
	    public SpawnDataReference() : base() { }
	    public SpawnDataReference(SpawnData value) : base(value) { }
	}
#endif
}