using UnityEngine;
using UnityEditor;
using System.IO;

public class SetupLevelSprites
{
    [MenuItem("Tools/Setup Level Sprites and Font")]
    public static void Setup()
    {
        // --- 1. Create white sprite PNG ---
        string spritePath = "Assets/Sprites/WhiteSquare.png";
        if (!File.Exists(Application.dataPath + "/../" + spritePath))
        {
            var tex = new Texture2D(32, 32);
            var pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(Application.dataPath + "/../" + spritePath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(spritePath);
        }

        // Set import settings to Sprite
        var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }

        Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (white == null)
        {
            Debug.LogError("Could not load WhiteSquare sprite after creation.");
            return;
        }

        // --- 2. Assign sprite to every unassigned SpriteRenderer ---
        var renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int count = 0;
        foreach (var sr in renderers)
        {
            if (sr.sprite == null)
            {
                Undo.RecordObject(sr, "Assign White Sprite");
                sr.sprite = white;
                EditorUtility.SetDirty(sr);
                count++;
            }
        }

        // --- 3. Load TMP default font and assign to TextMeshProUGUI ---
        var tmpFont = Resources.Load<TMPro.TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (tmpFont != null)
        {
            var texts = Object.FindObjectsByType<TMPro.TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var t in texts)
            {
                if (t.font == null)
                {
                    Undo.RecordObject(t, "Assign TMP Font");
                    t.font = tmpFont;
                    EditorUtility.SetDirty(t);
                }
            }
        }

        // --- 4. Tag Main Camera ---
        var cam = Camera.main;
        if (cam == null)
        {
            var allCams = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (allCams.Length > 0)
            {
                Undo.RecordObject(allCams[0].gameObject, "Tag Camera");
                allCams[0].gameObject.tag = "MainCamera";
                EditorUtility.SetDirty(allCams[0].gameObject);
            }
        }

        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        Debug.Log($"Setup complete: {count} sprites assigned, TMP font wired, scene saved.");
    }
}
