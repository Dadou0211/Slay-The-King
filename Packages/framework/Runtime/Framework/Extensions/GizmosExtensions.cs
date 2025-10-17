using UnityEngine;

namespace Framework.Extensions
{
    public static class GizmosExtensions
    {
        public static Vector3 DrawGizmosCircle(Vector3 pos, Vector3 up, Vector3 right, float radius, int numSegments = 20, float maxAngleRadian = Mathf.PI * 2f, float internalRadius = -1f)
        {
            Vector3 forward = Vector3.Cross(right, up);
            Vector3 prevPt = pos + (forward * radius);
            Vector3 lastPt = pos;
            if (internalRadius >= 0f && maxAngleRadian < (Mathf.PI * 2f - 0.01f))
            {
                Gizmos.DrawLine(pos + (forward * internalRadius), prevPt);
            }
            float angleStep = maxAngleRadian / (numSegments - 1);
            for (int i = 0; i < (numSegments - 1); i++)
            {
                float angle = (i == numSegments - 1) ? 0f : (i + 1) * angleStep;
                Vector3 nextPtLocal = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * radius;
                Vector3 nextPt = pos + (right * nextPtLocal.x) + (forward * nextPtLocal.z);
                Gizmos.DrawLine(prevPt, nextPt);
                prevPt = nextPt;
                if (i == numSegments - 2)
                {
                    Vector3 lastPtLocal = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * internalRadius;
                    lastPt = pos + (right * lastPtLocal.x) + (forward * lastPtLocal.z);
                }
            }
            if (internalRadius >= 0f && maxAngleRadian < (Mathf.PI * 2f - 0.01f))
            {
                Gizmos.DrawLine(lastPt, prevPt);
            }
            return prevPt;
        }

        public static void DrawWireCylinder(Vector3 position, Vector3 up, Vector3 right, float thickness, float radius, int numSegments = 20, float maxAngleRadian = Mathf.PI * 2f, float internalRadius = -1f)
        {
            float halfThickness = thickness / 2f;
            Vector3 forward = Vector3.Cross(right, up);
            Vector3 lastPointUp = GizmosExtensions.DrawGizmosCircle(position + up * halfThickness, up, right, radius, numSegments, maxAngleRadian, internalRadius);
            Vector3 lastPointDown = GizmosExtensions.DrawGizmosCircle(position - up * halfThickness, up, right, radius, numSegments, maxAngleRadian, internalRadius);

            Gizmos.DrawLine(position + up * halfThickness + forward * radius,
                  position - up * halfThickness + forward * radius);

            if (maxAngleRadian > (Mathf.PI / 2f))
            {
                Gizmos.DrawLine(position + up * halfThickness + right * radius,
                    position - up * halfThickness + right * radius);
            }
            if (maxAngleRadian > Mathf.PI)
            {
                Gizmos.DrawLine(position + up * halfThickness - forward * radius,
                    position - up * halfThickness - forward * radius); 
            }
            if (maxAngleRadian > (Mathf.PI * 1.5f))
            {
                Gizmos.DrawLine(position + up * halfThickness - right * radius,
                    position - up * halfThickness - right * radius);
            }

            if (maxAngleRadian < (Mathf.PI * 2f - 0.01f))
            {
                Gizmos.DrawLine(lastPointUp, lastPointDown);
                if (internalRadius == 0f)
                {
                    Gizmos.DrawLine(position + up * halfThickness, position - up * halfThickness);
                }
            }
        }

        public static void DrawGizmosRectangle(Vector3 position, Vector3 up, Vector3 right, float width, float length)
        {
            Vector3 forward = Vector3.Cross(right, up);
            Vector3 point1 = position - right * (width / 2f) + forward * (length / 2f);
            Vector3 point2 = position + right * (width / 2f) + forward * (length / 2f);
            Vector3 point3 = position + right * (width / 2f) - forward * (length / 2f);
            Vector3 point4 = position - right * (width / 2f) - forward * (length / 2f);
            Gizmos.DrawLine(point1, point2);
            Gizmos.DrawLine(point2, point3);
            Gizmos.DrawLine(point3, point4);
            Gizmos.DrawLine(point4, point1);
        }

        public static void DrawWireBox(Vector3 position, Vector3 up, Vector3 right, float width, float length, float thickness)
        {
            float halfThickness = thickness / 2f;
            Vector3 forward = Vector3.Cross(right, up);
            GizmosExtensions.DrawGizmosRectangle(position + up * halfThickness, up, right, width, length);
            GizmosExtensions.DrawGizmosRectangle(position - up * halfThickness, up, right, width, length);
            Gizmos.DrawLine(position + up * halfThickness + right * width/ 2f + forward * length / 2f,
                position - up * halfThickness + right * width / 2f + forward * length / 2f);
            Gizmos.DrawLine(position + up * halfThickness - right * width / 2f - forward * length / 2f,
                position - up * halfThickness - right * width / 2f - forward * length / 2f);
            Gizmos.DrawLine(position + up * halfThickness + forward * length / 2f - right * width / 2f,
                position - up * halfThickness + forward * length / 2f - right * width / 2f);
            Gizmos.DrawLine(position + up * halfThickness - forward * length / 2f + right * width / 2f,
                position - up * halfThickness - forward * length / 2f + right * width / 2f);
        }
    }
}