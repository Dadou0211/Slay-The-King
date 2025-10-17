using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Framework.Tools.Editor
{
    public class BulkAction : MonoBehaviour
    {
        [MenuItem("Tools/Framework/SortChildrenAlphabeticaly")]
        private static void SortChildrenAlphabeticaly()
        {
            Transform[] selectedObjects = Selection.transforms;
            for (int i = 0; i < selectedObjects.Length; i++)
            {
                List<Transform> children = new List<Transform>();
                foreach (Transform child in selectedObjects[i])
                {
                    children.Add(child);
                }
                children.Sort((transform1, transform2) => string.Compare(transform1.gameObject.name, transform2.gameObject.name));

                for (int j = 0; j < children.Count; j++)
                {
                    children[j].SetSiblingIndex(j);
                }
            }
        }

        [MenuItem("Tools/Framework/RemoveAllColliders")]
        private static void RemoveAllColliders()
        {
            void RemoveColliders(Transform child)
            {
                foreach (Collider collider in child.GetComponents<Collider>())
                {
                    DestroyImmediate(collider);
                }

                for (int i = 0; i < child.childCount; i++)
                {
                    RemoveColliders(child.GetChild(i));
                }
            }

            Transform[] selectedObjects = Selection.transforms;

            for (int i = 0; i < selectedObjects.Length; i++)
            {
                RemoveColliders(selectedObjects[i]);
            }
        }
    }
}