using System.IO;
using UnityEditor;
using UnityEngine;

public static class CharacterAssetsSetup
{
    const string Folder = "Assets/RooftopRunner/Resources/Characters";

    [MenuItem("Rooftop Runner/Import Character Assets")]
    public static void Import()
    {
        if (!Directory.Exists(Folder))
        {
            Debug.LogWarning("Character resources folder not found: " + Folder);
            return;
        }
        int count = 0;
        foreach (var file in Directory.GetFiles(Folder, "*.png"))
        {
            string assetPath = file.Replace('\\', '/');
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            if (!importer) continue;
            // Must be Sprite with NPOTScale.None so 1536x1024 sheets and cropped jump/fall
            // sprites keep exact pixel dimensions instead of rescaling to power-of-two!
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.isReadable = false;
            importer.maxTextureSize = 2048;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            if (assetPath.EndsWith("_UpperBody.png"))
            {
                importer.spritePixelsPerUnit = 435;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(720f / 1536f, 60f / 1024f);
                importer.SetTextureSettings(settings);
            }
            else
            {
                importer.spritePixelsPerUnit = 100;
            }
            importer.SaveAndReimport();
            count++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("ROOFTOP_CHARACTERS_IMPORTED: " + count);
    }
}
