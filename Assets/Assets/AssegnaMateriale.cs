using System.Linq;
using UnityEditor;
using UnityEngine;

public static class AssegnaMateriale
{
    [MenuItem("Tools/Assegna materiale Pirate")]
    static void Assegna()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Assets/Pirate/M_Pirate.mat");
        if (mat == null) { Debug.LogError("M_Pirate non trovato"); return; }

        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Assets/Pirate/FBX" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) continue;

            foreach (var m in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>())
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(m), mat);

            importer.SaveAndReimport();
        }
    }
}
