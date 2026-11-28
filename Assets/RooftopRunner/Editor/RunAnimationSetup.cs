using UnityEngine;
using UnityEditor;
using RooftopRunner;
public static class RunAnimationSetup
{
    public static void Import(SunsetArt art)
    {
        const string path = "Assets/RooftopRunner/Art/Sunset/runner-run-v3.png";
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true; importer.mipmapEnabled = false;
        importer.maxTextureSize = 2048; importer.isReadable = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        int transparent = 0; foreach (var pixel in texture.GetPixels32()) if (pixel.a < 10) transparent++;
        if (transparent < texture.width * texture.height / 4) throw new System.Exception("Run sheet requires transparent background");
        const string torsoPath = "Assets/RooftopRunner/Art/Sunset/runner-upper-body.png";
        var torsoImporter = (TextureImporter)AssetImporter.GetAtPath(torsoPath);
        torsoImporter.textureType = TextureImporterType.Sprite;
        torsoImporter.spriteImportMode = SpriteImportMode.Single;
        torsoImporter.spritePixelsPerUnit = 435;
        var torsoSettings = new TextureImporterSettings();
        torsoImporter.ReadTextureSettings(torsoSettings);
        torsoSettings.spriteAlignment = (int)SpriteAlignment.Custom;
        torsoSettings.spritePivot = new Vector2(720f / 1536, 60f / 1024);
        torsoImporter.SetTextureSettings(torsoSettings);
        torsoImporter.alphaIsTransparency = true;
        torsoImporter.mipmapEnabled = false;
        torsoImporter.SaveAndReimport();
        art.rigTorso = AssetDatabase.LoadAssetAtPath<Sprite>(torsoPath);
        const string materialPath = "Assets/RooftopRunner/Shaders/RunnerCutout.mat";
        art.rigMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (!art.rigMaterial)
        {
            art.rigMaterial = new Material(Shader.Find("RooftopRunner/RunnerCutout"));
            AssetDatabase.CreateAsset(art.rigMaterial, materialPath);
        }
        art.rigSheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RooftopRunner/Art/Sunset/runner-rig.png");
        art.runSheet = texture;
        art.runRects = new Rect[8]; art.runPivots = new Vector2[8];
        // Reviewed cell boundaries preserve the extended toes and scarf. Common origins
        // follow the torso/ground baseline, not each pose's changing opaque bounds.
        float[] edges = {0,410,770,1140,1536};
        float[] origins = {200,585,960,1340};
        float sx = texture.width / 1536f, sy = texture.height / 1024f;
        for (int i=0;i<8;i++)
        {
            int col=i%4, row=i/4;
            art.runRects[i]=new Rect(edges[col]*sx,(1-row)*512*sy,(edges[col+1]-edges[col])*sx,512*sy);
            art.runPivots[i]=new Vector2((origins[col]-edges[col])/(edges[col+1]-edges[col]), (row==0 ? 16f : 49f)/512f);
        }
        art.runReferenceHeight = 445*sy/100f;
        EditorUtility.SetDirty(art);
        importer.isReadable=false; importer.SaveAndReimport();
    }
}