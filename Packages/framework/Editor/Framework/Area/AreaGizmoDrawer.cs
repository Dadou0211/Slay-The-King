using Framework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace Framework.Area.Editor
{

    public class AreaGizmoDrawer : MonoBehaviour
    {
        [DrawGizmo(GizmoType.InSelectionHierarchy | GizmoType.NotInSelectionHierarchy | GizmoType.Pickable)]
        public static void DrawGizmo(Area area, GizmoType gizmoType)
        {
            GUI.color = area.GizmosColor;
            Gizmos.color = area.GizmosColor;
            Handles.color = area.GizmosColor;
            Handles.Label(area.transform.position, area.GetName());
            var packagePath = Path.GetExecutingAssemblyPath();
            Gizmos.DrawIcon(area.transform.position + Vector3.up * 0.5f, packagePath + "/Editor Resources/Gizmos/icon_area.png", false, area.GizmosColor);
        }
    }

}
