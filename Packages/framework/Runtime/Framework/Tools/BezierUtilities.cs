using System.Linq;
using UnityEngine;

namespace Framework.Tools
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S2234:Parameters should be passed in the correct order", Justification = "<En attente>")]
    public static class BezierUtilities
    {
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
        {
            return a + (b - a) * t;
        }

        public static Vector3 QuadraticCurve(Vector3 a, Vector3 b, Vector3 c, float t)
        {
            var p0 = Vector3.Lerp(a, b, t);
            var p1 = Vector3.Lerp(b, c, t);
            return Lerp(p0, p1, t);
        }

        public static Vector3 CubicCurve(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
        {
            var p0 = QuadraticCurve(a, b, c, t);
            var p1 = QuadraticCurve(b, c, d, t);
            return Lerp(p0, p1, t);
        }

        public static Vector3 QuarticCurve (Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 e, float t)
        {
            var p0 = CubicCurve(a, b, c, d, t);
            var p1 = CubicCurve(b, c, d, e, t);
            return Lerp(p0, p1, t);
        }

        public static Vector3 RecursiveCurve(Vector3[] points, float t)
        {
            if (points.Length == 1)
            {
                return points[0];
            }
            else if (points.Length == 2)
            {
                return Lerp(points[0], points[1], t);
            }
            else if (points.Length == 3)
            {
                return QuadraticCurve(points[0], points[1], points[2], t);
            }
            else if (points.Length == 4)
            {
                return CubicCurve(points[0], points[1], points[2], points[3], t);
            }
            else if (points.Length == 5)
            {
                return QuarticCurve(points[0], points[1], points[2], points[3], points[4], t);
            }
            else if (points.Length > 5)
            {
                var p0 = RecursiveCurve(points.Take(points.Length - 1).ToArray(), t);
                var p1 = RecursiveCurve(points.Skip(1).Take(points.Length - 1).ToArray(), t);
                return Lerp(p0, p1, t);
            }
            else
                return Vector3.zero;
        }

    }
}
