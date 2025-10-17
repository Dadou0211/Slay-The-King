using UnityEditor;
using UnityEngine;

namespace Framework.Area.Editor
{
    public class OrderedPointListAreaGizmoDrawer : AreaGizmoDrawer
    {
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.NotInSelectionHierarchy | GizmoType.Pickable)]
        public static void DrawGizmo(OrderedPointListArea area, GizmoType gizmoType)
        {
            PointListAreaGizmoDrawer.DrawGizmo(area, gizmoType);

            for(int i=0; i<area.Points.Count; i++)
            {
                if(i<area.Points.Count -1)
                {
                    Gizmos.DrawLine(
                        area.Points[i].position, 
                        area.Points[area.GetNextIndex(i)].position);

                }
                else if(area.PointListOrderType == OrderedPointListArea.OrderType.Loop)
                {
                    Gizmos.DrawLine(
                        area.Points[i].position,
                        area.Points[area.GetNextIndex(i)].position);
                }

            }

        }
    }
}
