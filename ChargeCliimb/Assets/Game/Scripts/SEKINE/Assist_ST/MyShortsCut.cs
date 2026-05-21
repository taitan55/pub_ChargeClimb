using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.ShortcutManagement;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MyShortsCut
{

    #region//ALT+10キーでシーン読み込み 0今のシーン 1登録順
    // シーンパス一覧を BuildSettings から取得
    private static List<string> ScenePaths => GetBuildScenes();

    private static List<string> GetBuildScenes()
    {
        var scenes = new List<string>();
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled)
                scenes.Add(scene.path);
        }
        return scenes;
    }

    // 0: 現在のシーンを再読み込み
    [Shortcut("MyTools/Reload Current Scene", KeyCode.Alpha0, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Reload Current Scene (Keypad)", KeyCode.Keypad0, ShortcutModifiers.Alt)]
    static void ReloadCurrentScene()
    {
        string currentScenePath = SceneManager.GetActiveScene().path;
        if (!string.IsNullOrEmpty(currentScenePath))
        {
            EditorSceneManager.OpenScene(currentScenePath);
            Debug.Log($"🔄 シーンを再読み込み: {currentScenePath}");
        }
        else
        {
            Debug.LogWarning("⚠ 現在のシーンのパスが取得できませんでした（保存されていない？）");
        }
    }

    // 1〜9のショートカット → BuildSettingsのシーンを読み込み
    [Shortcut("MyTools/Load Scene 1", KeyCode.Alpha1, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 1 (Keypad)", KeyCode.Keypad1, ShortcutModifiers.Alt)]
    static void LoadScene1() => LoadSceneByIndex(0);

    [Shortcut("MyTools/Load Scene 2", KeyCode.Alpha2, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 2 (Keypad)", KeyCode.Keypad2, ShortcutModifiers.Alt)]
    static void LoadScene2() => LoadSceneByIndex(1);

    [Shortcut("MyTools/Load Scene 3", KeyCode.Alpha3, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 3 (Keypad)", KeyCode.Keypad3, ShortcutModifiers.Alt)]
    static void LoadScene3() => LoadSceneByIndex(2);

    [Shortcut("MyTools/Load Scene 4", KeyCode.Alpha4, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 4 (Keypad)", KeyCode.Keypad4, ShortcutModifiers.Alt)]
    static void LoadScene4() => LoadSceneByIndex(3);

    [Shortcut("MyTools/Load Scene 5", KeyCode.Alpha5, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 5 (Keypad)", KeyCode.Keypad5, ShortcutModifiers.Alt)]
    static void LoadScene5() => LoadSceneByIndex(4);

    [Shortcut("MyTools/Load Scene 6", KeyCode.Alpha6, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 6 (Keypad)", KeyCode.Keypad6, ShortcutModifiers.Alt)]
    static void LoadScene6() => LoadSceneByIndex(5);

    [Shortcut("MyTools/Load Scene 7", KeyCode.Alpha7, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 7 (Keypad)", KeyCode.Keypad7, ShortcutModifiers.Alt)]
    static void LoadScene7() => LoadSceneByIndex(6);

    [Shortcut("MyTools/Load Scene 8", KeyCode.Alpha8, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 8 (Keypad)", KeyCode.Keypad8, ShortcutModifiers.Alt)]
    static void LoadScene8() => LoadSceneByIndex(7);

    [Shortcut("MyTools/Load Scene 9", KeyCode.Alpha9, ShortcutModifiers.Alt)]
    [Shortcut("MyTools/Load Scene 9 (Keypad)", KeyCode.Keypad9, ShortcutModifiers.Alt)]
    static void LoadScene9() => LoadSceneByIndex(8);

    // 共通シーン読み込み処理
    static void LoadSceneByIndex(int index)
    {
        var paths = ScenePaths;
        if (index >= 0 && index < paths.Count)
        {
            string scenePath = paths[index];
            if (System.IO.File.Exists(scenePath))
            {
                EditorSceneManager.OpenScene(scenePath);
                Debug.Log($"✅ シーンを読み込み: {scenePath}");
            }
            else
            {
                Debug.LogWarning($"❌ シーンファイルが存在しません: {scenePath}");
            }
        }
        else
        {
            Debug.LogWarning($"⚠ インデックス {index + 1} は BuildSettings に登録されていません");
        }
    }
    #endregion
}


