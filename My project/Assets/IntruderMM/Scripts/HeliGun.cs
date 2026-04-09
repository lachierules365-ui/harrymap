using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliGun : MonoBehaviour
{
    public Transform shootTransform;
    public LayerMask shouldShootMask;
    public SightSensor sightSensor;
    public bool on = false;
    public float checkInterval = 1.3f;
    public bool shootIntruders = true;
    public bool shootGuards = false;
    public SpawnProjectile spawnProjectile;
    public float targetingRotationSpeed = 20.0f;
    public int shotsPerSalvo = 5;
    public float fireRate = 0.1f;

    void Start()
    {
    }

    void Updater()
    {
    }

    void CheckSight()
    {
    }

    public IEnumerator Salvo()
    {
        yield return null;
    }

    public void Update()
    {
    }
}