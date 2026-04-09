using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HeliGun))]
public class HeliGunEditor : Editor
{
    private SerializedProperty shootTransform;
    private SerializedProperty sightSensor;
    private SerializedProperty spawnProjectile;
    private SerializedProperty shouldShootMask;
    private SerializedProperty on;
    private SerializedProperty checkInterval;
    private SerializedProperty shootIntruders;
    private SerializedProperty shootGuards;
    private SerializedProperty targetingRotationSpeed;
    private SerializedProperty shotsPerSalvo;
    private SerializedProperty fireRate;

    private void OnEnable()
    {
        shootTransform = serializedObject.FindProperty("shootTransform");
        sightSensor = serializedObject.FindProperty("sightSensor");
        spawnProjectile = serializedObject.FindProperty("spawnProjectile");
        shouldShootMask = serializedObject.FindProperty("shouldShootMask");
        on = serializedObject.FindProperty("on");
        checkInterval = serializedObject.FindProperty("checkInterval");
        shootIntruders = serializedObject.FindProperty("shootIntruders");
        shootGuards = serializedObject.FindProperty("shootGuards");
        targetingRotationSpeed = serializedObject.FindProperty("targetingRotationSpeed");
        shotsPerSalvo = serializedObject.FindProperty("shotsPerSalvo");
        fireRate = serializedObject.FindProperty("fireRate");

        if (shouldShootMask != null)
        {
            int mask = 0;
            mask |= 1 << 8;
            mask |= 1 << 16;
            mask |= 1 << 18;
            mask |= 1 << 20;
            mask |= 1 << 0;

            shouldShootMask.intValue = mask;
            serializedObject.ApplyModifiedProperties();
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("HeliGun Configuration", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("References", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(shootTransform, new GUIContent("Shoot Transform", "Where projectiles will spawn from"));
        EditorGUILayout.PropertyField(sightSensor, new GUIContent("Sight Sensor", "Component that detects visible targets"));
        EditorGUILayout.PropertyField(spawnProjectile, new GUIContent("Projectile Spawner", "Handles projectile creation"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Shooting Configuration", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(on, new GUIContent("Enabled", "Toggle gun on/off"));
        EditorGUILayout.PropertyField(checkInterval, new GUIContent("Check Interval", "Seconds between target checks"));
        EditorGUILayout.PropertyField(targetingRotationSpeed, new GUIContent("Rotation Speed", "Degrees/second when tracking targets"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Target Selection", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(shootIntruders, new GUIContent("Shoot Intruders"));
        EditorGUILayout.PropertyField(shootGuards, new GUIContent("Shoot Guards"));
        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Firing Behavior", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(shotsPerSalvo, new GUIContent("Shots Per Salvo", "Number of rounds fired in each burst"));
        EditorGUILayout.PropertyField(fireRate, new GUIContent("Fire Rate", "Seconds between shots in a salvo"));

        EditorGUILayout.Space();
        if (sightSensor.objectReferenceValue == null)
        {
            EditorGUILayout.HelpBox("Sight Sensor is not assigned! The gun will not detect targets.", MessageType.Error);
        }

        if (spawnProjectile.objectReferenceValue == null)
        {
            EditorGUILayout.HelpBox("Projectile Spawner is not assigned! The gun cannot fire.", MessageType.Error);
        }

        serializedObject.ApplyModifiedProperties();
    }
}