using UnityEngine;

public enum AttachmentBoneType
{
    None,
    Head,
    BeltRight,
    BeltLeft,
    Back,
    Chest
}
[System.Serializable]
public class AttachmentTransformData
{
    public bool showOnCharacter = false;
    public AttachmentBoneType attachmentBoneType;
    public Vector3 localPosition;
    public Vector3 localRotation;
    public float scaleMultiplier = 1f;
}


public class AttachmentBone : MonoBehaviour
{
    AttachmentBoneType attachmentBoneType = AttachmentBoneType.Head;
}
