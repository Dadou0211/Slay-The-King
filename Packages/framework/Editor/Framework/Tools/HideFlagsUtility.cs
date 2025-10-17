using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace Framework.Tools.Editor
{

    public static class HideFlagsUtility
    {
        // For revert purpose
        private static Dictionary<int, HideFlags> s_initialFlags = new Dictionary<int, HideFlags>();

        [MenuItem("Tools/Framework/Hide Flags/Show All Objects")]
        private static void ShowAll()
        {
            var allGameObjects = Object.FindObjectsOfType<GameObject>();
            foreach (var go in allGameObjects)
            {
                int objectID = go.GetInstanceID();
                if (!s_initialFlags.ContainsKey(objectID))
                    s_initialFlags[objectID] = go.hideFlags;

                switch (go.hideFlags)
                {
                    case HideFlags.HideAndDontSave:
                        go.hideFlags = HideFlags.DontSave;
                        break;
                    case HideFlags.HideInHierarchy:
                    case HideFlags.HideInInspector:
                        go.hideFlags = HideFlags.None;
                        break;
                }
            }
        }

        [MenuItem("Tools/Framework/Hide Flags/Revert All Objects Flags")]
        private static void RevertAll()
        {
            var allGameObjects = Object.FindObjectsOfType<GameObject>();
            foreach (var go in allGameObjects)
            {
                int objectID = go.GetInstanceID();
                if (s_initialFlags.ContainsKey(objectID))
                {
                    go.hideFlags = s_initialFlags[objectID];
                }

            }
        }

    }
}