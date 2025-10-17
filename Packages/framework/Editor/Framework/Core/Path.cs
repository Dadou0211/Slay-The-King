using System.Reflection;

namespace Framework.Core.Editor
{
    public class Path
    {
        public static string GetExecutingAssemblyPath()
        {
            var assembly = Assembly.GetExecutingAssembly();
            return UnityEditor.PackageManager.PackageInfo.FindForAssembly(assembly).assetPath;
        }
    }
}