using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(WheelSpinController))]
public class WheelSpinControllerEditor : Editor
{
    SerializedProperty wheelRect;
    SerializedProperty arrowRect;
    SerializedProperty segments;
    SerializedProperty startOffsetAngle;
    SerializedProperty ultraSecondsPerTurn;
    SerializedProperty ultraLandingAnimation;
    SerializedProperty ultraLandingPulseImages;
    SerializedProperty ultraLandingPulseMinimumOpacity;
    SerializedProperty ultraLandingPulseFadeDuration;
    SerializedProperty alignmentOffset;

    private void OnEnable()
    {
        wheelRect = serializedObject.FindProperty("wheelRect");
        arrowRect = serializedObject.FindProperty("arrowRect");
        segments = serializedObject.FindProperty("segments");
        startOffsetAngle = serializedObject.FindProperty("startOffsetAngle");
        ultraSecondsPerTurn = serializedObject.FindProperty("ultraSecondsPerTurn");
        ultraLandingAnimation = serializedObject.FindProperty("ultraLandingAnimation");
        ultraLandingPulseImages = serializedObject.FindProperty("ultraLandingPulseImages");
        ultraLandingPulseMinimumOpacity = serializedObject.FindProperty("ultraLandingPulseMinimumOpacity");
        ultraLandingPulseFadeDuration = serializedObject.FindProperty("ultraLandingPulseFadeDuration");
        alignmentOffset = serializedObject.FindProperty("alignmentOffset");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Wheel Configuration", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(wheelRect);
        EditorGUILayout.PropertyField(arrowRect);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Ultra Wheel Spin", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(ultraSecondsPerTurn,
            new GUIContent("Seconds per Turn", ultraSecondsPerTurn.tooltip));
        EditorGUILayout.PropertyField(ultraLandingAnimation,
            new GUIContent("Landing Animation", ultraLandingAnimation.tooltip));
        EditorGUILayout.PropertyField(ultraLandingPulseImages,
            new GUIContent("Pulse Images", ultraLandingPulseImages.tooltip), includeChildren: true);
        if (ultraLandingPulseImages.arraySize > 0)
        {
            EditorGUILayout.PropertyField(ultraLandingPulseMinimumOpacity,
                new GUIContent("Minimum Opacity", ultraLandingPulseMinimumOpacity.tooltip));
            EditorGUILayout.PropertyField(ultraLandingPulseFadeDuration,
                new GUIContent("Fade Duration", ultraLandingPulseFadeDuration.tooltip));
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Angle Settings", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(startOffsetAngle);
        EditorGUILayout.PropertyField(alignmentOffset);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Segments (CLOCKWISE ORDER)", EditorStyles.boldLabel);

        for (int i = 0; i < segments.arraySize; i++)
        {
            SerializedProperty segment = segments.GetArrayElementAtIndex(i);
            SerializedProperty valueText = segment.FindPropertyRelative("valueText");

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"Segment {i}", EditorStyles.miniBoldLabel);

            EditorGUILayout.PropertyField(valueText);
            
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Remove", GUILayout.Width(60)))
            {
                segments.DeleteArrayElementAtIndex(i);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("Add New Segment"))
        {
            segments.InsertArrayElementAtIndex(segments.arraySize);
        }

        serializedObject.ApplyModifiedProperties();
    }

}
