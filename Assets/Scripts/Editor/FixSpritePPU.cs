using UnityEngine;
using UnityEditor;

public class FixSpritePPU
{
    [MenuItem("Tools/Fix Sprite PPU and Colliders")]
    public static void Fix()
    {
        // Fix sprite to 32 PPU so 32x32 texture = 1x1 world unit
        string path = "Assets/Sprites/WhiteSquare.png";
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { Debug.LogError("Could not find TextureImporter for " + path); return; }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.filterMode = FilterMode.Point;
        settings.mipmapEnabled = false;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
        Debug.Log("Sprite reimported at 32 PPU.");

        // After reimport, explicitly set BoxCollider2D sizes to match intended world sizes
        // Each object's BoxCollider2D should cover the full scaled area (1x1 local = matches sprite at 32ppu)
        // We just need to reset any auto-sized colliders back to (1,1) local
        var colliders = Object.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var col in colliders)
        {
            if (col.isTrigger) continue; // skip triggers (death zone, goal)
            Undo.RecordObject(col, "Fix Collider Size");
            col.size = Vector2.one;
            col.offset = Vector2.zero;
            EditorUtility.SetDirty(col);
        }

        // Fix Marvin's collider to be slightly smaller (0.9 wide) so feet detection works cleanly
        var marvinCol = GameObject.Find("Marvin")?.GetComponent<BoxCollider2D>();
        if (marvinCol != null)
        {
            marvinCol.size = new Vector2(0.9f, 0.95f);
        }

        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        Debug.Log("All solid BoxCollider2Ds reset to (1,1). Scene saved.");
    }
}
