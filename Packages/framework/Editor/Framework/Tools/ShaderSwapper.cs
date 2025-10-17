using UnityEditor;
using UnityEngine;

namespace Framework.Tools.Editor
{
    public class ReplaceShaderInScene : EditorWindow
    {
        [SerializeField] Shader _shaderToBeReplaced;
        [SerializeField] Shader _replacingShader;

        [MenuItem("Tools/Framework/Replace Shader in Scene")]
        static void CreateReplaceShaderInScene()
        {
            EditorWindow.GetWindow<ReplaceShaderInScene>();
        }

        private void OnGUI()
        {
            _shaderToBeReplaced = (Shader)
                EditorGUILayout.ObjectField("Shader To Replace", _shaderToBeReplaced, typeof(Shader), false);
            _replacingShader = (Shader)
                EditorGUILayout.ObjectField("Replacing Shader", _replacingShader, typeof(Shader), false);

            if(_shaderToBeReplaced != null && _replacingShader != null )
            {
                if (GUILayout.Button("Replace"))
                {
                    var selection = Object.FindObjectsOfType<Renderer>();

                    for (var i = selection.Length - 1; i >= 0; --i)
                    {
                        var selected = selection[i];

                        for (int j = 0; j < selected.sharedMaterials.Length; ++j)
                        {
                            var material = selected.sharedMaterials[j];
                            if (material != null && material.shader == _shaderToBeReplaced)
                            {
                                material.shader = _replacingShader;
                            }
                        }
                    }
                }
            }
        }
    }
}