using UnityEngine;

namespace ScriptableObjectArchitecture
{

#if IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE
	[System.Serializable]
	[CreateAssetMenu(
	    fileName = "SpawnDataGameEvent.asset",
	    menuName = SOArchitecture_Utility.GAME_EVENT + "Spawn",
	    order = 120)]
	public sealed class SpawnDataGameEvent : GameEventBase<SpawnData>
	{
	}
	
	[System.Serializable]
	public struct SpawnData
	{
		public string FullName;
		//Instance ID ?
		public Vector3 Position;

		public SpawnData(string fullName, Vector3 position)
		{
			FullName = fullName;
			Position = position;
		}
	}
#endif
}