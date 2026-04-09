#if UNITY_EDITOR
using UnityEngine;
using System;
using UnityEditor;

[ExecuteInEditMode]
[Serializable]
public class BriefcaseProxy : MonoBehaviour
{
    private static Mesh briefcaseMesh;
    private static Quaternion briefcaseMeshRotation;

    private void OnDrawGizmos()
    {
        if (briefcaseMesh == null)
        {
            briefcaseMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/IntruderMM/Models/Briefcase01.obj");
        }

        if (briefcaseMesh == null) return;

        briefcaseMeshRotation = transform.rotation;

        Color meshColor = new Color(0.4f, 0.6f, 1f, 0.5f);
        Color wireColor = new Color(0.4f, 0.6f, 1f, 0.45f);

        Gizmos.color = wireColor;
        Gizmos.DrawWireMesh(briefcaseMesh, 0, transform.position, briefcaseMeshRotation, transform.localScale);

        Gizmos.color = meshColor;
        Gizmos.DrawMesh(briefcaseMesh, 0, transform.position, briefcaseMeshRotation, transform.localScale);
    }
}
#endif
