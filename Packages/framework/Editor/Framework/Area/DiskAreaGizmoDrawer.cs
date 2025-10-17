using Framework.Extensions;
using UnityEditor;

namespace Framework.Area.Editor
{
    public class DiskAreaGizmoDrawer : AreaGizmoDrawer
    {
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.NotInSelectionHierarchy | GizmoType.Pickable)]
        public static void DrawGizmo(DiskArea area, GizmoType gizmoType)
        {
            AreaGizmoDrawer.DrawGizmo(area, gizmoType);
            if (area.Thickness == 0f)
            {
                GizmosExtensions.DrawGizmosCircle(area.transform.position, area.transform.up, area.transform.right, area.Radius, maxAngleRadian: area.PieAngle, internalRadius: area.InternalRadius);
                if (area.InternalRadius > 0f)
                {
                    GizmosExtensions.DrawGizmosCircle(area.transform.position, area.transform.up, area.transform.right, area.InternalRadius, maxAngleRadian: area.PieAngle);
                }
            }
            else
            {
                GizmosExtensions.DrawWireCylinder(area.transform.position, area.transform.up, area.transform.right, area.Thickness, area.Radius, maxAngleRadian: area.PieAngle, internalRadius: area.InternalRadius);
                if (area.InternalRadius > 0f)
                {
                    GizmosExtensions.DrawWireCylinder(area.transform.position, area.transform.up, area.transform.right, area.Thickness, area.InternalRadius, maxAngleRadian: area.PieAngle);
                }
            }
        }
    }
}
