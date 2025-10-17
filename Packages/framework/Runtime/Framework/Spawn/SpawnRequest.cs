using System.Collections;
using UnityEngine;

namespace Framework.Spawn
{
    public struct SpawnRequest
    {
        public string AreaName;
        public string TypeName;
        public Transform DefaultParent;

        public SpawnRequest(string areaName, string typeName, Transform parent = null)
        {
            AreaName = areaName;
            TypeName = typeName;
            DefaultParent = parent;
        }
    }
}