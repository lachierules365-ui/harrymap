#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SpawnProjectile))]
public class SpawnProjectileEditor : Editor
{
    private readonly string[] projectileOptions = new string[]
    {
        "BananaRifleBullet",
        "CSGrenade",
        "FlubberProjectile",
        "Grenade",
        "GrenadeShortFuse",
        "Mortar",
        "Pistol2Bullet",
        "PistolBullet",
        "Rocket",
        "RockGadgetProjectile",
        "RockGadgetProjectileSkipper",
        "ShotgunBullet",
        "SMGBullet",
        "SmokeGrenade",
        "SniperBullet",
        "Snowball",
        "AR1Bullet",
        "BananaPeel"
    };

    private readonly Dictionary<string, string> displayNames = new Dictionary<string, string>
    {
        {"PistolBullet", "PantherBullet"},
        {"Pistol2Bullet", "ShrikeBullet"},
        {"FlubberProjectile", "GooberGrenade"},
        {"AR1Bullet", "DragonBullet"},
        {"Mortar", "MortarRound"},
    };

    public override void OnInspectorGUI()
    {


        SpawnProjectile script = (SpawnProjectile)target;

        int currentIndex = System.Array.IndexOf(projectileOptions, script.projectileName);
        if (currentIndex < 0) currentIndex = 0;

        EditorGUILayout.Space();

        string[] displayOptions = projectileOptions
            .Select(option => displayNames.TryGetValue(option, out string displayName) ? displayName : option)
            .ToArray();

        int newIndex = EditorGUILayout.Popup("Projectile", currentIndex, displayOptions);
        if (newIndex != currentIndex)
        {
            script.projectileName = projectileOptions[newIndex];
            EditorUtility.SetDirty(script);
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Basic Settings", EditorStyles.boldLabel);
        script.speed = EditorGUILayout.IntField("Bullet Speed", script.speed);
        script.forwardOffset = EditorGUILayout.FloatField("Forward Offset", script.forwardOffset);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Firing Settings", EditorStyles.boldLabel);
        script.fireRate = EditorGUILayout.FloatField("Fire Rate", script.fireRate);
        script.canFire = EditorGUILayout.Toggle("Can Fire", script.canFire);
        script.currentAmmo = EditorGUILayout.IntField("Current Ammo", script.currentAmmo);
        script.defaultAmmo = EditorGUILayout.IntField("Default Ammo", script.defaultAmmo);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Sound Settings", EditorStyles.boldLabel);
        script.playSound = EditorGUILayout.Toggle("Play Sound", script.playSound);
        if (script.playSound)
        {
            script.spawnSound = (Sound)EditorGUILayout.ObjectField("Spawn Sound", script.spawnSound, typeof(Sound), false);
            script.myAudio = (AudioSource)EditorGUILayout.ObjectField("Audio Source", script.myAudio, typeof(AudioSource), true);
        }

        if (!script.canHitOwner)
        {
            script.canHitOwner = true;
            EditorUtility.SetDirty(script);
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(script);
        }
    }
}
#endif