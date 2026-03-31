using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.SceneManagement;

public class GenerateGameArt
{
    const int SZ  = 24;   // character sprite size
    const int PPU = 24;   // pixels per unit for characters (1 world unit = 24px)
    const int TSZ = 16;   // tile sprite size
    const int TPPU = 16;  // tile pixels per unit

    [MenuItem("Tools/Generate All Game Art")]
    static void Generate()
    {
        Directory.CreateDirectory(Application.dataPath + "/Sprites");

        SaveSprite("Assets/Sprites/Marvin.png",     MarvinPixels(),  SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Goomba.png",     GoombaPixels(),  SZ,  SZ,  PPU);
        SaveSprite("Assets/Sprites/Coin.png",       CoinPixels(),    TSZ, TSZ, TPPU);
        SaveSprite("Assets/Sprites/Ground.png",     GroundPixels(),  TSZ, TSZ, TPPU);
        SaveSprite("Assets/Sprites/Pipe.png",       PipePixels(),    TSZ, TSZ, TPPU);
        SaveSprite("Assets/Sprites/Block.png",      BlockPixels(),   TSZ, TSZ, TPPU);
        SaveSprite("Assets/Sprites/Background.png", BgPixels(),     512, 288,   64);
        AssetDatabase.Refresh();

        AssignSprite("Marvin",    "Assets/Sprites/Marvin.png");
        for (int i = 1; i <= 3;  i++) AssignSprite($"Goomba{i}",        "Assets/Sprites/Goomba.png");
        for (int i = 1; i <= 10; i++) AssignSprite($"Coin{i}",          "Assets/Sprites/Coin.png");
        AssignSprite("Ground",    "Assets/Sprites/Ground.png");
        for (int i = 1; i <= 4;  i++) AssignSprite($"Pipe{i}",          "Assets/Sprites/Pipe.png");
        for (int i = 1; i <= 4;  i++) AssignSprite($"QuestionBlock{i}", "Assets/Sprites/Block.png");
        for (int i = 1; i <= 4;  i++) AssignSprite($"Stair{i}",         "Assets/Sprites/Ground.png");
        AssignSprite("FlagPole",  "Assets/Sprites/Pipe.png");

        SetupBackground();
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
        // 512x288 at ppu=64 → 8x4.5 world units naturally; scale to fill a wide level
        bg.transform.position = new Vector3(34f, 3.5f, 1f);
        bg.transform.localScale = new Vector3(12f, 4.3f, 1f);
        EditorUtility.SetDirty(bg);
    }

    static void AssignSprite(string goName, string spritePath)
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
        imp.maxTextureSize = 1024;
        imp.SaveAndReimport();
    }

    // ────────────────────────────────────────────────────────────────────────────
    // MARVIN  24×24 — detailed pixel art
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] MarvinPixels()
    {
        int W = SZ, H = SZ;
        var p = Blank(W, H);

        Color K  = C(0,    0,    0   );
        Color R  = C(0.85f,0.12f,0.12f);  // red hat/shirt
        Color RD = C(0.55f,0.05f,0.05f);  // dark red shadow
        Color SK = C(0.98f,0.79f,0.52f);  // skin
        Color SKD= C(0.80f,0.58f,0.32f);  // skin shadow
        Color BL = C(0.20f,0.42f,0.88f);  // blue overalls
        Color BLD= C(0.10f,0.25f,0.60f);  // dark blue
        Color BR = C(0.40f,0.22f,0.06f);  // brown shoes/hair
        Color BRD= C(0.22f,0.10f,0.02f);  // dark brown
        Color WH = C(1,    1,    1   );    // white eyes
        Color YL = C(1,    0.9f, 0.1f);    // gold buttons

        // ── SHOES ──────────────────────────────────────────────────────────────
        // left shoe  x:2-9   y:0-2
        FillRect(p,W, 2,0, 9,2, BR);
        FillRect(p,W, 2,0, 4,0, BRD);
        FillRect(p,W, 9,0, 9,2, BRD);
        // right shoe x:13-21 y:0-2
        FillRect(p,W,13,0,21,2, BR);
        FillRect(p,W,13,0,14,0, BRD);
        FillRect(p,W,21,0,21,2, BRD);
        // sole highlight
        HLine(p,W, 2, 5, 9, BRD);
        HLine(p,W, 2,14,21, BRD);

        // ── LEGS ───────────────────────────────────────────────────────────────
        FillRect(p,W, 3,2, 9,5, BL);
        FillRect(p,W,14,2,20,5, BL);
        FillRect(p,W, 3,5, 4,5, BLD);
        FillRect(p,W,19,5,20,5, BLD);

        // ── OVERALLS / TORSO ──────────────────────────────────────────────────
        FillRect(p,W, 3,6,20,11, BL);
        FillRect(p,W, 3,6, 4,11, BLD);
        FillRect(p,W,19,6,20,11, BLD);
        // bib lighter centre
        FillRect(p,W, 8,7,15,10, C(0.28f,0.52f,1f));
        // buttons
        SetP(p,W, 8,10, YL); SetP(p,W,15,10, YL);

        // ── ARMS ───────────────────────────────────────────────────────────────
        FillRect(p,W, 0,7, 2,10, SK);  // left arm
        FillRect(p,W,21,7,23,10, SK);  // right arm
        // gloves
        FillRect(p,W, 0,6, 2, 7, WH);
        FillRect(p,W,21,6,23, 7, WH);

        // ── SHIRT COLLAR ──────────────────────────────────────────────────────
        FillRect(p,W, 5,11,18,12, R);
        SetP(p,W, 5,11, RD); SetP(p,W,18,11, RD);

        // ── NECK ──────────────────────────────────────────────────────────────
        FillRect(p,W, 9,12,14,12, SK);

        // ── HEAD ──────────────────────────────────────────────────────────────
        // base face
        FillRect(p,W, 5,13,18,19, SK);
        FillRect(p,W, 5,13, 5,19, SKD);
        FillRect(p,W,18,13,18,19, SKD);
        // ears
        SetP(p,W, 4,16, SK); SetP(p,W,19,16, SK);

        // ── HAT BRIM ──────────────────────────────────────────────────────────
        FillRect(p,W, 3,19,20,20, R);
        HLine(p,W,19, 3,20, RD);

        // ── HAT TOP ───────────────────────────────────────────────────────────
        FillRect(p,W, 6,20,17,23, R);
        HLine(p,W,23, 6,17, RD);
        VLine(p,W, 6,20,23, RD);
        VLine(p,W,17,20,23, RD);

        // ── HAIR under brim ───────────────────────────────────────────────────
        HLine(p,W,18, 3, 6, BR);
        HLine(p,W,18,17,20, BR);

        // ── EYES ──────────────────────────────────────────────────────────────
        FillRect(p,W, 7,16, 9,17, WH);
        FillRect(p,W,14,16,16,17, WH);
        SetP(p,W, 8,16, K); SetP(p,W,15,16, K); // pupils

        // ── EYEBROWS ──────────────────────────────────────────────────────────
        HLine(p,W,18, 6,10, BR);
        HLine(p,W,18,13,17, BR);

        // ── NOSE ──────────────────────────────────────────────────────────────
        SetP(p,W,11,15, SKD); SetP(p,W,12,15, SKD);

        // ── MUSTACHE ──────────────────────────────────────────────────────────
        FillRect(p,W, 7,14,16,14, BR);
        SetP(p,W, 6,14, K); SetP(p,W,17,14, K);

        // ── OUTLINE ────────────────────────────────────────────────────────────
        Outline(p, W, H, K);

        return p;
    }

    // ────────────────────────────────────────────────────────────────────────────
    // GOOMBA  24×24
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] GoombaPixels()
    {
        int W = SZ, H = SZ;
        var p = Blank(W, H);

        Color K  = C(0,0,0);
        Color DB = C(0.40f,0.20f,0.04f);  // dark brown
        Color MB = C(0.62f,0.38f,0.14f);  // mid brown
        Color LB = C(0.85f,0.64f,0.38f);  // light face
        Color WH = C(1,1,1);
        Color FT = C(0.20f,0.08f,0.01f);  // foot dark

        // feet
        FillRect(p,W, 0,0, 9,4, FT);
        FillRect(p,W,14,0,23,4, FT);
        HLine(p,W, 4, 0, 9, DB);
        HLine(p,W, 4,14,23, DB);

        // body oval
        Ellipse(p,W,H, 11,13, 10,9, DB);
        Ellipse(p,W,H, 11,13,  8,7, MB);

        // face lighter area
        Ellipse(p,W,H, 11,11,  7,5, LB);

        // angry brow lines
        HLine(p,W,19, 3, 8, K);
        HLine(p,W,20, 2, 7, K);
        HLine(p,W,19,15,20, K);
        HLine(p,W,20,16,21, K);

        // eyes
        FillRect(p,W, 4,15, 8,17, WH);
        FillRect(p,W,15,15,19,17, WH);
        FillRect(p,W, 5,15, 7,16, K);
        FillRect(p,W,16,15,18,16, K);

        // mouth fangs
        FillRect(p,W, 7, 8,16, 9, K);
        SetP(p,W, 8, 7, WH); SetP(p,W, 9, 7, WH);
        SetP(p,W,14, 7, WH); SetP(p,W,15, 7, WH);

        Outline(p, W, H, K);
        return p;
    }

    // ────────────────────────────────────────────────────────────────────────────
    // COIN  16×16
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] CoinPixels()
    {
        int W = TSZ, H = TSZ;
        var p = Blank(W, H);
        Color G  = C(1f,   0.82f,0.08f);
        Color LG = C(1f,   0.96f,0.70f);
        Color DG = C(0.70f,0.50f,0.02f);
        Color K  = C(0,0,0);

        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float d = Dist(x,y,7.5f,7.5f);
                if (d <= 7f)
                    p[y*W+x] = d >= 5.8f ? DG : (x < 8 && d >= 3.5f ? LG : G);
            }
        // shine
        SetP(p,W, 5,10, C(1,1,0.9f)); SetP(p,W, 4,9, C(1,1,0.9f));
        Outline(p, W, H, K);
        return p;
    }

    // ────────────────────────────────────────────────────────────────────────────
    // GROUND TILE  16×16
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] GroundPixels()
    {
        int W = TSZ, H = TSZ;
        var p = Blank(W, H);
        Color GRASS  = C(0.30f,0.72f,0.16f);
        Color GRASSD = C(0.18f,0.52f,0.08f);
        Color DIRT   = C(0.55f,0.35f,0.12f);
        Color DIRTD  = C(0.38f,0.22f,0.06f);
        Color DIRTL  = C(0.70f,0.50f,0.22f);

        for (int i = 0; i < p.Length; i++) p[i] = DIRT;
        // grass top 3px
        HLine(p,W,15, 0,15, GRASSD);
        HLine(p,W,14, 0,15, GRASS);
        HLine(p,W,13, 0,15, GRASS);
        // dirt detail
        for (int y = 0; y < 13; y += 4)
            for (int x = 2; x < W; x += 5)
            { SetP(p,W,x,y,DIRTD); if (x+1<W) SetP(p,W,x+1,y,DIRTL); }

        return p;
    }

    // ────────────────────────────────────────────────────────────────────────────
    // PIPE TILE  16×16
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] PipePixels()
    {
        int W = TSZ, H = TSZ;
        var p = Blank(W, H);
        Color DG = C(0.05f,0.38f,0.05f);
        Color MG = C(0.12f,0.58f,0.12f);
        Color LG = C(0.40f,0.85f,0.40f);
        Color K  = C(0,0,0);

        for (int i = 0; i < p.Length; i++) p[i] = MG;
        VLine(p,W,  0, 0,15, K);
        VLine(p,W,  1, 0,15, DG);
        VLine(p,W, 15, 0,15, K);
        VLine(p,W, 14, 0,15, DG);
        VLine(p,W,  5, 0,15, LG);
        VLine(p,W,  6, 0,15, LG);
        HLine(p,W, 15, 0,15, K);
        HLine(p,W, 14, 1,14, LG);
        return p;
    }

    // ────────────────────────────────────────────────────────────────────────────
    // QUESTION BLOCK  16×16
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] BlockPixels()
    {
        int W = TSZ, H = TSZ;
        var p = Blank(W, H);
        Color Y  = C(0.92f,0.72f,0.10f);
        Color DY = C(0.58f,0.40f,0.02f);
        Color LY = C(1f,   0.92f,0.55f);
        Color K  = C(0,0,0);
        Color QM = C(0.20f,0.10f,0.02f);

        for (int i = 0; i < p.Length; i++) p[i] = Y;
        // border
        HLine(p,W, 0, 0,15, K); HLine(p,W,15, 0,15, K);
        VLine(p,W,  0, 0,15, K); VLine(p,W, 15, 0,15, K);
        // bevel
        HLine(p,W,14, 1,14, LY); VLine(p,W, 1, 1,14, LY);
        HLine(p,W, 1, 1,14, DY); VLine(p,W,14, 1,14, DY);

        // ? mark
        HLine(p,W,11, 6, 9, QM);
        VLine(p,W,10, 9,11, QM);
        HLine(p,W, 9, 7, 9, QM);
        VLine(p,W, 6, 8,11, QM);
        HLine(p,W, 8, 6, 7, QM);
        SetP(p,W, 7, 5, QM);
        // dot
        SetP(p,W, 7, 3, QM); SetP(p,W, 8, 3, QM);
        SetP(p,W, 7, 4, QM); SetP(p,W, 8, 4, QM);

        return p;
    }

    // ────────────────────────────────────────────────────────────────────────────
    // BACKGROUND  512×288 — detailed scrolling scenery
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] BgPixels()
    {
        int W = 512, H = 288;
        var p = new Color[W * H];

        Color skyTop   = C(0.20f,0.46f,0.95f);
        Color skyBot   = C(0.55f,0.78f,1.00f);
        Color hillF1   = C(0.22f,0.62f,0.15f);
        Color hillF1d  = C(0.14f,0.45f,0.08f);
        Color hillF2   = C(0.32f,0.72f,0.20f);
        Color hillF2d  = C(0.20f,0.55f,0.12f);
        Color hillB    = C(0.45f,0.78f,0.30f);
        Color hillBd   = C(0.30f,0.60f,0.18f);
        Color dirtCol  = C(0.50f,0.32f,0.10f);
        Color dirtDark = C(0.35f,0.20f,0.06f);
        Color cloud    = C(0.97f,0.97f,1.00f);
        Color cloudSh  = C(0.82f,0.88f,0.98f);

        // Sky gradient
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                p[y * W + x] = Color.Lerp(skyBot, skyTop, (float)y / H);

        // Distant hills (layer 1)
        for (int x = 0; x < W; x++)
        {
            float t = x / (float)W;
            int hh = (int)(H * 0.52f + Mathf.Sin(t * Mathf.PI * 3.1f) * H * 0.08f
                                      + Mathf.Sin(t * Mathf.PI * 7.3f) * H * 0.04f);
            hh = Mathf.Clamp(hh, 0, H - 1);
            for (int y = 0; y <= hh; y++)
                p[y * W + x] = (y >= hh - 2) ? hillBd : hillB;
        }

        // Mid hills (layer 2)
        for (int x = 0; x < W; x++)
        {
            float t = x / (float)W;
            int hh = (int)(H * 0.38f + Mathf.Sin(t * Mathf.PI * 4.2f + 0.8f) * H * 0.09f
                                      + Mathf.Sin(t * Mathf.PI * 9.1f + 0.4f) * H * 0.04f);
            hh = Mathf.Clamp(hh, 0, H - 1);
            for (int y = 0; y <= hh; y++)
                p[y * W + x] = (y >= hh - 2) ? hillF1d : hillF1;
        }

        // Near hills (layer 3)
        for (int x = 0; x < W; x++)
        {
            float t = x / (float)W;
            int hh = (int)(H * 0.24f + Mathf.Sin(t * Mathf.PI * 5.8f + 1.5f) * H * 0.08f
                                      + Mathf.Sin(t * Mathf.PI * 12f  + 2.1f) * H * 0.03f);
            hh = Mathf.Clamp(hh, 0, H - 1);
            for (int y = 0; y <= hh; y++)
                p[y * W + x] = (y >= hh - 2) ? hillF2d : hillF2;
        }

        // Dirt strip at bottom
        for (int x = 0; x < W; x++)
            for (int y = 0; y < 26; y++)
            {
                p[y * W + x] = (y < 4) ? dirtDark : dirtCol;
                // dirt texture dots
                if (y > 4 && y % 6 == 0 && (x + y / 6) % 8 == 0) p[y * W + x] = dirtDark;
            }

        // Clouds — wispy multi-oval clouds
        void Cloud(int cx, int cy, int rx, int ry)
        {
            // shadow
            OvalFill(p, W, H, cx + 2, cy - 2, rx, ry, cloudSh);
            // main body
            OvalFill(p, W, H, cx - rx/3, cy, (int)(rx * 0.8f), (int)(ry * 0.8f), cloud);
            OvalFill(p, W, H, cx,        cy, rx, ry, cloud);
            OvalFill(p, W, H, cx + rx/2, cy + ry/4, (int)(rx * 0.6f), (int)(ry * 0.7f), cloud);
            // top puff
            OvalFill(p, W, H, cx, cy + ry, (int)(rx * 0.55f), (int)(ry * 0.6f), cloud);
        }

        Cloud( 45, 235, 28, 14);
        Cloud(160, 245, 22, 11);
        Cloud(290, 230, 32, 16);
        Cloud(400, 242, 24, 12);
        Cloud( 80, 195, 18,  9);
        Cloud(230, 200, 26, 13);
        Cloud(470, 220, 20, 10);

        // Pixel dithering on hill edges for retro feel
        for (int x = 0; x < W; x += 2)
            for (int y = 0; y < H; y += 2)
            {
                int i = y * W + x;
                if (i < p.Length - 1 && p[i] == hillF2 && p[i + 1] != hillF2)
                    p[i] = hillF2d;
            }

        return p;
    }

    static void OvalFill(Color[] p, int W, int H, int cx, int cy, int rx, int ry, Color c)
    {
        if (rx <= 0 || ry <= 0) return;
        for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                if (x < 0 || x >= W || y < 0 || y >= H) continue;
                float dx = (float)(x - cx) / rx, dy = (float)(y - cy) / ry;
                if (dx * dx + dy * dy <= 1f) p[y * W + x] = c;
            }
    }

    // ────────────────────────────────────────────────────────────────────────────
    // HELPERS
    // ────────────────────────────────────────────────────────────────────────────
    static Color[] Blank(int w, int h) => new Color[w * h];
    static Color C(float r, float g, float b) => new Color(r, g, b, 1f);
    static float Dist(float x, float y, float cx, float cy)
        => Mathf.Sqrt((x-cx)*(x-cx) + (y-cy)*(y-cy));

    static void SetP(Color[] p, int W, int x, int y, Color c)
    { if (x >= 0 && x < W && y >= 0) { int i = y * W + x; if (i < p.Length) p[i] = c; } }

    static void HLine(Color[] p, int W, int y, int x0, int x1, Color c)
    { for (int x = x0; x <= x1; x++) SetP(p, W, x, y, c); }

    static void VLine(Color[] p, int W, int x, int y0, int y1, Color c)
    { for (int y = y0; y <= y1; y++) SetP(p, W, x, y, c); }

    static void FillRect(Color[] p, int W, int x0, int y0, int x1, int y1, Color c)
    { for (int y = y0; y <= y1; y++) HLine(p, W, y, x0, x1, c); }

    static void Ellipse(Color[] p, int W, int H, int cx, int cy, int rx, int ry, Color c)
    {
        for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float dx = (float)(x-cx)/rx, dy = (float)(y-cy)/ry;
                if (dx*dx + dy*dy <= 1f) SetP(p, W, x, y, c);
            }
    }

    static void Outline(Color[] p, int W, int H, Color k)
    {
        Color trans = new Color(0,0,0,0);
        var copy = (Color[])p.Clone();
        int[] dx = {1,-1,0,0};
        int[] dy = {0,0,1,-1};
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                if (copy[y*W+x].a > 0.01f) continue;
                foreach (var d in new[]{0,1,2,3})
                {
                    int nx = x+dx[d], ny = y+dy[d];
                    if (nx>=0&&nx<W&&ny>=0&&ny<H&&copy[ny*W+nx].a > 0.01f)
                    { p[y*W+x] = k; break; }
                }
            }
    }
}
