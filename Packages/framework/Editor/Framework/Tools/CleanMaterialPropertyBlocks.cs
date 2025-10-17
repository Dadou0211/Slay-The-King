using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace Framework.Tools.Editor
{

    public static class CleanMaterialPropertyBlocks
    {

        [MenuItem("Tools/Framework/Materials/Remove material property blocks")]
        private static void Clean ()
        {
            Transform[] selectedObjects = Selection.transforms;
            for(int i=0; i<selectedObjects.Length; i++)
            {
                MeshRenderer renderer = selectedObjects[i].GetComponent<MeshRenderer>();
                if(renderer != null)
                {
                    renderer.SetPropertyBlock(null);
                    for (int j=0; j< renderer.sharedMaterials.Length; j++)
                    {
                        renderer.SetPropertyBlock(null, j);
                    }
                }
            }
        }

    }
}