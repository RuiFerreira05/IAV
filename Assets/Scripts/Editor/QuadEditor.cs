using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Quad))]
public class QuadEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Quad quad = (Quad)target;

        if (GUILayout.Button("Test"))
        {
            quad.render();
        }
    }
}