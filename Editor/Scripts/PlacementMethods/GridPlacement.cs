using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using RKode.Utils;

namespace RKode.DRIP {
public class GridPlacement : PlacementBase<GridSetting> {
    public GridPlacement(EditorWindow window, GridSetting data): base(window, data) {}

    public override List<Vector3> OnCalculatePositions() {
        List<Vector3> positions = new List<Vector3>();

        var gridSize = Data.size;
        var spacing = Data.spacing;

        for(int x = 0; x < gridSize.x; x++) {
            for(int y = 0; y < gridSize.y; y++) {
                var isEdge = x == 0 || x == gridSize.x - 1 ||
                             y == 0 || y == gridSize.y -1;

                if(Data.hollow && !isEdge) continue;

                // var offset = randomInfluence + Random.insideUnitSphere;
                var position = Data.originPoint + new Vector3(
                    x * spacing.x, 0, 
                    y * spacing.y
                );

                // positions.Add(position + offset);
                positions.Add(position);
            }
        }

        return positions;
    }

    public void RecenterOrigin() {
        // Undo.RecordObject(_data, "Move Origin Point");
        OnChangedUndoable?.Invoke("Moved Origin Point");
        Data.originPoint = SceneUtility.GetSceneCenterPosition();
    }

    public override void OnEditorGUI() {
        GUILayout.Label("Grid Settings", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        Data.originPoint = EditorGUILayout.Vector3Field("Origin Point", Data.originPoint);
        if(GUILayout.Button("Recenter Origin", GUILayout.Width(120), GUILayout.Height(38))) RecenterOrigin();

        EditorGUILayout.EndHorizontal();

        Data.size = EditorGUILayout.Vector2IntField("Grid Size", Data.size);
        Data.spacing = EditorGUILayout.Vector2Field("Cell Space", Data.spacing);
        
        Data.hollow = EditorGUILayout.Toggle("Hollow", Data.hollow);
    }

    public override void OnSceneGUI(PlacementToolkitEditor window, DebugSetting setting) {
        if(!CanEdit || !window.IsInFocus) return;

        // Drawing Position Handle for Origin point
        EditorGUI.BeginChangeCheck();
        Vector3 newOrigin = Handles.PositionHandle(Data.originPoint, Quaternion.identity);
        if(EditorGUI.EndChangeCheck()) {
            // Undo.RecordObject(_settings, "Moved Origin Point");
            OnChangedUndoable?.Invoke("Moved Origin Point");
            Data.originPoint = newOrigin;
            window.Repaint();
        }
    }
}
}