using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using RKode.Utils.Math;

namespace RKode.DRIP {
public class PlacementToolkit : System.IDisposable {
    public PlacementToolkitSettingSO settings;
    public BezierCurve bezierCurve;
    public Dictionary<PlacementType, IPlacableMethod> _typeLookup;

    public IPlacableMethod GetMethod(PlacementType type) => _typeLookup[type];

    public PlacementToolkit(EditorWindow window, PlacementToolkitSettingSO settings) {
        this.settings = settings;

        bezierCurve = new BezierCurve(new List<Vector3>() {
            settings.grid.originPoint + Vector3.left,
            settings.grid.originPoint + (Vector3.left + Vector3.up) * .5f,
            settings.grid.originPoint + (Vector3.right + Vector3.down) * .5f,
            settings.grid.originPoint + Vector3.right 
        }, settings.bezier.resolution);

        _typeLookup = new Dictionary<PlacementType, IPlacableMethod>{
            {
                PlacementType.Grid, 
                new GridPlacement(window, settings.grid)
            },{
                PlacementType.BezierCurvePath, 
                new BezierCurvePathPlacement(window, settings.bezier)
            },
        };

        foreach(var values in _typeLookup) {
            values.Value.OnChangedUndoable += RecordUndoAction;
        }
    }

    ~PlacementToolkit() {
        Dispose();
    }

    public void Dispose() {
        foreach(var values in _typeLookup) {
            values.Value.OnChangedUndoable -= RecordUndoAction;
        }
    }

    public void CalculateSpawnPosition() {
        settings.spawnProperties.Clear();

        var positions = _typeLookup[settings.placementType].OnCalculatePositions();
        foreach(var position in positions) {
            var offset = new Vector3(
                settings.randomPositionInfluence.x * Random.Range(-1f, 1f),
                settings.randomPositionInfluence.y * Random.Range(-1f, 1f),
                settings.randomPositionInfluence.z * Random.Range(-1f, 1f)
            );
            var property = PositionToSpawnProperty(position + offset);
            if(property == null)
                continue;

            settings.spawnProperties.Add(property);
        }

        UpdateRotation();
    }

    public SpawnProperty PositionToSpawnProperty(Vector3 position) {
        SpawnProperty property = new SpawnProperty(position);

        // Raycast to adjust Y based on placement mode
        switch (settings.placementMode) {
            case PlacementMode.OnPath:
                break;
            case PlacementMode.SurfaceNormal:
                Vector3 rayOrigin = property.position + Vector3.up * 100f;
                RaycastHit hit;
                if (Physics.Raycast(rayOrigin, Vector3.down, out hit, Mathf.Infinity, settings.layerMask)) {
                    property.position.y = hit.point.y;
                    if(settings.faceNormals) {
                        property.normal = hit.normal;
                    }
                }
                break;
            case PlacementMode.OriginPointY:
                property.position.y = settings.grid.originPoint.y;
                break;
            default:
                property.position.y = 0;
                break;
        }

        switch(settings.yLimitMode) {
            case YLimitMode.Clamp:
                property.position.y = Mathf.Clamp(property.position.y, settings.minYLimit, settings.maxYLimit);
                break;
            case YLimitMode.OnlyInRange:
                if(!(property.position.y > settings.minYLimit && property.position.y < settings.maxYLimit)) {
                    return null;
                }
                break;
        }

        return property;
    }

    public void UpdateYPositions() {
        for (int i = 0; i < settings.spawnProperties.Count; i++) {
            var property = settings.spawnProperties[i];

            // Raycast to adjust Y based on placement mode
            switch (settings.placementMode) {
                case PlacementMode.SurfaceNormal:
                case PlacementMode.OnPath:
                    Vector3 rayOrigin = property.position + Vector3.up * 100f;
                    RaycastHit hit;
                    if (Physics.Raycast(rayOrigin, Vector3.down, out hit, Mathf.Infinity, settings.layerMask)) {
                        property.position.y = hit.point.y;
                        if(settings.faceNormals) {
                            property.normal = hit.normal;
                        }
                    }
                    break;
                case PlacementMode.OriginPointY:
                default:
                    property.position.y = settings.grid.originPoint.y;
                    break;
            }

            switch(settings.yLimitMode) {
                case YLimitMode.Clamp:
                    property.position.y = Mathf.Clamp(property.position.y, settings.minYLimit, settings.maxYLimit);
                    break;
                case YLimitMode.OnlyInRange:
                    if(!(property.position.y > settings.minYLimit && property.position.y < settings.maxYLimit)) {
                        settings.spawnProperties.RemoveAt(i);
                        continue;
                    }
                    break;
            }

            settings.spawnProperties[i] = property;
        }
    }

    public void UpdateRotation() {
        for(int i=0; i<settings.spawnProperties.Count; i++) {
            Vector3 forward;
            if (i == 0) {
                forward = (settings.spawnProperties[i + 1].position - settings.spawnProperties[i].position).normalized;
            } else if (i == settings.spawnProperties.Count - 1) {
                forward = (settings.spawnProperties[i].position - settings.spawnProperties[i - 1].position).normalized;
            } else {
                Vector3 dir1 = (settings.spawnProperties[i].position - settings.spawnProperties[i - 1].position).normalized;
                Vector3 dir2 = (settings.spawnProperties[i + 1].position - settings.spawnProperties[i].position).normalized;
                forward = ((dir1 + dir2) * 0.5f).normalized;
            }

            settings.spawnProperties[i].rotation = Quaternion.LookRotation(forward, settings.spawnProperties[i].normal);
        }
    }

    public GameObject GetPrefab() {
        int paletteIndex = settings.SelectedPaletteIndex;
        int prefabIndex = settings.SelectedPrefabIndex;
        if(settings.pickRandomFromPalette) {
            prefabIndex = Random.Range(0, settings.CurrentPalette.PrefabCount);
        }

        if(prefabIndex >= 0)
            return settings.CurrentPalette[prefabIndex];

        return null;
    }

    public void SpawnPrefabs() {
        if (settings.PrefabPalette == null || settings.PrefabPalette.Count == 0) {
            Debug.LogWarning("No Palette found.");
            return;
        }

        if (settings.spawnProperties.Count == 0) {
            Debug.LogWarning("Not enough spawn Points. Calculate the points before spawning.");
            return;
        }

        GameObject parent = settings.createParent ? new GameObject(settings.parentName) : null;
        if (parent != null) {
            Undo.RegisterCreatedObjectUndo(parent, "Create Spawn Parent");
        }

        for (int i = 0; i < settings.spawnProperties.Count; i++) {
            var property = settings.spawnProperties[i];
            GameObject obj = (GameObject) PrefabUtility.InstantiatePrefab(GetPrefab());

            obj.name += $"_{i}";
            obj.transform.position = property.position;
            obj.transform.rotation = property.rotation * Quaternion.Euler(0, Random.Range(settings.minRotationVariation, settings.maxRotationVariation), 0);
            obj.transform.localScale *= Random.Range(settings.minScaleVariation, settings.maxScaleVariation);

            if (settings.placementMode == PlacementMode.SurfaceNormal && settings.faceNormals)
                obj.transform.up = property.normal;

            if (parent != null)
                obj.transform.parent = parent.transform;

            Undo.RegisterCreatedObjectUndo(obj, "Created Objects");
        }

        SceneView.RepaintAll();
    }

    private void RecordUndoAction(string message) {
        Undo.RecordObject(settings, message);
    }
}
}