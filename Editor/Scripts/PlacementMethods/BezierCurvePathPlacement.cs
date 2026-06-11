using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using RKode.Utils;
using RKode.Utils.Math;

namespace RKode.DRIP {
public class BezierCurvePathPlacement : PlacementBase<BezierCurvePathSetting> {
    private BezierCurve _bezierCurve;
    private bool _pathPointFold = false;

    public int SelectedPoint { private set; get; }
    public Vector3 MousePos { private set; get; }

    private const float _segmentSelectDistanceThreshold = .1f;
    private int _selectedSegmentIndex = -1;

    private Vector2 _pointScrollPosition;

    public BezierCurvePathPlacement(EditorWindow window, BezierCurvePathSetting data): base(window, data) {
        var centerPoint = SceneUtility.GetSceneCenterPosition();
        _bezierCurve = new BezierCurve(new List<Vector3>() {
            centerPoint + Vector3.left,
            centerPoint + (Vector3.left + Vector3.up) * .5f,
            centerPoint + (Vector3.right + Vector3.down) * .5f,
            centerPoint + Vector3.right 
        }, Data.resolution);
    }

    public override List<Vector3> OnCalculatePositions() {
        List<Vector3> positions = _bezierCurve.CalculateEvenlySpacedPoints(Data.spacing);
        // for(int i=0; i<positions.Count; i++) {
        //     var offset = new Vector3(Random.value, 0f, Random.value) * Data.randomPositionInfluence;
        //     var property = new SpawnProperty(positions[i] + offset);
        //     Data.spawnProperties.Add(property);
        // }

        return positions;
    }

    public override void OnEditorGUI() {
        GUILayout.Label("Bezier Curve Path Settings", EditorStyles.boldLabel);

        var list = _bezierCurve.points;
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Path Point", GUILayout.Width(EditorGUIUtility.labelWidth));
        if (GUILayout.Button("Add Point")) {
            list?.Add(SceneUtility.GetSceneCenterPosition());
        }

        if(GUILayout.Button("Clear")) {
            list.Clear();
        }

        EditorGUILayout.EndHorizontal();
        DrawPathPointList();

        Data.spacing = EditorGUILayout.FloatField("Spacing", Data.spacing);
        var newResolution = EditorGUILayout.FloatField("Resolution", Data.resolution);
        if(newResolution != Data.resolution) {
            Data.resolution = newResolution;
            _bezierCurve.Resolution = newResolution;
        }
    }

    public override void OnSceneGUI(PlacementToolkitEditor window, DebugSetting setting) {
        // Showing moving Handle for selected Point...
        var points = _bezierCurve.points;
        if(CanEdit && (SelectedPoint >= 0 && SelectedPoint < points.Count)) {
            EditorGUI.BeginChangeCheck();
            Vector3 newPos = Handles.PositionHandle(points[SelectedPoint], Quaternion.identity);

            if (EditorGUI.EndChangeCheck()) {
                // Undo.RecordObject(this, "Move Point");
                OnChangedUndoable?.Invoke("Move Point");
                points[SelectedPoint] = newPos;
            }
        }

        // Control Drawing Points...
        for (int i = 0; i < points.Count; i++) {
            Handles.color = i%3 == 0 ? setting.anchorPointColor : setting.controlPointColor;
            if (Handles.Button(points[i], Quaternion.identity, setting.bezierPointGizmoSize, 0.2f, Handles.SphereHandleCap)) {
                SelectedPoint = i;
            }

            Handles.Label(points[i] + Vector3.up * 0.2f, $"Point {i}");
        }

        DrawCurve(setting);
        HandleInputForBezierCurve();
    }

    private void DrawPathPointList() {
        _pathPointFold = EditorGUILayout.Foldout(_pathPointFold, "Path Point List");

        var list = _bezierCurve.points;
        if(!_pathPointFold || list.Count == 0) return;

        var height = Mathf.Min(250, (40 * list.Count) + 16);
        _pointScrollPosition = EditorGUILayout.BeginScrollView(_pointScrollPosition, GUI.skin.box, GUILayout.Height(height));
        for (int i = 0; i < list.Count; i++) {
            EditorGUILayout.BeginHorizontal();
            list[i] = EditorGUILayout.Vector3Field($"Point {i + 1}", (Vector3)(object)list[i]);

            EditorGUILayout.BeginVertical(GUILayout.Width(60));
            EditorGUILayout.Space(20);
            if (GUILayout.Button("Remove")) {
                list.RemoveAt(i);
                break;
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawCurve(DebugSetting setting) {
        // Drawing Curve...
        if (_bezierCurve.TotalPoints < 4) return;

        for (int i = 0; i < _bezierCurve.TotalSegment; i++) {
            Vector3[] segmentPoints = _bezierCurve.GetPointsInSegment(i);

            Handles.color = setting.bezierLineColor;
            Handles.DrawBezier(
                segmentPoints[0],
                segmentPoints[3],
                segmentPoints[1],
                segmentPoints[2],
                setting.bezierLineColor, null, 5f
            );
        }
    }

    private void HandleInputForBezierCurve() {
        if(!CanEdit) return;

        Event e = Event.current;
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit)) {
            MousePos = hit.point;
        }

        // Selecting Segment
        if(e.type == EventType.MouseMove && _bezierCurve.TotalSegment > 0) {
            float minDistanceToSegment = _segmentSelectDistanceThreshold;
            int newSelectedSegmentIndex = -1;

            for(int i=0; i<_bezierCurve.TotalSegment; i+=3) {
                Vector3[] points = _bezierCurve.GetPointsInSegment(i);
                float distance = HandleUtility.DistancePointBezier(MousePos, points[0], points[3], points[1], points[2]);
                if(distance < minDistanceToSegment) {
                    minDistanceToSegment = distance;
                    newSelectedSegmentIndex = i;
                }
            }

            if(newSelectedSegmentIndex != _selectedSegmentIndex) {
                _selectedSegmentIndex = newSelectedSegmentIndex;
                HandleUtility.Repaint();
            }
        }

        // Creating New Points
        if(e.type == EventType.MouseDown && e.button == 0 && e.shift) {
            // Undo.RegisterCompleteObjectUndo(_settings, "Add Segment");
            OnChangedUndoable?.Invoke("Segment added");
            _bezierCurve.points.Add(MousePos);
        }

        // Removing Existing Points 
        if(e.type == EventType.MouseDown && e.button == 1) {
            float minDistanceToAnchor = .05f;
            int closestAnchorIndex = -1;

            for ( int i = 0; i < _bezierCurve.TotalPoints; i+=3) {
                float distance = Vector2.Distance(MousePos, _bezierCurve[i]);
                if(distance < minDistanceToAnchor) {
                    minDistanceToAnchor = distance;
                    closestAnchorIndex = i;
                }
            }

            if(closestAnchorIndex != -1) {
                // Undo.RecordObject(_settings, "Delete segment");
                OnChangedUndoable?.Invoke("Segment deleted");
                _bezierCurve.DeleteSegment(closestAnchorIndex);
            }
        }
    }

}
}