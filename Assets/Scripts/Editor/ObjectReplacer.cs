using UnityEditor;
using UnityEngine;

public class ObjectReplacer : EditorWindow
{
    GameObject newObjectPrefab;

    [MenuItem("Tools/Object Replacer")]
    public static void ShowWindow()
    {
        GetWindow<ObjectReplacer>("Object Replacer");
    }

    void OnGUI()
    {
        GUILayout.Label("Objeleri Deðiþtir", EditorStyles.boldLabel);

        newObjectPrefab = (GameObject)EditorGUILayout.ObjectField("Yeni Obje (Prefab):", newObjectPrefab, typeof(GameObject), false);

        if (GUILayout.Button("Seçili Objeleri Deðiþtir"))
        {
            ReplaceSelectedObjects();
        }
    }

    void ReplaceSelectedObjects()
    {
        if (newObjectPrefab == null)
        {
            Debug.LogError("Lütfen önce yeni bir obje (Prefab) seçin!");
            return;
        }

        foreach (GameObject oldObj in Selection.gameObjects)
        {
            GameObject newObj = (GameObject)PrefabUtility.InstantiatePrefab(newObjectPrefab);

            if (newObj == null)
            {
                newObj = Instantiate(newObjectPrefab);
                newObj.name = newObjectPrefab.name;
            }

            newObj.transform.position = oldObj.transform.position;
            newObj.transform.rotation = oldObj.transform.rotation;
            newObj.transform.localScale = oldObj.transform.localScale;
            newObj.transform.parent = oldObj.transform.parent;

            Undo.RegisterCreatedObjectUndo(newObj, "Created New Object");
            Undo.DestroyObjectImmediate(oldObj);
        }
    }
}