using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Одноразовая настройка проекта (режим ввода) из меню.
/// </summary>
public static class CookVRSetup
{
    [MenuItem("CookVR/0. Настроить проект (Input System)")]
    public static void SetInputHandling()
    {
        var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0];
        var so = new SerializedObject(settings);
        var p = so.FindProperty("activeInputHandler");
        if (p != null) { p.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); } // 2 = Both
        AssetDatabase.SaveAssets();
        Debug.Log("[CookVR] Input Handler = Both. Если Unity переспросит — выбери Yes/Restart.");
    }
}
