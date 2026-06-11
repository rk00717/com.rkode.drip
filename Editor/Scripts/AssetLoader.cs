using UnityEditor;
using UnityEngine;

namespace RKode.DRIP {
public static class AssetLoader {
    private static T LoadAsset<T>(string path) where T : ScriptableObject {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);

        if (asset == null) {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
        }

        return asset;
    }

    public static PlacementToolkitSettingSO LoadSettings() => 
        LoadAsset<PlacementToolkitSettingSO>($"{Constant.DATA_PATH}{Constant.SETTING_FILE}");

    public static PrefabPalette LoadPrefabPalette() => 
        LoadAsset<PrefabPalette>($"{Constant.DATA_PATH}{Constant.PALETTE_FILE}");
}
}