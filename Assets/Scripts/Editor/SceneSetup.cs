using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Run via Mario Clone > Setup Scene to build the full game scene.
/// </summary>
public static class SceneSetup
{
    private static readonly int GroundLayer = LayerMask.NameToLayer("Ground");
    private static readonly int WallLayer = LayerMask.NameToLayer("Wall");

    [MenuItem("Mario Clone/Setup Scene")]
    public static void Setup()
    {
        SetupCamera();
        SetupPlayer();
        SetupTilemap();
        SetupDeathZone();
        SetupManagers();
        SetupUI();
        SetupGoalFlag();

        Debug.Log("[SceneSetup] Scene setup complete. Check the Hierarchy and assign sprites/tiles.");
    }

    private static void SetupCamera()
    {
        var cam = Camera.main?.gameObject ?? new GameObject("Main Camera");
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0, 0, -10);

        if (!cam.GetComponent<CameraFollow>())
            cam.AddComponent<CameraFollow>();

        if (!cam.GetComponent<Camera>())
            cam.AddComponent<Camera>();
    }

    private static void SetupPlayer()
    {
        var player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(2, 2, 0);

        var sr = player.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 1;

        var rb = player.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = player.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 0.9f);

        var pc = player.AddComponent<PlayerController>();

        // Wire camera target
        var cam = Camera.main;
        if (cam != null)
        {
            var follow = cam.GetComponent<CameraFollow>();
            if (follow != null)
            {
                var targetField = typeof(CameraFollow).GetField("target",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                targetField?.SetValue(follow, player.transform);
            }
        }
    }

    private static void SetupTilemap()
    {
        // Grid root
        var gridGo = new GameObject("Grid");
        var grid = gridGo.AddComponent<Grid>();

        // Ground tilemap
        var groundGo = new GameObject("Ground Tilemap");
        groundGo.transform.SetParent(gridGo.transform);
        groundGo.layer = GroundLayer;
        groundGo.AddComponent<Tilemap>();
        var groundRenderer = groundGo.AddComponent<TilemapRenderer>();
        groundRenderer.sortingOrder = 0;
        var groundCol = groundGo.AddComponent<TilemapCollider2D>();

        // Wall tilemap (shares ground tilemap for this simple setup — separate if needed)
        Debug.Log("[SceneSetup] Tilemap created. Open the Tile Palette (Window > 2D > Tile Palette) to paint tiles.");
    }

    private static void SetupDeathZone()
    {
        var dz = new GameObject("Death Zone");
        dz.tag = "DeathZone";
        dz.transform.position = new Vector3(0, -10, 0);

        var col = dz.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(500f, 2f);
    }

    private static void SetupManagers()
    {
        if (Object.FindFirstObjectByType<GameManager>() == null)
        {
            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }

        if (Object.FindFirstObjectByType<UIManager>() == null)
        {
            var um = new GameObject("UIManager");
            um.AddComponent<UIManager>();
        }
    }

    private static void SetupUI()
    {
        // Canvas
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        // Score
        var scoreGo = CreateTextElement("Score Text", canvasGo.transform, "Score: 0",
            new Vector2(160, 40), new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -10));

        // Coins
        var coinsGo = CreateTextElement("Coins Text", canvasGo.transform, "x0",
            new Vector2(100, 40), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10));

        // Lives
        var livesGo = CreateTextElement("Lives Text", canvasGo.transform, "x3",
            new Vector2(100, 40), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -10));

        // Wire UIManager references via reflection
        var uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager != null)
        {
            SetPrivateField(uiManager, "scoreText", scoreGo.GetComponent<TextMeshProUGUI>());
            SetPrivateField(uiManager, "coinsText", coinsGo.GetComponent<TextMeshProUGUI>());
            SetPrivateField(uiManager, "livesText", livesGo.GetComponent<TextMeshProUGUI>());
        }
    }

    private static GameObject CreateTextElement(string name, Transform parent, string text,
        Vector2 sizeDelta, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);

        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = sizeDelta;
        rect.anchoredPosition = anchoredPos;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = 24;
        tmp.color = Color.white;
        tmp.fontStyle = FontStyles.Bold;

        return go;
    }

    private static void SetupGoalFlag()
    {
        var flag = new GameObject("Goal Flag");
        flag.transform.position = new Vector3(50, 2, 0);

        var col = flag.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1f, 3f);

        flag.AddComponent<GoalFlag>();
    }

    private static void SetPrivateField(object obj, string fieldName, object value)
    {
        var field = obj.GetType().GetField(fieldName,
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        field?.SetValue(obj, value);
    }
}
