using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using System.IO;
using System.Collections.Generic;

public static class OrbitDriftSetup
{
    // ── Sprite helpers ────────────────────────────────────────────────────

    static Sprite GetDefaultSprite() =>
        AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

    static Sprite LoadSprite(string assetPath)
    {
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sp == null)
            Debug.LogWarning($"[Setup] Sprite not found: {assetPath} — using default");
        return sp != null ? sp : GetDefaultSprite();
    }

    static readonly string MeteorPath = "Assets/Sprites/PNG/Meteors/";
    static readonly string BgPath     = "Assets/Sprites/Backgrounds/darkPurple.png";
    static readonly string ShipPath   = "Assets/Sprites/PNG/playerShip1_blue.png";
    static readonly string StationPath= "Assets/Sprites/PNG/ufoGreen.png";
    static readonly string FirePath   = "Assets/Sprites/PNG/Effects/";

    static Sprite GetAsteroidSprite(AType type)
    {
        return type switch
        {
            AType.Giant      => LoadSprite($"{MeteorPath}meteorBrown_big{Random.Range(1, 5)}.png"),
            AType.GravLarge  => LoadSprite($"{MeteorPath}meteorGrey_big{Random.Range(1, 5)}.png"),
            AType.GravMedium => LoadSprite(Random.value > 0.5f
                                    ? $"{MeteorPath}meteorBrown_med1.png"
                                    : $"{MeteorPath}meteorBrown_med3.png"),
            AType.Rocky      => LoadSprite($"{MeteorPath}meteorGrey_small{Random.Range(1, 3)}.png"),
            _                => LoadSprite($"{MeteorPath}meteorGrey_tiny{Random.Range(1, 3)}.png"),
        };
    }

    // ── Explosion prefab (created once per scene setup) ───────────────────

    static GameObject CreateExplosionPrefab()
    {
        // Collect fire frames in order
        var sprites = new List<Sprite>();
        for (int i = 0; i <= 19; i++)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{FirePath}fire{i:D2}.png");
            if (sp != null) sprites.Add(sp);
        }
        if (sprites.Count == 0)
        {
            Debug.LogWarning("[Setup] No fire sprites found — explosion will be invisible");
            sprites.Add(GetDefaultSprite());
        }

        // Build prefab GameObject
        var go = new GameObject("ExplosionPrefab");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprites[0];
        sr.sortingOrder = 10;
        sr.color = new Color(1f, 0.7f, 0.3f);

        var ctrl = go.AddComponent<ExplosionController>();
        var so = new SerializedObject(ctrl);
        var framesProp = so.FindProperty("frames");
        framesProp.arraySize = sprites.Count;
        for (int i = 0; i < sprites.Count; i++)
            framesProp.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        so.FindProperty("fps").floatValue = 20f;
        so.FindProperty("startScale").floatValue = 0.4f;
        so.FindProperty("endScale").floatValue = 3.5f;
        so.ApplyModifiedProperties();

        // Save as prefab asset
        string dir = Application.dataPath + "/Prefabs/Effects";
        Directory.CreateDirectory(dir);
        string prefabPath = "Assets/Prefabs/Effects/ExplosionPrefab.prefab";
        AssetDatabase.Refresh();
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);
        Debug.Log($"[Setup] Explosion prefab saved: {prefabPath} ({sprites.Count} frames)");
        return prefab;
    }

    // ── Background plane ──────────────────────────────────────────────────

    static void AddBackground()
    {
        // Set texture to Repeat wrap mode so tiling looks correct
        string bgPath = BgPath;
        var importer = AssetImporter.GetAtPath(bgPath) as TextureImporter;
        if (importer != null && importer.wrapMode != TextureWrapMode.Repeat)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            AssetDatabase.ImportAsset(bgPath, ImportAssetOptions.ForceUpdate);
        }

        var go = new GameObject("Background");
        go.transform.position = new Vector3(0f, 0f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(bgPath);
        sr.sortingOrder = -100;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = new Vector2(90f, 60f);
    }

    [MenuItem("OrbitDrift/Setup Level 1 Scene")]
    public static void SetupLevel1()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Level_01";

        SetupGameplayScene(scene, 1);
        SaveScene(scene, "Assets/Scenes/Level_01.unity");
    }

    [MenuItem("OrbitDrift/Setup Level 2 Scene")]
    public static void SetupLevel2()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Level_02";

        SetupGameplayScene(scene, 2);
        SaveScene(scene, "Assets/Scenes/Level_02.unity");
    }

    [MenuItem("OrbitDrift/Setup Level 3 Scene")]
    public static void SetupLevel3()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Level_03";

        SetupGameplayScene(scene, 3);
        SaveScene(scene, "Assets/Scenes/Level_03.unity");
    }

    [MenuItem("OrbitDrift/Setup Main Menu Scene")]
    public static void SetupMainMenu()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "MainMenu";

        // Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 10f;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.1f);
        camGo.AddComponent<AudioListener>();

        // Global Light 2D — обязателен для URP 2D
        var lightGo = new GameObject("Global Light 2D");
        var light2d = lightGo.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
        light2d.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Global;
        light2d.intensity = 1f;

        // Canvas
        var canvas = CreateCanvas("Canvas");

        // Title
        var title = CreateTextTMP(canvas.transform, "TitleText", "ORBIT DRIFT", 72);
        title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 120);
        title.color = new Color(0.4f, 0.8f, 1f);

        // Subtitle
        var sub = CreateTextTMP(canvas.transform, "SubtitleText", "маневрируй · дрейфуй · выживай", 22);
        sub.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 60);
        sub.color = new Color(0.5f, 0.7f, 0.9f);

        // Buttons
        var playBtnGo = CreateMenuButtonGo(canvas.transform, "PlayButton", "ИГРАТЬ",  new Vector2(0,   0));
        var quitBtnGo = CreateMenuButtonGo(canvas.transform, "QuitButton", "ВЫХОД",   new Vector2(0, -80));

        // MainMenuController с прямыми ссылками (не GameObject.Find)
        var controller = new GameObject("MainMenuController");
        var menuCtrl = controller.AddComponent<MainMenuController>();
        var menuSO = new SerializedObject(menuCtrl);
        menuSO.FindProperty("playButton").objectReferenceValue = playBtnGo.GetComponent<Button>();
        menuSO.FindProperty("quitButton").objectReferenceValue = quitBtnGo.GetComponent<Button>();
        menuSO.ApplyModifiedProperties();

        SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    [MenuItem("OrbitDrift/Add All Scenes to Build Settings")]
    public static void AddScenesToBuild()
    {
        var scenes = new[]
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Level_01.unity",
            "Assets/Scenes/Level_02.unity",
            "Assets/Scenes/Level_03.unity",
        };

        var buildScenes = new EditorBuildSettingsScene[scenes.Length];
        for (int i = 0; i < scenes.Length; i++)
            buildScenes[i] = new EditorBuildSettingsScene(scenes[i], true);

        EditorBuildSettings.scenes = buildScenes;
        Debug.Log("Build settings updated with 4 scenes.");
    }

    static void SetupGameplayScene(Scene scene, int levelIndex)
    {
        // Explosion prefab — создаём один раз, используем для корабля и астероидов
        var explosionPrefab = CreateExplosionPrefab();

        // Background
        AddBackground();

        // Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 10f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camGo.AddComponent<AudioListener>();
        camGo.AddComponent<CameraController>();

        // Global Light 2D
        var globalLightGo = new GameObject("Global Light 2D");
        var globalLight = globalLightGo.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
        globalLight.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Global;
        globalLight.intensity = 1f;
        globalLight.color = Color.white;

        // GameManager
        var gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        // Player Ship
        var ship = CreateShip(levelIndex, explosionPrefab);

        // HUD Canvas
        var canvas = CreateCanvas("HUD Canvas");
        SetupHUD(canvas.transform);

        // Level content
        switch (levelIndex)
        {
            case 1: SetupLevel1Content(explosionPrefab); break;
            case 2: SetupLevel2Content(explosionPrefab); break;
            case 3: SetupLevel3Content(explosionPrefab); break;
        }

        // Boundaries
        CreateBoundaries(levelIndex);

        // LevelManager
        var lm = new GameObject("LevelManager");
        lm.AddComponent<LevelManager>();
    }

    static GameObject CreateShip(int levelIndex, GameObject explosionPrefab)
    {
        var shipGo = new GameObject("Player Ship");
        shipGo.tag = "Player";
        shipGo.layer = LayerMask.NameToLayer("Player");
        shipGo.transform.position = new Vector3(-35f, 0f, 0f);

        var rb = shipGo.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.angularDamping = 0.5f;
        rb.linearDamping = 0.05f;

        // Хитбокс = 0.7 ≈ половина ширины визуала (1.5 u широкий спрайт / 2 = 0.75)
        var col = shipGo.AddComponent<CircleCollider2D>();
        col.radius = 0.7f;

        var fuel = shipGo.AddComponent<FuelSystem>();
        float maxFuel = levelIndex switch { 1 => 80f, 2 => 55f, 3 => 35f, _ => 80f };
        var fuelSO = new SerializedObject(fuel);
        fuelSO.FindProperty("maxFuel").floatValue = maxFuel;
        fuelSO.FindProperty("fuelCostPerThrust").floatValue = 10f;
        fuelSO.ApplyModifiedProperties();

        shipGo.AddComponent<ThrusterSystem>();
        var shipCtrl = shipGo.AddComponent<ShipController>();

        // Привязываем взрыв к кораблю через SerializedObject
        if (explosionPrefab != null)
        {
            var shipSO = new SerializedObject(shipCtrl);
            shipSO.FindProperty("explosionPrefab").objectReferenceValue = explosionPrefab;
            shipSO.ApplyModifiedProperties();
        }

        // Визуал на дочернем объекте — root scale (1,1,1) для точного коллайдера
        var visual = new GameObject("Visual");
        visual.transform.SetParent(shipGo.transform);
        visual.transform.localPosition = Vector3.zero;
        // Спрайт playerShip1_blue.png ~99x75px → при scale (1.5,2) ≈ 1.49×1.5 world units
        visual.transform.localScale = new Vector3(1.5f, 2f, 1f);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(ShipPath);
        sr.sortingOrder = 2;

        return shipGo;
    }

    // ─────────────────────────────── УРОВНИ ───────────────────────────────

    static void SetupLevel1Content(GameObject explosionPrefab)
    {
        CreateAsteroid("A_Giant_01",   new Vector3(0f, 0f, 0f),    AType.Giant,      explosionPrefab);
        CreateAsteroid("A_GravMed_01", new Vector3(-15f,  9f, 0f), AType.GravMedium, explosionPrefab);
        CreateAsteroid("A_GravMed_02", new Vector3( 15f, -9f, 0f), AType.GravMedium, explosionPrefab);
        CreateAsteroid("A_Rocky_01",   new Vector3(-8f, -10f, 0f), AType.Rocky,      explosionPrefab);
        CreateAsteroid("A_Rocky_02",   new Vector3( 8f,  10f, 0f), AType.Rocky,      explosionPrefab);
        CreateAsteroid("A_Rocky_03",   new Vector3(22f,   5f, 0f), AType.Rocky,      explosionPrefab);
        CreateAsteroid("A_Pebble_01",  new Vector3(-25f,  5f, 0f), AType.Pebble,     explosionPrefab);
        CreateAsteroid("A_Pebble_02",  new Vector3( 10f, -5f, 0f), AType.Pebble,     explosionPrefab);
        CreateAsteroid("A_Pebble_03",  new Vector3( 25f,  8f, 0f), AType.Pebble,     explosionPrefab);
        CreateStation(new Vector3(35f, 0f, 0f), 2f);
    }

    static void SetupLevel2Content(GameObject explosionPrefab)
    {
        CreateAsteroid("A_Giant_01",   new Vector3(-8f,  10f, 0f), AType.Giant,      explosionPrefab);
        CreateAsteroid("A_Giant_02",   new Vector3( 8f, -10f, 0f), AType.Giant,      explosionPrefab);
        CreateAsteroid("A_GravLg_01",  new Vector3(-20f,  0f, 0f), AType.GravLarge,  explosionPrefab);
        CreateAsteroid("A_GravLg_02",  new Vector3( 20f,  0f, 0f), AType.GravLarge,  explosionPrefab);
        CreateAsteroid("A_GravMed_01", new Vector3( 0f,  0f, 0f),  AType.GravMedium, explosionPrefab);
        CreateAsteroid("A_GravMed_02", new Vector3(-5f, -15f, 0f), AType.GravMedium, explosionPrefab);
        CreateAsteroid("A_GravMed_03", new Vector3( 5f,  15f, 0f), AType.GravMedium, explosionPrefab);
        CreateAsteroid("A_Rocky_01",   new Vector3(-28f, -8f, 0f), AType.Rocky,      explosionPrefab);
        CreateAsteroid("A_Rocky_02",   new Vector3( 28f,  8f, 0f), AType.Rocky,      explosionPrefab);
        CreateAsteroid("A_Rocky_03",   new Vector3( 15f, 12f, 0f), AType.Rocky,      explosionPrefab);
        CreateAsteroid("A_Rocky_04",   new Vector3(-15f,-12f, 0f), AType.Rocky,      explosionPrefab);
        for (int i = 0; i < 5; i++)
            CreateAsteroid($"A_Pebble_{i}", new Vector3(-30f + i * 12f, Random.Range(-6f, 6f), 0f), AType.Pebble, explosionPrefab);
        CreateStation(new Vector3(32f, 14f, 0f), 2f);
    }

    static void SetupLevel3Content(GameObject explosionPrefab)
    {
        CreateAsteroid("A_Giant_01",   new Vector3(-12f,  8f, 0f), AType.Giant,     explosionPrefab);
        CreateAsteroid("A_Giant_02",   new Vector3(  0f,-12f, 0f), AType.Giant,     explosionPrefab);
        CreateAsteroid("A_Giant_03",   new Vector3( 14f,  8f, 0f), AType.Giant,     explosionPrefab);
        CreateAsteroid("A_GravLg_01",  new Vector3(-22f, -5f, 0f), AType.GravLarge, explosionPrefab);
        CreateAsteroid("A_GravLg_02",  new Vector3( 22f, -5f, 0f), AType.GravLarge, explosionPrefab);
        CreateAsteroid("A_GravLg_03",  new Vector3(  5f, 16f, 0f), AType.GravLarge, explosionPrefab);

        float[] beltX = { -28f, -18f, -6f, 2f, 9f, 18f, 26f };
        float[] beltY = {   4f,  -7f,  5f,-4f, 6f, -3f,  5f };
        for (int i = 0; i < beltX.Length; i++)
            CreateAsteroid($"A_Rocky_{i}", new Vector3(beltX[i], beltY[i], 0f), AType.Rocky, explosionPrefab);

        float[] px = { -32f, -24f, -10f, 3f, 12f, 22f, 30f };
        float[] py = {  -3f,   7f,  -8f, 9f, -6f,  7f, -4f };
        for (int i = 0; i < px.Length; i++)
            CreateAsteroid($"A_Pebble_{i}", new Vector3(px[i], py[i], 0f), AType.Pebble, explosionPrefab);

        CreateStation(new Vector3(34f, -12f, 0f), 2f);
    }

    // ─────────────────────── ТИПЫ АСТЕРОИДОВ ──────────────────────────────

    enum AType { Giant, GravLarge, GravMedium, Rocky, Pebble }

    struct AsteroidDef
    {
        public float scaleMin, scaleMax;
        public float gravConst, gravRadius;
        public Color color;
    }

    static AsteroidDef DefFor(AType t) => t switch
    {
        AType.Giant      => new AsteroidDef { scaleMin=5f, scaleMax=7f,   gravConst=120f, gravRadius=13f, color=new Color(0.55f,0.42f,0.30f) },
        AType.GravLarge  => new AsteroidDef { scaleMin=3f, scaleMax=4.5f, gravConst= 70f, gravRadius= 9f, color=new Color(0.50f,0.40f,0.32f) },
        AType.GravMedium => new AsteroidDef { scaleMin=2f, scaleMax=3f,   gravConst= 35f, gravRadius= 6f, color=new Color(0.45f,0.38f,0.34f) },
        AType.Rocky      => new AsteroidDef { scaleMin=1.5f,scaleMax=2.5f,gravConst=  0f, gravRadius= 0f, color=new Color(0.38f,0.36f,0.38f) },
        _                => new AsteroidDef { scaleMin=0.7f,scaleMax=1.3f,gravConst=  0f, gravRadius= 0f, color=new Color(0.30f,0.29f,0.32f) },
    };

    static void CreateAsteroid(string name, Vector3 pos, AType type, GameObject explosionPrefab)
    {
        var def = DefFor(type);

        var go = new GameObject(name);
        go.tag = "Asteroid";
        go.layer = LayerMask.NameToLayer("Asteroid");
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * Random.Range(def.scaleMin, def.scaleMax);

        // CircleCollider на root — масштабируется вместе с объектом, совпадает с круглым спрайтом
        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;

        var asteroid = go.AddComponent<AsteroidBehaviour>();
        if (explosionPrefab != null)
        {
            var aso = new SerializedObject(asteroid);
            aso.FindProperty("explosionVFXPrefab").objectReferenceValue = explosionPrefab;
            aso.ApplyModifiedProperties();
        }

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetAsteroidSprite(type);
        sr.sortingOrder = 1;

        if (def.gravConst > 0f)
        {
            var gf = go.AddComponent<GravityField>();
            var so = new SerializedObject(gf);
            so.FindProperty("gravityConstant").floatValue = def.gravConst;
            so.FindProperty("gravitationalRadius").floatValue = def.gravRadius;
            so.ApplyModifiedProperties();
        }
    }

    // ─────────────────────────────── СТАНЦИЯ ──────────────────────────────

    static void CreateStation(Vector3 pos, float triggerRadius)
    {
        var go = new GameObject("OrbitalStation");
        go.tag = "Station";
        go.layer = LayerMask.NameToLayer("Station");
        go.transform.position = pos;
        // root scale = 1 — триггер в мировых единицах, без умножения на scale

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = triggerRadius;

        go.AddComponent<OrbitalStation>();

        // Визуал на дочернем объекте — root scale=1 чтобы триггер был точным
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = Vector3.one * 2.5f;

        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(StationPath);
        sr.sortingOrder = 1;
    }

    // ──────────────────────────── ГРАНИЦЫ ─────────────────────────────────

    static void CreateBoundaries(int levelIndex)
    {
        float halfW = 42f;
        float halfH = 28f;

        CreateBoundaryWall("Boundary_Top",    new Vector3(0f,  halfH, 0f), new Vector2(halfW * 2f, 1f));
        CreateBoundaryWall("Boundary_Bottom", new Vector3(0f, -halfH, 0f), new Vector2(halfW * 2f, 1f));
        CreateBoundaryWall("Boundary_Left",   new Vector3(-halfW, 0f, 0f), new Vector2(1f, halfH * 2f));
        CreateBoundaryWall("Boundary_Right",  new Vector3( halfW, 0f, 0f), new Vector2(1f, halfH * 2f));
    }

    static void CreateBoundaryWall(string name, Vector3 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.tag = "Boundary";
        go.layer = LayerMask.NameToLayer("Boundary");
        go.transform.position = pos;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = size;

        go.AddComponent<BoundaryKill>();
    }

    static GameObject CreateCanvas(string name)
    {
        // EventSystem — без него кнопки не работают.
        // InputSystemUIInputModule вместо StandaloneInputModule (проект на New Input System)
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        var go = new GameObject(name);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>();
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void SetupHUD(Transform parent)
    {
        var hud = new GameObject("HUDController");
        hud.transform.SetParent(parent);
        var hudComp = hud.AddComponent<HUDController>();

        // ── Timer — top-center ──────────────────────────────────────────────
        var timerGo = CreateTextTMP(parent, "TimerText", "00:00.0", 32);
        var timerRect = timerGo.GetComponent<RectTransform>();
        timerRect.anchorMin = new Vector2(0.5f, 1f);
        timerRect.anchorMax = new Vector2(0.5f, 1f);
        timerRect.pivot = new Vector2(0.5f, 1f);
        timerRect.anchoredPosition = new Vector2(0f, -20f);
        timerRect.sizeDelta = new Vector2(220f, 50f);
        timerGo.color = Color.white;

        // ── Fuel Bar — top-left ──────────────────────────────────────────────
        var fuelBg = new GameObject("FuelBar");
        fuelBg.transform.SetParent(parent);
        var fuelRect = fuelBg.AddComponent<RectTransform>();
        fuelRect.anchorMin = new Vector2(0f, 1f);
        fuelRect.anchorMax = new Vector2(0f, 1f);
        fuelRect.pivot = new Vector2(0f, 1f);
        fuelRect.anchoredPosition = new Vector2(20f, -20f);
        fuelRect.sizeDelta = new Vector2(160f, 22f);
        var fuelBgImg = fuelBg.AddComponent<Image>();
        fuelBgImg.color = new Color(0.1f, 0.1f, 0.15f, 0.8f);

        var fuelSlider = fuelBg.AddComponent<Slider>();
        fuelSlider.minValue = 0f;
        fuelSlider.maxValue = 1f;
        fuelSlider.value = 1f;

        var fuelFillArea = new GameObject("Fill Area");
        fuelFillArea.transform.SetParent(fuelBg.transform);
        var faRect = fuelFillArea.AddComponent<RectTransform>();
        faRect.anchorMin = Vector2.zero; faRect.anchorMax = Vector2.one;
        faRect.offsetMin = new Vector2(2, 2); faRect.offsetMax = new Vector2(-2, -2);

        var fuelFillGo = new GameObject("Fill");
        fuelFillGo.transform.SetParent(fuelFillArea.transform);
        var ffRect = fuelFillGo.AddComponent<RectTransform>();
        ffRect.anchorMin = Vector2.zero; ffRect.anchorMax = Vector2.one;
        ffRect.offsetMin = ffRect.offsetMax = Vector2.zero;
        var fuelFillImg = fuelFillGo.AddComponent<Image>();
        fuelFillImg.color = new Color(0.2f, 1f, 0.4f);
        fuelFillImg.sprite = GetDefaultSprite();

        fuelSlider.fillRect = ffRect;

        var fuelLabel = CreateTextTMP(fuelBg.transform, "FuelLabel", "⛽ FUEL", 13);
        var flRect = fuelLabel.GetComponent<RectTransform>();
        flRect.anchorMin = Vector2.zero; flRect.anchorMax = Vector2.one;
        flRect.offsetMin = flRect.offsetMax = Vector2.zero;
        fuelLabel.alignment = TextAlignmentOptions.Left;
        fuelLabel.margin = new Vector4(6, 0, 0, 0);
        fuelLabel.color = Color.white;

        // ── Speedometer — bottom-left ────────────────────────────────────────
        var speedPanel = new GameObject("SpeedPanel");
        speedPanel.transform.SetParent(parent);
        var spRect = speedPanel.AddComponent<RectTransform>();
        spRect.anchorMin = new Vector2(0f, 0f);
        spRect.anchorMax = new Vector2(0f, 0f);
        spRect.pivot = new Vector2(0f, 0f);
        spRect.anchoredPosition = new Vector2(20f, 20f);
        spRect.sizeDelta = new Vector2(110f, 110f);

        // Background circle (dark)
        var arcBgGo = new GameObject("SpeedArcBg");
        arcBgGo.transform.SetParent(speedPanel.transform);
        var arcBgRect = arcBgGo.AddComponent<RectTransform>();
        arcBgRect.anchorMin = Vector2.zero; arcBgRect.anchorMax = Vector2.one;
        arcBgRect.offsetMin = arcBgRect.offsetMax = Vector2.zero;
        var arcBgImg = arcBgGo.AddComponent<Image>();
        arcBgImg.sprite = GetDefaultSprite();
        arcBgImg.color = new Color(0.08f, 0.08f, 0.14f, 0.85f);
        arcBgImg.type = Image.Type.Filled;
        arcBgImg.fillMethod = Image.FillMethod.Radial360;
        arcBgImg.fillAmount = 0.75f;
        arcBgImg.fillOrigin = (int)Image.Origin360.Bottom;

        // Speed fill arc (cyan animated)
        var arcGo = new GameObject("SpeedArc");
        arcGo.transform.SetParent(speedPanel.transform);
        var arcRect = arcGo.AddComponent<RectTransform>();
        arcRect.anchorMin = new Vector2(0.05f, 0.05f);
        arcRect.anchorMax = new Vector2(0.95f, 0.95f);
        arcRect.offsetMin = arcRect.offsetMax = Vector2.zero;
        var arcImg = arcGo.AddComponent<Image>();
        arcImg.sprite = GetDefaultSprite();
        arcImg.color = new Color(0.1f, 0.8f, 1f, 0.9f);
        arcImg.type = Image.Type.Filled;
        arcImg.fillMethod = Image.FillMethod.Radial360;
        arcImg.fillAmount = 0f;
        arcImg.fillOrigin = (int)Image.Origin360.Bottom;

        // Speed value text inside arc
        var speedValGo = CreateTextTMP(speedPanel.transform, "SpeedValue", "0.0", 22);
        var svRect = speedValGo.GetComponent<RectTransform>();
        svRect.anchorMin = new Vector2(0.1f, 0.25f);
        svRect.anchorMax = new Vector2(0.9f, 0.65f);
        svRect.offsetMin = svRect.offsetMax = Vector2.zero;
        speedValGo.alignment = TextAlignmentOptions.Center;
        speedValGo.color = Color.white;
        speedValGo.fontSize = 22;

        var speedUnitGo = CreateTextTMP(speedPanel.transform, "SpeedUnit", "m/s", 11);
        var suRect = speedUnitGo.GetComponent<RectTransform>();
        suRect.anchorMin = new Vector2(0.15f, 0.12f);
        suRect.anchorMax = new Vector2(0.85f, 0.32f);
        suRect.offsetMin = suRect.offsetMax = Vector2.zero;
        speedUnitGo.alignment = TextAlignmentOptions.Center;
        speedUnitGo.color = new Color(0.6f, 0.6f, 0.7f);

        // Wire up HUDController references via SerializedObject
        var so = new SerializedObject(hudComp);
        so.FindProperty("fuelBar").objectReferenceValue = fuelSlider;
        so.FindProperty("fuelFill").objectReferenceValue = fuelFillImg;
        so.FindProperty("timerText").objectReferenceValue = timerGo;
        so.FindProperty("speedArc").objectReferenceValue = arcImg;
        so.FindProperty("speedValueText").objectReferenceValue = speedValGo;
        so.ApplyModifiedProperties();

        // ── Result panel (hidden) ────────────────────────────────────────────
        var resultGo = new GameObject("LevelResultPanel");
        resultGo.transform.SetParent(parent);
        var resRect = resultGo.AddComponent<RectTransform>();
        resRect.anchorMin = new Vector2(0.5f, 0.5f);
        resRect.anchorMax = new Vector2(0.5f, 0.5f);
        resRect.pivot = new Vector2(0.5f, 0.5f);
        resRect.anchoredPosition = Vector2.zero;
        resRect.sizeDelta = new Vector2(400f, 320f);
        var resBg = resultGo.AddComponent<Image>();
        resBg.color = new Color(0.05f, 0.05f, 0.12f, 0.92f);
        resultGo.AddComponent<LevelResultUI>();
        SetupResultPanel(resultGo.transform);
        resultGo.SetActive(false);

        so.FindProperty("resultPanel").objectReferenceValue = resultGo.GetComponent<LevelResultUI>();
        so.ApplyModifiedProperties();
    }

    static void SetupResultPanel(Transform parent)
    {
        var titleTmp  = CreateTextTMP(parent, "TitleText", "УРОВЕНЬ ПРОЙДЕН!", 48);
        titleTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 100);

        var fuelTmp = CreateTextTMP(parent, "FuelScoreText", "Топливо: +0", 28);
        fuelTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 30);

        var timeTmp = CreateTextTMP(parent, "TimeScoreText", "Время: -0", 28);
        timeTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -10);

        var totalTmp = CreateTextTMP(parent, "TotalScoreText", "Счёт: 0", 36);
        totalTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -60);

        CreateMenuButton(parent, "RetryButton", "ЗАНОВО", new Vector2(-80, -120));
        CreateMenuButton(parent, "NextLevelButton", "ДАЛЕЕ", new Vector2(80, -120));

        var resultUI = parent.GetComponent<LevelResultUI>();
        if (resultUI != null)
        {
            var rso = new SerializedObject(resultUI);
            rso.FindProperty("titleText").objectReferenceValue = titleTmp;
            rso.FindProperty("fuelScoreText").objectReferenceValue = fuelTmp;
            rso.FindProperty("timeScoreText").objectReferenceValue = timeTmp;
            rso.FindProperty("totalScoreText").objectReferenceValue = totalTmp;
            rso.FindProperty("retryButton").objectReferenceValue = parent.Find("RetryButton")?.GetComponent<Button>();
            rso.FindProperty("nextLevelButton").objectReferenceValue = parent.Find("NextLevelButton")?.GetComponent<Button>();
            rso.ApplyModifiedProperties();
        }
    }

    static TextMeshProUGUI CreateTextTMP(Transform parent, string name, string text, int fontSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(400f, 60f);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    static void CreateMenuButton(Transform parent, string name, string label, Vector2 pos)
        => CreateMenuButtonGo(parent, name, label, pos);

    static GameObject CreateMenuButtonGo(Transform parent, string name, string label, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(180f, 55f);
        rect.anchoredPosition = pos;

        var img = go.AddComponent<Image>();
        img.sprite = GetDefaultSprite();
        img.color = new Color(0.15f, 0.3f, 0.6f);

        go.AddComponent<Button>();

        var textGo = new GameObject("Label");
        textGo.transform.SetParent(go.transform);
        var textRect = textGo.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 22;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return go;
    }

    static void SaveScene(Scene scene, string path)
    {
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(
            Application.dataPath + "/../" + path));
        EditorSceneManager.SaveScene(scene, path);
        Debug.Log($"Scene saved: {path}");
    }
}
