using System;
using System.Collections.Generic;
using UnityEngine;
using ColorUtility = RKode.Utils.ColorUtility;
using RKode.Utils;

namespace RKode.DRIP {
[CreateAssetMenu(fileName = "NewToolkitSetting", menuName = "RKode/Placement Toolkit/PlacementToolkit Setting", order = 0)]
public class PlacementToolkitSettingSO : ScriptableObject {
    [NonSerialized]
    public List<SpawnProperty> spawnProperties = new List<SpawnProperty>();
    [NonSerialized]
    private List<PrefabPalette> _prefabPalette = new List<PrefabPalette>();

    private int _selectedPaletteIndex = 0;
    public int SelectedPaletteIndex {
        get => _selectedPaletteIndex;
        set => _selectedPaletteIndex = Mathf.Clamp(value, 0, _prefabPalette.Count-1);
    }
    private int _selectedPrefabIndex = 0;
    public int SelectedPrefabIndex { 
        get => _selectedPrefabIndex;
        set => _selectedPrefabIndex = Mathf.Clamp(value, 0, _prefabPalette[SelectedPaletteIndex].prefabs.Count-1);
    }

    public bool pickRandomFromPalette = false;

    public PrefabPalette CurrentPalette {
        get {
            if(SelectedPaletteIndex <0 || SelectedPaletteIndex >= PrefabPalette.Count) {
                return null;
            }

            return PrefabPalette[SelectedPaletteIndex];
        }
    }

    public List<PrefabPalette> PrefabPalette {
        get => _prefabPalette;
        set {
            _prefabPalette = value;
            SelectedPaletteIndex = Mathf.Clamp(SelectedPaletteIndex, 0, _prefabPalette.Count-1);

            var prefabs = _prefabPalette[SelectedPaletteIndex].prefabs;
            if(prefabs != null && prefabs.Count >= 0) {
                SelectedPrefabIndex = Mathf.Clamp(SelectedPrefabIndex, 0, prefabs.Count-1);
            }
        }
    }

    public GameObject CurrentPrefab {
        get {
            var palettePrefabs = CurrentPalette;
            if(palettePrefabs == null)
                return null;

            if(SelectedPrefabIndex <0 || SelectedPrefabIndex >= palettePrefabs.PrefabCount) {
                return null;
            }

            return palettePrefabs[SelectedPrefabIndex];
        }
    }

    [Header("Basic Setting")]
    public LayerMask layerMask = ~0;

    public PlacementMode placementMode = PlacementMode.OriginPointY;
    public PlacementType placementType = PlacementType.Grid;

    [Space]
    public GridSetting grid = new GridSetting {
        size = new Vector2Int(8, 8),
        spacing = new Vector2(4.5f, 5f),
        hollow = true,
    };

    public BezierCurvePathSetting bezier = new BezierCurvePathSetting {
        spacing = 1f,
        resolution = 100f,
    };

    [Header("Advance Settings")]
    public bool advanceMode = false;

    [Space]
    public bool createParent = true;
    public string parentName = "Spawned Object";

    public bool faceNormals = false;

    [Space]
    public YLimitMode yLimitMode = YLimitMode.None;
    public float minYLimit = 0;
    public float maxYLimit = 200;

    public DebugSetting debug = new DebugSetting{
        showGizmos = true,
        spawnPositionGizmoSize = .15f,
        gizmoColor = ColorUtility.HexToColor("#7cffd5d2"),

        visualizeHeatMap = false,
        visualizeHeatPercentage = false,
        heatMapGradient = new Gradient {
            colorKeys = new GradientColorKey[] {
                new GradientColorKey(ColorUtility.HexToColor("#93f315"), 0f),
                new GradientColorKey(ColorUtility.HexToColor("#ebb811"), .5f),
                new GradientColorKey(ColorUtility.HexToColor("#e7111f"), 1f)
            },
            alphaKeys = new GradientAlphaKey[] {
                new GradientAlphaKey(0.8f, 0f),
                new GradientAlphaKey(0.8f, 1f)
            }
        },

        bezierPointGizmoSize = .15f,
        anchorPointColor = ColorUtility.HexToColor("#c04b51af"),
        controlPointColor = ColorUtility.HexToColor("#eeeb3baf"),

        bezierLineWidth = 2f,
        bezierLineColor = ColorUtility.HexToColor("#81a5f3af"),
    };

    [Header("Randomizer Value")]
    public Vector3 randomPositionInfluence = Vector3.zero;

    public float minRotationVariation = 85f;
    public float maxRotationVariation = 95f;

    public float minScaleVariation = .8f;
    public float maxScaleVariation = 1.2f;

    public void Initialize() {
        grid.originPoint = SceneUtility.GetSceneCenterPosition();
    }
}
}