using System.IO;
using UnityEngine;
using UnityEditor;

namespace Framework.Tools.Editor
{
    public class SkinnedPoseToStaticMeshConverter : EditorWindow
    {
        [MenuItem("Tools/Framework/ConvertSkinnedToStatic")]
        static void Init()
        {
            SkinnedPoseToStaticMeshConverter window = (SkinnedPoseToStaticMeshConverter)EditorWindow.GetWindow(typeof(SkinnedPoseToStaticMeshConverter));
            window.minSize = new Vector2(300, 100);
            window.maxSize = new Vector2(300, 100);
            window.Show();
        }

        private readonly string _editorPrefsKeyPath = "Framework_SkinnedToStaticPath";
        private readonly string _defaultSaveMeshPath = "Assets/Objects/Generated/SkinnedToStatic/";
        protected string SaveMeshPath
        {
            get => _saveMeshPath;
            set
            {
                _saveMeshPath = value;
                EditorPrefs.SetString(_editorPrefsKeyPath, _saveMeshPath);
            }
        }
        private string _saveMeshPath;

        private bool _optimizeMesh = false;
        private bool _destroyOriginalSkinned = false;
        private bool _overrideOldMesh = false;

        private void OnEnable()
        {
            if (EditorPrefs.HasKey(_editorPrefsKeyPath))
                _saveMeshPath = EditorPrefs.GetString(_editorPrefsKeyPath);
            else
                _saveMeshPath = _defaultSaveMeshPath;
        }

        void OnGUI()
        {
            SaveMeshPath = GUILayout.TextField(SaveMeshPath);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Set path"))
                SaveMeshPath = ChoosePathThroughExplorer();

            if (GUILayout.Button("Convert selection"))
                ConvertSkinnedsToStatics();

            EditorGUILayout.EndHorizontal();

            _optimizeMesh = GUILayout.Toggle(_optimizeMesh, "Optimize mesh");
            EditorGUILayout.BeginHorizontal();
            _destroyOriginalSkinned = GUILayout.Toggle(_destroyOriginalSkinned, "Destroy original");
            _overrideOldMesh = GUILayout.Toggle(_overrideOldMesh, "Override old mesh");
            EditorGUILayout.EndHorizontal();
        }

        private void ConvertSkinnedsToStatics()
        {
            SkinnedMeshRenderer[] skinnedMeshRenderers = Selection.GetFiltered<SkinnedMeshRenderer>(SelectionMode.Deep);
            if (string.IsNullOrEmpty(SaveMeshPath))
            {
                SaveMeshPath = ChoosePathThroughExplorer();
            }

            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                SkinnedMeshRenderer skinned = skinnedMeshRenderers[i];

                Mesh mesh = new Mesh();
                skinned.BakeMesh(mesh, true);

                string folderPath = SaveMeshPath + "/" + skinned.gameObject.scene.name;
                string filePath = $"{folderPath}/{skinned.gameObject.name}.asset";

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                SaveMeshAtPath(mesh, filePath, !_overrideOldMesh, _optimizeMesh, out string finalPath);

                InstantiateStaticMesh(skinned, finalPath);
            }
        }

        private void SaveMeshAtPath(Mesh mesh, string path, bool makeNewInstance, bool optimizeMesh, out string finalFilePath)
        {
            finalFilePath = "";
            if (string.IsNullOrEmpty(path)) return;

            if (File.Exists(path) && makeNewInstance)
            {
                string name = Path.GetFileNameWithoutExtension(path);
                string folderPath = path.Replace(Path.GetFileName(path), "");

                int count = 1;
                while (File.Exists($"{folderPath}/{name}_{count}.asset"))
                {
                    count++;
                }
                path = $"{folderPath}/{name}_{count}.asset";
                path.Replace('\\', '/');
            }
            
            finalFilePath = path;
            path = FileUtil.GetProjectRelativePath(path);

            if (optimizeMesh)
                MeshUtility.Optimize(mesh);

            AssetDatabase.CreateAsset(mesh, path);
            AssetDatabase.SaveAssets();
        }

        private string ChoosePathThroughExplorer() => EditorUtility.OpenFolderPanel("Select Directory", "Assets/", "");

        private void InstantiateStaticMesh(SkinnedMeshRenderer originalObject, string meshPath)
        {
            GameObject copy = Instantiate(originalObject.gameObject);//new GameObject(originalObject.gameObject.name);

            DestroyImmediate(copy.GetComponent<SkinnedMeshRenderer>());
            
            copy.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(FileUtil.GetProjectRelativePath(meshPath));
            copy.AddComponent<MeshRenderer>().sharedMaterials = originalObject.sharedMaterials;

            copy.transform.localScale = originalObject.transform.lossyScale;

            copy.transform.SetParent(originalObject.transform.parent);
            copy.transform.SetSiblingIndex(originalObject.transform.GetSiblingIndex());
            
            copy.transform.localRotation = originalObject.transform.localRotation;
            copy.transform.localPosition = originalObject.transform.localPosition;
            

            if (_destroyOriginalSkinned)
                DestroyImmediate(originalObject.gameObject);
            else
                originalObject.gameObject.SetActive(false);
        }
    }
}

