using System;
using UnityEditor;
using UnityEngine;

namespace Framework.Timeline.Animator.Editor
{

	[CustomEditor(typeof(AnimatorClip))]
	public class AnimatorClipInspector : UnityEditor.Editor
	{
		private SerializedProperty _parameterTypeProp;

		private void OnEnable()
		{
			_parameterTypeProp = serializedObject.FindProperty("_parameterType");
		}

		public override void OnInspectorGUI()
		{
			EditorGUILayout.PropertyField(serializedObject.FindProperty("_parameterName"));
			EditorGUILayout.PropertyField(serializedObject.FindProperty("_applyOnlyOnce"));
			EditorGUILayout.PropertyField(_parameterTypeProp);

			int index = _parameterTypeProp.enumValueIndex;
			Array parameterEnumValues = Enum.GetValues(typeof(AnimatorControllerParameterType));

			if(parameterEnumValues.Length > index && index >= 0)
            {
				int realIndex = (int)parameterEnumValues.GetValue(index);
				AnimatorControllerParameterType parameterType = (AnimatorControllerParameterType)realIndex;

				switch (parameterType)
				{
					case AnimatorControllerParameterType.Int:
						EditorGUILayout.PropertyField(serializedObject.FindProperty("_intParameterValue"));
						break;

					case AnimatorControllerParameterType.Float:
						EditorGUILayout.PropertyField(serializedObject.FindProperty("_floatParameterValue"));
						break;

					case AnimatorControllerParameterType.Bool:
						EditorGUILayout.PropertyField(serializedObject.FindProperty("_boolParameterValue"));
						break;
				}
			}

			serializedObject.ApplyModifiedProperties();
		}
	}
}