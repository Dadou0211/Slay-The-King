using Framework.VR.WithDependencies.SOArchitecture;
using UnityEditor;


[CustomEditor(typeof(AbstractConditionalEvent), true)]
public class AbstractConditionalEventEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // Draw fields from the abstract class
        serializedObject.Update();
        SerializedProperty condValidEventToRelay = serializedObject.FindProperty("_condValidEventToRelay");
        SerializedProperty condInvalidEventToRelay = serializedObject.FindProperty("_condInvalidEventToRelay");

        EditorGUILayout.PropertyField(condValidEventToRelay);
        EditorGUILayout.PropertyField(condInvalidEventToRelay);

        serializedObject.ApplyModifiedProperties();
    }
}
