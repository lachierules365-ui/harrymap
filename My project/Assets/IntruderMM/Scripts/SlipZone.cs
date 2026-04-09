using UnityEngine;

public class SlipZone : MonoBehaviour
{
    public SlipZoneType slipType;
}

public enum SlipZoneType
{
    OnFall,
    OnTouch
}
