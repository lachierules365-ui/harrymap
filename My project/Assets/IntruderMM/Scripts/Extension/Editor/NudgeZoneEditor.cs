#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(NudgeZone))]
[CanEditMultipleObjects]
public class NudgeZoneEditor : Editor
{
    SerializedProperty speed;
    SerializedProperty ragSpeed;
    SerializedProperty lerpSpeed;
    SerializedProperty ragTorque;
    SerializedProperty directionTransform;
    SerializedProperty ragDirectionTransform;

    SerializedProperty twoWay;
    SerializedProperty twoWayDirectionTransform;
    SerializedProperty setYVelocity;
    SerializedProperty allowPlayerMovement;

    private void OnEnable()
    {
        speed = serializedObject.FindProperty("speed");
        ragSpeed = serializedObject.FindProperty("ragSpeed");
        lerpSpeed = serializedObject.FindProperty("lerpSpeed");
        ragTorque = serializedObject.FindProperty("ragTorque");
        directionTransform = serializedObject.FindProperty("directionTransform");
        ragDirectionTransform = serializedObject.FindProperty("ragDirectionTransform");

        twoWay = serializedObject.FindProperty("twoWay");
        twoWayDirectionTransform = serializedObject.FindProperty("twoWayDirectionTransform");
        setYVelocity = serializedObject.FindProperty("setYVelocity");
        allowPlayerMovement = serializedObject.FindProperty("allowPlayerMovement");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Nudge Settings", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(speed, new GUIContent("Nudge Speed", "How quickly to apply force in the nudge direction"));
        EditorGUILayout.PropertyField(lerpSpeed, new GUIContent("Lerp Speed", "How quickly to accelerate to max speed"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Ragdoll Interaction", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(ragSpeed, new GUIContent("Ragdoll Speed", "Force applied to ragdolled bodies"));
        EditorGUILayout.PropertyField(ragTorque, new GUIContent("Ragdoll Torque", "Torque applied to ragdolled bodies"));
        EditorGUILayout.PropertyField(ragDirectionTransform, new GUIContent("Ragdoll Direction Transform", "Direction for ragdoll nudge"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Direction Setup", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(directionTransform, new GUIContent("Direction Transform"));
        EditorGUILayout.PropertyField(twoWay, new GUIContent("Two Way", "Enable pushing in both directions depending on rotation"));

        if (twoWay.boolValue)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(twoWayDirectionTransform, new GUIContent("Alternate Direction Transform", "OPTIONAL. Used when player is behind the main direction transform"));
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Misc Options", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(setYVelocity, new GUIContent("Affect Y Velocity", "Whether to change Y-axis velocity when nudging"));
        EditorGUILayout.PropertyField(allowPlayerMovement, new GUIContent("Allow Player Movement", "Player movement is allowed while being nudged"));

        serializedObject.ApplyModifiedProperties();
    }
}
#endif