using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;

namespace Framework.Tools.Editor
{
    public class VerticesCount : EditorWindow
    {
        bool _useRenderer;
        bool _ignoreDisabled = true, _ignoreSkinnedMeshes;

        [MenuItem("Tools/Framework/Mesh Info")]
        static void Init()
        {
            // Get existing open window or if none, make a new one:
            VerticesCount window = (VerticesCount)EditorWindow.GetWindow(typeof(VerticesCount));
            Rect rect = window.position;
            rect.width = 400;
            rect.height = 150;
            window.position = rect;
            window.titleContent.text = "Mesh Info";
        }

        void OnSelectionChange()
        {
            Repaint();
        }



        void OnGUI()
        {
            if (Selection.activeGameObject)
            {
                EditorStyles.label.fontStyle = FontStyle.Bold;
                _useRenderer = EditorGUILayout.Toggle("Use renderers datas", _useRenderer);
                EditorStyles.label.fontStyle = FontStyle.Normal;

                if (_useRenderer)
                {
                    EditorGUILayout.BeginHorizontal();
                    _ignoreDisabled = EditorGUILayout.Toggle("Ignore disabled", _ignoreDisabled);
                    _ignoreSkinnedMeshes = EditorGUILayout.Toggle("Ignore skinned", _ignoreSkinnedMeshes);
                    EditorGUILayout.EndHorizontal();
                }

                GUILayout.Space(5);
                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

                Vector3Int globalCount = _useRenderer ? GetRenderersMeshData() : GetMeshFilterMeshData();

                EditorGUILayout.LabelField(Selection.activeGameObject.name);
                EditorGUILayout.LabelField("Vertices: ", globalCount.x.ToString());
                EditorGUILayout.LabelField("Triangles: ", globalCount.y.ToString());
                EditorGUILayout.LabelField("SubMeshes: ", globalCount.z.ToString());
            }
        }

        Vector3Int GetMeshFilterMeshData()
        {
            Vector3Int globalCount = new Vector3Int(0, 0, 0);

            MeshFilter[] meshFilters = Selection.GetFiltered<MeshFilter>(SelectionMode.Deep);
            for (int i = 0; i < meshFilters.Length; i++)
            {
                MeshFilter meshFilter = meshFilters[i];

                if (meshFilter.sharedMesh != null)
                {
                    globalCount.x += meshFilter.sharedMesh.vertexCount;
                    globalCount.y += meshFilter.sharedMesh.triangles.Length / 3;
                    globalCount.z += meshFilter.sharedMesh.subMeshCount;
                }
            }

            return globalCount;
        }

        Vector3Int GetRenderersMeshData()
        {
            Vector3Int globalCount = new Vector3Int(0, 0, 0);

            MeshRenderer[] meshRenderers = Selection.GetFiltered<MeshRenderer>(SelectionMode.Deep);
            for (int i = 0; i < meshRenderers.Length; i++)
            {
                MeshRenderer meshRenderer = meshRenderers[i];

                if (_ignoreDisabled && !meshRenderer.enabled) continue;

                if (meshRenderer.TryGetComponent(out MeshFilter meshFilter))
                {
                    globalCount.x += meshFilter.sharedMesh.vertexCount;
                    globalCount.y += meshFilter.sharedMesh.triangles.Length / 3;
                    globalCount.z += meshFilter.sharedMesh.subMeshCount;
                }
            }

            if (_ignoreSkinnedMeshes)
                return globalCount;

            SkinnedMeshRenderer[] skinnedMeshRenderers = Selection.GetFiltered<SkinnedMeshRenderer>(SelectionMode.Deep);
            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                SkinnedMeshRenderer skinnedRenderer = skinnedMeshRenderers[i];

                if (_ignoreDisabled && !skinnedRenderer.enabled) continue;

                if (skinnedRenderer.sharedMesh != null)
                {
                    globalCount.x += skinnedRenderer.sharedMesh.vertexCount;
                    globalCount.y += skinnedRenderer.sharedMesh.triangles.Length / 3;
                    globalCount.z += skinnedRenderer.sharedMesh.subMeshCount;
                }
            }

            return globalCount;
        }

    }
}