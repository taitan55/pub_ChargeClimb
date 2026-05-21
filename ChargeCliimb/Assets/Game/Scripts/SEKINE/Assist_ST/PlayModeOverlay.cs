#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.UIElements;

[InitializeOnLoad]
public class PlayModeOverlay
{
    private static readonly List<Type> targetWindowTypes;

    private static readonly Dictionary<EditorWindow, VisualElement> overlays = new();

    static PlayModeOverlay()
    {
        var list = new List<Type>
        {
            typeof(SceneView),
            GetEditorWindowType("UnityEditor.InspectorWindow"),
            GetEditorWindowType("UnityEditor.SceneHierarchyWindow"),
            GetEditorWindowType("UnityEditor.ProjectBrowser"),
            GetEditorWindowType("UnityEditor.AnimationWindow"),
        };

        // null‚ðœŠO‚µ‚Ä‘ã“ü
        targetWindowTypes = list.Where(x => x != null).ToList();

        EditorApplication.update += UpdateOverlay;
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private static void UpdateOverlay()
    {
        if (!EditorApplication.isPlaying)
        {
            foreach (var kvp in overlays)
            {
                if (kvp.Key != null && kvp.Value != null)
                {
                    kvp.Key.rootVisualElement.Remove(kvp.Value);
                }
            }
            overlays.Clear();
            return;
        }

        foreach (var type in targetWindowTypes)
        {
            var windows = Resources.FindObjectsOfTypeAll(type);
            foreach (EditorWindow window in windows)
            {
                if (window == null || overlays.ContainsKey(window)) continue;
                AddOverlay(window);
            }
        }
    }

    private static void AddOverlay(EditorWindow window)
    {
        var overlay = new VisualElement
        {
            pickingMode = PickingMode.Ignore,
            style =
            {
                position = Position.Absolute,
                top = 0,
                left = 0,
                right = 0,
                bottom = 0,
                backgroundColor = new Color(1f, 0f, 0f, 0.20f)
            }
        };

        window.rootVisualElement.Add(overlay);
        overlays[window] = overlay;
    }

    private static void OnSceneGUI(SceneView sceneView)
    {
        if (!EditorApplication.isPlaying) return;

        Handles.BeginGUI();
        Color overlayColor = new Color(1f, 0f, 0f, 0.1f);
        EditorGUI.DrawRect(new Rect(0, 0, sceneView.position.width, sceneView.position.height), overlayColor);
        Handles.EndGUI();
    }

    private static Type GetEditorWindowType(string typeName)
    {
        return Type.GetType(typeName + ", UnityEditor");
    }


}
#endif