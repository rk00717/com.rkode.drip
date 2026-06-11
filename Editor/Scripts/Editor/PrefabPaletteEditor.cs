using UnityEngine;
using UnityEditor;
using ColorUtility = RKode.Utils.ColorUtility;

namespace RKode.DRIP {
public class PrefabPaletteEditor : EditorWindow {
    private static PrefabPaletteEditor _window;

    private static PrefabPalette _palette;
    private static PrefabPalette _workingCopy;

    private static SerializedObject _so;
    private static SerializedProperty _prefabsProp;

    public static PrefabPalette Palette {
        get => _palette;
        set {
            _palette = value;
            if(_palette == null) return;

            _workingCopy = Instantiate(_palette);

            if (_workingCopy != null) {
                _so = new SerializedObject(_workingCopy);
                _prefabsProp = _so.FindProperty("prefabs");
            }else {
                _so = null;
                _prefabsProp = null;
            }
        }
    }

    [MenuItem(itemName: "RKode/DRIP/Palette Editor", priority = 1)]
    public static void ShowWindow() {
        _window = GetWindow<PrefabPaletteEditor>();
        _window.titleContent = new GUIContent("AddPaletteItem");
        _window.Show();
    }

    public static void ShowWindow(PrefabPalette palette) {
        Palette = palette;
        ShowWindow();
    }

    public void OnDestroy() {
        Palette = null;
    }

    private void OnGUI() {
        if(Palette == null) {
            EditorGUILayout.HelpBox("Please provide a palette reference for editing.", MessageType.Warning);
            Palette = (PrefabPalette) EditorGUILayout.ObjectField("Palette", _palette, typeof(PrefabPalette), false);

            return;
        }

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Palette Name", GUILayout.Width(EditorGUIUtility.labelWidth));
        _workingCopy.paletteName = EditorGUILayout.TextField(_workingCopy.paletteName);
        EditorGUILayout.EndHorizontal();

        _so.Update();
        EditorGUILayout.PropertyField(_prefabsProp, new GUIContent("Prefabs"), true);
        _so.ApplyModifiedProperties();
        
        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Cancel", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            CloseWindow();
        }

        if (GUILayout.Button("Save", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            SavePalette();
        }

        if (GUILayout.Button("Save & Close", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            SaveAndClosePalette();
        }
        EditorGUILayout.EndHorizontal();

        Color originalColor = GUI.backgroundColor;
        GUI.backgroundColor = ColorUtility.HexToColor("#b91821ff");
        if (GUILayout.Button("Delete", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            _palette.TryDeletePalette(() => CloseWindow());
        }
        GUI.backgroundColor = originalColor;
    }

    private void CloseWindow() {
        _window.Close();
    }

    private void SavePalette() {
        _palette.SavePalette(_workingCopy);
    }

    private void SaveAndClosePalette() {
        SavePalette();
        CloseWindow();
    }
}
}