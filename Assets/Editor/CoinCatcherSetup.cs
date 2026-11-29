using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class CoinCatcherSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string CoinPrefabPath = "Assets/Prefabs/Coin.prefab";
    private const string BombPrefabPath = "Assets/Prefabs/Bomb.prefab";

    [MenuItem("Tools/Setup Coin Catcher")]
    public static void SetupScene()
    {
        ConfigureSprite("Assets/Sprites/Coin.png", 64f);
        ConfigureSprite("Assets/Sprites/Bomb.png", 64f);
        ConfigureSprite("Assets/Sprites/Basket.png", 64f);
        AssetDatabase.Refresh();

        Sprite coinSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Coin.png");
        Sprite bombSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Bomb.png");
        Sprite basketSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Basket.png");

        GameObject coinPrefab = CreateFallingPrefab(CoinPrefabPath, "Coin", coinSprite, FallingItem.ItemType.Coin);
        GameObject bombPrefab = CreateFallingPrefab(BombPrefabPath, "Bomb", bombSprite, FallingItem.ItemType.Bomb);

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // Clean up any prior setup objects if re-running
        string[] generatedNames = { "Player", "Spawner", "GameManager", "Canvas", "EventSystem" };
        foreach (string objName in generatedNames)
        {
            GameObject existing = GameObject.Find(objName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }

        // Camera setup
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = new Color(0.09f, 0.07f, 0.17f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.orthographic = true;
            cam.orthographicSize = 5f;
        }

        // Player (Basket)
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, -3.8f, 0f);

        SpriteRenderer playerSr = player.AddComponent<SpriteRenderer>();
        playerSr.sprite = basketSprite;
        playerSr.sortingOrder = 5;

        BoxCollider2D playerCol = player.AddComponent<BoxCollider2D>();
        playerCol.isTrigger = true;
        playerCol.size = new Vector2(1.85f, 0.65f);

        Rigidbody2D playerRb = player.AddComponent<Rigidbody2D>();
        playerRb.bodyType = RigidbodyType2D.Kinematic;

        player.AddComponent<PlayerCatcher>();

        // Spawner
        GameObject spawnerObj = new GameObject("Spawner");
        Spawner spawner = spawnerObj.AddComponent<Spawner>();
        SerializedObject spawnerSo = new SerializedObject(spawner);
        spawnerSo.FindProperty("coinPrefab").objectReferenceValue = coinPrefab;
        spawnerSo.FindProperty("bombPrefab").objectReferenceValue = bombPrefab;
        spawnerSo.ApplyModifiedPropertiesWithoutUndo();

        // UI Canvas
        Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObj.AddComponent<GraphicRaycaster>();

        Text scoreText = CreateHudText("ScoreText", canvasObj.transform, uiFont, "Score: 0",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), TextAnchor.UpperLeft, 30, new Color(0.2f, 0.9f, 1f));

        Text highScoreText = CreateHudText("HighScoreText", canvasObj.transform, uiFont, "Best: 0",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -60f), TextAnchor.UpperLeft, 22, new Color(1f, 0.82f, 0.3f));

        Text livesText = CreateHudText("LivesText", canvasObj.transform, uiFont, "Lives: ♥♥♥ (3)",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -20f), TextAnchor.UpperRight, 30, new Color(1f, 0.38f, 0.52f));

        // Subtle controls hint at bottom
        CreateHudText("ControlsHint", canvasObj.transform, uiFont, "Move: [A] / [D] or [Left] / [Right]  •  Catch Energy Orbs, Avoid Hazard Mines",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), TextAnchor.LowerCenter, 17, new Color(0.72f, 0.8f, 0.95f, 0.7f));

        // Game Over Panel
        GameObject panelObj = new GameObject("GameOverPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        Image panelImg = panelObj.AddComponent<Image>();
        panelImg.color = new Color(0.06f, 0.05f, 0.13f, 0.95f);
        RectTransform panelRt = panelObj.GetComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.sizeDelta = new Vector2(440f, 290f);
        panelRt.anchoredPosition = Vector2.zero;

        CreatePanelText("GameOverTitle", panelObj.transform, uiFont, "GAME OVER", new Vector2(0f, 82f), 42, new Color(1f, 0.3f, 0.45f));
        Text finalScoreText = CreatePanelText("FinalScoreText", panelObj.transform, uiFont, "Final Score: 0\nHigh Score: 0", new Vector2(0f, 10f), 22, Color.white);

        // Restart Button
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(panelObj.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.72f, 0.88f, 1f);
        Button restartBtn = btnObj.AddComponent<Button>();
        RectTransform btnRt = btnObj.GetComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(0.5f, 0.5f);
        btnRt.anchorMax = new Vector2(0.5f, 0.5f);
        btnRt.sizeDelta = new Vector2(210f, 54f);
        btnRt.anchoredPosition = new Vector2(0f, -76f);

        Text btnText = CreatePanelText("Text", btnObj.transform, uiFont, "PLAY AGAIN", Vector2.zero, 22, Color.white);
        RectTransform btnTextRt = btnText.GetComponent<RectTransform>();
        btnTextRt.anchorMin = Vector2.zero;
        btnTextRt.anchorMax = Vector2.one;
        btnTextRt.sizeDelta = Vector2.zero;

        panelObj.SetActive(false);

        // GameManager
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("scoreText").objectReferenceValue = scoreText;
        gmSo.FindProperty("highScoreText").objectReferenceValue = highScoreText;
        gmSo.FindProperty("livesText").objectReferenceValue = livesText;
        gmSo.FindProperty("gameOverPanel").objectReferenceValue = panelObj;
        gmSo.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;
        gmSo.ApplyModifiedPropertiesWithoutUndo();

        UnityEventTools.AddPersistentListener(restartBtn.onClick, gm.RestartGame);

        // EventSystem with InputSystemUIInputModule
        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Coin Catcher scene and prefabs set up successfully.");
    }

    public static void SetupAndBuild()
    {
        SetupScene();

        string buildDir = "Build";
        if (!Directory.Exists(buildDir))
        {
            Directory.CreateDirectory(buildDir);
        }

        string buildPath = Path.Combine(buildDir, "CoinCatcher.app");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = buildPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.LogError($"Build failed: {report.summary.result} ({report.summary.totalErrors} errors)");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"Build succeeded: {buildPath} ({report.summary.totalSize} bytes)");
        EditorApplication.Exit(0);
    }

    private static void ConfigureSprite(string assetPath, float pixelsPerUnit)
    {
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    private static GameObject CreateFallingPrefab(string prefabPath, string name, Sprite sprite, FallingItem.ItemType type)
    {
        GameObject temp = new GameObject(name);
        SpriteRenderer sr = temp.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 3;

        CircleCollider2D col = temp.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.42f;

        Rigidbody2D rb = temp.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        FallingItem item = temp.AddComponent<FallingItem>();
        SerializedObject itemSo = new SerializedObject(item);
        itemSo.FindProperty("itemType").enumValueIndex = (int)type;
        itemSo.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, prefabPath);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    private static Text CreateHudText(string name, Transform parent, Font font, string text,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos,
        TextAnchor alignment, int fontSize, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text t = obj.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.alignment = alignment;
        t.color = color;

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(460f, 48f);
        return t;
    }

    private static Text CreatePanelText(string name, Transform parent, Font font, string text,
        Vector2 anchoredPos, int fontSize, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text t = obj.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(380f, 90f);
        return t;
    }
}
