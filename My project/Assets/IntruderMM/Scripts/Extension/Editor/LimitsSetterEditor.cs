using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LimitsSetter))]
public class LimitsSetterEditor : Editor
{
    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUIForChildren;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUIForChildren;
    }

    private void OnSceneGUIForChildren(SceneView sceneView)
    {
        LimitsSetter limitsSetter = (LimitsSetter)target;

        if (Selection.activeGameObject == null) return;

        Transform selectedTransform = Selection.activeGameObject.transform;

        if (selectedTransform == limitsSetter.transform ||
            selectedTransform == limitsSetter.Xn ||
            selectedTransform == limitsSetter.Xp ||
            selectedTransform == limitsSetter.Yn ||
            selectedTransform == limitsSetter.Yp ||
            selectedTransform == limitsSetter.Zn ||
            selectedTransform == limitsSetter.Zp)
        {
            DrawHandles(limitsSetter);
        }
    }

    private void DrawHandles(LimitsSetter limitsSetter)
    {
        if (limitsSetter.Xn == null || limitsSetter.Xp == null ||
            limitsSetter.Yn == null || limitsSetter.Yp == null ||
            limitsSetter.Zn == null || limitsSetter.Zp == null)
        {
            Handles.color = Color.red;
            Handles.Label(limitsSetter.transform.position, "Assign all boundary GameObjects.");
            return;
        }

        Transform t = limitsSetter.transform;

        EditorGUI.BeginChangeCheck();
        Undo.RecordObjects(new Object[] {limitsSetter.Xn,limitsSetter.Xp, limitsSetter.Yn,limitsSetter.Yp, limitsSetter.Zn,limitsSetter.Zp}, "Move Limit Boundaries");

        // X
        Handles.color = Color.red;
        Vector3 newXn = Handles.Slider(limitsSetter.Xn.position, Vector3.left);
        Vector3 newXp = Handles.Slider(limitsSetter.Xp.position, Vector3.right);

        if (newXn.x < limitsSetter.Xp.position.x - 0.01f)
            limitsSetter.Xn.position = new Vector3(newXn.x, t.position.y, t.position.z);

        if (newXp.x > limitsSetter.Xn.position.x + 0.01f)
            limitsSetter.Xp.position = new Vector3(newXp.x, t.position.y, t.position.z);

        // Y
        Handles.color = Color.green;
        Vector3 newYn = Handles.Slider(limitsSetter.Yn.position, Vector3.down);
        Vector3 newYp = Handles.Slider(limitsSetter.Yp.position, Vector3.up);

        if (newYn.y < limitsSetter.Yp.position.y - 0.01f)
            limitsSetter.Yn.position = new Vector3(t.position.x, newYn.y, t.position.z);

        if (newYp.y > limitsSetter.Yn.position.y + 0.01f)
            limitsSetter.Yp.position = new Vector3(t.position.x, newYp.y, t.position.z);

        // Z
        Handles.color = Color.blue;
        Vector3 newZn = Handles.Slider(limitsSetter.Zn.position, Vector3.back);
        Vector3 newZp = Handles.Slider(limitsSetter.Zp.position, Vector3.forward);

        if (newZn.z < limitsSetter.Zp.position.z - 0.01f)
            limitsSetter.Zn.position = new Vector3(t.position.x, t.position.y, newZn.z);

        if (newZp.z > limitsSetter.Zn.position.z + 0.01f)
            limitsSetter.Zp.position = new Vector3(t.position.x, t.position.y, newZp.z);

        if (EditorGUI.EndChangeCheck())
        {
            EditorUtility.SetDirty(limitsSetter.Xn);
            EditorUtility.SetDirty(limitsSetter.Xp);
            EditorUtility.SetDirty(limitsSetter.Yn);
            EditorUtility.SetDirty(limitsSetter.Yp);
            EditorUtility.SetDirty(limitsSetter.Zn);
            EditorUtility.SetDirty(limitsSetter.Zp);
        }

        DrawBoundingBox(limitsSetter);
    }

    private void DrawBoundingBox(LimitsSetter limitsSetter)
    {
        float XnPos = limitsSetter.Xn.position.x;
        float XpPos = limitsSetter.Xp.position.x;
        float YnPos = limitsSetter.Yn.position.y;
        float YpPos = limitsSetter.Yp.position.y;
        float ZnPos = limitsSetter.Zn.position.z;
        float ZpPos = limitsSetter.Zp.position.z;

        // define corners
        Vector3[] corners = new Vector3[]
        {
            new Vector3(XnPos, YnPos, ZnPos),
            new Vector3(XnPos, YnPos, ZpPos),
            new Vector3(XnPos, YpPos, ZnPos),
            new Vector3(XnPos, YpPos, ZpPos),
            new Vector3(XpPos, YnPos, ZnPos),
            new Vector3(XpPos, YnPos, ZpPos),
            new Vector3(XpPos, YpPos, ZnPos),
            new Vector3(XpPos, YpPos, ZpPos)
        };

        // draw edge
        Handles.color = new Color(0.5f, 0f, 0.5f);

        // draw line for edge
        Handles.DrawLine(corners[0], corners[1]);
        Handles.DrawLine(corners[1], corners[5]);
        Handles.DrawLine(corners[5], corners[4]);
        Handles.DrawLine(corners[4], corners[0]);

        Handles.DrawLine(corners[2], corners[3]);
        Handles.DrawLine(corners[3], corners[7]);
        Handles.DrawLine(corners[7], corners[6]);
        Handles.DrawLine(corners[6], corners[2]);

        Handles.DrawLine(corners[0], corners[2]);
        Handles.DrawLine(corners[1], corners[3]);
        Handles.DrawLine(corners[4], corners[6]);
        Handles.DrawLine(corners[5], corners[7]);

        Handles.color = new Color(0.5f, 0f, 0.5f, 0.2f);
        Handles.DrawAAConvexPolygon(corners[0], corners[1], corners[3], corners[2]); // front face
        Handles.DrawAAConvexPolygon(corners[4], corners[5], corners[7], corners[6]); // back face
        Handles.DrawAAConvexPolygon(corners[0], corners[2], corners[6], corners[4]); // left face
        Handles.DrawAAConvexPolygon(corners[1], corners[3], corners[7], corners[5]); // right face
        Handles.DrawAAConvexPolygon(corners[2], corners[3], corners[7], corners[6]); // top face
        Handles.DrawAAConvexPolygon(corners[0], corners[1], corners[5], corners[4]); // bottom face
    }
}