#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Dựng toàn bộ scene game (1 lần bấm menu): nền, quầy, 9 trạm bếp, 6 bàn, khách, HUD, navgrid.
/// Menu: Tools/BepTruong/Build Game
/// </summary>
public static class GameBuilder
{
    const string ScenePath = "Assets/Scenes/Restaurant.unity";
    const string MenuPath = "Assets/Scenes/Menu.unity";
    const string PrefabFolder = "Assets/Prefabs";

    /// <summary>Bật để scene có DevTools tự chơi thử (tắt khi nộp bài).</summary>
    static readonly bool IncludeDevTools = false;

    static bool preserveArtForLayoutBuild;
    static NavGrid nav;
    static Transform root;

    // ---- layout ----
    // Bếp chia 2 khu rõ ràng:
    //   * KHU NGUYÊN LIỆU (góc trái): 4 thùng xếp thành khối 2x2 trên sàn đá phiến.
    //   * KHU CHẾ BIẾN (dãy phải, sát tường): thớt, chảo, nồi, lò, bày món.
    //   * Thùng rác: 2 cái ở hai đầu dãy chế biến -> chạy vài bước là vứt được.
    const float StationY = 19.2f;      // dãy bếp sát tường
    const float PantryFrontY = 16.2f;  // hàng thùng nguyên liệu phía trước
    const float CounterY = 14f;
    const float CameraSize = 11.25f;
    static readonly Vector3 CameraPos = new Vector3(20f, 11.25f, -10f);
    static readonly float[] PantryX = { 8.5f, 11.5f };
    static readonly float[] StationX = { 15.5f, 18.5f, 21.5f, 24.5f, 27.5f };
    static readonly float[] TrashX = { 6.5f, 30.5f };
    static readonly float[] SlotX = { 12.5f, 16.5f, 20.5f, 24.5f, 28.5f };
    static readonly Vector2[] TablePos =
    {
        new Vector2(11f, 10.3f), new Vector2(17f, 10.3f), new Vector2(23f, 10.3f), new Vector2(29f, 10.3f),
        new Vector2(11f, 6.5f), new Vector2(17f, 6.5f), new Vector2(23f, 6.5f), new Vector2(29f, 6.5f),
        new Vector2(14f, 2.8f), new Vector2(20f, 2.8f), new Vector2(26f, 2.8f),
    };

    [MenuItem("Tools/BepTruong/Build All")]
    public static void BuildAll()
    {
        BuildGame();
        BuildMenu();
        BuildWindows();
    }

    [MenuItem("Tools/BepTruong/Build Windows")]
    public static void BuildWindows()
    {
        var opts = new BuildPlayerOptions
        {
            scenes = SceneList(),
            locationPathName = "Builds/Windows/BepTruong.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.CleanBuildCache,
        };

        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("[GameBuilder] Build: " + report.summary.result + " | " +
                  (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB | " +
                  report.summary.outputPath);
    }

    static string[] SceneList()
    {
        return new[] { MenuPath, ScenePath };
    }

    static void ApplyBuildSettings()
    {
        var list = new List<EditorBuildSettingsScene>();
        foreach (var p in SceneList()) list.Add(new EditorBuildSettingsScene(p, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    [MenuItem("Tools/BepTruong/Build Restaurant Layout (Preserve Art)")]
    public static void BuildRestaurantLayoutPreserveArt()
    {
        preserveArtForLayoutBuild = true;
        try { BuildGame(); }
        finally { preserveArtForLayoutBuild = false; }
    }

    [MenuItem("Tools/BepTruong/Build Game")]
    public static void BuildGame()
    {
        // 0. sinh art
        if (!preserveArtForLayoutBuild) GameArt.GenerateAll();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        ConfigureTransparencySort();
        PlayerSettings.runInBackground = true;
        PlayerSettings.productName = "Bep Truong Giua Rung Tham";
        PlayerSettings.companyName = "Game Design 2026";
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;

        // 1. scene mới
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var rootGo = new GameObject("Restaurant");
        root = rootGo.transform;

        // 2. nav
        var navGo = new GameObject("NavGrid");
        nav = navGo.AddComponent<NavGrid>();
        nav.ClearAll();

        // 3. camera
        BuildCamera();

        // 4. nền + cửa sổ
        MakeSprite("Background", "bg_scene", new Vector2(20f, 11f), -100, root);
        MakeSprite("Window", "prop_window", new Vector2(21f, 21f), -50, root);

        // 5. quầy + ô phục vụ
        BuildCounter();

        // 6. trạm bếp
        BuildStations();

        // 7. bàn ghế
        BuildTables();

        // 8. decor
        BuildDecor();

        // 9. tường chặn + player
        BuildWalls();
        var player = BuildPlayer();

        // 10. khách
        BuildCustomerSystem();

        // 11. HUD + game manager
        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gm.Spawner = Object.FindAnyObjectByType<CustomerSpawner>();

        var hudGo = new GameObject("HUD");
        hudGo.AddComponent<Hud>();

        // dev: tự chơi thử + chụp ảnh (F12)
        if (IncludeDevTools)
        {
            var devGo = new GameObject("DevTools");
            var dev = devGo.AddComponent<DevCapture>();
            dev.autoStart = true;
            dev.autoTest = true;
        }

        // 12. lưu
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        var playerPos = player != null ? player.transform.position : Vector3.zero;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);

        ApplyBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        Debug.Log("[GameBuilder] Xong! Scene: " + ScenePath + " | trạm: " + StationX.Length +
                  " | bàn: " + TablePos.Length + " | player: " + playerPos);

        // Bước cuối: mở lại scene 1 lần để Unity thay tham chiếu MonoScript tạm (fileID cục bộ)
        // bằng tham chiếu asset thật — nếu không, bản build sẽ thiếu script / hỏng level0.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var reloaded = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        EditorSceneManager.SaveScene(reloaded);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Tools/BepTruong/Open Restaurant Scene")]
    public static void OpenRestaurantScene()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    // ==================================================================
    //  MENU CHÍNH (rồng Ignarok)
    // ==================================================================
    [MenuItem("Tools/BepTruong/Build Menu")]
    public static void BuildMenu()
    {
        if (!System.IO.File.Exists(GameArt.Folder + "/menu_bg.png"))
        {
            if (!preserveArtForLayoutBuild) GameArt.GenerateAll();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // camera đúng 1 màn hình 16:9
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 11.25f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.04f, 1f);
        cam.transform.position = new Vector3(20f, 11.25f, -10f);
        camGo.AddComponent<AudioListener>();
        camGo.AddComponent<UniversalAdditionalCameraData>();

        // ảnh nền 640x360 = 40x22.5 unit
        var bgGo = new GameObject("MenuBackground");
        var sr = bgGo.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("menu_bg");
        sr.sortingOrder = -100;
        bgGo.transform.position = new Vector3(20f, 11.25f, 0f);

        // ---- UI ----
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        // nền menu là ảnh làng trong rừng (tông tối) => chữ kem / vàng cho dễ đọc
        var cream = new Color(0.95f, 0.91f, 0.79f);
        var gold = new Color(0.93f, 0.72f, 0.30f);
        var dim = new Color(0.84f, 0.81f, 0.72f, 0.92f);
        var soft = new Color(0.86f, 0.83f, 0.75f, 0.8f);

        UILabel(canvasGo.transform, "Eyebrow", "IGNAROK ĐANG ĐỢI…", 32, TextAnchor.MiddleCenter, gold,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -48f), new Vector2(1400f, 34f));

        UILabel(canvasGo.transform, "Title", "BẾP TRƯỞNG GIỮA RỪNG THẲM", 84, TextAnchor.MiddleCenter, cream,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -88f), new Vector2(1800f, 84f));

        UILabel(canvasGo.transform, "Subtitle",
            "Một đầu bếp vụng về, một con rồng đòi nợ — và 3 ngày để trả hết.",
            38, TextAnchor.MiddleCenter, dim,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -186f), new Vector2(1600f, 44f));

        var prompt = UILabel(canvasGo.transform, "Prompt", "[ SPACE ]   Bắt đầu", 52, TextAnchor.MiddleCenter, gold,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 156f), new Vector2(1200f, 56f));

        UILabel(canvasGo.transform, "Controls",
            "WASD di chuyển   ·   E tương tác   ·   SPACE xác nhận", 32, TextAnchor.MiddleCenter, dim,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 108f), new Vector2(1600f, 38f));

        UILabel(canvasGo.transform, "Credits", "Đồ án Unity 2D — 2026", 26, TextAnchor.LowerLeft, soft,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(36f, 26f), new Vector2(600f, 30f));

        UILabel(canvasGo.transform, "Quit", "ESC — Thoát", 26, TextAnchor.LowerRight, soft,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-36f, 26f), new Vector2(400f, 30f));

        var ctrl = canvasGo.AddComponent<MenuController>();
        ctrl.gameScene = "Restaurant";
        ctrl.prompt = prompt;

        // ---- lưu ----
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, MenuPath);
        ApplyBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        Debug.Log("[GameBuilder] Menu xong: " + MenuPath);
    }

    static RectTransform UIRect(Transform parent, string name, Vector2 amin, Vector2 amax, Vector2 pivot,
        Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = amin;
        rt.anchorMax = amax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static Font LoadUiFont()
    {
        var f = AssetDatabase.LoadAssetAtPath<Font>("Assets/Resources/Fonts/VT323-Regular.ttf");
        if (f == null) f = Resources.Load<Font>("Fonts/VT323-Regular");
        if (f == null) f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return f;
    }

    static Text UILabel(Transform parent, string name, string content, int size, TextAnchor anchor, Color color,
        Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 box)
    {
        var rt = UIRect(parent, name, amin, amax, pivot, pos, box);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = LoadUiFont();
        t.text = content;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = color;
        t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;

        var shadow = rt.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.9f);
        shadow.effectDistance = new Vector2(3f, -3f);
        return t;
    }

    // ==================================================================
    static Sprite LoadSprite(string name)
    {
        var s = Resources.Load<Sprite>("Art/" + name);
        if (s == null)
            s = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/" + name + ".png");
        if (s == null)
            Debug.LogWarning("[GameBuilder] Thiếu sprite: " + name);
        return s;
    }

    static GameObject MakeSprite(string goName, string spriteName, Vector2 pos, int order, Transform parent)
    {
        var go = new GameObject(goName);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(pos.x, pos.y, 0f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite(spriteName);
        sr.sortingOrder = order;

        return go;
    }

    static BoxCollider2D AddBox(GameObject go, Vector2 size, Vector2 offset)
    {
        var bc = go.AddComponent<BoxCollider2D>();
        bc.size = size;
        bc.offset = offset;
        return bc;
    }

    static void BlockTiles(float cx, float cy, float w, float h)
    {
        int x0 = Mathf.FloorToInt(cx - w * 0.5f);
        int x1 = Mathf.FloorToInt(cx + w * 0.5f - 0.001f);
        int y0 = Mathf.FloorToInt(cy - h * 0.5f);
        int y1 = Mathf.FloorToInt(cy + h * 0.5f - 0.001f);
        nav.BlockRect(x0, y0, Mathf.Max(1, x1 - x0 + 1), Mathf.Max(1, y1 - y0 + 1));
    }

    // ==================================================================
    static void ConfigureTransparencySort()
    {
        var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/Settings/Renderer2D.asset");
        if (asset == null)
        {
            Debug.LogWarning("[GameBuilder] Không thấy Renderer2D.asset");
            return;
        }

        var so = new SerializedObject(asset);
        var mode = so.FindProperty("m_TransparencySortMode");
        if (mode != null) mode.intValue = 2; // CustomAxis
        var axis = so.FindProperty("m_TransparencySortAxis");
        if (axis != null) axis.vector3Value = new Vector3(0f, 1f, 0f);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        Debug.Log("[GameBuilder] Y-sort: CustomAxis (0,1,0)");
    }

    static void BuildCamera()
    {
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";

        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = CameraSize;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.07f, 0.08f, 1f);
        cam.transform.position = CameraPos;
        cam.transform.rotation = Quaternion.identity;

        camGo.AddComponent<AudioListener>();
        camGo.AddComponent<UniversalAdditionalCameraData>();
    }

    // ==================================================================
    static void BuildCounter()
    {
        for (int x = 0; x < 40; x++)
        {
            string sprite = x == 0 ? "prop_counter_left" : (x == 39 ? "prop_counter_right" : "prop_counter_mid");
            MakeSprite("Counter_" + x, sprite, new Vector2(x + 0.5f, CounterY), 0, root);
        }

        // chặn cả dải quầy
        nav.BlockRect(0, 14, 40, 1);
        var blocker = new GameObject("CounterBlocker");
        blocker.transform.SetParent(root, false);
        blocker.transform.position = new Vector3(20f, CounterY + 0.5f, 0f);
        AddBox(blocker, new Vector2(40f, 1f), Vector2.zero);

        // 5 ô phục vụ ngang quầy
        for (int i = 0; i < SlotX.Length; i++)
        {
            var slotGo = MakeSprite("ServiceSlot_" + (i + 1), "prop_slot_tray", new Vector2(SlotX[i], CounterY), 5, root);
            var slot = slotGo.AddComponent<ServiceSlot>();
            slot.Index = i;
            slot.Label = "khay " + (i + 1);

            var cp = new GameObject("CustomerPoint");
            cp.transform.SetParent(slotGo.transform, false);
            cp.transform.localPosition = new Vector3(0f, -1.35f, 0f);
            slot.CustomerPoint = cp.transform;
        }
    }

    static void BuildStations()
    {
        // ---------- KHU NGUYÊN LIỆU (khối 2x2 góc trái) ----------
        AddBin(PantryX[0], StationY, Ingredient.Meat, "station_bin_meat", "Thùng thịt");
        AddBin(PantryX[1], StationY, Ingredient.Mushroom, "station_bin_mushroom", "Thùng nấm");
        AddBin(PantryX[0], PantryFrontY, Ingredient.Bread, "station_bin_bread", "Thùng bánh mì");
        AddBin(PantryX[1], PantryFrontY, Ingredient.Apple, "station_bin_apple", "Thùng táo");

        // ---------- THÙNG RÁC (2 đầu dãy chế biến) ----------
        AddTrash("Thùng rác 1", TrashX[0]);
        AddTrash("Thùng rác 2", TrashX[1]);

        // ---------- KHU CHẾ BIẾN (dãy phải) ----------
        var board = AddStation("Thớt", "station_chopping_board", StationX[0], StationY);
        board.AddComponent<ChopStation>();

        var pan = AddStation("Chảo", "station_stove_pan", StationX[1], StationY);
        var panCook = pan.AddComponent<CookStation>();
        panCook.kind = StepKind.Pan;
        panCook.stationName = "chảo";
        panCook.cookTime = 4.5f;
        panCook.burnGrace = 8f;

        var pot = AddStation("Nồi", "station_stove_pot", StationX[2], StationY);
        var potCook = pot.AddComponent<CookStation>();
        potCook.kind = StepKind.Pot;
        potCook.stationName = "nồi";
        potCook.cookTime = 6f;
        potCook.burnGrace = 9f;

        var oven = AddStation("Lò", "station_oven", StationX[3], StationY);
        var ovenCook = oven.AddComponent<CookStation>();
        ovenCook.kind = StepKind.Oven;
        ovenCook.stationName = "lò";
        ovenCook.cookTime = 5f;
        ovenCook.burnGrace = 8f;

        var prep = AddStation("Bày món", "station_prep", StationX[4], StationY);
        prep.AddComponent<PlateStation>();
    }

    static GameObject AddStation(string goName, string sprite, float x, float y)
    {
        var go = MakeSprite(goName, sprite, new Vector2(x, y), 0, root);
        // sprite 2x2 có pivot ở giữa -> collider phải canh giữa theo sprite,
        // nếu lệch lên sẽ chặn khoảng trống phía trên và cho đi xuyên chân đồ vật
        AddBox(go, new Vector2(1.9f, 1.9f), Vector2.zero);
        BlockTiles(x, y, 1.9f, 1.9f);
        return go;
    }

    static void AddBin(float x, float y, Ingredient ing, string sprite, string goName)
    {
        var go = AddStation(goName, sprite, x, y);
        var bin = go.AddComponent<BinStation>();
        bin.ingredient = ing;
    }

    static void AddTrash(string goName, float x)
    {
        var go = AddStation(goName, "station_trash", x, StationY);
        go.AddComponent<TrashStation>();
    }

    // ==================================================================
    static void BuildTables()
    {
        int seatIndex = 0;
        foreach (var p in TablePos)
        {
            var table = MakeSprite("Table", "prop_table", p, 0, root);
            AddBox(table, new Vector2(1.85f, 1.85f), Vector2.zero);
            BlockTiles(p.x, p.y, 1.8f, 1.8f);

            // ghế bắc (khách ngồi) — order 0 để Y-sort với khách đang đi;
            // khi có khách ngồi thì renderer ghế được ẩn (xem Customer/TableSeat)
            var north = new Vector2(p.x, p.y + 1.5f);
            var northChair = MakeSprite("ChairN", "prop_chair", north, 0, root);
            // Ghế là vật cản thật: khách đi tới ô cạnh ghế, không đi xuyên ghế.
            BlockTiles(north.x, north.y, 1f, 1f);

            var seatGo = new GameObject("Seat_" + (seatIndex + 1));
            seatGo.transform.SetParent(root, false);
            seatGo.transform.position = new Vector3(north.x, north.y + 0.05f, 0f);
            var tableSeat = seatGo.AddComponent<TableSeat>();
            tableSeat.chairRenderer = northChair.GetComponent<SpriteRenderer>();
            seatIndex++;
        }
    }

    // ==================================================================
    static void BuildDecor()
    {
        // phòng ăn: hai dãy đồ đạc đối xứng hai bên
        AddDecor("Barrel1", "prop_barrel", new Vector2(6.3f, 5.4f));
        AddDecor("Crate1", "prop_crate", new Vector2(6.3f, 8.4f));
        AddDecor("Plant1", "prop_plant", new Vector2(6.3f, 11.6f));

        AddDecor("Barrel2", "prop_barrel", new Vector2(34.7f, 5.4f));
        AddDecor("Crate2", "prop_crate", new Vector2(34.7f, 8.4f));
        AddDecor("Plant2", "prop_plant", new Vector2(34.7f, 11.6f));
        MakeSprite("Torch3", "prop_torch", new Vector2(1.6f, 9f), 0, root);
        MakeSprite("Torch4", "prop_torch", new Vector2(38.4f, 9f), 0, root);

        // cửa
        MakeSprite("Door", "prop_door", new Vector2(39.2f, 4.5f), 0, root);

        // thảm giữa phòng ăn
        MakeSprite("Rug", "prop_rug", new Vector2(20f, 8.4f), -5, root);

        // đuốc trên tường
        MakeSprite("Torch1", "prop_torch", new Vector2(6.2f, 20.3f), 0, root);
        MakeSprite("Torch2", "prop_torch", new Vector2(34.6f, 20.3f), 0, root);
    }

    static void AddDecor(string goName, string sprite, Vector2 pos)
    {
        var go = MakeSprite(goName, sprite, pos, 0, root);
        AddBox(go, new Vector2(0.85f, 0.85f), Vector2.zero);
        BlockTiles(pos.x, pos.y, 1f, 1f);
    }

    // ==================================================================
    static void BuildWalls()
    {
        var walls = new GameObject("Walls");
        walls.transform.SetParent(root, false);

        var top = new GameObject("TopWall");
        top.transform.SetParent(walls.transform, false);
        top.transform.position = new Vector3(20f, 21.5f, 0f);
        AddBox(top, new Vector2(40f, 2f), Vector2.zero);
        nav.BlockRect(0, 20, 40, 2);

        var bottom = new GameObject("BottomWall");
        bottom.transform.SetParent(walls.transform, false);
        bottom.transform.position = new Vector3(20f, 0.5f, 0f);
        AddBox(bottom, new Vector2(40f, 1f), Vector2.zero);
        nav.BlockRect(0, 0, 40, 1);

        var left = new GameObject("LeftWall");
        left.transform.SetParent(walls.transform, false);
        left.transform.position = new Vector3(0.2f, 11f, 0f);
        AddBox(left, new Vector2(0.4f, 22f), Vector2.zero);

        var right = new GameObject("RightWall");
        right.transform.SetParent(walls.transform, false);
        right.transform.position = new Vector3(39.8f, 11f, 0f);
        AddBox(right, new Vector2(0.4f, 22f), Vector2.zero);
    }

    // ==================================================================
    static PlayerController BuildPlayer()
    {
        var go = new GameObject("Player");
        // đứng trước chảo, ngoài collider của trạm (trạm chiếm y 18.25..20.15;
        // capsule cao 0.35, offset +0.18 -> đỉnh capsule = y + 0.355)
        go.transform.position = new Vector3(20.5f, 17.8f, 0f);

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = go.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.55f, 0.35f);
        col.offset = new Vector2(0f, 0.18f);

        var body = new GameObject("Body");
        body.transform.SetParent(go.transform, false);
        var sr = body.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("chef_idle_0");
        sr.sortingOrder = 5;   // luôn nổi trên đồ bếp (đồ bếp đứng sát tường)

        var pc = go.AddComponent<PlayerController>();
        pc.body = sr;

        return pc;
    }

    // ==================================================================
    static void BuildCustomerSystem()
    {
        var doorPoint = new GameObject("DoorPoint");
        doorPoint.transform.position = new Vector3(39.7f, 5.8f, 0f);

        System.IO.Directory.CreateDirectory(PrefabFolder);

        var cgo = new GameObject("Customer");
        var sr = cgo.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("customer_knight_idle_0");
        sr.sortingOrder = 0;
        cgo.AddComponent<Customer>();

        var prefab = PrefabUtility.SaveAsPrefabAsset(cgo, PrefabFolder + "/Customer.prefab");
        Object.DestroyImmediate(cgo);

        var spawnerGo = new GameObject("CustomerSpawner");
        var spawner = spawnerGo.AddComponent<CustomerSpawner>();
        spawner.customerPrefab = prefab.GetComponent<Customer>();
        spawner.doorPoint = doorPoint.transform;
    }
}
#endif
