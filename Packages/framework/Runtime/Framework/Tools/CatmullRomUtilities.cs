using UnityEngine;

namespace Framework.Tools
{
    public static class CatmullRomUtilities
    {
        /*public static Vector3 Evaluate(Vector3[] points, float t)
        {
            int nbSections = points.Length - 3;
            int currPt = Mathf.Min(Mathf.FloorToInt(t * (float)nbSections), nbSections - 1);

            Vector3 a = points[currPt];
            Vector3 b = points[currPt + 1];
            Vector3 c = points[currPt + 2];
            Vector3 d = points[currPt + 3];

            // TODO: use a more "understandable" implemtnation of catmull - Rom
            // this one originates from https://blog.actorsfit.com/a?ID=00700-503d2b98-ab56-485d-b99b-d05972d66d4e
            float u = t * (float)nbSections - (float)currPt;
            return .5f * (
                (-a + 3f * b - 3f * c + d) * (u * u * u)
                + (2f * a - 5f * b + 4f * c - d) * (u * u)
                + (-a + c) * u
                + 2f * b
            );
        }*/

        public static Vector3 EvaluateTangent(Vector3[] points, float t)
        {
            CalculateParameters(points, t, out Vector3 p0, out Vector3 p1, out Vector3 m0, out Vector3 m1, out float u);

            return CalculateTangent(p0, p1, m0, m1, u);
        }

        public static Vector3 Evaluate(Vector3[] points, float t)
        {
            CalculateParameters(points, t, out Vector3 p0, out Vector3 p1, out Vector3 m0, out Vector3 m1, out float u);

            return CalculatePosition(p0, p1, m0, m1, u);
        }

        // Note: we dont support t value of 1 !
        private static void CalculateParameters(Vector3[] points, float t, out Vector3 p0, out Vector3 p1, out Vector3 m0, out Vector3 m1, out float relativeT)
        {
            t = Mathf.Clamp01(t);
            float pointIndex = t * (points.Length - 1);
            int floorIndex = Mathf.FloorToInt(pointIndex);
            relativeT = pointIndex - floorIndex;

            p0 = points[floorIndex];
            p1 = points[floorIndex == points.Length - 1 ? floorIndex : floorIndex + 1];

            // m0
            if (floorIndex == 0) // Tangent M[k] = (P[k+1] - P[k-1]) / 2
            {
                m0 = p1 - p0;
            }
            else
            {
                m0 = p1 - points[floorIndex - 1];
            }

            // m1
            if (floorIndex < points.Length - 2)
            {
                m1 = points[(floorIndex + 2) % points.Length] - p0;
            }
            else
            {
                m1 = p1 - p0;
            }

            m0 *= 0.5f;
            m1 *= 0.5f;
        }

        // Hermite curve formula:
        // (2t^3 - 3t^2 + 1) * p0 + (t^3 - 2t^2 + t) * m0 + (-2t^3 + 3t^2) * p1 + (t^3 - t^2) * m1
        private static Vector3 CalculatePosition(Vector3 start, Vector3 end, Vector3 tanPoint1, Vector3 tanPoint2, float t)
        {
            Vector3 position = (2.0f * t * t * t - 3.0f * t * t + 1.0f) * start
                + (t * t * t - 2.0f * t * t + t) * tanPoint1
                + (-2.0f * t * t * t + 3.0f * t * t) * end
                + (t * t * t - t * t) * tanPoint2;

            return position;
        }

        // Tangent formula
        // p'(t) = (6t² - 6t)p0 + (3t² - 4t + 1)m0 + (-6t² + 6t)p1 + (3t² - 2t)m1
        private static Vector3 CalculateTangent(Vector3 start, Vector3 end, Vector3 tanPoint1, Vector3 tanPoint2, float t)
        {
            Vector3 tangent = (6 * t * t - 6 * t) * start
                + (3 * t * t - 4 * t + 1) * tanPoint1
                + (-6 * t * t + 6 * t) * end
                + (3 * t * t - 2 * t) * tanPoint2;

            return tangent.normalized;
        }

        // Calculates normal vector from tangent
        private static Vector3 NormalFromTangent(Vector3 tangent)
        {
            return Vector3.Cross(tangent, Vector3.up).normalized / 2;
        }
    }
}
