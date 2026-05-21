#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;

public class ComponentFinder : EditorWindow
{
    private string searchText = "";
    private List<Type> allComponentTypes = new List<Type>();
    private List<Type> filteredTypes = new List<Type>();
    private int selectedIndex = -1;

    private List<Component> foundComponents = new List<Component>();
    private int currentIndex = -1;

    private Vector2 scrollPos;

    private GUIStyle iconStyle;
    private GUIStyle textStyle;

    [MenuItem("Tools/Component Finder")]
    private static void ShowWindow() => GetWindow<ComponentFinder>("Component Finder");

    private void OnEnable()
    {
        allComponentTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => { try { return a.GetTypes(); } catch { return Array.Empty<Type>(); } })
            .Where(t => typeof(Component).IsAssignableFrom(t) && !t.IsAbstract)
            .OrderBy(t => t.FullName)
            .ToList();

        filteredTypes = new List<Type>(allComponentTypes);
    }

    private void CacheGUIStyles()
    {
        if (iconStyle == null)
            iconStyle = new GUIStyle(GUI.skin.button)
            {
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0),
                alignment = TextAnchor.MiddleCenter
            };

        if (textStyle == null)
            textStyle = new GUIStyle(GUI.skin.button)
            {
                normal = { textColor = Color.white },
                fontSize = 16,
                alignment = TextAnchor.MiddleLeft
            };
    }

    private void OnGUI()
    {
        CacheGUIStyles();

        Event e = Event.current;
        if (EditorWindow.focusedWindow == this
            && e.type == EventType.KeyDown
            && (e.keyCode == KeyCode.LeftAlt || e.keyCode == KeyCode.RightAlt || e.keyCode == KeyCode.Return))
        {
            if (foundComponents.Count > 0)
            {
                SelectNext();
                e.Use();
            }
        }

        GUILayout.Label("コンポーネント検索 (AddComponent風)", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        string newSearchText = EditorGUILayout.TextField("検索ワード", searchText);
        if (EditorGUI.EndChangeCheck())
        {
            searchText = newSearchText;
            selectedIndex = -1;
            FilterList();
            Repaint();
        }

        GUILayout.Space(5);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("次を選択", GUILayout.Width(200))) SelectNext();
        GUILayout.FlexibleSpace();
        GUILayout.Label($"見つかった数: {foundComponents.Count}", GUILayout.Width(120));
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(5);

        float rowHeight = 32f;
        int visibleRows = 15;
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(rowHeight * visibleRows));
        for (int i = 0; i < filteredTypes.Count; i++)
        {
            var type = filteredTypes[i];
            Texture icon = EditorGUIUtility.ObjectContent(null, type).image;

            Color prevColor = GUI.backgroundColor;
            if (i == selectedIndex) GUI.backgroundColor = new Color(1f, 1f, 0f, 1f);

            EditorGUILayout.BeginHorizontal("box");

            if (GUILayout.Button(icon, iconStyle, GUILayout.Width(24), GUILayout.Height(24))
                || GUILayout.Button(type.FullName, textStyle))
            {
                selectedIndex = i;
                SearchComponents(filteredTypes[selectedIndex]);
                Repaint();
            }

            EditorGUILayout.EndHorizontal();
            GUI.backgroundColor = prevColor;
        }
        EditorGUILayout.EndScrollView();
    }

    private void FilterList()
    {
        filteredTypes = string.IsNullOrEmpty(searchText)
            ? new List<Type>(allComponentTypes)
            : allComponentTypes.Where(t => t.FullName.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

        selectedIndex = filteredTypes.Count == 0 ? -1 : Math.Min(selectedIndex, filteredTypes.Count - 1);
    }

    private void SearchComponents(Type type)
    {
        foundComponents.Clear();
        currentIndex = -1;

        foreach (var obj in Resources.FindObjectsOfTypeAll(type).OfType<Component>())
        {
            if (obj.gameObject.scene.isLoaded) foundComponents.Add(obj);
        }

        Debug.Log($"{type.Name} を持つオブジェクト数: {foundComponents.Count}");
    }

    private void SelectNext()
    {
        if (foundComponents.Count == 0) return;

        currentIndex = (currentIndex + 1) % foundComponents.Count;
        Selection.activeObject = foundComponents[currentIndex].gameObject;
        EditorGUIUtility.PingObject(foundComponents[currentIndex].gameObject);
    }
}
#endif