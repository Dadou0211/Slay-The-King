using System.IO;
using UnityEditor;
using UnityEngine;

namespace Framework.Tools.Editor
{
    public class CreateFoldersTool : MonoBehaviour
    {
        private static string TEMP_FOLDER_NAME = "NewArtistAsset";

        [MenuItem("Assets/Create/Framework/Create Artist Folders")]
        private static void CreateArtistFolder()
        {
            if (Selection.assetGUIDs == null || Selection.assetGUIDs.Length != 1)
            {
                Debug.LogError("[CreateFoldersTool] Select a folder in the project window.");
                return;
            }
            var path = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
            if (path.Length > 0 && Directory.Exists(path))
            {
                string guidRoot = AssetDatabase.CreateFolder(path, TEMP_FOLDER_NAME);
                AssetDatabase.GUIDToAssetPath(guidRoot);
                CreateArtistSubFolders(path + Path.DirectorySeparatorChar + TEMP_FOLDER_NAME);
            }
            else
            {
                Debug.LogError("[CreateFoldersTool] The selection is not a folder.");
                return;
            }
        }

        [MenuItem("Assets/Create/Framework/Create Artist SubFolders")]
        private static void CreateArtistSubFolders()
        {
            if (Selection.assetGUIDs == null || Selection.assetGUIDs.Length != 1)
            {
                Debug.LogError("[CreateFoldersTool] Select a folder in the project window.");
                return;
            }
            var path = AssetDatabase.GUIDToAssetPath(Selection.assetGUIDs[0]);
            if (path.Length > 0 && Directory.Exists(path))
            {
                CreateArtistSubFolders(path);
            }
            else
            {
                Debug.LogError("[CreateFoldersTool] The selection is not a folder.");
                return;
            }
        }

        private static void CreateArtistSubFolders(string path)
        {
            string guidAnimations = AssetDatabase.CreateFolder(path, "Animations");
            string guidMaterials = AssetDatabase.CreateFolder(path, "Materials");
            string guidModels = AssetDatabase.CreateFolder(path, "Models");
            string guidPrefabs = AssetDatabase.CreateFolder(path, "Prefabs");
            string guidTextures = AssetDatabase.CreateFolder(path, "Textures");

            AssetDatabase.GUIDToAssetPath(guidAnimations);
            AssetDatabase.GUIDToAssetPath(guidMaterials);
            AssetDatabase.GUIDToAssetPath(guidModels);
            AssetDatabase.GUIDToAssetPath(guidPrefabs);
            AssetDatabase.GUIDToAssetPath(guidTextures);
        }
    }
}
