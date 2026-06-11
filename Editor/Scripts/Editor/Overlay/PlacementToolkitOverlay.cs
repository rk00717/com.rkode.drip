using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UIElements;

namespace RKode.DRIP {
[Overlay(typeof(SceneView), "Placement Toolkit Overlay")]
public class PlacementToolkitOverlay : Overlay {
    private PlacementToolkitEditor _editor;
    private PlacementToolkitSettingSO _settings;

    private Label _mousePosLabel;
    private Label _selectedPointLabel;

    private Label _spawnPositionsLabel;

    public PlacementToolkitOverlay(
        PlacementToolkitEditor editor,
        PlacementToolkitSettingSO settings
    ) {
        _editor = editor;
        _settings = settings;
    }

    public override VisualElement CreatePanelContent() {
        if(_editor == null)
            return default;

        var container = new VisualElement();
        container.style.paddingLeft = 10;
        container.style.paddingTop = 6;
        container.style.paddingBottom = 6;
        container.style.backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.6f); 

        var labelStyle = new StyleColor(Color.white);
        container.Add(new Label("Placement Toolkit Overlay") { style = { color = labelStyle } });

        _mousePosLabel = new Label($"Mouse Position: {_editor.MousePos}");
        _mousePosLabel.style.color = labelStyle;
        container.Add(_mousePosLabel);

        _selectedPointLabel = new Label($"Current Point: {_editor.SelectedPoint}");
        _selectedPointLabel.style.color = labelStyle;
        container.Add(_selectedPointLabel);

        _spawnPositionsLabel = new Label($"Spawn Positions: {_settings.spawnProperties.Count}");
        _spawnPositionsLabel.style.color = labelStyle;
        container.Add(_spawnPositionsLabel);

        return container;
    }

    public void Repaint() {
        if(_mousePosLabel != null) {
            _mousePosLabel.text = $"Mouse Position: {_editor.MousePos}";
        }

        if(_selectedPointLabel != null) {
            _selectedPointLabel.text = $"Mouse Position: {_editor.SelectedPoint}";
        }

        if(_spawnPositionsLabel != null) {
            _spawnPositionsLabel.text = $"Spawn Positions: {_settings.spawnProperties.Count}";
        }
    }
}
}