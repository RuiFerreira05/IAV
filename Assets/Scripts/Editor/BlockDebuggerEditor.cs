using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BlockDebugger))]
public class BlockDebuggerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        // bool enabled = false;
        // BlockDebugger blockDebugger = (BlockDebugger)target;

        // if (GUILayout.Button("Test") && !enabled)
        // {
        //     blockDebugger.Run();
        //     enabled = true;
        // }
    }
}