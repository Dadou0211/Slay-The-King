using UnityEditor;
using UnityEngine;

namespace Framework.Area.Editor
{
    public class PointListAreaGizmoDrawer : AreaGizmoDrawer
    {
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.NotInSelectionHierarchy | GizmoType.Pickable)]
        public static void DrawGizmo(PointListArea area, GizmoType gizmoType)
        {
            AreaGizmoDrawer.DrawGizmo(area, gizmoType);

            foreach (var onePoint in area.Points)
            {
                Gizmos.DrawSphere(onePoint.position, 0.1f);
            }
        }
    }
}
