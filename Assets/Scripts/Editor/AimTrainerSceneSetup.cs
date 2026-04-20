using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class AimTrainerSceneSetup : EditorWindow
{
    [MenuItem("AimTrainer/Setup Scene", priority = 0)]
    public static void SetupScene()
    {
        Undo.SetCurrentGroupName("AimTrainer Scene Setup");
        int undoGroup = Undo.GetCurrentGroup();

        CreateDifficultyConfigs();
        CreatePlayer();
        CreateGameManager();
        CreateScoreManager();
        CreateGameTimer();
        CreateTargetSpawner();
        CreateAudioManager();
        CreateUIManager();
        CreateEnvironment();

        Undo.CollapseUndoOperations(undoGroup);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("AimTrainer scene setup complete! Please assign references in the Inspector.");
    }

    [MenuItem("AimTrainer/Create Difficulty Configs", priority = 1)]
    static void CreateDifficultyConfigs()
    {
        string path = "Assets/Resources/";
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        DifficultyConfig easy = ScriptableObject.CreateInstance<DifficultyConfig>();
        easy.difficultyName = "简单";
        easy.targetBallRadius = 0.75f;
        easy.targetLifetime = 5f;
        easy.maxTargets = 3;
        easy.spawnInterval = 2f;
        easy.spawnMinX = -6f;
        easy.spawnMaxX = 6f;
        easy.spawnMinY = 1f;
        easy.spawnMaxY = 4f;
        easy.spawnDistance = 12f;
        easy.baseScore = 100;
        easy.comboMultiplierStep = 0.3f;
        easy.maxComboMultiplier = 3;
        easy.targetColor = Color.green;
        easy.targetHighlightColor = Color.yellow;
        easy.targetsMove = false;
        easy.targetMoveSpeed = 0.5f;
        easy.targetMoveRange = 1f;
        AssetDatabase.CreateAsset(easy, path + "EasyDifficulty.asset");

        DifficultyConfig normal = ScriptableObject.CreateInstance<DifficultyConfig>();
        normal.difficultyName = "普通";
        normal.targetBallRadius = 0.5f;
        normal.targetLifetime = 3f;
        normal.maxTargets = 5;
        normal.spawnInterval = 1.5f;
        normal.spawnMinX = -8f;
        normal.spawnMaxX = 8f;
        normal.spawnMinY = 1f;
        normal.spawnMaxY = 5f;
        normal.spawnDistance = 15f;
        normal.baseScore = 100;
        normal.comboMultiplierStep = 0.5f;
        normal.maxComboMultiplier = 5;
        normal.targetColor = Color.red;
        normal.targetHighlightColor = Color.yellow;
        normal.targetsMove = false;
        normal.targetMoveSpeed = 1f;
        normal.targetMoveRange = 2f;
        AssetDatabase.CreateAsset(normal, path + "NormalDifficulty.asset");

        DifficultyConfig hard = ScriptableObject.CreateInstance<DifficultyConfig>();
        hard.difficultyName = "困难";
        hard.targetBallRadius = 0.3f;
        hard.targetLifetime = 2f;
        hard.maxTargets = 7;
        hard.spawnInterval = 1f;
        hard.spawnMinX = -10f;
        hard.spawnMaxX = 10f;
        hard.spawnMinY = 0.5f;
        hard.spawnMaxY = 6f;
        hard.spawnDistance = 18f;
        hard.baseScore = 150;
        hard.comboMultiplierStep = 0.5f;
        hard.maxComboMultiplier = 8;
        hard.targetColor = new Color(1f, 0.3f, 0f);
        hard.targetHighlightColor = Color.yellow;
        hard.targetsMove = true;
        hard.targetMoveSpeed = 2f;
        hard.targetMoveRange = 3f;
        AssetDatabase.CreateAsset(hard, path + "HardDifficulty.asset");

        AssetDatabase.SaveAssets();
        Debug.Log("Difficulty configs created at Assets/Resources/");
    }

    static void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = Vector3.zero;
        Undo.RegisterCreatedObjectUndo(player, "Create Player");

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.5f;
        cc.center = new Vector3(0f, 1f, 0f);

        GameObject cameraHolder = new GameObject("CameraHolder");
        cameraHolder.transform.SetParent(player.transform);
        cameraHolder.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        Undo.RegisterCreatedObjectUndo(cameraHolder, "Create CameraHolder");

        Camera cam = cameraHolder.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.01f;

        AudioListener listener = cameraHolder.AddComponent<AudioListener>();

        GameObject muzzlePoint = new GameObject("MuzzlePoint");
        muzzlePoint.transform.SetParent(cameraHolder.transform);
        muzzlePoint.transform.localPosition = new Vector3(0f, -0.15f, 0.5f);
        Undo.RegisterCreatedObjectUndo(muzzlePoint, "Create MuzzlePoint");

        FPSController fpsCtrl = player.AddComponent<FPSController>();
        fpsCtrl.playerCamera = cam;
        fpsCtrl.cameraHolder = cameraHolder.transform;

        ShootingController shootCtrl = player.AddComponent<ShootingController>();
        shootCtrl.playerCamera = cam;
        shootCtrl.muzzlePoint = muzzlePoint.transform;
        shootCtrl.targetLayerMask = LayerMask.GetMask("Target");

        Selection.activeGameObject = player;
    }

    static void CreateGameManager()
    {
        GameObject gm = new GameObject("GameManager");
        Undo.RegisterCreatedObjectUndo(gm, "Create GameManager");
        gm.AddComponent<GameManager>();
    }

    static void CreateScoreManager()
    {
        GameObject sm = new GameObject("ScoreManager");
        Undo.RegisterCreatedObjectUndo(sm, "Create ScoreManager");
        sm.AddComponent<ScoreManager>();
    }

    static void CreateGameTimer()
    {
        GameObject gt = new GameObject("GameTimer");
        Undo.RegisterCreatedObjectUndo(gt, "Create GameTimer");
        gt.AddComponent<GameTimer>();
    }

    static void CreateTargetSpawner()
    {
        GameObject ts = new GameObject("TargetSpawner");
        Undo.RegisterCreatedObjectUndo(ts, "Create TargetSpawner");

        TargetSpawner spawner = ts.AddComponent<TargetSpawner>();

        CreateTargetBallPrefab();

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TargetBall.prefab");
        if (prefab != null)
        {
            SerializedObject so = new SerializedObject(spawner);
            so.FindProperty("targetBallPrefab").objectReferenceValue = prefab;
            so.ApplyModifiedProperties();
        }

        CreateSpawnPoints(ts.transform);
    }

    static void CreateTargetBallPrefab()
    {
        GameObject targetObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetObj.name = "TargetBall";
        targetObj.layer = LayerMask.NameToLayer("Target");

        if (targetObj.layer == 0)
        {
            RegisterTargetLayer();
            targetObj.layer = LayerMask.NameToLayer("Target");
        }

        SphereCollider collider = targetObj.GetComponent<SphereCollider>();
        if (collider != null)
        {
            collider.isTrigger = false;
        }

        TargetBall tb = targetObj.AddComponent<TargetBall>();

        Renderer renderer = targetObj.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Color.red;
            mat.SetFloat("_Metallic", 0.1f);
            mat.SetFloat("_Glossiness", 0.8f);
            renderer.material = mat;
            tb.normalMaterial = mat;

            Material highlightMat = new Material(Shader.Find("Standard"));
            highlightMat.color = Color.yellow;
            highlightMat.SetFloat("_Metallic", 0.3f);
            highlightMat.SetFloat("_Glossiness", 0.9f);
            highlightMat.SetFloat("_EmissionStrength", 1f);
            tb.highlightMaterial = highlightMat;
        }

        string prefabPath = "Assets/Prefabs/TargetBall.prefab";
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(targetObj, prefabPath);
        DestroyImmediate(targetObj);

        Debug.Log("TargetBall prefab created at Assets/Prefabs/");
    }

    static void CreateSpawnPoints(Transform parent)
    {
        GameObject spawnPointsObj = new GameObject("SpawnPoints");
        spawnPointsObj.transform.SetParent(parent);
        spawnPointsObj.transform.localPosition = Vector3.zero;
        Undo.RegisterCreatedObjectUndo(spawnPointsObj, "Create SpawnPoints");

        float[] xPositions = { -7f, -3.5f, 0f, 3.5f, 7f };
        float[] yPositions = { 1.5f, 3f, 4.5f };

        Transform[] points = new Transform[xPositions.Length * yPositions.Length];
        int index = 0;

        foreach (float y in yPositions)
        {
            foreach (float x in xPositions)
            {
                GameObject point = new GameObject("SpawnPoint_" + index);
                point.transform.SetParent(spawnPointsObj.transform);
                point.transform.localPosition = new Vector3(x, y, 15f);
                Undo.RegisterCreatedObjectUndo(point, "Create SpawnPoint");
                points[index] = point.transform;
                index++;
            }
        }

        TargetSpawner spawner = parent.GetComponent<TargetSpawner>();
        if (spawner != null)
        {
            SerializedObject so = new SerializedObject(spawner);
            so.FindProperty("spawnPoints").arraySize = points.Length;
            for (int i = 0; i < points.Length; i++)
            {
                so.FindProperty("spawnPoints").GetArrayElementAtIndex(i).objectReferenceValue = points[i];
            }
            so.ApplyModifiedProperties();
        }
    }

    static void CreateAudioManager()
    {
        GameObject am = new GameObject("AudioManager");
        Undo.RegisterCreatedObjectUndo(am, "Create AudioManager");
        am.AddComponent<AudioManager>();
    }

    static void CreateUIManager()
    {
        GameObject uiRoot = new GameObject("UIManager");
        Undo.RegisterCreatedObjectUndo(uiRoot, "Create UIManager");

        Canvas canvas = uiRoot.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = uiRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        uiRoot.AddComponent<GraphicRaycaster>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.transform.SetParent(uiRoot.transform);
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        CreateStartPanel(uiRoot);
        CreateGamePanel(uiRoot);
        CreateResultPanel(uiRoot);
        CreateSettingsPanel(uiRoot);
        CreatePausePanel(uiRoot);
        CreateCrosshair(uiRoot);

        UIManager uiManager = uiRoot.AddComponent<UIManager>();

        Debug.Log("UI created. Please assign Text and Button references in UIManager Inspector.");
    }

    static void CreateStartPanel(GameObject parent)
    {
        GameObject panel = CreatePanel(parent, "StartPanel");

        Text title = CreateText(panel, "Title", "瞄准训练", 72, Color.white);
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 200);

        Text subtitle = CreateText(panel, "Subtitle", "尽可能快地点击目标！", 28, Color.gray);
        RectTransform subRect = subtitle.GetComponent<RectTransform>();
        subRect.anchoredPosition = new Vector2(0, 130);

        CreateDropdown(panel, "DifficultyDropdown", new Vector2(0, 40), new Vector2(300, 50));

        CreateButton(panel, "StartButton", "开始游戏", new Vector2(0, -30), new Vector2(300, 60));
        CreateButton(panel, "SettingsButton", "设置", new Vector2(0, -110), new Vector2(300, 60));
        CreateButton(panel, "QuitButton", "退出", new Vector2(0, -190), new Vector2(300, 60));
    }

    static void CreateGamePanel(GameObject parent)
    {
        GameObject panel = CreatePanel(parent, "GamePanel");
        panel.SetActive(false);

        Text scoreLabel = CreateText(panel, "ScoreLabel", "分数", 20, Color.gray);
        scoreLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-750, 450);
        scoreLabel.alignment = TextAnchor.MiddleLeft;

        Text scoreText = CreateText(panel, "ScoreText", "0", 48, Color.white);
        scoreText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-750, 400);
        scoreText.alignment = TextAnchor.MiddleLeft;

        Text timerText = CreateText(panel, "TimerText", "01:00", 56, Color.white);
        timerText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 450);
        timerText.alignment = TextAnchor.MiddleCenter;

        Text hitRateLabel = CreateText(panel, "HitRateLabel", "命中率", 20, Color.gray);
        hitRateLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(750, 450);
        hitRateLabel.alignment = TextAnchor.MiddleRight;

        Text hitRateText = CreateText(panel, "HitRateText", "0.0%", 36, Color.white);
        hitRateText.GetComponent<RectTransform>().anchoredPosition = new Vector2(750, 400);
        hitRateText.alignment = TextAnchor.MiddleRight;

        GameObject comboPanel = new GameObject("ComboPanel");
        comboPanel.transform.SetParent(panel.transform, false);
        comboPanel.SetActive(false);

        Text comboText = CreateText(comboPanel, "ComboText", "2x 连击 (1.5x)", 36, Color.yellow);
        comboText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 300);
        comboText.alignment = TextAnchor.MiddleCenter;
    }

    static void CreateResultPanel(GameObject parent)
    {
        GameObject panel = CreatePanel(parent, "ResultPanel");
        panel.SetActive(false);

        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.85f);

        Text title = CreateText(panel, "ResultTitle", "游戏结束", 64, Color.white);
        title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 300);

        Text scoreLabel = CreateText(panel, "FinalScoreLabel", "最终分数", 24, Color.gray);
        scoreLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 180);
        Text scoreText = CreateText(panel, "FinalScoreText", "0", 56, Color.yellow);
        scoreText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 130);

        Text hitRateLabel = CreateText(panel, "HitRateResultLabel", "命中率", 20, Color.gray);
        hitRateLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, 50);
        Text hitRateText = CreateText(panel, "FinalHitRateText", "0%", 32, Color.white);
        hitRateText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, 10);

        Text comboLabel = CreateText(panel, "MaxComboLabel", "最大连击", 20, Color.gray);
        comboLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(200, 50);
        Text comboText = CreateText(panel, "FinalMaxComboText", "0", 32, Color.white);
        comboText.GetComponent<RectTransform>().anchoredPosition = new Vector2(200, 10);

        Text shotsLabel = CreateText(panel, "TotalShotsLabel", "射击次数", 20, Color.gray);
        shotsLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, -60);
        Text shotsText = CreateText(panel, "FinalTotalShotsText", "0", 32, Color.white);
        shotsText.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, -100);

        Text hitsLabel = CreateText(panel, "TotalHitsLabel", "命中次数", 20, Color.gray);
        hitsLabel.GetComponent<RectTransform>().anchoredPosition = new Vector2(200, -60);
        Text hitsText = CreateText(panel, "FinalTotalHitsText", "0", 32, Color.white);
        hitsText.GetComponent<RectTransform>().anchoredPosition = new Vector2(200, -100);

        CreateButton(panel, "RestartButton", "再来一局", new Vector2(0, -200), new Vector2(300, 60));
        CreateButton(panel, "MenuButton", "返回主菜单", new Vector2(0, -280), new Vector2(300, 60));
    }

    static void CreateSettingsPanel(GameObject parent)
    {
        GameObject panel = CreatePanel(parent, "SettingsPanel");
        panel.SetActive(false);

        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.9f);

        Text title = CreateText(panel, "SettingsTitle", "设置", 48, Color.white);
        title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 300);

        CreateSettingsSlider(panel, "SensitivitySlider", "鼠标灵敏度", 150, 0);
        CreateSettingsSlider(panel, "VolumeSlider", "主音量", 30, 0);
        CreateSettingsSlider(panel, "SFXVolumeSlider", "音效音量", -90, 0);

        CreateButton(panel, "SettingsBackButton", "返回", new Vector2(0, -230), new Vector2(250, 55));
    }

    static void CreatePausePanel(GameObject parent)
    {
        GameObject panel = CreatePanel(parent, "PausePanel");
        panel.SetActive(false);

        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.7f);

        Text title = CreateText(panel, "PauseTitle", "已暂停", 56, Color.white);
        title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 150);

        CreateButton(panel, "ResumeButton", "继续游戏", new Vector2(0, 0), new Vector2(300, 60));
        CreateButton(panel, "SettingsButtonPause", "设置", new Vector2(0, -80), new Vector2(300, 60));
        CreateButton(panel, "QuitToMenuButton", "返回主菜单", new Vector2(0, -160), new Vector2(300, 60));
    }

    static void CreateCrosshair(GameObject parent)
    {
        GameObject crosshair = new GameObject("Crosshair");
        crosshair.transform.SetParent(parent.transform, false);
        RectTransform crossRect = crosshair.AddComponent<RectTransform>();
        crossRect.anchorMin = new Vector2(0.5f, 0.5f);
        crossRect.anchorMax = new Vector2(0.5f, 0.5f);
        crossRect.sizeDelta = new Vector2(100, 100);
        crossRect.anchoredPosition = Vector2.zero;

        Image topLine = CreateCrosshairLine(crosshair, "TopLine", new Vector2(2, 20), new Vector2(0, 8));
        Image bottomLine = CreateCrosshairLine(crosshair, "BottomLine", new Vector2(2, 20), new Vector2(0, -8));
        Image leftLine = CreateCrosshairLine(crosshair, "LeftLine", new Vector2(20, 2), new Vector2(-8, 0));
        Image rightLine = CreateCrosshairLine(crosshair, "RightLine", new Vector2(20, 2), new Vector2(8, 0));

        GameObject dot = new GameObject("CenterDot");
        dot.transform.SetParent(crosshair.transform, false);
        Image dotImage = dot.AddComponent<Image>();
        dotImage.color = Color.white;
        RectTransform dotRect = dot.GetComponent<RectTransform>();
        dotRect.anchorMin = new Vector2(0.5f, 0.5f);
        dotRect.anchorMax = new Vector2(0.5f, 0.5f);
        dotRect.sizeDelta = new Vector2(4, 4);
        dotRect.anchoredPosition = Vector2.zero;

        CrosshairUI crossUI = crosshair.AddComponent<CrosshairUI>();
        crossUI.topLine = topLine;
        crossUI.bottomLine = bottomLine;
        crossUI.leftLine = leftLine;
        crossUI.rightLine = rightLine;
        crossUI.centerDot = dotImage;
    }

    static Image CreateCrosshairLine(GameObject parent, string name, Vector2 size, Vector2 position)
    {
        GameObject line = new GameObject(name);
        line.transform.SetParent(parent.transform, false);
        Image image = line.AddComponent<Image>();
        image.color = Color.white;
        RectTransform rect = line.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return image;
    }

    static void CreateEnvironment()
    {
        if (!GameObject.Find("Ground"))
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(3f, 1f, 2f);
            Undo.RegisterCreatedObjectUndo(ground, "Create Ground");

            Renderer renderer = ground.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(0.3f, 0.3f, 0.35f);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Glossiness", 0.2f);
                renderer.material = mat;
            }
        }

        if (!GameObject.Find("BackWall"))
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "BackWall";
            wall.transform.position = new Vector3(0f, 5f, 20f);
            wall.transform.localScale = new Vector3(30f, 10f, 0.5f);
            Undo.RegisterCreatedObjectUndo(wall, "Create BackWall");

            Renderer renderer = wall.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = new Color(0.25f, 0.25f, 0.3f);
                mat.SetFloat("_Metallic", 0f);
                mat.SetFloat("_Glossiness", 0.1f);
                renderer.material = mat;
            }
        }

        GameObject dirLight = GameObject.Find("Directional Light");
        if (dirLight == null)
        {
            dirLight = new GameObject("Directional Light");
            Light light = dirLight.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Color.white;
            light.intensity = 1f;
            dirLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Undo.RegisterCreatedObjectUndo(dirLight, "Create Directional Light");
        }
    }

    #region UI Helper Methods

    static GameObject CreatePanel(GameObject parent, string name)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent.transform, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;

        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.75f);

        return panel;
    }

    static Font chineseFont;

    static Font GetChineseFont()
    {
        if (chineseFont != null) return chineseFont;

        chineseFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/msyh.ttf");
        if (chineseFont == null)
        {
            chineseFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/simhei.ttf");
        }
        if (chineseFont == null)
        {
            chineseFont = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 32);
        }
        if (chineseFont == null)
        {
            chineseFont = Font.CreateDynamicFontFromOSFont("SimHei", 32);
        }
        if (chineseFont == null)
        {
            chineseFont = Font.CreateDynamicFontFromOSFont("Arial Unicode MS", 32);
        }
        if (chineseFont == null)
        {
            chineseFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        return chineseFont;
    }

    static Text CreateText(GameObject parent, string name, string text, int fontSize, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent.transform, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(800, fontSize + 20);
        rect.anchoredPosition = Vector2.zero;

        Text uiText = textObj.AddComponent<Text>();
        uiText.text = text;
        uiText.fontSize = fontSize;
        uiText.color = color;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.fontStyle = FontStyle.Bold;

        Font font = GetChineseFont();
        if (font != null)
        {
            uiText.font = font;
        }

        return uiText;
    }

    static Button CreateButton(GameObject parent, string name, string text, Vector2 position, Vector2 size)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent.transform, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image bg = btnObj.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.5f, 0.8f, 0.9f);

        Button button = btnObj.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(0.3f, 0.6f, 0.9f);
        colors.pressedColor = new Color(0.15f, 0.4f, 0.7f);
        button.colors = colors;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;

        Text uiText = textObj.AddComponent<Text>();
        uiText.text = text;
        uiText.fontSize = 28;
        uiText.color = Color.white;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.fontStyle = FontStyle.Bold;

        Font font = GetChineseFont();
        if (font != null)
        {
            uiText.font = font;
        }

        return button;
    }

    static Dropdown CreateDropdown(GameObject parent, string name, Vector2 position, Vector2 size)
    {
        GameObject ddObj = new GameObject(name);
        ddObj.transform.SetParent(parent.transform, false);

        RectTransform rect = ddObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;

        Image bg = ddObj.AddComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.25f, 0.9f);

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(ddObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0);
        labelRect.anchorMax = new Vector2(1, 1);
        labelRect.offsetMin = new Vector2(10, 5);
        labelRect.offsetMax = new Vector2(-25, -5);
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = "普通";
        labelText.fontSize = 20;
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleLeft;

        Font font = GetChineseFont();
        if (font != null)
        {
            labelText.font = font;
        }

        GameObject arrowObj = new GameObject("Arrow");
        arrowObj.transform.SetParent(ddObj.transform, false);
        RectTransform arrowRect = arrowObj.AddComponent<RectTransform>();
        arrowRect.anchorMin = new Vector2(1, 0.5f);
        arrowRect.anchorMax = new Vector2(1, 0.5f);
        arrowRect.sizeDelta = new Vector2(20, 20);
        arrowRect.anchoredPosition = new Vector2(-15, 0);
        Image arrowImage = arrowObj.AddComponent<Image>();
        arrowImage.color = Color.white;

        GameObject templateObj = new GameObject("Template");
        templateObj.transform.SetParent(ddObj.transform, false);
        templateObj.SetActive(false);
        RectTransform templateRect = templateObj.AddComponent<RectTransform>();
        templateRect.anchorMin = new Vector2(0.5f, 0);
        templateRect.anchorMax = new Vector2(0.5f, 1);
        templateRect.sizeDelta = new Vector2(size.x, 150);
        templateRect.anchoredPosition = new Vector2(0, -2);
        Image templateBg = templateObj.AddComponent<Image>();
        templateBg.color = new Color(0.15f, 0.15f, 0.2f, 0.95f);

        GameObject viewportObj = new GameObject("Viewport");
        viewportObj.transform.SetParent(templateObj.transform, false);
        RectTransform viewportRect = viewportObj.AddComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.sizeDelta = Vector2.zero;
        viewportRect.pivot = new Vector2(0, 1);
        Image viewportMask = viewportObj.AddComponent<Image>();
        viewportMask.color = new Color(1, 1, 1, 0.01f);
        Mask mask = viewportObj.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        GameObject contentObj = new GameObject("Content");
        contentObj.transform.SetParent(viewportObj.transform, false);
        RectTransform contentRect = contentObj.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.5f, 1);
        contentRect.anchorMax = new Vector2(0.5f, 1);
        contentRect.sizeDelta = new Vector2(size.x - 20, 0);
        contentRect.pivot = new Vector2(0.5f, 1);

        ScrollRect scrollRect = templateObj.AddComponent<ScrollRect>();
        scrollRect.content = contentRect;
        scrollRect.viewport = viewportRect;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.scrollSensitivity = 30f;

        GameObject itemObj = new GameObject("Item");
        itemObj.transform.SetParent(contentObj.transform, false);
        RectTransform itemRect = itemObj.AddComponent<RectTransform>();
        itemRect.anchorMin = new Vector2(0.5f, 0.5f);
        itemRect.anchorMax = new Vector2(0.5f, 0.5f);
        itemRect.sizeDelta = new Vector2(size.x - 20, 40);
        itemRect.pivot = new Vector2(0.5f, 0.5f);

        Toggle itemToggle = itemObj.AddComponent<Toggle>();

        GameObject itemBgObj = new GameObject("Item Background");
        itemBgObj.transform.SetParent(itemObj.transform, false);
        RectTransform itemBgRect = itemBgObj.AddComponent<RectTransform>();
        itemBgRect.anchorMin = Vector2.zero;
        itemBgRect.anchorMax = Vector2.one;
        itemBgRect.sizeDelta = Vector2.zero;
        Image itemBg = itemBgObj.AddComponent<Image>();
        itemBg.color = new Color(0.25f, 0.25f, 0.3f, 0.8f);

        GameObject itemCheckObj = new GameObject("Item Checkmark");
        itemCheckObj.transform.SetParent(itemObj.transform, false);
        RectTransform itemCheckRect = itemCheckObj.AddComponent<RectTransform>();
        itemCheckRect.anchorMin = new Vector2(0, 0.5f);
        itemCheckRect.anchorMax = new Vector2(0, 0.5f);
        itemCheckRect.sizeDelta = new Vector2(16, 16);
        itemCheckRect.anchoredPosition = new Vector2(15, 0);
        Image itemCheck = itemCheckObj.AddComponent<Image>();
        itemCheck.color = Color.green;

        GameObject itemLabelObj = new GameObject("Item Label");
        itemLabelObj.transform.SetParent(itemObj.transform, false);
        RectTransform itemLabelRect = itemLabelObj.AddComponent<RectTransform>();
        itemLabelRect.anchorMin = Vector2.zero;
        itemLabelRect.anchorMax = Vector2.one;
        itemLabelRect.offsetMin = new Vector2(30, 5);
        itemLabelRect.offsetMax = new Vector2(-5, -5);
        Text itemLabel = itemLabelObj.AddComponent<Text>();
        itemLabel.text = "Option";
        itemLabel.fontSize = 18;
        itemLabel.color = Color.white;
        itemLabel.alignment = TextAnchor.MiddleLeft;

        if (font != null)
        {
            itemLabel.font = font;
        }

        Dropdown dropdown = ddObj.AddComponent<Dropdown>();
        dropdown.targetGraphic = bg;
        dropdown.template = templateRect;
        dropdown.captionText = labelText;
        dropdown.itemText = itemLabel;

        dropdown.options.Clear();
        dropdown.options.Add(new Dropdown.OptionData("简单"));
        dropdown.options.Add(new Dropdown.OptionData("普通"));
        dropdown.options.Add(new Dropdown.OptionData("困难"));
        dropdown.value = 1;
        dropdown.RefreshShownValue();

        return dropdown;
    }

    static void CreateSettingsSlider(GameObject parent, string sliderName, string labelText, float positionY, float xOffset)
    {
        GameObject rowObj = new GameObject(sliderName + "Row");
        rowObj.transform.SetParent(parent.transform, false);
        RectTransform rowRect = rowObj.AddComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0.5f, 0.5f);
        rowRect.anchorMax = new Vector2(0.5f, 0.5f);
        rowRect.sizeDelta = new Vector2(600, 80);
        rowRect.anchoredPosition = new Vector2(xOffset, positionY);

        GameObject labelObj = new GameObject(sliderName + "Label");
        labelObj.transform.SetParent(rowObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.5f);
        labelRect.anchorMax = new Vector2(0, 0.5f);
        labelRect.sizeDelta = new Vector2(180, 40);
        labelRect.anchoredPosition = new Vector2(90, 15);
        Text label = labelObj.AddComponent<Text>();
        label.text = labelText;
        label.fontSize = 22;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleRight;

        Font font = GetChineseFont();
        if (font != null)
        {
            label.font = font;
        }

        GameObject sliderObj = new GameObject(sliderName);
        sliderObj.transform.SetParent(rowObj.transform, false);
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(280, 30);
        sliderRect.anchoredPosition = new Vector2(20, -5);

        Image sliderBg = sliderObj.AddComponent<Image>();
        sliderBg.color = new Color(0.15f, 0.15f, 0.2f);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.interactable = true;

        GameObject valueObj = new GameObject(sliderName + "Value");
        valueObj.transform.SetParent(rowObj.transform, false);
        RectTransform valueRect = valueObj.AddComponent<RectTransform>();
        valueRect.anchorMin = new Vector2(1, 0.5f);
        valueRect.anchorMax = new Vector2(1, 0.5f);
        valueRect.sizeDelta = new Vector2(80, 40);
        valueRect.anchoredPosition = new Vector2(-40, -5);
        Text valueText = valueObj.AddComponent<Text>();
        valueText.text = "50%";
        valueText.fontSize = 20;
        valueText.color = Color.white;
        valueText.alignment = TextAnchor.MiddleCenter;

        if (font != null)
        {
            valueText.font = font;
        }
    }

    static void RegisterTargetLayer()
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");

        int targetIndex = -1;
        for (int i = 8; i < layers.arraySize; i++)
        {
            SerializedProperty layerProp = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(layerProp.stringValue))
            {
                targetIndex = i;
                break;
            }
        }

        if (targetIndex >= 0)
        {
            layers.GetArrayElementAtIndex(targetIndex).stringValue = "Target";
            tagManager.ApplyModifiedProperties();
            Debug.Log("Layer 'Target' registered at index " + targetIndex);
        }
    }

    #endregion
}
