#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PickupProxy))]
public class PickupProxyEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        PickupProxy proxy = (PickupProxy)target;

        EditorGUILayout.BeginVertical();

        // proxy.pickupType = (PickupType)EditorGUILayout.EnumPopup("Pickup Type", proxy.pickupType);

        EditorGUILayout.PropertyField(serializedObject.FindProperty("pickupItem"), new GUIContent("Pickup Item"));

        SerializedProperty pickupMessageProp = serializedObject.FindProperty("pickupMessage");
        pickupMessageProp.stringValue = EditorGUILayout.TextArea(pickupMessageProp.stringValue, GUILayout.MinHeight(60));

        EditorGUILayout.IntSlider(serializedObject.FindProperty("addedAmmo"), -1, 100, new GUIContent("Added Ammo"));
        EditorGUILayout.IntSlider(serializedObject.FindProperty("loadedAmmo"), -1, 100, new GUIContent("Loaded Ammo"));

        SerializedProperty respawnTimeProp = serializedObject.FindProperty("respawnTime");
        respawnTimeProp.floatValue = EditorGUILayout.Slider("Respawn Time", respawnTimeProp.floatValue, -1f, 120f);

        EditorGUILayout.PropertyField(serializedObject.FindProperty("activatorToActivate"), new GUIContent("Activator To Activate"));

        EditorGUILayout.PropertyField(serializedObject.FindProperty("teamsAllowed"), new GUIContent("Teams Allowed"));

        EditorGUILayout.EndVertical();

        serializedObject.ApplyModifiedProperties();
    }
}
#endif