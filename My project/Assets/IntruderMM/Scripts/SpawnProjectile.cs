using UnityEngine;

public class SpawnProjectile : MonoBehaviour
{
    public string projectileName;
    public GameObject proj;
    public int speed = 1000;
    public bool playSound = false;
    public Sound spawnSound;
    public float fireRate = 0.00f;
    public bool canFire = true;
    private bool autoAddPhotonView = false;
    public Transform myTransform;
    public AudioSource myAudio;
    public int currentAmmo = 1;
    public int defaultAmmo = -1;
    public float forwardOffset = 1.0f;
    public bool canHitOwner = true;
    public bool useLocalPos = false;

    public void SendAmmo(int da, int ca)
    {
    }

    public void ReloadToDefault()
    {
    }

    public void NetSpawn()
    {
    }
}