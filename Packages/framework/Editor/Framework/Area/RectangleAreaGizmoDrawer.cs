using Framework.Extensions;
using UnityEditor;

namespace Framework.Area.Editor
{
    public class RectangleAreaGizmoDrawer : AreaGizmoDrawer
    {
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.NotInSelectionHierarchy | GizmoType.Pickable)]
        public static void DrawGizmo(RectangleArea area, GizmoType gizmoType)
        {
            AreaGizmoDrawer.DrawGizmo(area, gizmoType);
            if (area.Thickness == 0f)
            {
                GizmosExtensions.DrawGizmosRectangle(area.transform.position, area.transform.up, area.transform.right, area.Width, area.Length);
            }
            else
            {
                GizmosExtensions.DrawWireBox(area.transform.position, area.transform.up, area.transform.right, area.Width, area.Length, area.Thickness);
            }
        }
    }
}
