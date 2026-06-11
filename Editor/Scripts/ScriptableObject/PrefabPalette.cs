using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace RKode.DRIP {
[CreateAssetMenu(fileName = "NewPrefabPalette", menuName = "RKode/Placement Toolkit/Prefab Palette")]
public class PrefabPalette : ScriptableObject {
    public string paletteName;
    public List<GameObject> prefabs;

    public GameObject this[int i] => prefabs[i];

    public int PrefabCount => prefabs.Count;

    public static void CreateNewPalette() {
        var path = Constant.PALETTE_PATH;
        if (!AssetDatabase.IsValidFolder(path)) {
            System.IO.Directory.CreateDirectory(path);
            Debug.Log($"Created directory: {path}");
        }

        string fullPath = System.IO.Path.Combine(path, "PrefabPalette.asset");
        fullPath = AssetDatabase.GenerateUniqueAssetPath(fullPath);

        var newPalette = CreateInstance<PrefabPalette>();
        newPalette.paletteName = "PrefabPalette_";

        AssetDatabase.CreateAsset(newPalette, fullPath);
        AssetDatabase.SaveAssets();

        PrefabPaletteEditor.ShowWindow(newPalette);
    }

    public void SavePalette(PrefabPalette newPalette) {
        if(paletteName != newPalette.paletteName) {
            RenamePaletteAsset(newPalette.paletteName);
        }

        paletteName = newPalette.paletteName;
        prefabs = new List<GameObject>(newPalette.prefabs);

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("Palette saved.");
    }

    public void TryDeletePalette(System.Action onDelete) {
        string assetPath = AssetDatabase.GetAssetPath(this);
        if (string.IsNullOrEmpty(assetPath)) {
            Debug.LogError("Could not get asset path for the selected ScriptableObject.");
            return;
        }

        bool canDelete = EditorUtility.DisplayDialog(
            "Confirm Deletion",
            $"Are you sure you want to delete '{paletteName}' at '{assetPath}'?",
            "Yes",
            "No"
        );

        if (canDelete) {
            AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.SaveAssets(); // Save changes to the asset database
            AssetDatabase.Refresh();    // Refresh the AssetDatabase to reflect changes
            Debug.Log($"ScriptableObject '{paletteName}' deleted successfully.");

            onDelete?.Invoke();
        }
    }

    public void RenamePaletteAsset(string paletteName) {
        string assetPath = AssetDatabase.GetAssetPath(this);
        if(string.IsNullOrEmpty(assetPath)) {
            Debug.LogError("Could not find asset path for the ScriptableObject.");
            return;
        }

        var directoryName = System.IO.Path.GetDirectoryName(assetPath);
        var newPath = System.IO.Path.Combine(directoryName, $"{paletteName}.asset");
        var uniquePalettePath = AssetDatabase.GenerateUniqueAssetPath(newPath);
        var newPaletteName = System.IO.Path.GetFileNameWithoutExtension(uniquePalettePath);
        string result = AssetDatabase.RenameAsset(assetPath, newPaletteName);
        if(string.IsNullOrEmpty(result)) {
            Debug.Log($"Successfully renamed to '{paletteName}'.");
        } else {
            Debug.LogError($"Failed to rename asset: {result}");
        }
    }
}
}