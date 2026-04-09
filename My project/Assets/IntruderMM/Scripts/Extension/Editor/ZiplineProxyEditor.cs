#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Assets.IntruderMM.Editor;

[CustomEditor(typeof(ZiplineProxy))]
public class ZiplineProxyEditor : Editor
{
    SerializedProperty startPoint;
    SerializedProperty endPoint;
    SerializedProperty zipSpeed;
    SerializedProperty numberOfVertices;
    SerializedProperty maxGravityDangle;
    SerializedProperty forceDismountAtPercent;

    static bool showColliders = false;

    void OnEnable()
    {
        startPoint = serializedObject.FindProperty("startPoint");
        endPoint = serializedObject.FindProperty("endPoint");
        zipSpeed = serializedObject.FindProperty("zipSpeed");
        numberOfVertices = serializedObject.FindProperty("numberOfVertices");
        maxGravityDangle = serializedObject.FindProperty("maxGravityDangle");
        forceDismountAtPercent = serializedObject.FindProperty("forceDismountAtPercent");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUI.BeginChangeCheck();

        EditorGUILayout.PropertyField(startPoint);
        EditorGUILayout.PropertyField(endPoint);
        EditorGUILayout.PropertyField(zipSpeed);
        EditorGUILayout.PropertyField(numberOfVertices);
        EditorGUILayout.PropertyField(maxGravityDangle);
        EditorGUILayout.PropertyField(forceDismountAtPercent);

        EditorGUILayout.Space();

        bool newShowColliders = EditorGUILayout.Toggle("Show Zipline Colliders", showColliders);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(target, "Modify ZiplineProxy Properties");
            serializedObject.ApplyModifiedProperties();

            if (showColliders != newShowColliders)
            {
                Undo.RecordObject(target, "Toggle Show Colliders");
                showColliders = newShowColliders;
            }

            EditorUtility.SetDirty(target);
        }
        else
        {
            serializedObject.ApplyModifiedProperties();
        }
    }

    void OnSceneGUI()
    {
        var proxy = (ZiplineProxy)target;

        if (proxy.startPoint == null || proxy.endPoint == null)
        {
            return;
        }

        int verts = Mathf.Max(proxy.numberOfVertices, 2);

        Handles.color = new Color(0f, 0f, 0f, 1f);
        Vector3[] positions = new Vector3[verts];
        for (int i = 0; i < verts; i++)
        {
            float ratio = i / (float)(verts - 1);
            positions[i] = GetLinePosition(proxy.startPoint.transform.position, proxy.endPoint.transform.position, ratio, proxy.maxGravityDangle);
        }
        Handles.DrawAAPolyLine(10f, positions);

        if (showColliders)
        {
            float radius = 0.4f;

            Handles.color = new Color(1.0f, 0.5f, 0.0f, 0.85f);
            for (int i = 1; i < positions.Length; i++)
            {
                DrawCapsule(positions[i - 1], positions[i], radius);
            }

            Handles.color = new Color(0.3f, 0.7f, 0.3f, 0.6f);
            Vector3 startPos = proxy.startPoint.transform.position;
            Handles.SphereHandleCap(GUIUtility.GetControlID(FocusType.Passive), startPos, Quaternion.identity, 0.75f * 2f, EventType.Repaint);
        }
    }

    Vector3 GetLinePosition(Vector3 start, Vector3 end, float ratio, float maxDangle)
    {
        Vector3 delta = end - start;
        float sinRatio = Mathf.Sin(ratio * Mathf.PI);
        Vector3 dangleOffset = Vector3.down * sinRatio * maxDangle;
        return start + delta * ratio + dangleOffset;
    }

    void DrawCapsule(Vector3 p1, Vector3 p2, float radius)
    {
        Vector3 segment = p2 - p1;
        float length = segment.magnitude;
        if (length < 0.0001f)
        {
            return;
        }

        Vector3 dir = segment.normalized;

        Handles.color = new Color(0.3f, 0.7f, 0.3f, 0.6f);

        Vector3 side1 = Vector3.Cross(dir, Vector3.up);
        if (side1.sqrMagnitude < 0.001f)
        {
            side1 = Vector3.Cross(dir, Vector3.right);
        }
        side1.Normalize();
        Vector3 side2 = Vector3.Cross(dir, side1);

        Vector3 p1a = p1 + side1 * radius;
        Vector3 p1b = p1 - side1 * radius;
        Vector3 p1c = p1 + side2 * radius;
        Vector3 p1d = p1 - side2 * radius;

        Vector3 p2a = p2 + side1 * radius;
        Vector3 p2b = p2 - side1 * radius;
        Vector3 p2c = p2 + side2 * radius;
        Vector3 p2d = p2 - side2 * radius;

        Handles.DrawLine(p1a, p2a);
        Handles.DrawLine(p1b, p2b);
        Handles.DrawLine(p1c, p2c);
        Handles.DrawLine(p1d, p2d);

        Handles.SphereHandleCap(GUIUtility.GetControlID(FocusType.Passive), p1, Quaternion.identity, radius * 2f, EventType.Repaint);
        Handles.SphereHandleCap(GUIUtility.GetControlID(FocusType.Passive), p2, Quaternion.identity, radius * 2f, EventType.Repaint);
    }
}
#endif
