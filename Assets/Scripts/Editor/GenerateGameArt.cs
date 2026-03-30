using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.SceneManagement;

public class GenerateGameArt
{
    const int SZ = 16;
    const int PPU = 16;

    [MenuItem("Tools/Generate All Game Art")]
    static void Generate()
    {
        Directory.CreateDirectory(Application.dataPath + "/Sprites");

        SaveSprite("Assets/Sprites/Marvin.png",     MarvinPixels(),  SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Goomba.png",     GoombaPixels(),  SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Coin.png",       CoinPixels(),    SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Ground.png",     GroundPixels(),  SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Pipe.png",       PipePixels(),    SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Block.png",      BlockPixels(),   SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Background.png", BgPixels(),     256, 144,   32);
        AssetDatabase.Refresh();

        AssignAndReset("Marvin",    "Assets/Sprites/Marvin.png");
        for (int i = 1; i <= 3;  i++) AssignAndReset($"Goomba{i}",        "Assets/Sprites/Goomba.png");
        for (int i = 1; i <= 10; i++) AssignAndReset($"Coin{i}",          "Assets/Sprites/Coin.png");
        AssignAndReset("Ground",    "Assets/Sprites/Ground.png");
        for (int i = 1; i <= 4;  i++) AssignAndReset($"Pipe{i}",          "Assets/Sprites/Pipe.png");
        for (int i = 1; i <= 4;  i++) AssignAndReset($"QuestionBlock{i}", "Assets/Sprites/Block.png");
        for (int i = 1; i <= 4;  i++) AssignAndReset($"Stair{i}",         "Assets/Sprites/Ground.png");
        AssignAndReset("FlagPole",  "Assets/Sprites/Pipe.png");

        SetupBackground();

        // Wire Marvin's wallLayer
        var marvin = GameObject.Find("Marvin");
        if (marvin != null)
        {
            var pc = marvin.GetComponent<PlayerController>();
            if (pc != null)
            {
                var so = new SerializedObject(pc);
                so.FindProperty("wallLayer").intValue = 512; // Wall = layer 9
                so.ApplyModifiedProperties();
            }
        }

        EditorSceneManager.SaveOpenScenes();
        Debug.Log("All game art generated!");
    }

    static void SetupBackground()
    {
        var bg = GameObject.Find("Background");
        if (bg == null) bg = new GameObject("Background");
        var sr = bg.GetComponent<SpriteRenderer>();
        if (sr == null) sr = bg.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Background.png");
        sr.color = Color.white;
        sr.sortingOrder = -10;
        // Background is 256x144 at ppu=32 → natural 8x4.5 world units; scale to cover 72x13
        bg.transform.position = new Vector3(35f, 3.5f, 1f);
        bg.transform.localScale = new Vector3(9f, 2.9f, 1f);
        EditorUtility.SetDirty(bg);
    }

    static void AssignAndReset(string goName, string spritePath)
    {
        var go = GameObject.Find(goName);
        if (go == null) return;
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr == null) return;
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (sprite == null) return;
        Undo.RecordObject(sr, "Assign Sprite");
        sr.sprite = sprite;
        sr.color = Color.white;
        EditorUtility.SetDirty(sr);
    }

    static void SaveSprite(string path, Color[] pixels, int w, int h, int ppu)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels(pixels);
        tex.Apply();
        string full = Path.GetFullPath(Path.Combine(Application.dataPath, "../" + path));
        File.WriteAllBytes(full, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = ppu;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.filterMode = FilterMode.Point;
        s.mipmapEnabled = false;
        imp.SetTextureSettings(s);
        imp.maxTextureSize = 512;
        imp.SaveAndReimport();
    }

    // ─── PIXEL ART ──────────────────────────────────────────────────────────────

    static Color[] MarvinPixels()
    {
        var p = Blank(SZ, SZ);
        Color R  = C(0.85f, 0.12f, 0.12f); // red
        Color S  = C(1f,    0.76f, 0.44f); // skin
        Color B  = C(0.2f,  0.4f,  0.9f);  // blue overalls
        Color N  = C(0.42f, 0.24f, 0.08f); // brown
        Color WH = Color.white;
        Color K  = Color.black;
        Color Y  = C(1f, 0.9f, 0.1f);      // yellow buttons

        // Hat (top of character = high y in texture)
        H(p, 15, 5, 10, R);
        H(p, 14, 4, 11, R);
        H(p, 13, 3, 12, R);
        H(p, 12, 2, 13, R); // brim

        // Sideburns
        Set(p, 2, 11, N); Set(p, 3, 11, N); Set(p, 12, 11, N); Set(p, 13, 11, N);

        // Face
        H(p, 11, 2, 13, S);
        H(p, 10, 2, 13, S);
        H(p, 9,  2, 13, S);

        // Eyes (y=10)
        Set(p, 4, 10, WH); Set(p, 5, 10, K);
        Set(p, 10, 10, WH); Set(p, 9, 10, K);

        // Mustache (y=9)
        H(p, 9, 5, 10, N);
        // Nose bridge (y=9 mid)
        Set(p, 7, 9, S); Set(p, 8, 9, S);

        // Shirt
        H(p, 8, 3, 12, S);
        H(p, 7, 3, 12, R);

        // Overalls + arms
        H(p, 6, 2, 13, B); Set(p, 1, 6, S); Set(p, 14, 6, S);
        H(p, 5, 2, 13, B); Set(p, 1, 5, S); Set(p, 14, 5, S);
        Set(p, 5, 6, Y); Set(p, 10, 6, Y); // buttons

        // Legs
        H(p, 4, 3, 6, B); H(p, 4, 9, 12, B);
        H(p, 3, 3, 6, B); H(p, 3, 9, 12, B);

        // Shoes
        H(p, 2, 2, 7,  N); H(p, 2, 8,  13, N);
        H(p, 1, 1, 8,  N); H(p, 1, 7,  14, N);
        H(p, 0, 0, 8,  N); H(p, 0, 7,  15, N);

        return p;
    }

    static Color[] GoombaPixels()
    {
        var p = Blank(SZ, SZ);
        Color D  = C(0.52f, 0.28f, 0.08f); // dark brown body
        Color M  = C(0.72f, 0.50f, 0.28f); // mid brown
        Color L  = C(0.92f, 0.78f, 0.55f); // light face
        Color K  = Color.black;
        Color WH = Color.white;
        Color FT = C(0.25f, 0.10f, 0.02f); // very dark feet

        // Round body
        Ellipse(p, 7, 9, 7, 6, D);
        Ellipse(p, 7, 9, 5, 4, M);
        // Face
        Ellipse(p, 7, 8, 4, 3, L);

        // Angry brows
        Set(p, 3, 11, K); Set(p, 4, 11, K); Set(p, 5, 12, K);
        Set(p, 10, 12, K); Set(p, 11, 11, K); Set(p, 12, 11, K);

        // Eyes
        Set(p, 4, 10, WH); Set(p, 5, 10, WH); Set(p, 5, 9, K); Set(p, 4, 9, K);
        Set(p, 10, 10, WH); Set(p, 11, 10, WH); Set(p, 10, 9, K); Set(p, 11, 9, K);

        // Fangs
        Set(p, 5, 6, WH); Set(p, 6, 6, WH);
        Set(p, 9, 6, WH); Set(p, 10, 6, WH);

        // Feet
        H(p, 2, 1, 6,  FT); H(p, 2, 9, 14, FT);
        H(p, 1, 0, 7,  FT); H(p, 1, 8, 15, FT);
        H(p, 0, 0, 7,  FT); H(p, 0, 8, 15, FT);

        return p;
    }

    static Color[] CoinPixels()
    {
        var p = Blank(SZ, SZ);
        Color G  = C(1f,    0.82f, 0.08f); // gold
        Color LG = C(1f,    0.96f, 0.62f); // light gold
        Color DG = C(0.75f, 0.55f, 0.02f); // dark rim
        Color WH = Color.white;

        float cx = 7.5f, cy = 7.5f;
        for (int y = 0; y < SZ; y++)
            for (int x = 0; x < SZ; x++)
            {
                float d = Dist(x, y, cx, cy);
                if (d <= 7f) p[y * SZ + x] = d >= 6f ? DG : G;
            }

        // Left highlight arc
        for (int y = 3; y < 12; y++)
            for (int x = 3; x < 9; x++)
            {
                float d = Dist(x, y, cx, cy);
                if (d >= 3.5f && d <= 5.5f && x < cx) p[y * SZ + x] = LG;
            }

        Set(p, 5, 10, WH);
        return p;
    }

    static Color[] GroundPixels()
    {
        var p = Blank(SZ, SZ);
        Color TOP = C(0.45f, 0.78f, 0.2f);  // grass
        Color MID = C(0.52f, 0.33f, 0.1f);  // dirt
        Color DRK = C(0.35f, 0.20f, 0.05f); // dark dirt detail
        Color GDK = C(0.30f, 0.62f, 0.15f); // grass dark

        for (int i = 0; i < p.Length; i++) p[i] = MID;
        H(p, 15, 0, 15, TOP);
        H(p, 14, 0, 15, TOP);
        H(p, 13, 0, 15, GDK);

        // Dirt texture dots
        for (int y = 0; y < 13; y += 3)
            for (int x = 1; x < SZ; x += 4)
                Set(p, x, y, DRK);

        return p;
    }

    static Color[] PipePixels()
    {
        var p = Blank(SZ, SZ);
        Color DG = C(0.08f, 0.45f, 0.08f);
        Color MG = C(0.2f,  0.65f, 0.2f);
        Color LG = C(0.5f,  0.9f,  0.5f);
        Color K  = Color.black;

        for (int i = 0; i < p.Length; i++) p[i] = MG;
        for (int y = 0; y < SZ; y++)
        {
            Set(p, 0,  y, K);  Set(p, 1,  y, DG); Set(p, 2, y, DG);
            Set(p, 15, y, K);  Set(p, 14, y, DG); Set(p, 13, y, DG);
            Set(p, 6,  y, LG); Set(p, 7,  y, LG);
        }
        // Pipe lip at top
        H(p, 15, 0, 15, DG); H(p, 14, 0, 15, LG);

        return p;
    }

    static Color[] BlockPixels()
    {
        var p = Blank(SZ, SZ);
        Color Y  = C(0.95f, 0.75f, 0.1f);
        Color DY = C(0.60f, 0.42f, 0.0f);
        Color LY = C(1f,    0.92f, 0.5f);
        Color K  = Color.black;
        Color QM = C(0.25f, 0.12f, 0.0f);

        for (int i = 0; i < p.Length; i++) p[i] = Y;
        // Border
        H(p, 0,  0, 15, K); H(p, 15, 0, 15, K);
        for (int y = 0; y < SZ; y++) { Set(p, 0, y, K); Set(p, 15, y, K); }
        // Inner bevel
        H(p, 1,  1, 14, DY); H(p, 14, 1, 14, LY);
        for (int y = 1; y < 15; y++) { Set(p, 1, y, LY); Set(p, 14, y, DY); }

        // "?" mark
        int[] qx = {7,8,9, 10, 9,8, 8, 8};
        int[] qy = {11,11,11, 10, 9,8, 6, 5};
        for (int i = 0; i < qx.Length; i++) Set(p, qx[i], qy[i], QM);
        Set(p, 10, 10, QM); Set(p, 6, 10, QM);

        return p;
    }

    static Color[] BgPixels()
    {
        int W = 256, H = 144;
        var p = new Color[W * H];

        Color skyT = C(0.3f,  0.5f,  1f);
        Color skyB = C(0.65f, 0.83f, 1f);
        Color fH   = C(0.55f, 0.78f, 0.38f);
        Color fHd  = C(0.38f, 0.60f, 0.25f);
        Color nH   = C(0.28f, 0.58f, 0.18f);
        Color nHd  = C(0.18f, 0.42f, 0.10f);
        Color dirt = C(0.50f, 0.32f, 0.10f);
        Color cloud = C(0.97f, 0.97f, 1.00f);

        // Sky
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                p[y * W + x] = Color.Lerp(skyB, skyT, (float)y / H);

        // Far hills
        for (int x = 0; x < W; x++)
        {
            int hh = (int)(35 + Mathf.Sin(x * 0.04f) * 12 + Mathf.Sin(x * 0.011f) * 18);
            hh = Mathf.Clamp(hh, 0, H - 1);
            for (int y = 0; y <= hh; y++)
                p[y * W + x] = (y >= hh - 1) ? fHd : fH;
        }

        // Near hills
        for (int x = 0; x < W; x++)
        {
            int hh = (int)(22 + Mathf.Sin(x * 0.06f + 1.2f) * 10 + Mathf.Sin(x * 0.022f + 0.4f) * 16);
            hh = Mathf.Clamp(hh, 0, H - 1);
            for (int y = 0; y <= hh; y++)
                p[y * W + x] = (y >= hh - 1) ? nHd : nH;
        }

        // Dirt strip
        for (int x = 0; x < W; x++)
            for (int y = 0; y <= 14; y++)
                p[y * W + x] = dirt;

        // Clouds (drawn as ovals)
        void Cloud(int cx, int cy, int rx, int ry)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
                for (int x = cx - rx; x <= cx + rx; x++)
                {
                    if (x < 0 || x >= W || y < 0 || y >= H) continue;
                    float dx = (float)(x - cx) / rx, dy = (float)(y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) p[y * W + x] = cloud;
                }
        }

        Cloud(30,  112, 14,  8); Cloud(50, 116, 10, 6); Cloud(16, 116, 9, 5);
        Cloud(110, 120, 12,  7); Cloud(126,115, 15, 8); Cloud(96, 116, 8, 5);
        Cloud(195, 110, 16,  9); Cloud(215,115, 12, 7); Cloud(178,115, 9, 5);

        return p;
    }

    // ─── HELPERS ────────────────────────────────────────────────────────────────

    static Color[] Blank(int w, int h) { var p = new Color[w * h]; return p; }
    static Color C(float r, float g, float b) => new Color(r, g, b, 1f);
    static float Dist(float x, float y, float cx, float cy)
        => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));

    static void Set(Color[] p, int x, int y, Color c)
    { if (x >= 0 && x < SZ && y >= 0 && y < SZ) p[y * SZ + x] = c; }

    static void H(Color[] p, int y, int x0, int x1, Color c)
    { for (int x = x0; x <= x1; x++) Set(p, x, y, c); }

    static void Ellipse(Color[] p, int cx, int cy, int rx, int ry, Color c)
    {
        for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float dx = (float)(x - cx) / rx, dy = (float)(y - cy) / ry;
                if (dx * dx + dy * dy <= 1f) Set(p, x, y, c);
            }
    }
}
