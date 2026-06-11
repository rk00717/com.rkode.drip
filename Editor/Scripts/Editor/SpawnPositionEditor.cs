using UnityEngine;
using UnityEditor;
using RKode.Utils;

namespace RKode.DRIP {
public class SpawnPositionEditor : EditorWindow {
    private static SpawnPositionEditor _window;
    private PlacementToolkitSettingSO _settings;

    [MenuItem(itemName: "RKode/DRIP/Spawn Position Editor", priority = 1)]
    public static void ShowWindow() {
        _window = GetWindow<SpawnPositionEditor>();
        _window.titleContent = new GUIContent("SpawnPosition");
        _window.Show();
    }

    public static void CloseWindow() {
        _window?.Close();
    }

    private void OnGUI() {
        if (_settings == null) {
            EditorGUILayout.HelpBox("Settings not loaded.", MessageType.Warning);
            return;
        }

        var spawnList = _settings.spawnProperties;
        if (spawnList == null) return;

        for (int i = 0; i < spawnList.Count; i++) {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField($"Spawn Point {i + 1}");
            spawnList[i].position = EditorGUILayout.Vector3Field("Position", spawnList[i].position);
            spawnList[i].normal = EditorGUILayout.Vector3Field("Normal", spawnList[i].normal);
            EditorGUILayout.EndVertical();
        }

        if (GUILayout.Button("Add Spawn Point")) {
            Undo.RecordObject(_settings, "Add Spawn Point");
            spawnList.Add(new SpawnProperty {
                position = SceneUtility.GetSceneCenterPosition(),
                normal = Vector3.up
            });
            UnityEditor.EditorUtility.SetDirty(_settings);
        }

    }

    private void OnEnable() {
        if(_settings == null)
            _settings = AssetLoader.LoadSettings();
    }
}
}