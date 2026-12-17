#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public static class AdventureSceneBuilder
{
    private const string Sprites = "Assets/Sprites";
    private const string Tiles = "Assets/Tiles";
    private const string Animations = "Assets/Animations";
    private const string Sounds = "Assets/Sounds";

    private static Sprite whiteSprite;
    private static readonly string[] Kunci = { "A", "B", "A", "A", "B" };
    private static readonly string[] Pertanyaan =
    {
        "Soal 1 - Berapakah hasil dari 7 + 5?",
        "Soal 2 - Ibukota Indonesia adalah ...?",
        "Soal 3 - Bentuk sederhana dari 8/4 adalah ...?",
        "Soal 4 - Hewan yang dapat terbang adalah ...?",
        "Soal 5 - Salah satu warna primer adalah ...?"
    };
    private static readonly string[] OpsiA = { "A. 12", "A. Bandung", "A. 2", "A. Kucing", "A. Hijau" };
    private static readonly string[] OpsiB = { "B. 10", "B. Jakarta", "B. 4", "B. Burung", "B. Merah" };

    [MenuItem("2D Adventure/Build Full Game (Scene + UI + Audio)")]
    public static void BuildAll()
    {
        PrepareFolders();
        AddTag("pos");
        ImportTMP();
        ConfigureSpriteImports();
        whiteSprite = MakeWhiteSprite();
        AdventureAnimatorBuilder.Build();
        List<Tile> tiles = BuildTiles();

        BuildGameplayScene(tiles);
        BuildMenuScene();
        ConfigureBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[2D Adventure] Build selesai: gameplay.unity + menu.unity siap dipakai.");
    }

    private static void PrepareFolders()
    {
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Animations");
        EnsureFolder("Assets/Sprites", "UI");
        EnsureFolder("Assets/Sprites/UI", "Generated");
        EnsureFolder("Assets/Tiles", "TileAssets");
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
    }

    private static void AddTag(string tag)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return;

        SerializedObject settings = new SerializedObject(assets[0]);
        SerializedProperty tags = settings.FindProperty("tags");
        if (tags == null) return;

        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        }
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        settings.ApplyModifiedProperties();
    }

    private static void ImportTMP()
    {
        if (!File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset"))
            TMP_PackageResourceImporter.ImportResources(true, false, false);
    }

    private static void ConfigureSpriteImports()
    {
        string[] folders = { Sprites + "/Character", Sprites + "/Background", Sprites + "/Object", Tiles };
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", folders);
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            if (importer.textureType == TextureImporterType.Sprite &&
                Mathf.Approximately(importer.spritePixelsPerUnit, 32f) &&
                importer.filterMode == FilterMode.Point) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
    }

    private static Sprite MakeWhiteSprite()
    {
        string path = Sprites + "/UI/Generated/white.png";
        string full = Path.Combine(Application.dataPath, "Sprites/UI/Generated/white.png");
        if (!File.Exists(full))
        {
            Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            texture.SetPixels(colors);
            texture.Apply();
            File.WriteAllBytes(full, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null && importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 32f;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static List<Tile> BuildTiles()
    {
        List<Tile> result = new List<Tile>();
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Tiles });
        System.Array.Sort(guids, (a, b) =>
        {
            string pa = AssetDatabase.GUIDToAssetPath(a);
            string pb = AssetDatabase.GUIDToAssetPath(b);
            return ExtractNumber(pa).CompareTo(ExtractNumber(pb));
        });

        for (int i = 0; i < guids.Length; i++)
        {
            string texturePath = AssetDatabase.GUIDToAssetPath(guids[i]);
            string tilePath = Tiles + "/TileAssets/tile_" + (i + 1) + ".asset";
            Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, tilePath);
            }
            tile.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
            tile.colliderType = Tile.ColliderType.Sprite;
            EditorUtility.SetDirty(tile);
            result.Add(tile);
        }
        return result;
    }

    private static int ExtractNumber(string path)
    {
        string name = Path.GetFileNameWithoutExtension(path);
        System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(name, @"\d+");
        int value;
        return match.Success && int.TryParse(match.Value, out value) ? value : 0;
    }

    private static void BuildGameplayScene(List<Tile> tiles)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        BuildTilemap(tiles);
        BuildWorld();
        player character = BuildPlayer();
        Animator playerAnimator = character.GetComponent<Animator>();
        if (playerAnimator != null)
            playerAnimator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Animations + "/player.controller");
        AudioSource playerAudio = character.GetComponent<AudioSource>();
        character.audioSource = playerAudio;
        character.jumpSfx = LoadClip("jump.wav");
        character.gameOverSfx = LoadClip("gameover.wav");
        character.winSfx = LoadClip("menang.wav");

        BuildCanvas(character);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/gameplay.unity");
    }

    private static AudioClip LoadClip(string file)
    {
        string path = Sounds + "/" + file;
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip == null)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        return clip;
    }

    private static void BuildTilemap(List<Tile> tiles)
    {
        GameObject grid = new GameObject("Grid");
        grid.AddComponent<Grid>();

        GameObject mapGo = new GameObject("Tilemap");
        mapGo.transform.SetParent(grid.transform, false);
        mapGo.AddComponent<Tilemap>();
        TilemapRenderer mapRenderer = mapGo.GetComponent<TilemapRenderer>();
        if (mapRenderer == null) mapRenderer = mapGo.AddComponent<TilemapRenderer>();
        mapRenderer.sortingOrder = 0;

        TilemapCollider2D tileCollider = mapGo.AddComponent<TilemapCollider2D>();
        Rigidbody2D mapBody = mapGo.AddComponent<Rigidbody2D>();
        mapBody.bodyType = RigidbodyType2D.Static;
        mapGo.AddComponent<CompositeCollider2D>();
        tileCollider.usedByComposite = true;

        Tilemap map = mapGo.GetComponent<Tilemap>();
        if (tiles.Count == 0) return;

        for (int x = -12; x <= 16; x++)
        {
            if (x == 6 || x == 7) continue;
            map.SetTile(new Vector3Int(x, -1, 0), tiles[(x + 12 + tiles.Count) % tiles.Count]);
            map.SetColor(new Vector3Int(x, -1, 0), Color.white);
        }
        for (int x = 2; x <= 4; x++) map.SetTile(new Vector3Int(x, 2, 0), tiles[3 % tiles.Count]);
        for (int x = 11; x <= 13; x++) map.SetTile(new Vector3Int(x, 3, 0), tiles[5 % tiles.Count]);
    }

    private static void BuildWorld()
    {
        GameObject water = new GameObject("water");
        water.transform.position = new Vector3(6.5f, -3f, 0f);
        water.transform.localScale = new Vector3(3f, 2f, 1f);
        SpriteRenderer waterRender = water.AddComponent<SpriteRenderer>();
        waterRender.sprite = whiteSprite;
        waterRender.color = new Color(0.20f, 0.50f, 0.95f, 0.85f);
        waterRender.sortingOrder = 1;
        BoxCollider2D waterCollider = water.AddComponent<BoxCollider2D>();
        waterCollider.isTrigger = true;

        GameObject posRoot = new GameObject("Pos Soal");
        for (int i = 0; i < 5; i++)
        {
            GameObject pos = new GameObject("pos (" + (i + 1) + ")");
            pos.tag = "pos";
            pos.transform.SetParent(posRoot.transform, false);
            pos.transform.position = new Vector3(-9f + i * 5f, 0.2f, 0f);
            pos.transform.localScale = new Vector3(0.6f, 1.2f, 1f);
            SpriteRenderer render = pos.AddComponent<SpriteRenderer>();
            render.sprite = whiteSprite;
            render.color = new Color(1f, 0.85f, 0.15f, 0.9f);
            render.sortingOrder = 2;
            BoxCollider2D collider = pos.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
        }

        GameObject finish = new GameObject("Finish");
        finish.tag = "Finish";
        finish.transform.position = new Vector3(15f, 0f, 0f);
        finish.transform.localScale = new Vector3(0.8f, 2f, 1f);
        SpriteRenderer finishRender = finish.AddComponent<SpriteRenderer>();
        finishRender.sprite = whiteSprite;
        finishRender.color = new Color(0.25f, 0.85f, 0.35f, 1f);
        finishRender.sortingOrder = 2;
        BoxCollider2D finishCollider = finish.AddComponent<BoxCollider2D>();
        finishCollider.isTrigger = true;
    }

    private static player BuildPlayer()
    {
        GameObject character = new GameObject("Player");
        character.transform.position = new Vector3(-11f, 0.5f, 0f);

        SpriteRenderer render = character.AddComponent<SpriteRenderer>();
        render.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + "/Character/Idle (1).png");
        render.sortingOrder = 5;

        Rigidbody2D body = character.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.freezeRotation = true;
        body.gravityScale = 2f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CapsuleCollider2D capsule = character.AddComponent<CapsuleCollider2D>();
        capsule.size = new Vector2(0.7f, 1f);
        capsule.direction = CapsuleDirection2D.Vertical;

        character.AddComponent<Animator>();
        AudioSource audio = character.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        player controller = character.AddComponent<player>();
        controller.speed = 5f;
        controller.jumpscale = 8f;

        GameObject ground = new GameObject("GroundDetector");
        ground.transform.SetParent(character.transform, false);
        ground.transform.localPosition = new Vector3(0f, -0.55f, 0f);
        BoxCollider2D groundCollider = ground.AddComponent<BoxCollider2D>();
        groundCollider.isTrigger = true;
        groundCollider.size = new Vector2(0.6f, 0.12f);
        grounddetector groundDetector = ground.AddComponent<grounddetector>();
        groundDetector.target = controller;

        GameObject wall = new GameObject("WallDetector");
        wall.transform.SetParent(character.transform, false);
        wall.transform.localPosition = new Vector3(0.42f, 0f, 0f);
        BoxCollider2D wallCollider = wall.AddComponent<BoxCollider2D>();
        wallCollider.isTrigger = true;
        wallCollider.size = new Vector2(0.12f, 0.7f);
        walldetector wallDetector = wall.AddComponent<walldetector>();
        wallDetector.target = controller;

        GameObject cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraGo.tag = "MainCamera";
        cameraGo.transform.SetParent(character.transform, false);
        cameraGo.transform.localPosition = new Vector3(0f, 0f, -10f);
        Camera camera = cameraGo.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.60f, 0.78f, 1f, 1f);

        return controller;
    }

    private static void BuildCanvas(player character)
    {
        GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        eventSystem.transform.SetParent(canvasGo.transform, false);

        TMP_Text skorText = Label("Skor", canvasGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(30f, -25f), new Vector2(420f, 60f), "Skor: 0", 34, Color.white, TextAlignmentOptions.Left);
        TMP_Text soalText = Label("Soal", canvasGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(30f, -90f), new Vector2(420f, 60f), "Soal: 0 / 5", 34, Color.white, TextAlignmentOptions.Left);

        GameObject touchRoot = UI("Tombol Touch", canvasGo.transform);
        Button left = TouchButton("btn kiri", touchRoot.transform, new Vector2(0f, 0f), new Vector2(150f, 140f), new Vector2(180f, 180f), "<");
        Button right = TouchButton("btn kanan", touchRoot.transform, new Vector2(0f, 0f), new Vector2(370f, 140f), new Vector2(180f, 180f), ">");
        Button jump = TouchButton("btn jump", touchRoot.transform, new Vector2(1f, 0f), new Vector2(-150f, 140f), new Vector2(180f, 180f), "^");

        SetupTouch(left.gameObject, character, touchbutton.Aksi.Kiri);
        SetupTouch(right.gameObject, character, touchbutton.Aksi.Kanan);
        SetupTouch(jump.gameObject, character, touchbutton.Aksi.Lompat);

        GameObject soalRoot = UI("Soal", canvasGo.transform);
        soalmanager manager = soalRoot.AddComponent<soalmanager>();
        AudioSource soalAudio = soalRoot.AddComponent<AudioSource>();
        soalAudio.playOnAwake = false;
        manager.skor_T = skorText;
        manager.terjawab_T = soalText;
        manager.kuncijawaban = Kunci;
        manager.audioSource = soalAudio;
        manager.benarSfx = LoadClip("benar.wav");
        manager.salahSfx = LoadClip("salah.wav");
        manager.warnatombolbenar = new Color(0.20f, 0.78f, 0.35f, 1f);
        manager.warnatombolsalah = new Color(0.90f, 0.25f, 0.25f, 1f);

        AnimatorController popupController = BuildPopupController();
        for (int i = 0; i < 5; i++)
        {
            GameObject panel = FullPanel("soal (" + (i + 1) + ")", soalRoot.transform, new Color(0.05f, 0.10f, 0.20f, 0.88f));
            Animator panelAnimator = panel.AddComponent<Animator>();
            panelAnimator.runtimeAnimatorController = popupController;

            Label("Pertanyaan", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 170f), new Vector2(1000f, 120f), Pertanyaan[i], 46, Color.white, TextAlignmentOptions.Center);

            Button answerA = SafeButton("A", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(-250f, -20f),
                new Vector2(420f, 110f), OpsiA[i], new Color(0.20f, 0.45f, 0.80f, 1f));
            Button answerB = SafeButton("B", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(250f, -20f),
                new Vector2(420f, 110f), OpsiB[i], new Color(0.20f, 0.45f, 0.80f, 1f));
            UnityEventTools.AddObjectPersistentListener<GameObject>(answerA.onClick, manager.jawab, answerA.gameObject);
            UnityEventTools.AddObjectPersistentListener<GameObject>(answerB.onClick, manager.jawab, answerB.gameObject);
            panel.SetActive(false);
        }

        GameObject pausePanel = FullPanel("Pause Panel", canvasGo.transform, new Color(0f, 0f, 0f, 0.75f));
        Label("JUDUL", pausePanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 120f), new Vector2(800f, 100f), "PAUSE", 64, Color.white, TextAlignmentOptions.Center);

        GameObject gameOverPanel = FullPanel("Game Over", canvasGo.transform, new Color(0.20f, 0f, 0f, 0.85f));
        Label("JUDUL", gameOverPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 180f), new Vector2(900f, 120f), "GAME OVER", 72, Color.white, TextAlignmentOptions.Center);

        GameObject finishPanel = FullPanel("Congratulation", canvasGo.transform, new Color(0f, 0.20f, 0.10f, 0.88f));
        Label("JUDUL", finishPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 250f), new Vector2(1000f, 110f), "CONGRATULATION!", 68, Color.white, TextAlignmentOptions.Center);
        TMP_Text nilaiText = Label("Nilai", finishPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 100f), new Vector2(900f, 90f), "NILAI KAMU: 0", 50, Color.white, TextAlignmentOptions.Center);
        TMP_Text predikatText = Label("Predikat", finishPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 10f), new Vector2(900f, 90f), "BELAJAR LAGI", 50, new Color(1f, 0.85f, 0.2f, 1f), TextAlignmentOptions.Center);

        GameObject navGo = new GameObject("Navigation");
        navigation nav = navGo.AddComponent<navigation>();
        nav.pausePanel = pausePanel;
        nav.gameOverPanel = gameOverPanel;
        nav.finishPanel = finishPanel;
        nav.nilai_T = nilaiText;
        nav.predikat_T = predikatText;
        nav.manager = manager;

        character.soal = soalRoot;
        character.gameOverPanel = gameOverPanel;
        character.finishPanel = finishPanel;

        Button pauseButton = SafeButton("btn pause", canvasGo.transform, new Vector2(1f, 1f), new Vector2(-70f, -60f),
            new Vector2(110f, 90f), "II", new Color(0.15f, 0.20f, 0.30f, 0.9f));
        UnityEventTools.AddPersistentListener(pauseButton.onClick, nav.TogglePause);

        Button resumeButton = SafeButton("btn resume", pausePanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -40f),
            new Vector2(360f, 100f), "LANJUT", new Color(0.20f, 0.45f, 0.80f, 1f));
        UnityEventTools.AddPersistentListener(resumeButton.onClick, nav.Resume);
        AddMenuButtons(pausePanel.transform, nav, -160f);
        AddMenuButtons(gameOverPanel.transform, nav, 0f);
        AddMenuButtons(finishPanel.transform, nav, -110f);

        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        finishPanel.SetActive(false);
    }

    private static void AddMenuButtons(Transform parent, navigation nav, float y)
    {
        Button again = SafeButton("btn main lagi", parent, new Vector2(0.5f, 0.5f), new Vector2(-230f, y),
            new Vector2(380f, 100f), "MAIN LAGI", new Color(0.20f, 0.60f, 0.35f, 1f));
        UnityEventTools.AddPersistentListener(again.onClick, nav.MainLagi);
        Button menu = SafeButton("btn menu", parent, new Vector2(0.5f, 0.5f), new Vector2(230f, y),
            new Vector2(380f, 100f), "MENU", new Color(0.45f, 0.35f, 0.70f, 1f));
        UnityEventTools.AddPersistentListener(menu.onClick, nav.Menu);
    }

    private static AnimatorController BuildPopupController()
    {
        string path = Animations + "/popup.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        ChildAnimatorState[] states = machine.states;
        for (int i = states.Length - 1; i >= 0; i--) machine.RemoveState(states[i].state);

        AnimatorState state = machine.AddState("Popup", new Vector3(260f, 100f, 0f));
        state.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(Animations + "/popup.anim");
        state.writeDefaultValues = true;
        machine.defaultState = state;
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void BuildMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraGo.tag = "MainCamera";
        cameraGo.transform.position = new Vector3(0f, 0f, -10f);
        Camera camera = cameraGo.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.15f, 0.25f, 0.45f, 1f);

        GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        Label("JUDUL", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 180f), new Vector2(1200f, 140f), "2D ADVENTURE", 88, Color.white, TextAlignmentOptions.Center);
        Label("SUB", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 80f), new Vector2(1200f, 80f), "Game Edukasi Platformer", 40, new Color(1f, 0.85f, 0.3f, 1f), TextAlignmentOptions.Center);

        GameObject navGo = new GameObject("Navigation");
        navigation nav = navGo.AddComponent<navigation>();

        Button start = SafeButton("btn mulai", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -60f),
            new Vector2(420f, 110f), "MULAI", new Color(0.20f, 0.60f, 0.35f, 1f));
        UnityEventTools.AddPersistentListener(start.onClick, nav.Mulai);
        Button quit = SafeButton("btn keluar", canvasGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -210f),
            new Vector2(420f, 110f), "KELUAR", new Color(0.70f, 0.25f, 0.25f, 1f));
        UnityEventTools.AddPersistentListener(quit.onClick, nav.Keluar);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/menu.unity");
    }

    private static void ConfigureBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/gameplay.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/menu.unity", true)
        };
    }

    private static GameObject UI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static TMP_Text Label(string name, Transform parent, Vector2 anchor, Vector2 pivot,
        Vector2 position, Vector2 size, string content, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        GameObject go = UI(name, parent);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        return text;
    }

    private static GameObject FullPanel(string name, Transform parent, Color color)
    {
        GameObject go = UI(name, parent);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = go.AddComponent<Image>();
        image.sprite = whiteSprite;
        image.color = color;
        return go;
    }

    private static Button TouchButton(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, string label)
    {
        return SafeButton(name, parent, anchor, position, size, label, new Color(0.20f, 0.35f, 0.55f, 0.75f));
    }

    private static Button SafeButton(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, string label, Color color)
    {
        GameObject go = UI(name, parent);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.AddComponent<Image>();
        image.sprite = whiteSprite;
        image.color = color;
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;

        Label("Label", go.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, size, label, Mathf.Min(42f, size.y * 0.45f), Color.white, TextAlignmentOptions.Center);
        return button;
    }

    private static void SetupTouch(GameObject button, player character, touchbutton.Aksi aksi)
    {
        touchbutton touch = button.AddComponent<touchbutton>();
        touch.target = character;
        touch.aksi = aksi;
        touch.stopSaatLepas = aksi != touchbutton.Aksi.Lompat;
    }
}
#endif
