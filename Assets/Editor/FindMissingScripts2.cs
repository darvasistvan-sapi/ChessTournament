using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class FindMissingScripts2
{
    [MenuItem("Tools/Find And Fix Missing Scripts")]
    static void Run()
    {
        int total = 0;
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (!go.scene.IsValid()) continue;
            var components = go.GetComponents<Component>();
            foreach (var c in components)
            {
                if (c == null)
                {
                    Debug.LogWarning($"[Missing] GO: '{go.name}' path: '{GetPath(go)}'", go);
                    total++;
                    break;
                }
            }
        }
        Debug.Log($"[FindMissing] {total} objektumon van missing script.");
        if (total > 0)
        {
            foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (!go.scene.IsValid()) continue;
                int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                if (removed > 0)
                {
                    EditorUtility.SetDirty(go);
                    Debug.Log($"[Fixed] '{go.name}': {removed} eltávolítva");
                }
            }
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[FindMissing] Jelenet mentve.");
        }
    }

    static string GetPath(GameObject go)
    {
        string path = go.name;
        var t = go.transform.parent;
        while (t != null) { path = t.name + "/" + path; t = t.parent; }
        return path;
    }
}
