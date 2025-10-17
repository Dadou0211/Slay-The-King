using UnityEngine;

namespace Framework.Extensions
{
    public static class TransformExtensions
    {
        public static Transform TranslateX(this Transform transform, float x)
        {
            transform.Translate(new Vector3(x, 0, 0));
            return transform;
        }

        public static Transform TranslateY(this Transform transform, float y)
        {
            transform.Translate(new Vector3(0, y, 0));
            return transform;
        }

        public static Transform TranslateZ(this Transform transform, float z)
        {
            transform.Translate(new Vector3(0, 0, z));
            return transform;
        }
    }
}