using UnityEditor;
using UnityEngine;

namespace Framework.Area.Editor
{
    public class SphereAreaGizmoDrawer : AreaGizmoDrawer
    {
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.NotInSelectionHierarchy | GizmoType.Pickable)]
        public static void DrawGizmo(SphereArea area, GizmoType gizmoType)
        {
            AreaGizmoDrawer.DrawGizmo(area, gizmoType);
            Gizmos.DrawWireSphere(area.transform.position, area.Radius);
            if (area.InternalRadius > 0f)
            {
                Gizmos.DrawWireSphere(area.transform.position, area.InternalRadius);
            }
        }
    }
}
