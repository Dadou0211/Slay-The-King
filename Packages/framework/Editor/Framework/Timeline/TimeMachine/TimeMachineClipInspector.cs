using UnityEditor;

namespace Framework.Timeline.TimeMachine.Editor
{

	[CustomEditor(typeof(TimeMachineClip))]
	public class TimeMachineClipInspector : UnityEditor.Editor
	{
		private SerializedProperty actionProp, conditionProp;

		private void OnEnable()
		{
			actionProp = serializedObject.FindProperty("_action");
			conditionProp = serializedObject.FindProperty("_condition");
		}

		public override void OnInspectorGUI()
		{
			bool isMarker = false; //if it's a marker we don't need to draw any Condition or parameters

			//Action
			EditorGUILayout.PropertyField(actionProp);

			//change the int into an enum
			int index = actionProp.enumValueIndex;
			TimeMachineBehaviour.TimeMachineAction actionType = (TimeMachineBehaviour.TimeMachineAction)index;

			//Draws only the appropriate information based on the Action Type
			switch (actionType)
			{
				case TimeMachineBehaviour.TimeMachineAction.Marker:
					isMarker = true;
					EditorGUILayout.PropertyField(serializedObject.FindProperty("_markerLabel"));
					break;

				case TimeMachineBehaviour.TimeMachineAction.JumpToMarker:
					EditorGUILayout.PropertyField(serializedObject.FindProperty("_markerToJumpTo"));
					break;

				case TimeMachineBehaviour.TimeMachineAction.JumpToTime:
					EditorGUILayout.PropertyField(serializedObject.FindProperty("_timeToJumpTo"));
					break;
			}


			if (!isMarker)
			{
				//Condition
				EditorGUILayout.Space();
				EditorGUILayout.LabelField("Logic", EditorStyles.boldLabel);

				//change the int into an enum
				index = conditionProp.enumValueIndex;
				TimeMachineBehaviour.TimeMachineCondition conditionType = (TimeMachineBehaviour.TimeMachineCondition)index;

				//Draws only the appropriate information based on the Condition type
				switch (conditionType)
				{
					case TimeMachineBehaviour.TimeMachineCondition.Always:
						EditorGUILayout.HelpBox("The above action will always be executed.", MessageType.Warning);
						EditorGUILayout.PropertyField(conditionProp);
						break;

					case TimeMachineBehaviour.TimeMachineCondition.Never:
						EditorGUILayout.HelpBox("The above action will never be executed. Practically, it's as if clip was disabled.", MessageType.Warning);
						EditorGUILayout.PropertyField(conditionProp);
						break;

					case TimeMachineBehaviour.TimeMachineCondition.CheckerReturnsTrue:
						EditorGUILayout.HelpBox("The above action will be executed if the checker returns true.", MessageType.Warning);
						EditorGUILayout.Space();
						EditorGUILayout.PropertyField(conditionProp);
						EditorGUILayout.PropertyField(serializedObject.FindProperty("_checker"));
						break;

					case TimeMachineBehaviour.TimeMachineCondition.CheckerReturnsFalse:
						EditorGUILayout.HelpBox("The above action will be executed if the checker returns false.", MessageType.Warning);
						EditorGUILayout.Space();
						EditorGUILayout.PropertyField(conditionProp);
						EditorGUILayout.PropertyField(serializedObject.FindProperty("_checker"));
						break;

				}
			}

			serializedObject.ApplyModifiedProperties();
		}
	}
}