using UnityEngine;
using UnityEditor;

public static class RemoveMeshyBridgeMissing
{
    [MenuItem("Tools/Fix MeshyBridge Missing Scripts")]
public static void Fix()
    {
        GameObject go = null;
        foreach (var g in Resources.FindObjectsOfTypeAll<GameObject>())
            if (g.name == "MeshyBridge") { go = g; break; }

        if (go == null) { Debug.LogError("[Fix] MeshyBridge nem található!"); return; }

        Debug.Log($"[Fix] MeshyBridge found. Components:");
        var comps = go.GetComponents<Component>();
        for (int i = 0; i < comps.Length; i++)
        {
            if (comps[i] == null)
                Debug.LogWarning($"  [{i}] NULL component!");
            else
                Debug.Log($"  [{i}] {comps[i].GetType().FullName}");
        }

        // Also check serialized object for missing script references
        var so = new SerializedObject(go);
        var prop = so.GetIterator();
        while (prop.Next(true))
        {
            if (prop.propertyType == SerializedPropertyType.ObjectReference &&
                prop.objectReferenceValue == null &&
                prop.objectReferenceInstanceIDValue != 0)
            {
                Debug.LogWarning($"  SerializedProp missing ref: {prop.propertyPath}");
            }
        }

        int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
        EditorUtility.SetDirty(go);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log($"[Fix] MeshyBridge: {removed} hiányzó MonoBehaviour eltávolítva.");
    }
}
