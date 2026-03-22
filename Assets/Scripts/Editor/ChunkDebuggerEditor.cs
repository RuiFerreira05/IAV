using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ChunkDebugger))]
public class ChunkDebuggerEditor : Editor
{
    SerializedProperty randomizeSeedProp;
    SerializedProperty seedProp;

    void OnEnable()
    {
        randomizeSeedProp = serializedObject.FindProperty("randomizeSeed");
        seedProp = serializedObject.FindProperty("seed");
    }

    public override void OnInspectorGUI()
    {
        ChunkDebugger debugger = (ChunkDebugger)target;
        serializedObject.Update();

        EditorGUI.BeginChangeCheck();
        DrawPropertiesExcluding(serializedObject, "randomizeSeed", "seed");
        bool paramsChanged = EditorGUI.EndChangeCheck();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Seed", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(randomizeSeedProp, new GUIContent("Randomize Seed"));

        if (!randomizeSeedProp.boolValue)
        {
            EditorGUILayout.PropertyField(seedProp);
        }

        serializedObject.ApplyModifiedProperties();

        // Regenerate when parameters change
        if (paramsChanged)
        {
            Undo.RegisterFullObjectHierarchyUndo(debugger.gameObject, "Regenerate Chunks");
            debugger.GenerateChunks();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Debug Actions", EditorStyles.boldLabel);

        if (GUILayout.Button("Generate Chunks"))
        {
            if (debugger.randomizeSeed)
            {
                Undo.RecordObject(debugger, "Randomize Seed");
                debugger.seed = Random.Range(0, int.MaxValue);
            }
            Undo.RegisterFullObjectHierarchyUndo(debugger.gameObject, "Generate Chunks");
            debugger.GenerateChunks();
        }

        if (GUILayout.Button("Clear Chunks"))
        {
            Undo.RegisterFullObjectHierarchyUndo(debugger.gameObject, "Clear Chunks");
            debugger.ClearChunks();
        }
    }
}
