using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class DeleteMoveHistoryHeader
{
    [MenuItem("Tools/Delete MoveHistoryHeader")]
    public static void Run()
    {
        int deleted = 0;
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (!go.scene.IsValid()) continue;
            if (go.name == "MoveHistoryHeader")
            {
                Debug.Log($"[Delete] Törölöm: {GetPath(go)}", go);
                Object.DestroyImmediate(go);
                deleted++;
            }
        }

        if (deleted > 0)
        {
            EditorSceneManager.MarkSceneDirty(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log($"[Delete] {deleted} objektum törölve és elmentve.");
        }
        else
        {
            Debug.Log("[Delete] MoveHistoryHeader nem található a jelenetben.");
        }
    }

    static string GetPath(GameObject go)
    {
        string p = go.name;
        var t = go.transform.parent;
        while (t != null) { p = t.name + "/" + p; t = t.parent; }
        return p;
    }
}
