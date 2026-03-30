using UnityEngine;
using UnityEditor;

public class AssignWhiteSprite
{
    [MenuItem("Tools/Assign White Sprite to All SpriteRenderers")]
    public static void AssignAll()
    {
        Sprite white = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/WhiteSquare.png");
        if (white == null)
        {
            Debug.LogError("WhiteSquare.png not found at Assets/Sprites/WhiteSquare.png");
            return;
        }

        var renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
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

        Debug.Log($"Assigned WhiteSquare sprite to {count} SpriteRenderers.");
    }
}
