using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BuildingGenerator))]
public class GeneratorEditor : Editor
{
    BuildingGenerator instance;
    public override void OnInspectorGUI()
    {
        instance = (BuildingGenerator)target;
        base.OnInspectorGUI();
    }

    private void OnSceneGUI()
    {
        instance = (BuildingGenerator)target;

        if (instance.Points == null || instance.Points.Count == 0) return;

        Vector3 center = Vector3.zero;

        foreach(Vector3 points in instance.Points)
        {
            center += points;
        }

        center = center / instance.Points.Count;

        float height = instance.Height;

        Vector3 basePosition = instance.transform.position + center;
        Vector3 heightPosition = basePosition + (Vector3.up * height * instance.NumFloors);

        Handles.color = Color.green;
        Handles.CircleHandleCap(0, basePosition, Quaternion.LookRotation(Vector3.up, Vector3.forward), 2f, EventType.Repaint);
        Handles.DrawLine(basePosition, heightPosition, 3f);

        EditorGUI.BeginChangeCheck();

        Vector3 position = Handles.FreeMoveHandle(heightPosition, 1f, Vector3.up * height, Handles.SphereHandleCap);

        if (EditorGUI.EndChangeCheck())
        {
            position -= basePosition;

            float floors = position.y / height;

            if (floors <= 0) { floors = 1; }

            Undo.RecordObject(instance, "Change number of floors");

            instance.NumFloors = (int)floors;
            instance.OnValidate();
        }
        Handles.color = Color.white;
    }
}
