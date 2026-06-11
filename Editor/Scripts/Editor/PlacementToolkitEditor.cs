using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System;
using RKode.Utils.Editor;
using ColorUtility = RKode.Utils.ColorUtility;

namespace RKode.DRIP {
public class PlacementToolkitEditor : EditorWindow {
    private static PlacementToolkitEditor _editorWindow;
    private bool _isInFocus = false;
    public bool IsInFocus => _isInFocus;

    private PlacementToolkit _toolkit;
    private PlacementToolkitSettingSO _settings;
    private PlacementToolkitOverlay _overlay;

    private const int MIN_WINDOW_WIDTH = 472;
    private const int SCROLLBAR_WIDTH = 2;

    public int SelectedPoint { private set; get; }
    public Vector3 MousePos { private set; get; }

    private Vector2 _windowScrollPos;
    private Vector2 _paletteGridScrollPos;

    private bool _spawnPositionWindowOpen;

    [MenuItem(itemName: "RKode/DRIP/Placement Editor", priority = 0)]
    public static void ShowWindow() {
        _editorWindow = GetWindow<PlacementToolkitEditor>();
        _editorWindow.titleContent = new GUIContent("Placement Toolkit");

        _editorWindow.OnInitialize();
        _editorWindow.Show();
    }

    private void OnGUI() {
        if (_settings == null) {
            EditorGUILayout.HelpBox("Settings not loaded.", MessageType.Warning);
            return;
        } 
        // else {
        //     Undo.RecordObject(_settings, "ObjectPopulator Settings");
        // }

        var windowStyle = new GUIStyle(GUI.skin.box){
            padding = new RectOffset(10, 10, 10, 10),
            margin = new RectOffset(0, SCROLLBAR_WIDTH, 0, 0),
        };
        _windowScrollPos = EditorGUILayout.BeginScrollView(
            _windowScrollPos, 
            windowStyle, 
            GUILayout.Width(Mathf.Max(MIN_WINDOW_WIDTH-20, position.width))
        );

        EditorGUILayout.Space(5);
        DrawTitle("Placement Toolkit".ToUpper());
        EditorGUILayout.Space(5);

        DrawBasicSettings();
        EditorGUILayout.Space(10);
        DrawExtraOptions();
        EditorGUILayout.Space(10);
        DrawAdvanceSettings();

        EditorGUILayout.EndScrollView();
    }

    private void OnSceneGUI(SceneView _) {
        if (_settings == null) {
            EditorGUILayout.HelpBox("Settings not loaded.", MessageType.Warning);
            return;
        } 

        if(_settings.debug.showGizmos) {
            _toolkit.GetMethod(_settings.placementType).OnSceneGUI(this, _settings.debug);
            VisualizeSpawnPositions();
        }
    }

    private void OnEnable() {
        if(_settings == null)
            _settings = AssetLoader.LoadSettings();
        
        if(_toolkit == null)
            _toolkit = new PlacementToolkit(this, _settings);

        if (_overlay == null) {
            _overlay = new PlacementToolkitOverlay(this, _settings);
            SceneView.AddOverlayToActiveView(_overlay);
            _overlay.displayed = true; 

            EditorApplication.update += UpdateOverlay;
        }

        FindPalette();
    }

    private void OnFocus() {
        _isInFocus = true;
        RefreshWindow();
    }

    private void OnLostFocus() {
        _isInFocus = false;
    }

    private void OnDisable() {
        autoRepaintOnSceneChange = false;

        if (_overlay != null) {
            EditorApplication.update -= UpdateOverlay;
            SceneView.RemoveOverlayFromActiveView(_overlay);
        }
    }

    private void OnDestroy() {
        SceneView.duringSceneGui -= OnSceneGUI;

        if (_overlay != null) {
            EditorApplication.update -= UpdateOverlay;
            SceneView.RemoveOverlayFromActiveView(_overlay);
            _overlay = null;
        }

        if (_editorWindow == this) {
            _editorWindow = null;
        }

        _toolkit = null;
        _settings = null;
    }

    public void OnInitialize() {
        _editorWindow.position = new Rect(position.x, position.y, MIN_WINDOW_WIDTH + 20 + SCROLLBAR_WIDTH, position.height);
        _settings = AssetLoader.LoadSettings();
        _toolkit = new PlacementToolkit(this, _settings);

        FindPalette();
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void UpdateOverlay() {
        if(_overlay == null) return;

        _overlay.Repaint();
    }

    private void FindPalette() {
        _settings.PrefabPalette.Clear();

        string[] guids = AssetDatabase.FindAssets("t:PrefabPalette", new string[]{ Constant.PALETTE_PATH });
        foreach (string guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            PrefabPalette palette = AssetDatabase.LoadAssetAtPath<PrefabPalette>(path);
            if (palette != null)
                _settings.PrefabPalette.Add(palette);
        }

        EditorUtility.SetDirty(_settings);
        Repaint();
    }

    private void RefreshWindow() {
        OnEnable();
        Repaint();
    }

#region OnGUIDraw

    private void DrawMinMaxField(string title, ref float minTarget, ref float maxTarget) {
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField(title, GUILayout.Width(EditorGUIUtility.labelWidth));

        EditorGUILayout.LabelField("Min", GUILayout.Width(40));
        minTarget = EditorGUILayout.FloatField(minTarget);

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField("Max", GUILayout.Width(40));
        maxTarget = EditorGUILayout.FloatField(maxTarget);

        EditorGUILayout.EndHorizontal();
    }

    private void DrawTitle(string title, int fontSize = 18, Color color = default) {
        GUIStyle headerStyle = new GUIStyle(GUI.skin.label);
        headerStyle.alignment = TextAnchor.MiddleCenter; 
        headerStyle.fontSize = fontSize;
        headerStyle.fontStyle = FontStyle.Bold;

        var finalColor = (color == default)? ColorUtility.HexToColor("#7df3f3ff") : color;
        headerStyle.normal.textColor = finalColor;
        headerStyle.hover.textColor = finalColor;
        headerStyle.active.textColor = finalColor;
        headerStyle.focused.textColor = finalColor;

        GUILayout.Label(title, headerStyle);
    }

    private void DrawBasicSettings() {
        DrawPrefabPalette();
        EditorGUILayout.Space(10);

        RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
            borderColor = ColorUtility.HexToColor("#f3bc25ff")
        });
        GUILayout.Label("Basic Settings", EditorStyles.boldLabel);

        var placementMode = (PlacementMode) EditorGUILayout.EnumPopup("Placement Mode", _settings.placementMode);
        if (placementMode != _settings.placementMode) {
            _settings.placementMode = placementMode;
            _toolkit.UpdateYPositions();
        }
        _settings.placementType = (PlacementType) EditorGUILayout.EnumPopup("Placement Type", _settings.placementType);
        _settings.layerMask = EditorGUILayout.MaskField("Layer Mask", _settings.layerMask, UnityEditorInternal.InternalEditorUtility.layers);

        EditorGUILayout.Space(5);
        _toolkit.GetMethod(_settings.placementType)?.OnEditorGUI();
        var canEdit = _toolkit.GetMethod(_settings.placementType).CanEdit;
        if(GUILayout.Button($"{(canEdit? "Disable" : "Enable")} Edit", GUILayout.Height(EditorGUIUtility.singleLineHeight * 1.5f))) {
            _toolkit.GetMethod(_settings.placementType).CanEdit = !canEdit;
        }

        EditorGUILayout.Space(5);
        _settings.advanceMode = EditorGUILayout.Toggle("Advanced Mode", _settings.advanceMode);

        RoundedPanelLayout.EndRoundedBox();
    }

    private void DrawPrefabPalette() {
        if (_settings.PrefabPalette.Count == 0){
            RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
                borderColor = ColorUtility.HexToColor("#74f1ebff")
            });

            EditorGUILayout.HelpBox("No palettes found. Create one via the button below.", MessageType.Warning);
            DrawCreatePaletteBtn();

            RoundedPanelLayout.EndRoundedBox();
            return;
        }

        RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
            borderColor = ColorUtility.HexToColor("#74f1ebff")
        });

        GUILayout.Label("Prefab Settings", EditorStyles.boldLabel);
        PrefabPalette currentPalette = _settings.CurrentPalette;
        string[] paletteNames = _settings.PrefabPalette.ConvertAll(p => p.paletteName).ToArray();
        _settings.SelectedPaletteIndex = EditorGUILayout.Popup("Current Palette", _settings.SelectedPaletteIndex, paletteNames);

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(currentPalette.paletteName, EditorStyles.boldLabel);

        var paletteStyle = new GUIStyle() {
            padding = new RectOffset(4, 4, 4, 4),
        };
        _paletteGridScrollPos = EditorGUILayout.BeginScrollView(
            _paletteGridScrollPos,
            false,
            false,
            GUIStyle.none,
            GUI.skin.verticalScrollbar,
            paletteStyle,
            GUILayout.Height(210f),
            GUILayout.ExpandWidth(true)
        );

        DrawPrefabGrid(currentPalette.prefabs);
        EditorGUILayout.EndScrollView();
        EditorGUILayout.Space();
        EditorGUILayout.EndVertical();

        _settings.pickRandomFromPalette = EditorGUILayout.Toggle("Pick Random", _settings.pickRandomFromPalette);
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button($"Remove Selected Prefab", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            var prefab = _settings.CurrentPrefab;
            _settings.CurrentPalette.prefabs.Remove(prefab);
            EditorUtility.SetDirty(_settings.CurrentPalette);
            AssetDatabase.SaveAssets();
        }

        if (GUILayout.Button($"Edit Palette ({currentPalette.paletteName})", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            PrefabPaletteEditor.ShowWindow(_settings.CurrentPalette);
        }

        EditorGUILayout.EndHorizontal();
        DrawCreatePaletteBtn();

        RoundedPanelLayout.EndRoundedBox();
    }

    private void DrawCreatePaletteBtn() {
        if (GUILayout.Button("Create New Palette", GUILayout.Height(EditorGUIUtility.singleLineHeight * 2))) {
            PrefabPalette.CreateNewPalette();
            RefreshWindow();
        }
    }

    private void DrawPrefabGrid(List<GameObject> prefabs) {
        bool isEmpty = prefabs == null || prefabs.Count == 0;

        int halfSpacing = 4;
        int thumbnailSize = 74;
        int totalCells = Mathf.Max(isEmpty? 0:prefabs.Count + 1, 1);
        int columns = Mathf.Max(5, Mathf.FloorToInt(position.width/(thumbnailSize + (halfSpacing * 2)))-1);
        int rows = Mathf.CeilToInt(totalCells / (float) columns);

        RoundedPanelStyle borderStyle = new RoundedPanelStyle(new GUIStyle {
            fixedHeight = thumbnailSize,
            fixedWidth = thumbnailSize,
            padding = new RectOffset(0, 0, 0, 0),
            margin = new RectOffset(2, 2, 2, 2)
        }) {
            radius = 2f,
            borderWidth = 4f,
        };

        EditorGUILayout.BeginVertical();
        for (int row = 0; row < rows; row++) {
            GUILayout.Space(halfSpacing);
            EditorGUILayout.BeginHorizontal();
            for (int col = 0; col < columns; col++) {
                GUILayout.Space(halfSpacing);
                int index = row * columns + col;
                borderStyle.borderColor = ColorUtility.HexToColor("#0000003b");
                if(isEmpty || index >= prefabs.Count) {
                    DrawAddPrefabOption(thumbnailSize, borderStyle);
                    break;
                }else {
                    if(index == _settings.SelectedPrefabIndex)
                        borderStyle.borderColor = ColorUtility.HexToColor("#9af136ff");

                    DrawPrefabSelector(prefabs[index], thumbnailSize, borderStyle, () => {
                        _settings.SelectedPrefabIndex = index;
                    });
                }
                GUILayout.Space(halfSpacing);
            }
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(halfSpacing);
        }
        EditorGUILayout.EndVertical();
    }

    public void DrawPrefabSelector(GameObject prefab, int thumbnailSize, RoundedPanelStyle style, Action onSelect) {
        RoundedPanelLayout.BeginRoundedBox(style);
        Rect boxRect = GUILayoutUtility.GetRect(thumbnailSize, thumbnailSize, GUILayout.ExpandWidth(false), GUILayout.ExpandHeight(false));
        GUI.BeginGroup(boxRect);

        Texture2D preview = AssetPreview.GetAssetPreview(prefab) ?? AssetPreview.GetMiniThumbnail(prefab);
        Rect btnRect = new Rect(0, 0, boxRect.width, boxRect.height);
        GUIStyle thumbnailButtonStyle = new GUIStyle(GUIStyle.none) {
            margin  = new RectOffset(0, 0, 0, 0),
            padding = new RectOffset(0, 0, 0, 0),
            border  = new RectOffset(0, 0, 0, 0)
        };

        // Draw button (preview image)
        if (GUI.Button(btnRect, preview, thumbnailButtonStyle)) {
            onSelect?.Invoke();
        }

        GUI.EndGroup();
        RoundedPanelLayout.EndRoundedBox();
    }

    private void DrawAddPrefabOption(int thumbnailSize, RoundedPanelStyle style) {
        RoundedPanelLayout.BeginRoundedBox(style);
        Rect boxRect = GUILayoutUtility.GetRect(thumbnailSize, thumbnailSize, GUILayout.ExpandWidth(false), GUILayout.ExpandHeight(false));
        GUI.BeginGroup(boxRect);

        Rect addBtnRect = new Rect(0, 0, boxRect.width, boxRect.height);
        GUIStyle btnStyle = new GUIStyle(GUI.skin.button) {
            fontSize = 40,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            contentOffset = new Vector2(0, -3),
        };
        if (GUI.Button(addBtnRect, "+", btnStyle)) {
            AddPrefabsToPalette();
        }

        GUI.EndGroup();
        RoundedPanelLayout.EndRoundedBox();
    }

    private void AddPrefabsToPalette() {
        var prefabs = _settings.CurrentPalette.prefabs;
        int addedCount = 0;

        foreach (var obj in Selection.objects) {
            if (obj is GameObject go && EditorUtility.IsPersistent(go)) {
                if (!prefabs.Contains(go)) {
                    prefabs.Add(go);
                    addedCount++;
                }
            }
        }

        if (addedCount > 0) {
            EditorUtility.SetDirty(_settings.CurrentPalette);
            AssetDatabase.SaveAssets();
            Repaint();
        } else {
            EditorUtility.DisplayDialog(
                "Invalid Selection",
                "Please select one or more prefab (GameObject) assets in the Project window.",
                "OK"
            );
        }
    }

    private void DrawExtraOptions() {
        RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
            borderColor = ColorUtility.HexToColor("#6685eeff")
        });

        GUILayout.Label("Extra Options", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh Editor")) { 
            RefreshWindow();
        }

        if(GUILayout.Button($"{(_spawnPositionWindowOpen? "Close" : "Open")} Spawn Position")) {
            _spawnPositionWindowOpen = !_spawnPositionWindowOpen;
            if(_spawnPositionWindowOpen) 
                SpawnPositionEditor.ShowWindow();
            else
                SpawnPositionEditor.CloseWindow();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if(GUILayout.Button("Calculate Spawn Points")) _toolkit.CalculateSpawnPosition();
        if(GUILayout.Button("Spawn Prefab")) _toolkit.SpawnPrefabs();
        EditorGUILayout.EndHorizontal();

        RoundedPanelLayout.EndRoundedBox();
    }

    private void DrawAdvanceSettings() {
        if (!_settings.advanceMode) return;

        var styleColor = ColorUtility.HexToColor("#a0d621ff");
        RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
            borderColor = styleColor
        });

        DrawTitle("--- Advanced Settings ---".ToUpper(), 16, styleColor);
        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        _settings.createParent = EditorGUILayout.Toggle("Create a Parent", _settings.createParent, GUILayout.Width(170));
        if(_settings.createParent) {
            var parentName = _settings.parentName;
            if(_settings.CurrentPalette != null) {
                parentName = _settings.CurrentPalette.paletteName;
            }

            _settings.parentName = EditorGUILayout.TextField(parentName, GUILayout.ExpandWidth(true));
        }
        EditorGUILayout.EndHorizontal();

        _settings.faceNormals = EditorGUILayout.Toggle("Face Normals", _settings.faceNormals);
        _settings.yLimitMode = (YLimitMode) EditorGUILayout.EnumPopup("Placement Mode", _settings.yLimitMode);
        if(_settings.yLimitMode != YLimitMode.None) 
            DrawMinMaxField("Y Limit", ref _settings.minYLimit, ref _settings.maxYLimit);

        EditorGUILayout.Space(15);
        DrawRandomizerProperties();
        EditorGUILayout.Space(10);
        DrawVisualizationSettings();

        RoundedPanelLayout.EndRoundedBox();
    }

    private void DrawRandomizerProperties() {
        RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
            borderColor = ColorUtility.HexToColor("#ff0055ff")
        });

        GUILayout.Label("Variations/Randomizer", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        _settings.randomPositionInfluence = EditorGUILayout.Vector3Field("Position Randomnesss", _settings.randomPositionInfluence);

        DrawMinMaxField("Rotation Variation", ref _settings.minRotationVariation, ref _settings.maxRotationVariation);
        DrawMinMaxField("Scale Variation", ref _settings.minScaleVariation, ref _settings.maxScaleVariation);

        RoundedPanelLayout.EndRoundedBox();
    }

    private void DrawVisualizationSettings() {
        if(!_settings.debug.showGizmos) {
            _settings.debug.showGizmos = EditorGUILayout.Toggle("Show Gizmos", _settings.debug.showGizmos);
        }else {
            RoundedPanelLayout.BeginRoundedBox(new RoundedPanelStyle{
                borderColor = ColorUtility.HexToColor("#121212ff")
            });

            GUILayout.Label("Visualization Settings", EditorStyles.boldLabel);
            _settings.debug.showGizmos = EditorGUILayout.Toggle("Show Gizmos", _settings.debug.showGizmos);
            _settings.debug.spawnPositionGizmoSize = EditorGUILayout.Slider("Gizmo Size", _settings.debug.spawnPositionGizmoSize, 0.1f, 5f);
            _settings.debug.gizmoColor = EditorGUILayout.ColorField("Gizmo Color", _settings.debug.gizmoColor);

            EditorGUILayout.Space(10);
            GUILayout.Label("HearMap", EditorStyles.boldLabel);
            _settings.debug.visualizeHeatMap = EditorGUILayout.Toggle("Visualize Heat Map", _settings.debug.visualizeHeatMap);
            _settings.debug.visualizeHeatPercentage = EditorGUILayout.Toggle("Visualize Heat Percentage", _settings.debug.visualizeHeatPercentage);
            _settings.debug.heatMapGradient = EditorGUILayout.GradientField("Heatmap Gradient", _settings.debug.heatMapGradient);

            EditorGUILayout.Space(10);
            GUILayout.Label("Bezier Curve", EditorStyles.boldLabel);
            _settings.debug.bezierPointGizmoSize = EditorGUILayout.Slider("Gizmo Size", _settings.debug.bezierPointGizmoSize, 0.1f, 5f);
            _settings.debug.anchorPointColor = EditorGUILayout.ColorField("Anchor Point Color", _settings.debug.anchorPointColor);
            _settings.debug.controlPointColor = EditorGUILayout.ColorField("Control Point Color", _settings.debug.controlPointColor);

            _settings.debug.bezierLineWidth = EditorGUILayout.FloatField("Line Width", _settings.debug.bezierLineWidth);
            _settings.debug.bezierLineColor = EditorGUILayout.ColorField("Line Color", _settings.debug.bezierLineColor);

            RoundedPanelLayout.EndRoundedBox();
        }

        if(_settings.debug.showGizmos) {
            SceneView.RepaintAll();
        }
    }

#endregion

#region OnSceneGUI

    private void VisualizeSpawnPositions() {
        if(_settings.spawnProperties.Count <= 0) {
            return;
        }

        foreach(var properties in _settings.spawnProperties) {
            float distance = Mathf.Abs(_settings.grid.originPoint.y - properties.position.y);
            float intensity = Mathf.InverseLerp(100f, 0f, distance);

            Color visualColor = _settings.debug.gizmoColor;
            if(_settings.debug.visualizeHeatMap) {
                visualColor = _settings.debug.heatMapGradient.Evaluate(intensity);
            }

            Handles.color = visualColor;
            Handles.SphereHandleCap(0, properties.position, Quaternion.identity, _settings.debug.spawnPositionGizmoSize, EventType.Repaint);

            if (_settings.debug.visualizeHeatMap && _settings.debug.visualizeHeatPercentage) {
                string label = $"{Mathf.RoundToInt(intensity * 100)}%";
                Vector3 labelPos = properties.position + Vector3.up * (_settings.debug.spawnPositionGizmoSize + 0.5f);
                GUIStyle style = new GUIStyle(EditorStyles.boldLabel) {
                    normal = new GUIStyleState { textColor = visualColor },
                    alignment = TextAnchor.MiddleCenter
                };
                Handles.Label(labelPos, label, style);
            }
        }
    }

#endregion
}
}