using UnityEditor;
using UnityEngine;
using System;
using System.Linq;

[CanEditMultipleObjects]
[CustomEditor(typeof(Transform))]
public class TransformCopyPasteEditor : Editor
{
    private static Vector3 copiedPosition;
    private static Quaternion copiedRotation;
    private static Vector3 copiedScale;
    private static bool hasCopied = false;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        Transform targetTransform = (Transform)target;

        // === トランスフォーム項目 + All Reset ボタンの全体枠 ===
        Rect totalRect = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight * 3 + 8);
        float spacing = 4f;
        float rowHeight = EditorGUIUtility.singleLineHeight + spacing;
        float allResetWidth = 22f;

        // 各行の幅調整
        Rect pRect = new Rect(totalRect.x, totalRect.y, totalRect.width - allResetWidth - spacing, EditorGUIUtility.singleLineHeight);
        Rect rRect = new Rect(pRect.x, pRect.y + rowHeight, pRect.width, EditorGUIUtility.singleLineHeight);
        Rect sRect = new Rect(pRect.x, rRect.y + rowHeight, pRect.width, EditorGUIUtility.singleLineHeight);
        Rect allResetRect = new Rect(pRect.xMax + spacing, totalRect.y, allResetWidth, rowHeight * 3 - spacing);

        DrawVector3Row(pRect, "P", targetTransform.localPosition, Vector3.zero,
            newVal => Apply(t => t.localPosition = newVal, "Change Position"),
            () => Apply(t => t.localPosition = Vector3.zero, "Reset Position")
        );

        DrawVector3Row(rRect, "R", targetTransform.localEulerAngles, Vector3.zero,
            newVal => Apply(t => t.localEulerAngles = newVal, "Change Rotation"),
            () => Apply(t => t.localEulerAngles = Vector3.zero, "Reset Rotation")
        );

        DrawVector3Row(sRect, "S", targetTransform.localScale, Vector3.one,
            newVal => Apply(t => t.localScale = newVal, "Change Scale"),
            () => Apply(t => t.localScale = Vector3.one, "Reset Scale")
        );

        if (GUI.Button(allResetRect, "↺"))
        {
            Apply(t =>
            {
                t.localPosition = Vector3.zero;
                t.localEulerAngles = Vector3.zero;
                t.localScale = Vector3.one;
            }, "Reset All Transform");
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("🛠 Transform Copy-Paste", EditorStyles.boldLabel);

        if (GUILayout.Button("📋 Copy Transform"))
        {
            var first = targets.Cast<Transform>().First();
            copiedPosition = first.localPosition;
            copiedRotation = first.localRotation;
            copiedScale = first.localScale;
            hasCopied = true;
        }

        GUI.enabled = hasCopied;

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("📥 Pos")) Apply(t => t.localPosition = copiedPosition, "Paste Position");
        if (GUILayout.Button("📥 Rot")) Apply(t => t.localRotation = copiedRotation, "Paste Rotation");
        if (GUILayout.Button("📥 Scl")) Apply(t => t.localScale = copiedScale, "Paste Scale");
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("📥 Paste All"))
        {
            foreach (Transform t in targets.Cast<Transform>())
            {
                Undo.RecordObject(t, "Paste Transform");
                t.localPosition = copiedPosition;
                t.localRotation = copiedRotation;
                t.localScale = copiedScale;
                EditorUtility.SetDirty(t);
            }
        }

        GUI.enabled = true;
        serializedObject.ApplyModifiedProperties();
    }

    void DrawVector3Row(Rect rect, string label, Vector3 value, Vector3 resetValue, Action<Vector3> onChange, Action onReset)
    {
        float spacing = 4f;
        float labelWidth = 14f;          // "P", "R", "S"の幅
        float xyzLabelWidth = 12f;       // X, Y, Z の文字幅
        float buttonWidth = 22f;

        // 全体幅からそれぞれの領域を割り振る
        float fieldWidth = (rect.width - labelWidth - buttonWidth - spacing * 8 - xyzLabelWidth * 3) / 3f;

        Rect labelRect = new Rect(rect.x, rect.y, labelWidth, rect.height);

        // Xラベルとフィールド
        Rect xLabelRect = new Rect(labelRect.xMax + spacing, rect.y, xyzLabelWidth, rect.height);
        Rect xRect = new Rect(xLabelRect.xMax + spacing, rect.y, fieldWidth, rect.height);

        // Yラベルとフィールド
        Rect yLabelRect = new Rect(xRect.xMax + spacing, rect.y, xyzLabelWidth, rect.height);
        Rect yRect = new Rect(yLabelRect.xMax + spacing, rect.y, fieldWidth, rect.height);

        // Zラベルとフィールド
        Rect zLabelRect = new Rect(yRect.xMax + spacing, rect.y, xyzLabelWidth, rect.height);
        Rect zRect = new Rect(zLabelRect.xMax + spacing, rect.y, fieldWidth, rect.height);

        Rect buttonRect = new Rect(zRect.xMax + spacing, rect.y, buttonWidth, rect.height);

        EditorGUI.LabelField(labelRect, label);

        EditorGUI.LabelField(xLabelRect, "X");
        EditorGUI.LabelField(yLabelRect, "Y");
        EditorGUI.LabelField(zLabelRect, "Z");

        EditorGUI.BeginChangeCheck();
        float x = EditorGUI.FloatField(xRect, value.x);
        float y = EditorGUI.FloatField(yRect, value.y);
        float z = EditorGUI.FloatField(zRect, value.z);
        if (EditorGUI.EndChangeCheck())
        {
            onChange(new Vector3(x, y, z));
        }

        if (GUI.Button(buttonRect, "↺"))
        {
            onReset();
        }
    }

    void Apply(Action<Transform> applyAction, string undoLabel)
    {
        foreach (Transform t in targets.Cast<Transform>())
        {
            Undo.RecordObject(t, undoLabel);
            applyAction(t);
            EditorUtility.SetDirty(t);
        }
    }
}