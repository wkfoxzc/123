#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sinh toàn bộ pixel art của game vào Assets/Resources/Art (16x16 / 16 PPU, Point filter).
/// Chỉ cần thay file PNG cùng tên là có thể thay bằng art thật.
/// </summary>
public static class GameArt
{
    public const string Folder = "Assets/Resources/Art";

    // ------------------------------------------------------------------
    //  Bảng màu
    // ------------------------------------------------------------------
    static readonly Color32
        Ink = C("#1B120C"),
        WoodD = C("#4A2D19"),
        Wood = C("#6E4527"),
        WoodL = C("#8A5A34"),
        WoodHi = C("#B07A46"),
        StoneD = C("#34343C"),
        Stone = C("#5A5A64"),
        StoneL = C("#82828E"),
        Cream = C("#EFE2C0"),
        White = C("#F7F2E4"),
        Gold = C("#E8B13C"),
        Red = C("#B03A2E"),
        RedD = C("#7E2A22"),
        Green = C("#4E7A3A"),
        GreenD = C("#2E4A26"),
        Skin = C("#E0A878"),
        SkinD = C("#B77B4E"),
        Metal = C("#B8BCC8"),
        MetalD = C("#6C7280"),
        Fire1 = C("#F7D65A"),
        Fire2 = C("#E8752E"),
        Fire3 = C("#C43E1E"),
        Clear = new Color32(0, 0, 0, 0);

    // ==================================================================
    //  ENTRY
    // ==================================================================
    /// <summary>Chỉ sinh lại ảnh nền menu (dùng khi tinh chỉnh nhanh).</summary>
    public static void GenerateMenuOnly()
    {
        Directory.CreateDirectory(Folder);
        Save("menu_bg", MenuBackground());
        AssetDatabase.Refresh();
        ApplyImportSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[GameArt] Đã sinh lại menu_bg");
    }

    public static void GenerateAll()
    {
        Directory.CreateDirectory(Folder);

        // --- tiles ---
        Save("tile_floor_wood", FloorWood());
        Save("tile_floor_stone", FloorStone());
        Save("tile_wall_back", WallBack());
        Save("tile_wall_front", WallFront());
        Save("prop_window", Window());
        Save("bg_scene", SceneBackground());
        Save("menu_bg", MenuBackground());

        // --- counter ---
        Save("prop_counter_left", Counter(true, false));
        Save("prop_counter_mid", Counter(false, false));
        Save("prop_counter_right", Counter(false, true));
        Save("prop_slot_tray", Tray());

        // --- stations ---
        Save("station_bin_meat", Bin(Ingredient.Meat));
        Save("station_bin_mushroom", Bin(Ingredient.Mushroom));
        Save("station_bin_bread", Bin(Ingredient.Bread));
        Save("station_bin_apple", Bin(Ingredient.Apple));
        Save("station_chopping_board", ChoppingBoard());
        Save("station_stove_pan", StovePan());
        Save("station_stove_pot", StovePot());
        Save("station_oven", Oven());
        Save("station_prep", PrepTable());
        Save("station_trash", TrashBin());

        // --- furniture / decor ---
        Save("prop_table", Table());
        Save("prop_chair", Chair());
        Save("prop_door", Door());
        Save("prop_barrel", Barrel());
        Save("prop_crate", Crate16());
        Save("prop_fireplace", Fireplace());
        Save("prop_shelf", Shelf());
        Save("prop_rug", Rug());
        Save("prop_plant", Plant());
        Save("prop_torch", Torch());

        // --- characters ---
        Save("chef_front", Chef(true, false));
        Save("chef_back", Chef(false, false));
        Save("chef_side", Chef(true, true));
        Save("customer_knight", Knight());
        Save("customer_mage", Mage());
        Save("customer_archer", Archer());
        Save("customer_dwarf", Dwarf());

        // --- food ---
        foreach (Ingredient ing in System.Enum.GetValues(typeof(Ingredient)))
        {
            var key = ing.ToString().ToLowerInvariant();
            Save("food_" + key + "_raw", Food(ing, 0));
            Save("food_" + key + "_chop", Food(ing, 1));
            Save("food_" + key + "_cook", Food(ing, 2));
        }
        Save("food_burnt", Burnt());

        // --- dishes ---
        Save("dish_grilled_meat", PlateDish(Food(Ingredient.Meat, 2), "#6E4527"));
        Save("dish_toast", PlateDish(Food(Ingredient.Bread, 2), "#E8B13C"));
        Save("dish_roast_mushroom", PlateDish(Food(Ingredient.Mushroom, 2), "#4E7A3A"));
        Save("dish_baked_apple", PlateDish(Food(Ingredient.Apple, 2), "#E8B13C"));
        Save("dish_mushroom_soup", Soup(false));
        Save("dish_stew", Soup(true));

        // --- thay art món ăn bằng pack FreePixelFood / Pixel Mart (nếu có) ---
        ApplyFoodPack();

        // --- nhân vật: cắt frame animation từ pack Minifolks ---
        ApplyVillagerPack();

        // --- UI / FX ---
        Save("ui_card", UiCard());
        Save("ui_panel", UiPanel());
        Save("ui_pill", UiPill());
        Save("ui_key", UiKey());
        Save("ui_pin", UiPin());
        Save("ui_bar_bg", BarBg());
        Save("ui_bar_fill", BarFill());
        Save("ui_icon_heart", UiHeart(true));
        Save("ui_icon_heart_empty", UiHeart(false));
        Save("ui_icon_star", UiStar());
        Save("ui_icon_coin", UiCoin());
        Save("ui_icon_clock", UiClock());
        Save("ui_icon_sun", UiSun());
        Save("fx_flame", Flame());
        Save("fx_flame_0", FlameFrame(0));
        Save("fx_flame_1", FlameFrame(1));
        Save("fx_flame_2", FlameFrame(2));
        Save("fx_spark", Spark());
        Save("fx_smoke", Smoke());

        AssetDatabase.Refresh();
        ApplyImportSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[GameArt] Đã sinh xong pixel art vào " + Folder);
    }

    // ==================================================================
    //  TIỆN ÍCH
    // ==================================================================
    public static Color32 C(string hex)
    {
        if (hex.StartsWith("#")) hex = hex.Substring(1);
        byte r = System.Convert.ToByte(hex.Substring(0, 2), 16);
        byte g = System.Convert.ToByte(hex.Substring(2, 2), 16);
        byte b = System.Convert.ToByte(hex.Substring(4, 2), 16);
        byte a = hex.Length >= 8 ? System.Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
        return new Color32(r, g, b, a);
    }

    static Color32 Shade(Color32 c, float f)
    {
        return new Color32(
            (byte)Mathf.Clamp(c.r * f, 0, 255),
            (byte)Mathf.Clamp(c.g * f, 0, 255),
            (byte)Mathf.Clamp(c.b * f, 0, 255),
            c.a);
    }

    static void Save(string name, Canvas c)
    {
        var tex = new Texture2D(c.W, c.H, TextureFormat.RGBA32, false);
        tex.SetPixels32(c.P);
        tex.Apply();
        File.WriteAllBytes(Path.Combine(Folder, name + ".png"), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    static void ApplyImportSettings()
    {
        foreach (var file in Directory.GetFiles(Folder, "*.png"))
        {
            var name = Path.GetFileNameWithoutExtension(file);
            var path = Folder + "/" + Path.GetFileName(file);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;

            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 16f;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.maxTextureSize = 2048;
            ti.wrapMode = TextureWrapMode.Clamp;

            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = 16f;
            settings.filterMode = FilterMode.Point;
            settings.mipmapEnabled = false;
            settings.alphaIsTransparency = true;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 0;

            if (name.StartsWith("chef_") || name.StartsWith("customer_") || name == "prop_plant")
            {
                settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (name == "ui_bar_fill")
            {
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = new Vector2(0f, 0.5f);
            }
            else
            {
                settings.spriteAlignment = (int)SpriteAlignment.Center;
            }

            ti.SetTextureSettings(settings);

            if (name == "ui_card") ti.spriteBorder = new Vector4(5, 5, 5, 5);
            else if (name == "ui_panel") ti.spriteBorder = new Vector4(4, 4, 4, 4);
            else if (name == "ui_pill") ti.spriteBorder = new Vector4(6, 6, 6, 6);
            else if (name == "ui_bar_bg") ti.spriteBorder = new Vector4(2, 1, 2, 1);
            else ti.spriteBorder = Vector4.zero;

            ti.SaveAndReimport();
        }
    }

    // ==================================================================
    //  CANVAS
    // ==================================================================
    public class Canvas
    {
        public int W, H;
        public Color32[] P;

        public Canvas(int w, int h)
        {
            W = w; H = h;
            P = new Color32[w * h];
            for (int i = 0; i < P.Length; i++) P[i] = Clear;
        }

        public void Set(int x, int y, Color32 c)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            P[y * W + x] = c;
        }

        public Color32 Get(int x, int y)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return Clear;
            return P[y * W + x];
        }

        public void Rect(int x, int y, int w, int h, Color32 c)
        {
            for (int j = y; j < y + h; j++)
                for (int i = x; i < x + w; i++)
                    Set(i, j, c);
        }

        public void Ellipse(float cx, float cy, float rx, float ry, Color32 c)
        {
            int x0 = Mathf.FloorToInt(cx - rx), x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry), y1 = Mathf.CeilToInt(cy + ry);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f - cx) / rx;
                    float dy = (y + 0.5f - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) Set(x, y, c);
                }
        }

        public void Line(int x0, int y0, int x1, int y1, Color32 c, int thick = 1)
        {
            int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
            int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;
            while (true)
            {
                if (thick <= 1) Set(x0, y0, c);
                else
                {
                    for (int oy = 0; oy < thick; oy++)
                        for (int ox = 0; ox < thick; ox++)
                            Set(x0 + ox, y0 + oy, c);
                }
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        public void Blit(Canvas src, int dx, int dy)
        {
            for (int y = 0; y < src.H; y++)
                for (int x = 0; x < src.W; x++)
                {
                    var c = src.Get(x, y);
                    if (c.a > 0) Set(dx + x, dy + y, c);
                }
        }

        public void Grain(int seed, int count, Color32 color, int minX, int minY, int maxX, int maxY)
        {
            var rnd = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                int x = rnd.Next(minX, maxX);
                int y = rnd.Next(minY, maxY);
                Set(x, y, color);
            }
        }
    }

    static Canvas New(int w, int h) => new Canvas(w, h);

    // ==================================================================
    //  TILES
    // ==================================================================
    static Canvas FloorWood()
    {
        var c = New(16, 16);
        c.Rect(0, 0, 16, 16, C("#6E4527"));

        for (int y = 0; y < 16; y += 8)
        {
            c.Rect(0, y, 16, 1, C("#4A2E1A"));
            c.Rect(0, y + 1, 16, 2, C("#7C5130"));
            c.Rect(0, y + 6, 16, 1, C("#5C3A21"));
            int joint = (y == 0) ? 5 : 12;
            c.Rect(joint, y + 1, 1, 7, C("#55351F"));
        }

        c.Grain(11, 10, C("#5E3A20"), 0, 0, 16, 16);
        c.Grain(12, 5, C("#845634"), 0, 0, 16, 16);
        return c;
    }

    static Canvas FloorStone()
    {
        // sàn đá phiến (flagstone) — phiến LỚN, mạch so le, tông xám ấm.
        // Trước đây là gạch 8x4 lạnh màu xanh nên đọc thành "tường gạch".
        var c = New(16, 16);
        var mortar = C("#372F26");
        c.Rect(0, 0, 16, 16, mortar);

        // hàng trên: mạch dọc ở x=6 ; hàng dưới: mạch dọc ở x=11 (so le)
        Flagstone(c, 0, 8, 11, 8, C("#5E5649"), C("#7A7161"), C("#453E33"));  // C
        Flagstone(c, 12, 8, 4, 8, C("#575043"), C("#736A5B"), C("#413A30"));  // D
        Flagstone(c, 0, 0, 6, 7, C("#5B5346"), C("#786F5F"), C("#443D32"));   // A
        Flagstone(c, 7, 0, 9, 7, C("#625A4C"), C("#7E7564"), C("#463F34"));   // B

        c.Grain(21, 14, C("#4F483D"), 0, 0, 16, 16);
        c.Grain(22, 8, C("#6E6555"), 0, 0, 16, 16);
        return c;
    }

    /// <summary>
    /// Sàn đá phiến có phối cảnh: hàng gần cao hơn, phiến rộng ngẫu nhiên, mạch so le.
    /// Vẽ thẳng vào nền (không lặp tile) để không còn đọc thành "tường gạch".
    /// </summary>
    static void StoneFloor(Canvas c, int yFront, int yBack)
    {
        var rnd = new System.Random(7);
        var tones = new[] { "#5F574A", "#585044", "#635B4D", "#5A5245", "#534B3F" };
        var mortar = C("#332C24");
        var dark = C("#3B342B");
        var light = C("#857B69");

        int[] rows = { 13, 12, 12, 11, 11, 11, 10 };   // gần -> xa (7 hàng = 80 px)
        int y = yFront;
        for (int r = 0; r < rows.Length; r++)
        {
            int hh = rows[r];
            c.Rect(0, y, 640, hh, mortar);

            int x = -rnd.Next(16, 70);
            while (x < 640)
            {
                int w = 40 + rnd.Next(0, 36);
                var fill = C(tones[rnd.Next(tones.Length)]);
                int sx = Mathf.Max(0, x);
                int ex = Mathf.Min(639, x + w - 1);
                if (ex - sx >= 6)
                {
                    int sw = ex - sx;                       // chừa 1 px mạch dọc
                    c.Rect(sx, y, sw, hh, fill);
                    c.Rect(sx, y, sw, 1, dark);             // cạnh trước (gần) tối
                    c.Rect(sx, y + hh - 1, sw, 1, light);   // cạnh sau bắt sáng
                }
                x += w;
            }
            y += hh;
        }

        // hạt sỏi / vết đá lốm đốm
        for (int i = 0; i < 420; i++)
        {
            int px = rnd.Next(640);
            int py = yFront + rnd.Next(yBack - yFront);
            var col = (i % 3 == 0) ? C("#8C8270") : C("#433C32");
            c.Set(px, py, Lerp(c.Get(px, py), col, 0.30f));
        }

        // mép trước của sàn (giáp sàn gỗ)
        c.Rect(0, yFront, 640, 1, C("#2A241C"));
    }

    /// <summary>Một phiến đá: thân + mép trên bắt sáng + mép dưới tối.</summary>
    static void Flagstone(Canvas c, int x, int y, int w, int h, Color32 fill, Color32 top, Color32 bottom)
    {
        c.Rect(x, y, w, h, fill);
        c.Rect(x, y, w, 1, top);
        c.Rect(x, y + h - 1, w, 1, bottom);
        c.Rect(x, y + 1, 1, h - 2, top);
    }

    static Canvas WallBack()
    {
        var c = New(16, 16);
        c.Rect(0, 0, 16, 16, C("#6A4326"));

        for (int x = 0; x < 16; x += 4)
        {
            c.Rect(x, 0, 1, 16, C("#3E2717"));
            c.Rect(x + 1, 0, 1, 16, C("#7A4F2E"));
            c.Rect(x + 3, 0, 1, 16, C("#573720"));
        }

        c.Grain(31, 10, C("#5C3A22"), 0, 0, 16, 16);
        c.Rect(0, 14, 16, 2, C("#3A2414")); // đà ngang
        return c;
    }

    static Canvas WallFront()
    {
        var c = New(16, 16);
        c.Rect(0, 0, 16, 16, C("#3A3A42"));
        c.Rect(0, 12, 16, 4, C("#2A2A32"));
        c.Rect(0, 10, 16, 2, C("#4A4A54"));
        c.Grain(41, 12, C("#34343C"), 0, 0, 16, 12);
        return c;
    }

    // ------------------------------------------------------------------
    //  CỬA SỔ NHÌN RA RỪNG & RỒNG IGNAROK (128 x 32)
    // ------------------------------------------------------------------
    static Canvas Window()
    {
        var c = New(128, 32);

        // nền đêm
        for (int y = 0; y < 32; y++)
        {
            float t = y / 31f;
            var col = Lerp(C("#101A22"), C("#24404A"), t);
            c.Rect(0, y, 128, 1, col);
        }

        // trăng
        c.Ellipse(23f, 25f, 4.2f, 4.2f, C("#F3E7B8"));
        c.Ellipse(21.5f, 26.5f, 3.6f, 3.6f, C("#101A22"));

        // rừng thông xa
        for (int i = 0; i < 9; i++)
        {
            int tx = 6 + i * 14;
            int th = 10 + (i * 7) % 8;
            c.Line(tx, 0, tx, th, C("#16241E"));
            for (int k = 0; k < 4; k++)
            {
                int yy = th - k * 3;
                c.Line(tx - (2 + k), yy, tx + (2 + k), yy, C("#1B2E22"));
                c.Rect(tx - (1 + k), yy - 2, 3 + k * 2, 2, C("#1B2E22"));
            }
        }

        // rồng Ignarok (bóng đen)
        c.Ellipse(84f, 9f, 15f, 5f, C("#0E1418"));
        c.Line(92, 11, 100, 21, C("#0E1418"), 3);
        c.Ellipse(101f, 22f, 5f, 3.5f, C("#0E1418"));
        c.Line(103, 24, 110, 27, C("#0E1418"), 2);      // mõm
        c.Line(97, 24, 95, 28, C("#0E1418"), 1);        // sừng
        c.Line(100, 25, 101, 29, C("#0E1418"), 1);
        c.Line(74, 11, 64, 19, C("#0E1418"), 2);        // cánh
        c.Line(74, 11, 82, 21, C("#0E1418"), 2);
        c.Line(80, 11, 72, 20, C("#0E1418"), 1);
        c.Set(103, 23, C("#F7D65A"));
        c.Set(104, 23, C("#F7D65A"));
        c.Set(44, 18, C("#E8752E"));                     // đốm lửa xa

        // khung gỗ
        var frame = C("#4A2D19");
        var frameL = C("#7A4F2E");
        c.Rect(0, 0, 128, 2, frame);
        c.Rect(0, 30, 128, 2, frame);
        c.Rect(0, 2, 2, 28, frame);
        c.Rect(126, 2, 2, 28, frame);
        c.Rect(0, 2, 128, 1, frameL);
        for (int x = 32; x < 128; x += 32)
        {
            c.Rect(x, 2, 2, 28, frame);
            c.Rect(x + 2, 2, 1, 28, frameL);
        }
        c.Rect(2, 15, 124, 2, frame);

        return c;
    }

    /// <summary>Ghép toàn bộ sàn + tường thành 1 ảnh nền 640x352 (40x22 tile).</summary>
    static Canvas SceneBackground()
    {
        var c = New(640, 352);
        var wood = FloorWood();
        var wallB = WallBack();
        var wallF = WallFront();

        for (int y = 0; y < 22; y++)
        {
            for (int x = 0; x < 40; x++)
            {
                Canvas src = (y == 0) ? wallF : (y >= 20) ? wallB : wood;
                c.Blit(src, x * 16, y * 16);
            }
        }

        // sàn đá phiến khu bếp: vẽ trực tiếp theo hàng có phối cảnh (phiến to dần về phía trước)
        StoneFloor(c, 240, 320);

        // chiều sâu: sàn đá tối dần về phía chân tường + bóng tường đổ xuống sàn
        var depth = C("#1E1811");
        for (int y = 240; y < 320; y++)
        {
            float t = Mathf.Clamp01((y - 240) / 80f);
            float a = 0.02f + 0.13f * t * t;
            for (int x = 0; x < 640; x++)
                c.Set(x, y, Lerp(c.Get(x, y), depth, a));
        }

        var wallShadow = C("#100B07");
        for (int y = 313; y < 320; y++)
        {
            float a = 0.40f * (y - 312) / 8f;
            for (int x = 0; x < 640; x++)
                c.Set(x, y, Lerp(c.Get(x, y), wallShadow, a));
        }

        // đánh dấu khu kho bằng màu sàn (không dùng tấm ván lớn)
        PantryFloorStain(c);

        return c;
    }

    static Color32 Lerp(Color32 a, Color32 b, float t)
    {
        return new Color32(
            (byte)Mathf.Lerp(a.r, b.r, t),
            (byte)Mathf.Lerp(a.g, b.g, t),
            (byte)Mathf.Lerp(a.b, b.b, t),
            255);
    }

    // ==================================================================
    //  MÀN HÌNH MENU — nền là ảnh làng trong rừng (người dùng cung cấp)
    // ==================================================================
    static Canvas MenuBackground()
    {
        var img = LoadPngFull("Art/Free/Menu/village_bg.png");
        if (img == null)
        {
            Debug.LogWarning("[GameArt] Thiếu ảnh nền menu — dùng nền tự vẽ.");
            return ProceduralMenuBackground();
        }

        // ảnh gốc 1104×624 (gần 16:9) -> thu nearest về đúng 640×360
        var c = Scale(img, 640, 360);

        // tối dần ở mép trên (chỗ đặt tiêu đề) và mép dưới (chỗ ghi chú) cho chữ nổi
        var dark = new Color32(9, 15, 26, 255);
        for (int y = 0; y < 360; y++)
        {
            float t = 0f;
            float top = (y - 248f) / 112f;
            if (top > 0f) t = Mathf.Pow(top, 1.45f) * 0.66f;
            float bot = (34f - y) / 34f;
            if (bot > 0f) t = Mathf.Max(t, bot * 0.45f);
            if (t <= 0.002f) continue;

            for (int x = 0; x < 640; x++)
            {
                var p = c.P[y * 640 + x];
                c.P[y * 640 + x] = new Color32(
                    (byte)Mathf.Lerp(p.r, dark.r, t),
                    (byte)Mathf.Lerp(p.g, dark.g, t),
                    (byte)Mathf.Lerp(p.b, dark.b, t),
                    255);
            }
        }

        return c;
    }

    static Canvas ProceduralMenuBackground()
    {
        var c = New(640, 360);

        // ---- trời đêm: ấm ở chân trời, lạnh ở trên cao ----
        for (int y = 0; y < 360; y++)
        {
            float t = y / 359f;
            Color32 col;
            if (t < 0.36f) col = Lerp(C("#6A2A1C"), C("#8A4224"), t / 0.36f);
            else if (t < 0.60f) col = Lerp(C("#8A4224"), C("#2C1B36"), (t - 0.36f) / 0.24f);
            else col = Lerp(C("#2C1B36"), C("#05060D"), (t - 0.60f) / 0.40f);
            c.Rect(0, y, 640, 1, col);
        }

        // ---- sao ----
        var rnd = new System.Random(7);
        for (int i = 0; i < 150; i++)
        {
            int x = rnd.Next(0, 640), y = rnd.Next(185, 356);
            int b = 80 + rnd.Next(0, 90);
            c.Set(x, y, new Color32((byte)b, (byte)(b + 6), (byte)(b + 34), 255));
            if (rnd.Next(0, 14) == 0)
            {
                c.Set(x + 1, y, C("#DCE3FF"));
                c.Set(x, y + 1, C("#AEB9DC"));
            }
        }

        // ---- quầng trăng + trăng ----
        Dither(c, 118, 296, 44, C("#3A3552"), 0.30f, 3);
        c.Ellipse(118, 296, 26, 26, C("#F2E8C0"));
        c.Ellipse(112, 303, 8, 6, C("#DDD1A4"));
        c.Ellipse(125, 289, 6, 5, C("#E4DAB2"));
        c.Ellipse(121, 305, 3, 2, C("#D2C598"));
        c.Ellipse(108, 292, 3, 2, C("#D2C598"));

        // ---- mây ----
        CloudBand(c, -10, 262, 250, C("#241B3E"), C("#33264F"), 12);
        CloudBand(c, 150, 232, 320, C("#1E1736"), C("#2A2048"), 10);
        CloudBand(c, 420, 250, 240, C("#1B1531"), C("#261D42"), 9);

        // ---- núi xa ----
        for (int x = 0; x < 640; x++)
        {
            int h = 168 + (int)(13 * Mathf.Sin(x * 0.010f) + 9 * Mathf.Sin(x * 0.027f + 1.1f) + 5 * Mathf.Sin(x * 0.061f + 2.4f));
            c.Rect(x, 140, 1, h - 140, C("#1B1636"));
            c.Set(x, h, C("#2A2350"));
        }
        for (int x = 0; x < 640; x++)
        {
            int h = 146 + (int)(9 * Mathf.Sin(x * 0.016f + 0.8f) + 6 * Mathf.Sin(x * 0.043f + 2.0f));
            c.Rect(x, 120, 1, h - 120, C("#141129"));
            c.Set(x, h, C("#1F1A3C"));
        }

        // ---- rừng thông xa ----
        for (int i = 0; i < 32; i++)
        {
            int x = -12 + i * 21 + (i % 3) * 4;
            int h = 30 + (i * 17) % 26;
            Pine(c, x, 118, h, C("#0B1411"), C("#14241C"));
        }
        for (int i = 0; i < 18; i++)
        {
            int x = -20 + i * 38 + (i % 2) * 9;
            int h = 44 + (i * 23) % 30;
            Pine(c, x, 96, h, C("#070E0C"), C("#0E1B15"));
        }

        // ---- mặt đất ----
        c.Rect(0, 0, 640, 110, C("#06090A"));
        for (int x = 0; x < 640; x++)
        {
            int g = 104 + (int)(4 * Mathf.Sin(x * 0.019f) + 3 * Mathf.Sin(x * 0.047f + 1f));
            c.Rect(x, 100, 1, g - 100, C("#0A100E"));
            c.Set(x, g, C("#12201A"));
        }

        // ---- lối đi tới quán ----
        for (int i = 0; i < 240; i++)
        {
            float t = i / 239f;
            int x = (int)Mathf.Lerp(182, 372, t);
            int y = (int)Mathf.Lerp(62, 12, t) + (int)(5 * Mathf.Sin(t * 7f));
            int w = 16 - (int)(6 * t);
            c.Rect(x - w / 2, y - 2, w, 4, C("#161210"));
            c.Set(x - w / 2 - 1, y + 1, C("#1D1815"));
            c.Set(x + w / 2, y - 1, C("#1D1815"));
        }

        // ---- rồng Ignarok ----
        if (!BlitSampleDragon(c)) Dragon(c);

        // ---- quán ăn ----
        if (!BlitSampleHouse(c)) Hut(c);

        // ---- hàng rào mảnh phía trước ----
        for (int x = 258; x <= 448; x += 26)
        {
            c.Rect(x, 26, 4, 26, C("#15110D"));
            c.Rect(x, 48, 4, 3, C("#211A14"));
        }
        c.Rect(258, 36, 194, 3, C("#15110D"));
        c.Rect(258, 44, 194, 2, C("#1C1610"));

        // ---- vũng sáng hắt ra từ cửa sổ quán ----
        Dither(c, 146, 58, 74, C("#4A2A16"), 0.15f, 81);
        Dither(c, 132, 50, 40, C("#5E351A"), 0.12f, 82);

        // ---- cỏ, đá, đom đóm ----
        var gr = new System.Random(19);
        for (int i = 0; i < 140; i++)
        {
            int x = gr.Next(0, 640), y = gr.Next(6, 66);
            if (gr.Next(0, 2) == 0) c.Set(x, y, C("#132018"));
            else c.Set(x, y + 1, C("#0F1A14"));
        }
        for (int i = 0; i < 10; i++)
        {
            int x = 30 + i * 61, y = 14 + (i * 37) % 40;
            c.Rect(x, y, 5, 3, C("#1A1A1E"));
            c.Set(x + 1, y + 3, C("#26262C"));
        }
        for (int i = 0; i < 14; i++)
        {
            int x = 30 + i * 46, y = 56 + (i * 31) % 44;
            c.Set(x, y, C("#F7D65A"));
            Dither(c, x, y, 4, C("#8A6A2A"), 0.25f, 100 + i);
        }

        return c;
    }

    static void CloudBand(Canvas c, int x0, int y0, int w, Color32 body, Color32 top, int h)
    {
        for (int x = x0; x < x0 + w; x++)
        {
            float f = Mathf.Sin((x - x0) * 0.05f) + 0.6f * Mathf.Sin((x - x0) * 0.13f + 1.7f);
            int bump = (int)(f * 3f);
            for (int y = y0; y < y0 + h + bump; y++)
            {
                float ft = (y - y0) / (float)(h + bump);
                if (ft > 0.75f) c.Set(x, y, top);
                else c.Set(x, y, body);
            }
            // mép mây mờ
            if ((x + y0) % 4 == 0) c.Set(x, y0 + h + bump, C("#2A2048"));
        }
    }

    static void Pine(Canvas c, int x, int yBase, int h, Color32 body, Color32 rim)
    {
        c.Rect(x, yBase, 2, Mathf.Max(2, h / 5), body);
        for (int i = 0; i < 3; i++)
        {
            int yb = yBase + h / 6 + i * (h / 4);
            int half = Mathf.Max(2, (h / 3) - i * 2);
            Tri(c, x - half, yb, x + half + 1, yb, x, yb + h / 3 + 2, body);
            c.Line(x - half, yb, x, yb + h / 3 + 2, rim);
        }
    }

    /// <summary>Rồng Ignarok: thân đỏ sẫm, viền sáng cam từ lửa, mắt vàng.</summary>
    static void Dragon(Canvas c)
    {
        var body = C("#3A1316");
        var bodyL = C("#4A181C");
        var bodyD = C("#220A0E");
        var rim = C("#8E3A26");
        var rimHi = C("#C2482A");

        // quầng sáng ấm phía sau đầu
        Dither(c, 570, 210, 96, C("#6A2416"), 0.10f, 41);

        // ---- cánh (màng lớn, góc trên phải) ----
        Tri(c, 588, 196, 640, 360, 640, 236, bodyD);
        Tri(c, 594, 204, 640, 350, 640, 246, C("#33121A"));
        c.Line(594, 204, 640, 350, C("#4A1A20"), 2);
        c.Line(594, 204, 640, 300, C("#4A1A20"), 2);
        c.Line(594, 204, 640, 258, C("#4A1A20"), 2);
        c.Line(588, 196, 640, 238, C("#5A2024"), 3);

        // ---- cổ ----
        c.Line(648, 26, 610, 140, body, 62);
        c.Line(610, 140, 566, 192, body, 50);
        c.Line(648, 32, 614, 142, bodyL, 36);
        c.Line(614, 144, 572, 192, bodyL, 26);

        // ---- ngực ----
        c.Ellipse(634, 62, 46, 40, body);
        c.Ellipse(630, 70, 32, 28, bodyL);

        // ---- đầu ----
        c.Ellipse(540, 236, 46, 34, body);        // hộp sọ
        c.Ellipse(542, 240, 36, 26, bodyL);
        // mõm trên: ngắn, dày
        Tri(c, 506, 252, 506, 218, 432, 226, body);
        Tri(c, 506, 246, 506, 222, 440, 228, bodyL);
        // khoang miệng mở
        Tri(c, 506, 216, 506, 202, 438, 214, C("#0D0407"));
        // hàm dưới
        Tri(c, 508, 202, 508, 192, 442, 206, body);
        Tri(c, 506, 200, 506, 194, 450, 205, bodyD);
        c.Line(442, 206, 508, 194, C("#8E3A26"), 1);
        // răng trên (nhọn)
        for (int i = 0; i < 5; i++)
        {
            int x = 440 + i * 13;
            Tri(c, x, 215, x + 4, 215, x + 2, 209, C("#EFE2C0"));
        }
        // răng dưới
        Tri(c, 456, 207, 460, 207, 458, 212, C("#D8C9A4"));
        Tri(c, 486, 205, 490, 205, 488, 210, C("#D8C9A4"));

        // mắt + cung mày
        c.Ellipse(518, 242, 11, 9, C("#5A2A0E"));
        c.Ellipse(518, 242, 7, 6, C("#FFC24A"));
        c.Rect(516, 240, 3, 5, C("#210805"));
        c.Ellipse(519, 244, 2, 2, C("#FFF0B0"));
        c.Line(500, 254, 534, 256, C("#1A0709"), 3);
        Dither(c, 518, 242, 20, C("#F0A02E"), 0.11f, 51);

        // lỗ mũi + khói
        c.Rect(438, 231, 4, 3, C("#160608"));
        Dither(c, 418, 222, 22, C("#2E2E3A"), 0.14f, 61);
        Dither(c, 404, 214, 10, C("#C2482A"), 0.10f, 62);

        // ---- sừng (nhọn, cong ra sau) ----
        Tri(c, 556, 238, 578, 252, 640, 298, C("#2A1A16"));
        Tri(c, 544, 250, 558, 264, 604, 318, C("#2A1A16"));
        c.Line(558, 240, 639, 298, C("#4A2C22"), 1);
        c.Line(546, 252, 603, 317, C("#4A2C22"), 1);

        // ---- gai sống lưng (theo cổ) ----
        for (int i = 0; i < 6; i++)
        {
            int x = 578 + i * 11, y = 192 - i * 13;
            Tri(c, x, y, x + 15, y + 9, x + 5, y + 15, C("#4A1A20"));
        }

        // ---- vảy ----
        Dither(c, 620, 86, 44, C("#2A0E12"), 0.25f, 91);
        Dither(c, 596, 150, 30, C("#2A0E12"), 0.22f, 92);

        // ---- viền sáng (ánh lửa) ----
        for (int i = 0; i < 46; i++)
        {
            float t = i / 45f;
            int x = (int)Mathf.Lerp(570, 618, t);
            int y = (int)Mathf.Lerp(198, 148, t);
            c.Set(x - 3, y, i % 4 == 0 ? rimHi : rim);
        }
        for (int a = 30; a <= 180; a += 2)
        {
            float rad = a * Mathf.Deg2Rad;
            int x = (int)(540 + Mathf.Cos(rad) * 46);
            int y = (int)(236 + Mathf.Sin(rad) * 34);
            c.Set(x, y, a % 6 == 0 ? rimHi : rim);
        }
        // mép trên mõm
        for (int i = 0; i < 74; i++)
        {
            int x = 432 + i;
            int y = 226 + (int)(i * 0.35f);
            c.Set(x, y, i % 5 == 0 ? rimHi : rim);
        }
        // mép cánh
        c.Line(588, 196, 640, 360, rim, 1);
        for (int i = 0; i < 12; i++) c.Set(590 + i * 4, 200 + i * 13, rimHi);

        // ---- chân trước ----
        c.Line(626, 44, 606, 4, body, 22);
        c.Line(606, 6, 588, 0, body, 14);
        for (int i = 0; i < 3; i++) c.Line(580 + i * 7, 4, 574 + i * 7, 0, C("#2A1216"), 2);

        // ---- đuôi ----
        c.Line(646, 40, 614, 22, body, 16);
        c.Line(614, 22, 586, 16, body, 10);
        Tri(c, 586, 16, 566, 26, 574, 8, C("#4A1A20"));
    }

    /// <summary>Quán ăn gỗ nhỏ, cửa sổ ấm.</summary>
    static void Hut(Canvas c)
    {
        int x0 = 76, x1 = 208, yb = 54, yt = 116;

        // thân nhà
        c.Rect(x0, yb, x1 - x0, yt - yb, C("#332013"));
        c.Rect(x0, yb, x1 - x0, 5, C("#22150C"));
        for (int x = x0; x <= x1; x += 22) c.Rect(x, yb, 3, yt - yb, C("#1B1009"));
        c.Rect(x0, yt - 4, x1 - x0, 4, C("#1B1009"));
        // ván ngang
        for (int y = yb + 10; y < yt; y += 12) c.Rect(x0, y, x1 - x0, 1, C("#2A1A10"));

        // mái
        Tri(c, 56, yt - 4, 228, yt - 4, 142, yt + 46, C("#17100C"));
        Tri(c, 64, yt, 220, yt, 142, yt + 38, C("#231610"));
        for (int i = 0; i < 6; i++) c.Line(78 + i * 16, yt + 2, 142, yt + 34, C("#1B120D"), 1);
        c.Rect(52, yt - 6, 180, 4, C("#2A1A12"));
        c.Rect(52, yt - 6, 180, 1, C("#3E2718"));

        // ống khói + khói
        c.Rect(186, yt + 8, 14, 30, C("#24160F"));
        c.Rect(184, yt + 36, 18, 4, C("#2E1C13"));
        Dither(c, 200, yt + 52, 12, C("#2A2A36"), 0.30f, 71);
        Dither(c, 210, yt + 66, 14, C("#232330"), 0.22f, 72);

        // cửa sổ ấm
        c.Rect(94, 74, 32, 26, C("#3A2418"));
        c.Rect(97, 77, 26, 20, C("#E8A340"));
        c.Rect(104, 77, 5, 20, C("#F7CE78"));
        c.Rect(97, 86, 26, 2, C("#3A2418"));
        c.Rect(109, 77, 2, 20, C("#3A2418"));
        Dither(c, 110, 87, 40, C("#C2762E"), 0.10f, 73);

        // cửa
        c.Rect(154, yb, 26, 36, C("#1E120B"));
        c.Rect(154, yb + 34, 26, 3, C("#3A2418"));
        c.Rect(174, yb + 20, 2, 3, C("#C08A3E"));
        c.Set(158, yb + 12, C("#7A4A24"));

        // biển hiệu
        c.Rect(120, yt + 6, 40, 14, C("#4A2D19"));
        c.Rect(120, yt + 19, 40, 2, C("#6E4527"));
        for (int i = 0; i < 3; i++) c.Rect(126 + i * 10, yt + 11, 6, 2, C("#E8B13C"));
        c.Line(126, yt + 20, 134, yt + 26, C("#2A1A10"));
        c.Line(154, yt + 20, 146, yt + 26, C("#2A1A10"));

        // thùng + bao trước quán
        c.Rect(66, 44, 16, 20, C("#3E2717"));
        c.Rect(66, 60, 16, 3, C("#5C3A21"));
        c.Rect(68, 46, 12, 1, C("#2A1A10"));
        c.Rect(64, 42, 20, 3, C("#22150C"));
    }

    static void Tri(Canvas c, int x1, int y1, int x2, int y2, int x3, int y3, Color32 col)
    {
        int minX = Mathf.Min(x1, Mathf.Min(x2, x3)), maxX = Mathf.Max(x1, Mathf.Max(x2, x3));
        int minY = Mathf.Min(y1, Mathf.Min(y2, y3)), maxY = Mathf.Max(y1, Mathf.Max(y2, y3));
        float d = (float)((y2 - y3) * (x1 - x3) + (x3 - x2) * (y1 - y3));
        if (Mathf.Abs(d) < 0.0001f) return;
        for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                float a = ((y2 - y3) * (x - x3) + (x3 - x2) * (y - y3)) / d;
                float b = ((y3 - y1) * (x - x3) + (x1 - x3) * (y - y3)) / d;
                float cc = 1f - a - b;
                if (a >= 0f && b >= 0f && cc >= 0f) c.Set(x, y, col);
            }
    }

    static void Dither(Canvas c, float cx, float cy, float r, Color32 col, float density, int seed)
    {
        var rnd = new System.Random(seed);
        int x0 = Mathf.FloorToInt(cx - r), x1 = Mathf.CeilToInt(cx + r);
        int y0 = Mathf.FloorToInt(cy - r), y1 = Mathf.CeilToInt(cy + r);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float dx = x - cx, dy = y - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > r) continue;
                if (rnd.NextDouble() < density * (1f - d / r)) c.Set(x, y, col);
            }
    }

    // ==================================================================
    //  QUẦY
    // ==================================================================
    static Canvas Counter(bool leftEnd, bool rightEnd)
    {
        var c = New(16, 16);

        // mặt quầy
        c.Rect(0, 6, 16, 10, C("#8A5A34"));
        for (int y = 6; y < 16; y += 3)
            c.Rect(0, y, 16, 1, C("#6E4527"));
        c.Rect(0, 14, 16, 2, C("#B07A46"));
        c.Rect(0, 15, 16, 1, C("#7A4F2E"));

        // thành trước
        c.Rect(0, 0, 16, 6, C("#5A3A20"));
        c.Rect(0, 5, 16, 1, C("#3E2717"));
        for (int x = 0; x < 16; x += 5)
            c.Rect(x, 0, 1, 5, C("#462C18"));

        if (leftEnd) { c.Rect(0, 0, 2, 16, C("#4A2D19")); c.Rect(1, 0, 1, 16, C("#A9713D")); }
        if (rightEnd) { c.Rect(14, 0, 2, 16, C("#4A2D19")); c.Rect(14, 0, 1, 16, C("#A9713D")); }

        c.Grain(51, 8, C("#7A4F2E"), 0, 6, 16, 15);
        return c;
    }

    static Canvas Tray()
    {
        var c = New(16, 16);
        c.Ellipse(8f, 8f, 7f, 4.6f, C("#3A2414"));
        c.Ellipse(8f, 8.5f, 6.2f, 4f, C("#7A4F2E"));
        c.Ellipse(8f, 8.5f, 5.2f, 3.2f, C("#5A3A20"));
        c.Rect(2, 8, 12, 1, C("#2A1A10"));
        return c;
    }

    // ==================================================================
    //  TRẠM BẾP
    // ==================================================================
    // ---- tiện ích vẽ trạm bếp ----

    /// <summary>Viền mực 1px bao quanh toàn bộ silhouette (pixel trong suốt nằm
    /// cạnh pixel đặc). Gọi CUỐI CÙNG, sau khi đã vẽ xong sprite.</summary>
    static void InkOutline(Canvas c)
    {
        var src = (Color32[])c.P.Clone();
        for (int y = 0; y < c.H; y++)
            for (int x = 0; x < c.W; x++)
            {
                if (src[y * c.W + x].a != 0) continue;
                bool edge =
                    (x > 0 && src[y * c.W + x - 1].a != 0) ||
                    (x < c.W - 1 && src[y * c.W + x + 1].a != 0) ||
                    (y > 0 && src[(y - 1) * c.W + x].a != 0) ||
                    (y < c.H - 1 && src[(y + 1) * c.W + x].a != 0);
                if (edge) c.Set(x, y, Ink);
            }
    }

    /// <summary>Cung elip (độ, 0 = phải, 90 = trên) — dùng cho hắt sáng viền.</summary>
    static void Arc(Canvas c, float cx, float cy, float rx, float ry, float a0, float a1, Color32 col)
    {
        const int steps = 72;
        for (int i = 0; i <= steps; i++)
        {
            float a = Mathf.Deg2Rad * Mathf.Lerp(a0, a1, i / (float)steps);
            int x = Mathf.FloorToInt(cx + Mathf.Cos(a) * rx);
            int y = Mathf.FloorToInt(cy + Mathf.Sin(a) * ry);
            c.Set(x, y, col);
        }
    }

    /// <summary>Hình vòm: thân chữ nhật + nửa elip phía trên (cửa lò, miệng lò).</summary>
    static void Arch(Canvas c, int x, int y, int w, int h, Color32 col)
    {
        float rx = w / 2f;
        c.Rect(x, y, w, h - (int)rx, col);
        c.Ellipse(x + rx, y + h - rx, rx, rx, col);
    }

    /// <summary>Ngọn lửa nhỏ: chân đỏ, thân cam, đầu vàng.</summary>
    static void FireTongue(Canvas c, int x, int y, int h)
    {
        for (int i = 0; i < h; i++)
        {
            int half = i < 2 ? 1 : 0;
            Color32 col = i >= h - 2 ? Fire1 : (i >= 1 ? Fire2 : Fire3);
            for (int dx = -half; dx <= half; dx++)
                c.Set(x + dx, y + i, col);
        }
    }

    static void StationBase(Canvas c, bool stone)
    {
        if (stone)
        {
            // bệ đá (chỉ dùng khi cần): khối đá so le + mặt phẳng
            c.Rect(2, 0, 28, 17, C("#2B2B33"));
            for (int row = 0; row < 4; row++)
            {
                int by = row * 4;
                int off = row % 2 == 0 ? 0 : 5;
                for (int x = 2 - off; x < 30; x += 10)
                {
                    int bx = Mathf.Max(x, 2);
                    int bw = Mathf.Min(x + 9, 30) - bx;
                    if (bw < 2) continue;
                    c.Rect(bx, by, bw, 4, row % 2 == 0 ? C("#4E4E58") : C("#454550"));
                    c.Rect(bx, by + 3, bw, 1, row % 2 == 0 ? C("#666670") : C("#5A5A64"));
                    c.Rect(bx, by, bw, 1, C("#34343C"));
                }
            }
            c.Rect(1, 16, 30, 9, C("#4E4E58"));
            c.Rect(1, 16, 30, 1, C("#34343C"));
            c.Rect(2, 18, 28, 6, C("#5E5E68"));
            c.Rect(2, 23, 28, 2, C("#7A7A86"));
            c.Rect(2, 24, 28, 1, C("#9A9AA6"));
            return;
        }

        // chân bàn: 4 ván dọc + rãnh tối + vân gỗ
        c.Rect(2, 0, 28, 16, C("#3A2210"));
        for (int i = 0; i < 5; i++)
        {
            int x = 2 + i * 6;
            c.Rect(x, 1, 5, 15, i % 2 == 0 ? C("#5E3B22") : C("#6E4527"));
            c.Rect(x, 1, 1, 15, C("#8A5A34"));
            c.Rect(x + 4, 1, 1, 15, C("#3A2210"));
            c.Set(x + 2, 5 + i, C("#54341C"));
            c.Set(x + 2, 11 - (i % 3), C("#54341C"));
        }
        c.Rect(2, 0, 28, 1, C("#2A1808"));

        // mặt bàn dày, nhô 1px mỗi bên
        c.Rect(1, 16, 30, 9, C("#6E4527"));
        c.Rect(2, 18, 28, 6, C("#8A5A34"));
        c.Rect(2, 18, 28, 1, C("#5A3820"));
        c.Rect(2, 23, 28, 2, C("#B07A46"));
        c.Rect(2, 24, 28, 1, C("#D9A868"));
        c.Rect(1, 23, 1, 2, C("#D9A868"));
        c.Rect(29, 23, 1, 2, C("#8A5A34"));
        c.Rect(4, 20, 7, 1, C("#96612F"));
        c.Rect(15, 21, 9, 1, C("#96612F"));
        c.Rect(9, 19, 5, 1, C("#7A4F2E"));
        c.Set(4, 17, C("#D9B77A"));
        c.Set(27, 17, C("#D9B77A"));
    }

    /// <summary>Bệ bếp gang trên nền đá + cửa lò rực lửa (dùng chung cho chảo/nồi).</summary>
    static void StoveBase(Canvas c)
    {
        // tường đá: 3 hàng đá so le
        c.Rect(2, 0, 28, 13, C("#2B2B33"));
        for (int row = 0; row < 3; row++)
        {
            int by = row * 4;
            int off = row == 0 ? 0 : (row == 1 ? 5 : 2);
            for (int x = 2 - off; x < 30; x += 10)
            {
                int bx = Mathf.Max(x, 2);
                int bw = Mathf.Min(x + 9, 30) - bx;
                if (bw < 2) continue;
                Color32 baseCol = row % 2 == 0 ? C("#4E4E58") : C("#454550");
                c.Rect(bx, by, bw, 4, baseCol);
                c.Rect(bx, by + 3, bw, 1, row % 2 == 0 ? C("#666670") : C("#5A5A64"));
                c.Rect(bx, by, bw, 1, C("#34343C"));
                c.Rect(bx, by, 1, 4, C("#5A5A64"));
            }
        }

        // mặt gang của bếp
        c.Rect(1, 12, 30, 5, C("#22222A"));
        c.Rect(1, 12, 30, 1, C("#121216"));
        c.Rect(2, 13, 28, 3, C("#33333C"));
        c.Rect(2, 14, 28, 1, C("#464650"));
        c.Rect(2, 15, 28, 1, C("#5A5A64"));
        for (int x = 4; x < 29; x += 5) c.Set(x, 13, C("#1A1A20"));
        c.Set(3, 14, C("#8A8A96"));
        c.Set(28, 14, C("#8A8A96"));

        // cửa lò: khung gang + lòng tối + than hồng
        Arch(c, 8, 0, 17, 12, C("#141418"));
        Arch(c, 9, 1, 15, 11, C("#3A3A44"));
        Arch(c, 10, 2, 13, 9, C("#120C08"));
        c.Rect(10, 2, 13, 2, C("#3A1410"));
        c.Ellipse(16.5f, 3.4f, 5.6f, 1.7f, Fire3);
        c.Ellipse(16.5f, 3.4f, 3.6f, 1.2f, Fire2);
        c.Set(15, 4, Fire1);
        c.Set(18, 4, Fire1);
        c.Set(17, 5, Fire1);
        FireTongue(c, 12, 4, 4);
        FireTongue(c, 17, 4, 5);
        FireTongue(c, 21, 4, 3);
        c.Set(9, 2, C("#8A8A96"));
        c.Set(23, 2, C("#8A8A96"));
        c.Set(9, 9, C("#8A8A96"));
        c.Set(23, 9, C("#8A8A96"));
    }

    /// <summary>Chồng đĩa: mỗi đĩa có viền mực + vành sáng.</summary>
    static void PlateStack(Canvas c, float cx, int n, float rx, float ry, float y0, float step)
    {
        for (int i = 0; i < n; i++)
        {
            float cy = y0 + i * step;
            c.Ellipse(cx, cy - 0.3f, rx + 0.7f, ry + 0.7f, Ink);
            c.Ellipse(cx, cy, rx, ry, C("#E8DFC8"));
            c.Ellipse(cx, cy + 0.7f, rx - 1.3f, ry - 0.6f, C("#F7F2E4"));
            Arc(c, cx, cy + 0.7f, rx - 1.4f, ry - 0.7f, 30, 145, C("#FFFFFF"));
        }
    }

    /// <summary>Icon 10x10 vẽ tay cho nhãn thùng (không thu nhỏ Food 16px
    /// vì sẽ vỡ nét).</summary>
    static void MiniFood(Canvas c, Ingredient ing, int ox, int oy)
    {
        switch (ing)
        {
            case Ingredient.Meat:
                c.Rect(ox + 1, oy + 1, 8, 7, Ink);
                c.Rect(ox + 2, oy + 2, 6, 5, C("#B03A2E"));
                c.Rect(ox + 2, oy + 5, 6, 2, C("#8E2A20"));
                c.Rect(ox + 3, oy + 4, 3, 2, C("#D8765C"));
                c.Rect(ox, oy + 3, 3, 2, C("#EFE2C0"));
                c.Set(ox, oy + 2, C("#EFE2C0"));
                break;
            case Ingredient.Mushroom:
                c.Rect(ox + 4, oy + 1, 2, 5, Ink);
                c.Rect(ox + 5, oy + 2, 1, 4, C("#EFE2C0"));
                c.Ellipse(ox + 5f, oy + 6f, 4.6f, 2.6f, Ink);
                c.Ellipse(ox + 5f, oy + 6.2f, 3.8f, 2f, C("#8A5A34"));
                c.Ellipse(ox + 5f, oy + 6.4f, 2.8f, 1.3f, C("#A9713D"));
                c.Set(ox + 3, oy + 6, C("#EFE2C0"));
                c.Set(ox + 7, oy + 7, C("#EFE2C0"));
                break;
            case Ingredient.Bread:
                c.Ellipse(ox + 5f, oy + 5f, 5f, 3.4f, Ink);
                c.Ellipse(ox + 5f, oy + 5.2f, 4.2f, 2.7f, C("#C98A48"));
                c.Ellipse(ox + 5f, oy + 5.6f, 3.2f, 1.9f, C("#E0AA68"));
                c.Line(ox + 3, oy + 6, ox + 4, oy + 4, C("#A9713D"));
                c.Line(ox + 5, oy + 6, ox + 6, oy + 4, C("#A9713D"));
                c.Line(ox + 7, oy + 6, ox + 8, oy + 4, C("#A9713D"));
                break;
            case Ingredient.Apple:
                c.Ellipse(ox + 5f, oy + 4.5f, 4.4f, 4f, Ink);
                c.Ellipse(ox + 5f, oy + 4.5f, 3.6f, 3.2f, C("#B03A2E"));
                c.Ellipse(ox + 4.4f, oy + 5.2f, 2f, 1.7f, C("#D0503E"));
                c.Rect(ox + 5, oy + 8, 1, 2, C("#5A3A22"));
                c.Ellipse(ox + 7f, oy + 8.5f, 1.8f, 1f, C("#4E7A3A"));
                break;
        }
    }

    static Canvas Bin(Ingredient ing)
    {
        var c = New(32, 32);

        // thân thùng: 4 ván dọc có vân
        c.Rect(3, 0, 26, 17, C("#3A2210"));
        int[] px = { 3, 9, 15, 21 };
        for (int i = 0; i < 4; i++)
        {
            int x = px[i];
            c.Rect(x + 1, 1, 5, 16, i % 2 == 0 ? C("#6E4527") : C("#5E3B22"));
            c.Rect(x + 1, 1, 1, 16, C("#8A5A34"));
            c.Rect(x, 1, 1, 16, C("#3A2210"));
            c.Set(x + 3, 5 + i, C("#4A2D19"));
            c.Set(x + 2, 10 + (i % 2) * 2, C("#4A2D19"));
        }
        c.Rect(3, 0, 26, 1, C("#2A1808"));

        // miệng thùng: vành sau + lòng tối
        c.Rect(3, 17, 26, 3, C("#8A5A34"));
        c.Rect(3, 19, 26, 1, C("#B07A46"));
        c.Rect(3, 16, 26, 1, C("#3A2210"));
        c.Ellipse(16f, 18.6f, 11.6f, 3.2f, C("#2A1A10"));
        c.Ellipse(16f, 18.6f, 10.4f, 2.5f, C("#140A04"));

        // nguyên liệu đầy miệng, tràn lên trên
        var f = Food(ing, 0);
        c.Blit(f, 5, 12);
        c.Blit(f, 13, 13);
        c.Blit(f, 9, 12);

        // vành trước che chân nguyên liệu
        c.Rect(3, 14, 26, 4, C("#8A5A34"));
        c.Rect(3, 17, 26, 1, C("#B07A46"));
        c.Rect(3, 14, 26, 1, C("#5A3820"));

        // trụ góc
        c.Rect(3, 0, 3, 18, C("#4A2D19"));
        c.Rect(3, 0, 1, 18, C("#8A5A34"));
        c.Rect(26, 0, 3, 18, C("#4A2D19"));
        c.Rect(28, 0, 1, 18, C("#4A2D19"));

        // nhãn gỗ + icon nguyên liệu
        c.Rect(6, 1, 20, 13, Ink);
        c.Rect(7, 2, 18, 11, C("#B08A52"));
        c.Rect(7, 11, 18, 2, C("#C9A46A"));
        c.Rect(7, 2, 18, 1, C("#8E6E42"));
        c.Set(8, 3, C("#7A5C34"));
        c.Set(23, 3, C("#7A5C34"));
        MiniFood(c, ing, 11, 2);

        // đinh tán góc
        c.Set(4, 17, C("#D9B77A"));
        c.Set(27, 17, C("#D9B77A"));

        InkOutline(c);
        return c;
    }

    static Canvas ChoppingBoard()
    {
        var c = New(32, 32);
        StationBase(c, false);

        // thớt dày: mặt trên sáng hơn cạnh trước, viền mực
        c.Rect(4, 22, 24, 8, C("#5A4024"));
        c.Rect(5, 23, 22, 4, C("#7E5C34"));
        c.Rect(5, 27, 22, 3, C("#A98753"));
        c.Rect(5, 29, 22, 1, C("#C9A46A"));
        c.Rect(5, 23, 1, 4, C("#8E6E42"));
        c.Rect(26, 23, 1, 4, C("#5A4024"));
        c.Rect(5, 23, 22, 1, C("#5A4024"));
        c.Rect(7, 25, 9, 1, C("#8E6E42"));
        c.Rect(18, 24, 7, 1, C("#8E6E42"));
        c.Rect(17, 28, 6, 1, C("#8E6E42"));

        // dao chặt: lưỡi to bản + cán gỗ, viền tối
        c.Rect(8, 25, 16, 5, Ink);
        c.Rect(9, 26, 10, 3, C("#C8D0DC"));
        c.Rect(9, 26, 10, 1, C("#EEF2F8"));
        c.Rect(9, 28, 10, 1, C("#8A94A4"));
        c.Set(9, 27, C("#FFFFFF"));
        c.Set(13, 27, Ink);
        c.Set(14, 27, Ink);
        c.Set(18, 26, C("#8A94A4"));
        c.Rect(19, 26, 4, 3, C("#4A2D19"));
        c.Rect(19, 28, 4, 1, C("#8A5A34"));
        c.Set(19, 27, C("#B8C0CC"));
        c.Set(21, 27, C("#D9B77A"));

        // rau thơm + vụn thái
        c.Set(5, 27, GreenD);
        c.Set(6, 28, Green);
        c.Set(6, 29, GreenD);
        c.Set(7, 27, Green);
        c.Set(4, 25, C("#D9B77A"));

        InkOutline(c);
        return c;
    }

    static Canvas StovePan()
    {
        var c = New(32, 32);
        StoveBase(c);

        // tay cầm gang (núp dưới vành chảo)
        c.Rect(1, 21, 8, 3, Ink);
        c.Rect(2, 22, 7, 2, C("#4A4A54"));
        c.Rect(2, 23, 6, 1, C("#8A8A96"));
        c.Set(3, 22, C("#1A1A20"));
        c.Set(6, 23, C("#A8A8B4"));

        // thân chảo
        c.Ellipse(16.5f, 20.5f, 12.5f, 5.2f, C("#1E1E24"));
        c.Ellipse(16.5f, 19.6f, 11f, 3.8f, C("#26262E"));
        Arc(c, 16.5f, 20.5f, 11.8f, 4.6f, 105, 175, C("#3E3E48"));

        // vành chảo + lòng chảo
        c.Ellipse(16.5f, 23f, 13f, 4.6f, C("#0F0C0A"));
        c.Ellipse(16.5f, 23f, 12f, 3.8f, C("#3A3A44"));
        c.Ellipse(16.5f, 23f, 10.6f, 2.9f, C("#101014"));
        c.Ellipse(16.5f, 22.8f, 9.4f, 2.2f, C("#5A3A20"));
        c.Ellipse(16.5f, 23f, 8f, 1.6f, C("#7A4F2E"));
        Arc(c, 16.5f, 23f, 12f, 3.8f, 95, 175, C("#6A6A76"));
        Arc(c, 16.5f, 23f, 11.1f, 3.2f, 108, 162, C("#8A8A96"));

        // thức ăn trong chảo
        c.Rect(12, 23, 3, 2, C("#B03A2E"));
        c.Rect(12, 24, 3, 1, C("#D0503E"));
        c.Rect(17, 23, 4, 2, C("#C98A48"));
        c.Set(21, 24, Green);
        c.Set(22, 23, C("#6E9A4A"));
        c.Set(15, 24, Gold);
        c.Set(19, 23, C("#8E2A20"));

        InkOutline(c);
        return c;
    }

    static Canvas StovePot()
    {
        var c = New(32, 32);
        StoveBase(c);

        // quai nồi hai bên (tai nồi ngang vành, sắt sáng)
        c.Ellipse(4.5f, 26f, 3f, 2.8f, Ink);
        c.Ellipse(4.5f, 26f, 2.2f, 2f, C("#565660"));
        c.Set(2, 27, C("#8A8A96"));
        c.Ellipse(4.5f, 26f, 1.2f, 1.1f, Clear);
        c.Ellipse(27.5f, 26f, 3f, 2.8f, Ink);
        c.Ellipse(27.5f, 26f, 2.2f, 2f, C("#565660"));
        c.Set(29, 27, C("#8A8A96"));
        c.Ellipse(27.5f, 26f, 1.2f, 1.1f, Clear);

        // thân nồi gang: bụng dần sáng về phía trái
        c.Ellipse(16f, 22f, 12.5f, 7.5f, C("#1A1A20"));
        c.Ellipse(15.2f, 22.6f, 11.2f, 6.4f, C("#2A2A33"));
        c.Ellipse(13.8f, 23f, 8.2f, 5f, C("#363640"));
        Arc(c, 16f, 22f, 11.4f, 6.6f, 145, 215, C("#4A4A54"));
        Arc(c, 16f, 22f, 10.6f, 6f, 155, 205, C("#5A5A64"));
        Arc(c, 16f, 22f, 9.6f, 5.3f, 165, 195, C("#7A7A86"));
        Arc(c, 16f, 22f, 11.2f, 6.4f, 290, 342, C("#33333C"));
        Arc(c, 16f, 22f, 10.8f, 6f, 205, 265, C("#101014"));

        // vành nồi + súp
        c.Ellipse(16f, 27f, 12f, 3.8f, C("#0F0C0A"));
        c.Ellipse(16f, 27f, 11f, 3.1f, C("#3A3A44"));
        c.Ellipse(16f, 27f, 9.8f, 2.3f, C("#7A4A26"));
        c.Ellipse(16f, 27.1f, 8.4f, 1.6f, C("#9A5F32"));
        Arc(c, 16f, 27f, 11f, 3.1f, 95, 175, C("#6A6A76"));

        // thức ăn
        c.Set(12, 27, C("#C08A4A"));
        c.Set(13, 28, C("#8E2A20"));
        c.Set(18, 27, Green);
        c.Set(20, 28, C("#C98A48"));
        c.Set(15, 28, C("#B03A2E"));

        InkOutline(c);
        return c;
    }

    static Canvas Oven()
    {
        var c = New(32, 32);
        Color32 mortar = C("#4A3428");
        Color32 brickHi = C("#96735C");
        Color32 brickDk = C("#573E30");
        Color32[] bricks =
        {
            C("#6E5040"), C("#7A5A46"), C("#856450"), C("#745442"), C("#7E5C48")
        };

        // ống khói (vẽ trước, vòm lò che chân)
        c.Rect(23, 16, 6, 14, C("#5A4234"));
        for (int y = 17; y < 29; y += 4) c.Rect(23, y, 6, 1, mortar);
        c.Rect(24, 17, 1, 12, C("#6E5040"));
        c.Rect(28, 17, 1, 12, C("#463226"));
        c.Rect(22, 28, 8, 2, C("#3A2A20"));
        c.Rect(22, 29, 8, 1, C("#6E5040"));
        c.Rect(22, 28, 8, 1, C("#241A14"));

        // thân chữ nhật + vòm gạch
        for (int y = 0; y <= 29; y++)
        {
            for (int x = 1; x <= 30; x++)
            {
                bool inside;
                if (y <= 19) inside = x >= 2 && x <= 29;
                else
                {
                    float dx = (x + 0.5f - 16f) / 14f;
                    float dy = (y + 0.5f - 19f) / 11f;
                    inside = dx * dx + dy * dy <= 1f;
                }
                if (!inside) continue;

                int course = y / 4;
                bool joint = (y % 4 == 0) || ((x + (course % 2) * 4) % 8 == 0);
                if (joint) { c.Set(x, y, mortar); continue; }
                int k = (x * 5 + course * 7) % 11;
                c.Set(x, y, bricks[k < 3 ? 0 : k < 5 ? 1 : k < 7 ? 2 : k < 9 ? 3 : 4]);
            }
        }

        // hắt sáng mép vòm bên trái, tối bên phải
        for (int y = 20; y <= 29; y++)
        {
            for (int x = 2; x <= 29; x++)
                if (c.Get(x, y).a != 0) { c.Set(x, y, brickHi); break; }
            for (int x = 29; x >= 2; x--)
                if (c.Get(x, y).a != 0) { c.Set(x, y, brickDk); break; }
        }
        for (int y = 0; y <= 19; y++)
        {
            c.Set(2, y, brickHi);
            c.Set(29, y, brickDk);
        }

        // miệng lò hình vòm: viền tối -> gạch chịu lửa -> lòng tối
        Arch(c, 5, 2, 22, 16, Ink);
        Arch(c, 6, 2, 20, 15, C("#9A7A60"));
        Arch(c, 7, 3, 18, 13, C("#7A5A46"));
        Arch(c, 8, 3, 16, 12, C("#140C08"));

        // củi + than + lửa
        c.Rect(10, 3, 12, 2, C("#2A1A10"));
        c.Rect(10, 4, 12, 1, C("#5A3A20"));
        c.Set(11, 3, C("#5A3A20"));
        c.Set(20, 3, C("#5A3A20"));
        c.Ellipse(16f, 4.2f, 5.4f, 1.8f, Fire3);
        c.Ellipse(16f, 4.2f, 3.4f, 1.1f, Fire2);
        FireTongue(c, 12, 4, 5);
        FireTongue(c, 16, 5, 7);
        FireTongue(c, 20, 4, 4);
        c.Set(13, 9, Fire1);
        c.Set(17, 11, Fire1);
        c.Set(21, 8, Fire1);
        c.Set(11, 10, Fire2);
        c.Set(23, 9, Fire3);
        c.Set(14, 12, Fire2);
        c.Set(18, 13, Fire1);
        c.Set(12, 11, Fire1);
        c.Set(20, 12, Fire2);
        c.Set(16, 14, Gold);

        // gờ lò trước miệng
        c.Rect(4, 0, 24, 3, C("#8A6A52"));
        c.Rect(4, 2, 24, 1, C("#A88868"));
        c.Rect(4, 0, 24, 1, C("#4A3428"));
        c.Set(6, 1, C("#6E5040"));
        c.Set(24, 1, C("#6E5040"));

        InkOutline(c);
        return c;
    }

    static Canvas PrepTable()
    {
        var c = New(32, 32);
        StationBase(c, false);

        // chồng đĩa lớn + chồng nhỏ
        PlateStack(c, 10.5f, 3, 6.6f, 1.9f, 22.8f, 2.2f);
        PlateStack(c, 24f, 2, 5.2f, 1.6f, 24.2f, 2.1f);

        // khăn đỏ gấp
        c.Rect(3, 19, 9, 4, Ink);
        c.Rect(4, 20, 7, 2, Red);
        c.Rect(4, 21, 7, 1, C("#D0503E"));
        c.Set(5, 20, RedD);
        c.Set(9, 21, RedD);

        // lá thơm
        c.Set(18, 26, GreenD);
        c.Set(19, 27, Green);
        c.Set(20, 26, GreenD);
        c.Set(20, 28, Green);
        c.Set(21, 27, GreenD);

        InkOutline(c);
        return c;
    }

    /// <summary>Thùng rác: thùng gỗ đai sắt, miệng mở, nắp đậy lệch — chỗ vứt đồ cháy cho tiện.</summary>
    static Canvas TrashBin()
    {
        var c = New(32, 32);

        // thân thùng: 4 ván
        c.Rect(6, 0, 20, 17, C("#3A2A1C"));
        int[] sx = { 6, 11, 16, 21 };
        for (int i = 0; i < 4; i++)
        {
            int x = sx[i];
            c.Rect(x, 1, 5, 16, i % 2 == 0 ? C("#5E4430") : C("#6A4C36"));
            c.Rect(x, 1, 1, 16, C("#8A6A48"));
            c.Rect(x + 4, 1, 1, 16, C("#3A2A1C"));
            c.Set(x + 2, 6 + i, C("#543C2A"));
            c.Set(x + 3, 11 + (i % 2), C("#543C2A"));
        }
        c.Rect(6, 0, 20, 1, C("#241A12"));

        // đai sắt
        for (int i = 0; i < 2; i++)
        {
            int y = 4 + i * 7;
            c.Rect(6, y, 20, 3, C("#3E4450"));
            c.Rect(6, y + 2, 20, 1, C("#7A8290"));
            c.Rect(6, y, 20, 1, C("#2A2E38"));
            c.Set(9, y + 1, C("#9AA2B0"));
            c.Set(16, y + 1, C("#9AA2B0"));
            c.Set(22, y + 1, C("#9AA2B0"));
        }

        // miệng thùng mở
        c.Ellipse(16f, 16.5f, 10.8f, 3.6f, C("#3A2A1C"));
        c.Ellipse(16f, 16.5f, 9.9f, 3.1f, C("#8A5A34"));
        c.Ellipse(16f, 16.6f, 9.2f, 2.5f, C("#0E0A06"));
        Arc(c, 16f, 16.6f, 9.2f, 2.5f, 205, 335, C("#1A140E"));
        Arc(c, 16f, 16.5f, 9.9f, 3.1f, 205, 335, C("#B07A46"));

        // rác trong thùng (nửa trái còn hở)
        c.Set(10, 17, C("#B03A2E"));
        c.Set(11, 18, C("#8E2A20"));
        c.Set(12, 17, C("#EFE2C0"));
        c.Set(14, 18, C("#EFE2C0"));
        c.Set(15, 17, C("#D8C8A0"));
        c.Set(9, 18, C("#D8C8A0"));

        // nắp thùng đậy lệch sang phải, nửa trái vẫn hở
        c.Ellipse(22.5f, 19.2f, 5.8f, 3.2f, Ink);
        c.Ellipse(22.5f, 19.4f, 5f, 2.5f, C("#5E4430"));
        c.Ellipse(22.5f, 19.8f, 4.2f, 1.8f, C("#7A5A3E"));
        c.Rect(19, 19, 7, 1, C("#4A3424"));
        c.Rect(24, 19, 1, 3, C("#4A3424"));
        Arc(c, 22.5f, 19.8f, 4.2f, 1.8f, 30, 150, C("#96734C"));
        // quai nắp
        c.Rect(21, 21, 3, 2, Ink);
        c.Rect(21, 22, 3, 1, C("#C9A46A"));
        c.Set(21, 21, C("#D9B77A"));

        InkOutline(c);
        return c;
    }

    // ==================================================================
    //  NỘI THẤT
    // ==================================================================
    /// <summary>
    /// Vết sàn sẫm màu (như dầu mỡ / chỗ kê kho) dưới khu thùng nguyên liệu,
    /// cộng bóng đổ mềm ở chân 4 thùng — để thùng "đặt lên sàn" chứ không phải
    /// dựng trước một tấm ván lớn.
    /// </summary>
    static void PantryFloorStain(Canvas c)
    {
        // vết sàn sẫm màu dạng elip (dither ở rìa) — như chỗ kê kho lâu ngày
        var stain = C("#2E2820");
        const float cx = 144f, cy = 270f, rx = 76f, ry = 46f;
        for (int y = 220; y < 322; y++)
        {
            for (int x = 64; x < 224; x++)
            {
                float dx = (x - cx) / rx;
                float dy = (y - cy) / ry;
                float d = dx * dx + dy * dy;
                if (d >= 1f) continue;

                float w = 0.30f * (1f - d) * (1f - d);
                if (((x + y) & 1) == 0) w *= 0.55f;
                if (w <= 0.008f) continue;
                c.Set(x, y, Lerp(c.Get(x, y), stain, w));
            }
        }

        // bóng chân thùng (hàng sau y 18.2 · hàng trước y 15.2)
        ShadowBlob(c, 120, 291, 16, 5);
        ShadowBlob(c, 168, 291, 16, 5);
        ShadowBlob(c, 120, 243, 16, 5);
        ShadowBlob(c, 168, 243, 16, 5);
    }

    /// <summary>Bóng đổ ellipse mềm (tâm px, bán kính px).</summary>
    static void ShadowBlob(Canvas c, int cx, int cy, int rx, int ry)
    {
        var dark = C("#120C08");
        for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float dx = (x - cx) / (float)rx;
                float dy = (y - cy) / (float)ry;
                float d = dx * dx + dy * dy;
                if (d > 1f) continue;
                c.Set(x, y, Lerp(c.Get(x, y), dark, (1f - d) * 0.45f));
            }
    }

    /// <summary>Bóng tiếp đất mềm bằng alpha thật + dither (dùng cho bàn/ghế).</summary>
    static void GroundShadow(Canvas c, float cx, float cy, float rx, float ry, byte alpha)
    {
        var dark = new Color32(16, 10, 6, 255);
        for (int y = Mathf.FloorToInt(cy - ry); y <= Mathf.CeilToInt(cy + ry); y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx); x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;
                float d = dx * dx + dy * dy;
                if (d >= 1f) continue;

                float f = (1f - d) * (1f - d);
                int a = Mathf.RoundToInt(alpha * f);
                if (((x + y) & 1) == 1) a = Mathf.RoundToInt(a * 0.62f);
                if (a <= 3) continue;
                c.Set(x, y, new Color32(dark.r, dark.g, dark.b, (byte)Mathf.Min(255, a)));
            }
    }

    static Canvas Table()
    {
        var c = New(32, 32);

        // bóng tiếp đất mềm: alpha thật + dither (không phải mảng nâu đặc như trước)
        GroundShadow(c, 16f, 2.2f, 12.5f, 2.2f, 125);

        // chân sau (tối hơn, nằm sau khung)
        TableLeg(c, 8, 0, C("#3A2314"), C("#4A2D19"));
        TableLeg(c, 21, 0, C("#3A2314"), C("#4A2D19"));

        // chân trước
        TableLeg(c, 5, 0, C("#4A2D19"), C("#6E4527"));
        TableLeg(c, 24, 0, C("#4A2D19"), C("#6E4527"));

        // thanh giằng
        c.Rect(9, 2, 14, 2, C("#3A2314"));
        c.Rect(9, 3, 14, 1, C("#6E4527"));

        // váy bàn (apron) — phần dày lộ ra dưới mặt bàn
        c.Ellipse(16f, 6.4f, 10.6f, 1.9f, Ink);
        c.Ellipse(16f, 6.5f, 9.9f, 1.5f, C("#4A2D19"));

        // mặt bàn: viền ink -> gờ gỗ -> mặt sáng dần
        c.Ellipse(16f, 17f, 15f, 10.2f, Ink);
        c.Ellipse(16f, 17f, 14.2f, 9.5f, C("#4A2D19"));
        c.Ellipse(16f, 17.3f, 13.2f, 8.6f, C("#6E4527"));
        c.Ellipse(16.4f, 17.8f, 11.6f, 7.2f, C("#8A5A34"));
        c.Ellipse(16.8f, 18.2f, 9.4f, 5.6f, C("#A9713D"));

        // vân gỗ
        c.Line(7, 15, 25, 15, C("#7A4A28"));
        c.Line(9, 19, 23, 19, C("#7A4A28"));
        c.Line(11, 22, 21, 22, C("#8A5A34"));

        // đĩa chính + thức ăn
        c.Ellipse(14f, 18f, 3.8f, 2.5f, Ink);
        c.Ellipse(14f, 18.2f, 3.2f, 2.0f, C("#EFEAD8"));
        c.Ellipse(14f, 18.3f, 1.9f, 1.0f, C("#D8D2C0"));
        c.Set(13, 18, Fire3);
        c.Set(15, 19, Fire1);

        // nến
        c.Rect(16, 22, 2, 4, C("#D8D2C0"));
        c.Rect(16, 22, 1, 4, C("#EFEAD8"));
        c.Set(16, 26, Fire1);
        c.Set(17, 26, Fire2);

        // cốc + đĩa phụ
        c.Rect(22, 18, 3, 3, MetalD);
        c.Rect(22, 18, 3, 1, Metal);
        c.Set(25, 19, MetalD);
        c.Ellipse(10f, 21f, 2.2f, 1.4f, Ink);
        c.Ellipse(10f, 21.2f, 1.7f, 1.0f, C("#D8D2C0"));

        return c;
    }

    static void TableLeg(Canvas c, int x, int y, Color32 dark, Color32 light)
    {
        c.Rect(x, y, 4, 7, dark);
        c.Rect(x + 1, y, 2, 6, light);
        c.Rect(x + 1, y, 1, 5, C("#8A5A34"));
    }

    static Canvas Chair()
    {
        var c = New(16, 16);

        GroundShadow(c, 8f, 1.2f, 6.2f, 1.4f, 105);

        // chân
        c.Rect(3, 0, 2, 5, Ink);
        c.Rect(11, 0, 2, 5, Ink);
        c.Rect(4, 1, 1, 4, C("#4A2D19"));
        c.Rect(12, 1, 1, 4, C("#4A2D19"));

        // mặt ghế
        c.Rect(2, 4, 12, 6, Ink);
        c.Rect(3, 5, 10, 4, C("#8A5A34"));
        c.Rect(3, 5, 10, 1, C("#B07A46"));
        c.Rect(3, 8, 10, 1, C("#4A2D19"));

        // lưng ghế
        c.Rect(3, 9, 10, 5, Ink);
        c.Rect(4, 10, 8, 3, C("#6E4527"));
        c.Rect(4, 10, 8, 1, C("#8A5A34"));
        c.Rect(5, 11, 1, 2, C("#4A2D19"));
        c.Rect(10, 11, 1, 2, C("#4A2D19"));

        return c;
    }

    static Canvas Door()
    {
        var c = New(16, 24);

        c.Rect(1, 0, 14, 22, C("#5A3A20"));
        c.Rect(2, 1, 12, 20, C("#7A4F2E"));
        c.Rect(2, 1, 12, 1, C("#A9713D"));

        for (int y = 4; y < 21; y += 5)
            c.Rect(2, y, 12, 1, C("#5A3A20"));

        c.Rect(2, 7, 12, 2, C("#3A3A42"));
        c.Rect(2, 15, 12, 2, C("#3A3A42"));

        c.Rect(10, 10, 2, 2, Gold);

        c.Rect(0, 0, 16, 2, C("#3A3A42"));
        return c;
    }

    static Canvas Barrel()
    {
        var c = New(16, 16);
        c.Rect(3, 1, 10, 14, C("#6E4527"));
        c.Rect(3, 1, 2, 14, C("#8A5A34"));
        c.Rect(11, 1, 2, 14, C("#4A2D19"));
        c.Rect(2, 3, 12, 1, C("#6C7280"));
        c.Rect(2, 8, 12, 1, C("#6C7280"));
        c.Rect(2, 13, 12, 1, C("#6C7280"));
        c.Ellipse(8f, 14f, 5f, 1.8f, C("#8A5A34"));
        c.Ellipse(8f, 15f, 4f, 1.2f, C("#3A2414"));
        return c;
    }

    static Canvas Crate16()
    {
        var c = New(16, 16);
        c.Rect(2, 1, 12, 13, C("#7A4F2E"));
        c.Rect(2, 1, 12, 2, C("#A9713D"));
        c.Rect(2, 6, 12, 1, C("#5A3A20"));
        c.Rect(7, 1, 2, 14, C("#A9713D"));
        c.Rect(2, 1, 2, 14, C("#5A3A20"));
        c.Rect(12, 1, 2, 14, C("#5A3A20"));
        c.Rect(2, 12, 12, 2, C("#5A3A20"));
        return c;
    }

    static Canvas Fireplace()
    {
        var c = New(32, 32);

        // ống khói / đá
        c.Rect(2, 0, 28, 28, C("#5A5A64"));
        c.Rect(2, 0, 28, 3, C("#34343C"));
        for (int y = 4; y < 28; y += 5) c.Rect(2, y, 28, 1, C("#3A3A42"));
        for (int x = 7; x < 30; x += 7) c.Rect(x, 4, 1, 24, C("#3A3A42"));

        // miệng lò
        c.Rect(7, 4, 18, 16, C("#1A1010"));
        c.Ellipse(16f, 6f, 9f, 7f, C("#1A1010"));

        c.Ellipse(16f, 4f, 8f, 4.5f, Fire3);
        c.Ellipse(16f, 4.5f, 6f, 3.5f, Fire2);
        c.Ellipse(16f, 5f, 3.5f, 2.4f, Fire1);

        // vành
        c.Rect(5, 20, 22, 3, C("#82828E"));
        c.Rect(9, 23, 14, 3, C("#4A4A54"));

        // củi
        c.Rect(10, 2, 12, 2, C("#4A2D19"));
        return c;
    }

    static Canvas Shelf()
    {
        var c = New(32, 32);

        c.Rect(1, 0, 30, 30, C("#5A3A20"));
        c.Rect(3, 2, 26, 26, C("#3A2414"));

        for (int s = 0; s < 3; s++)
        {
            int y = 4 + s * 9;
            c.Rect(2, y, 28, 2, C("#8A5A34"));

            // chai lọ
            for (int i = 0; i < 4; i++)
            {
                int x = 5 + i * 6;
                Color32 col = i % 2 == 0 ? C("#4E7A3A") : C("#B03A2E");
                c.Rect(x, y + 2, 3, 5, col);
                c.Rect(x + 1, y + 7, 1, 1, C("#D8D2C0"));
                c.Rect(x, y + 5, 3, 1, Shade(col, 1.3f));
            }
        }

        c.Rect(1, 0, 2, 30, C("#7A4F2E"));
        c.Rect(29, 0, 2, 30, C("#4A2D19"));
        return c;
    }

    static Canvas Rug()
    {
        var c = New(160, 48);

        c.Rect(0, 0, 160, 48, C("#6E241E"));
        c.Rect(0, 0, 160, 3, C("#B07A2E"));
        c.Rect(0, 45, 160, 3, C("#B07A2E"));
        c.Rect(0, 0, 3, 48, C("#B07A2E"));
        c.Rect(157, 0, 3, 48, C("#B07A2E"));
        c.Rect(6, 6, 148, 36, C("#7E2A22"));

        // hoa văn trám
        for (int i = 0; i < 8; i++)
        {
            int x = 14 + i * 19;
            c.Line(x, 12, x + 6, 24, C("#9A3A2E"));
            c.Line(x + 6, 24, x, 36, C("#9A3A2E"));
            c.Line(x, 12, x - 6, 24, C("#9A3A2E"));
            c.Line(x - 6, 24, x, 36, C("#9A3A2E"));
            c.Set(x, 24, C("#C9963C"));
        }

        return c;
    }

    static Canvas Plant()
    {
        var c = New(16, 24);

        // chậu
        c.Rect(5, 0, 6, 6, C("#8A5A34"));
        c.Rect(4, 5, 8, 2, C("#A9713D"));
        c.Rect(6, 0, 4, 1, C("#4A2D19"));

        // lá
        c.Line(8, 6, 8, 18, C("#3E6A2E"), 1);
        c.Ellipse(5f, 14f, 3.5f, 2f, C("#4E7A3A"));
        c.Ellipse(11f, 16f, 3.5f, 2f, C("#4E7A3A"));
        c.Ellipse(5f, 19f, 3f, 1.8f, C("#5E8A46"));
        c.Ellipse(11f, 11f, 3f, 1.8f, C("#5E8A46"));
        c.Ellipse(8f, 21f, 2.5f, 1.6f, C("#6E9A4A"));
        c.Set(8, 23, C("#6E9A4A"));
        return c;
    }

    static Canvas Torch()
    {
        var c = New(16, 16);

        // giá treo
        c.Rect(7, 0, 2, 8, C("#4A4A54"));
        c.Rect(5, 7, 6, 2, C("#6C7280"));
        c.Rect(6, 8, 4, 2, C("#3A3A42"));

        // lửa
        c.Ellipse(8f, 12f, 3.2f, 3.4f, Fire3);
        c.Ellipse(8f, 12.5f, 2.2f, 2.6f, Fire2);
        c.Ellipse(8f, 13f, 1.2f, 1.6f, Fire1);
        return c;
    }

    // ==================================================================
    //  NHÂN VẬT (16 x 24, pivot đáy giữa)
    static void Legs(Canvas c, Color32 pants)
    {
        c.Rect(4, 0, 3, 5, Shade(pants, 0.85f));
        c.Rect(9, 0, 3, 5, pants);
        c.Rect(4, 0, 3, 2, C("#241A12"));
        c.Rect(9, 0, 3, 2, C("#241A12"));
    }

    static void Body(Canvas c, Color32 top, Color32 skin, bool arms = true)
    {
        c.Rect(3, 5, 10, 9, top);
        c.Rect(3, 12, 10, 2, Shade(top, 1.18f));
        c.Rect(3, 5, 10, 1, Shade(top, 0.75f));

        if (arms)
        {
            c.Rect(2, 6, 2, 6, Shade(top, 0.9f));
            c.Rect(12, 6, 2, 6, Shade(top, 0.9f));
            c.Rect(2, 5, 2, 2, skin);
            c.Rect(12, 5, 2, 2, skin);
        }
    }

    static void Face(Canvas c, Color32 skin, Color32 hair)
    {
        c.Rect(4, 14, 8, 6, skin);
        c.Rect(3, 15, 10, 4, skin);
        c.Rect(6, 17, 1, 1, Ink);
        c.Rect(9, 17, 1, 1, Ink);
        c.Rect(7, 15, 2, 1, Shade(skin, 0.8f));
        c.Rect(3, 19, 10, 1, hair);
    }

    static Canvas Chef(bool front, bool side)
    {
        var c = New(16, 24);
        var apron = C("#EFE2C0");
        var pants = C("#4A3524");

        Legs(c, pants);
        Body(c, apron, Skin);

        if (side)
        {
            c.Rect(4, 14, 8, 6, Skin);
            c.Rect(10, 16, 1, 1, Ink);
            c.Rect(6, 19, 6, 1, C("#6E4527"));
            c.Rect(4, 5, 8, 9, apron);
            c.Rect(4, 12, 8, 2, Shade(apron, 1.15f));
            c.Rect(11, 6, 2, 6, Shade(apron, 0.9f));
            c.Rect(11, 5, 2, 2, Skin);
        }
        else if (front)
        {
            Face(c, Skin, C("#6E4527"));
            c.Rect(7, 13, 3, 1, C("#8A4A2E")); // ria
            c.Rect(4, 8, 8, 5, apron);
            c.Rect(4, 9, 8, 1, C("#B03A2E"));  // đai
        }
        else
        {
            c.Rect(4, 14, 8, 6, Skin);
            c.Rect(3, 15, 10, 4, Skin);
            c.Rect(3, 19, 10, 1, C("#6E4527"));
            c.Rect(4, 9, 8, 5, apron);
            c.Rect(4, 9, 8, 1, C("#B03A2E"));
        }

        // mũ đầu bếp
        c.Rect(3, 20, 10, 2, White);
        c.Ellipse(8f, 22.5f, 6f, 2.4f, White);
        c.Rect(4, 20, 8, 1, C("#D8D2C0"));

        return c;
    }

    static void Helmet(Canvas c)
    {
        c.Rect(3, 15, 10, 7, Metal);
        c.Rect(3, 15, 10, 1, C("#DDE0E8"));
        c.Rect(3, 19, 10, 1, C("#2A2A32"));   // khe mắt
        c.Rect(4, 16, 8, 3, C("#8C93A0"));
        c.Rect(4, 14, 8, 2, MetalD);
        c.Rect(7, 22, 2, 2, Red);              // chùm lông
        c.Set(7, 23, C("#D0503E"));
    }

    static Canvas Knight()
    {
        var c = New(16, 24);
        Legs(c, C("#4A4A52"));
        Body(c, C("#3B5BA5"), Skin);
        Face(c, Skin, C("#6E4527"));
        c.Rect(4, 14, 8, 6, Skin);
        Helmet(c);
        c.Rect(4, 8, 8, 4, C("#3B5BA5"));
        c.Rect(7, 8, 2, 6, C("#DDE0E8"));
        return c;
    }

    static Canvas Mage()
    {
        var c = New(16, 24);
        Legs(c, C("#4A3A6A"));
        Body(c, C("#6A4A9A"), Skin);
        Face(c, Skin, C("#D8D2C0"));
        c.Rect(4, 12, 8, 3, C("#E8E4D8"));   // râu
        c.Rect(3, 19, 10, 2, C("#6A4A9A"));  // vành mũ
        c.Rect(5, 21, 6, 1, C("#6A4A9A"));
        c.Rect(6, 22, 4, 1, C("#6A4A9A"));
        c.Rect(7, 23, 2, 1, C("#8A6ABA"));
        c.Set(9, 17, Gold);
        return c;
    }

    static Canvas Archer()
    {
        var c = New(16, 24);
        Legs(c, C("#3A4A2A"));
        Body(c, C("#4E7A3A"), Skin);
        Face(c, Skin, C("#6E4527"));
        c.Rect(3, 18, 10, 3, C("#3A5A2A"));   // mũ trùm
        c.Rect(2, 16, 2, 6, C("#3A5A2A"));
        c.Rect(12, 16, 2, 6, C("#3A5A2A"));
        c.Rect(3, 21, 10, 1, C("#4E7A3A"));
        c.Rect(11, 6, 2, 8, C("#8A5A34"));    // bao tên
        c.Set(12, 14, C("#D8D2C0"));
        return c;
    }

    static Canvas Dwarf()
    {
        var c = New(16, 24);
        Legs(c, C("#5A3A22"));
        Body(c, C("#8A5A34"), Skin);
        Face(c, Skin, C("#6E4527"));
        c.Rect(4, 11, 8, 5, C("#8A5A34"));    // râu
        c.Rect(5, 10, 6, 2, C("#9A6A44"));
        c.Rect(6, 15, 4, 1, C("#3A2414"));
        c.Rect(3, 19, 10, 3, C("#B03A2E"));   // mũ
        c.Rect(10, 21, 4, 1, C("#B03A2E"));
        return c;
    }

    // ==================================================================
    //  ĐỒ ĂN
    // ==================================================================
    /// <summary>state: 0 = sống, 1 = đã thái, 2 = đã nấu.</summary>
    static Canvas Food(Ingredient ing, int state)
    {
        var c = New(16, 16);
        switch (ing)
        {
            case Ingredient.Meat: MeatIcon(c, state); break;
            case Ingredient.Mushroom: MushroomIcon(c, state); break;
            case Ingredient.Bread: BreadIcon(c, state); break;
            case Ingredient.Apple: AppleIcon(c, state); break;
        }
        return c;
    }

    static void MeatIcon(Canvas c, int state)
    {
        if (state == 0)
        {
            c.Ellipse(9f, 8f, 5.5f, 4.5f, C("#B03A2E"));
            c.Ellipse(9f, 8.5f, 4.2f, 3.3f, C("#C4553F"));
            c.Ellipse(9f, 9f, 2.6f, 1.8f, C("#D8765C"));
            c.Rect(2, 7, 4, 2, C("#EFE2C0"));
            c.Rect(2, 6, 1, 4, C("#EFE2C0"));
            c.Rect(3, 9, 3, 1, C("#D8C8A0"));
            c.Set(10, 6, C("#E8A48C"));
        }
        else if (state == 1)
        {
            c.Rect(3, 4, 4, 4, C("#B03A2E"));
            c.Rect(3, 4, 4, 1, C("#C4553F"));
            c.Rect(8, 7, 4, 4, C("#C4553F"));
            c.Rect(5, 9, 4, 3, C("#9A2E24"));
            c.Rect(9, 3, 3, 3, C("#B03A2E"));
        }
        else
        {
            c.Ellipse(8f, 8f, 5.5f, 4.2f, C("#7A3A22"));
            c.Ellipse(8f, 8.5f, 4.2f, 3.2f, C("#94502E"));
            c.Line(4, 9, 12, 9, C("#5A2A18"));
            c.Line(5, 6, 11, 6, C("#5A2A18"));
            c.Set(6, 11, C("#C8C8C8"));
            c.Set(10, 12, C("#A0A0A0"));
        }
    }

    static void MushroomIcon(Canvas c, int state)
    {
        Color32 cap = state == 2 ? C("#6A4022") : C("#8A5A34");
        Color32 capHi = state == 2 ? C("#8A5A34") : C("#A9713D");

        if (state == 1)
        {
            c.Rect(3, 4, 3, 5, C("#EFE2C0"));
            c.Rect(7, 4, 3, 6, C("#D8C8A0"));
            c.Rect(11, 3, 3, 5, C("#EFE2C0"));
            c.Rect(3, 9, 3, 2, cap);
            c.Rect(7, 10, 3, 2, cap);
            c.Rect(11, 8, 3, 2, cap);
        }
        else
        {
            c.Rect(7, 2, 3, 6, C("#EFE2C0"));
            c.Rect(7, 2, 1, 6, C("#D8C8A0"));
            c.Ellipse(8f, 10f, 6f, 4.2f, cap);
            c.Ellipse(8f, 10.5f, 4.6f, 3f, capHi);
            c.Set(5, 11, C("#EFE2C0"));
            c.Set(10, 12, C("#EFE2C0"));
            c.Set(8, 8, C("#EFE2C0"));
            if (state == 2) c.Set(11, 13, C("#C8C8C8"));
        }
    }

    static void BreadIcon(Canvas c, int state)
    {
        Color32 crust = state == 2 ? C("#8A5A2A") : C("#C98A48");
        Color32 crustHi = state == 2 ? C("#A9713D") : C("#E0AA68");

        if (state == 1)
        {
            c.Rect(2, 5, 5, 6, C("#C98A48"));
            c.Rect(8, 5, 5, 6, C("#E0AA68"));
            c.Rect(2, 5, 5, 1, C("#E0AA68"));
        }
        else
        {
            c.Ellipse(8f, 8f, 6f, 4.5f, crust);
            c.Ellipse(8f, 8.5f, 4.6f, 3.2f, crustHi);
            for (int i = 0; i < 3; i++)
                c.Line(5 + i * 3, 11, 7 + i * 3, 6, state == 2 ? C("#5A3A18") : C("#A9713D"));
            if (state == 2) { c.Set(6, 12, C("#C8C8C8")); c.Set(9, 13, C("#A0A0A0")); }
        }
    }

    static void AppleIcon(Canvas c, int state)
    {
        Color32 body = state == 2 ? C("#9A4A28") : C("#B03A2E");
        Color32 hi = state == 2 ? C("#B0603A") : C("#D0503E");

        if (state == 1)
        {
            c.Ellipse(5f, 7f, 3f, 4f, body);
            c.Ellipse(11f, 8f, 3f, 3.5f, body);
            c.Set(5, 9, hi);
        }
        else
        {
            c.Ellipse(8f, 7f, 5f, 5f, body);
            c.Ellipse(7f, 8f, 3f, 3f, hi);
            c.Rect(8, 12, 1, 2, C("#5A3A22"));
            c.Ellipse(10f, 12.5f, 2.2f, 1.2f, C("#4E7A3A"));
            if (state == 2) { c.Set(6, 11, Gold); c.Set(9, 10, Gold); }
        }
    }

    static Canvas Burnt()
    {
        var c = New(16, 16);
        c.Ellipse(8f, 6f, 5.5f, 3.5f, C("#2A2A2A"));
        c.Ellipse(8f, 7f, 4.5f, 2.6f, C("#1A1A1A"));
        c.Set(6, 8, C("#3A3A3A"));
        c.Set(10, 7, C("#444444"));
        c.Set(7, 11, C("#6A6A6A"));
        c.Set(10, 12, C("#555555"));
        return c;
    }

    static Canvas PlateDish(Canvas food, string garnishHex)
    {
        var c = New(16, 16);

        // đĩa
        c.Ellipse(8f, 4f, 7f, 2.8f, C("#C8C2B0"));
        c.Ellipse(8f, 4.6f, 6.4f, 2.2f, C("#EFEAD8"));
        c.Ellipse(8f, 4.8f, 4.6f, 1.4f, C("#DCD6C4"));

        // món
        c.Blit(food, 0, 4);

        // trang trí
        var g = C(garnishHex);
        c.Set(3, 7, g);
        c.Set(2, 8, g);
        c.Set(13, 5, g);
        c.Set(12, 4, g);

        return c;
    }

    static Canvas Soup(bool stew)
    {
        var c = New(16, 16);

        // tô
        c.Ellipse(8f, 6f, 7f, 4.4f, C("#3A3A42"));
        c.Ellipse(8f, 7f, 6.4f, 3.8f, C("#24242A"));
        c.Ellipse(8f, 9.5f, 6.2f, 2.6f, C("#4A4A54"));
        c.Ellipse(8f, 10f, 5.4f, 2f, C("#5A5A64"));

        // nước súp
        c.Ellipse(8f, 10f, 4.8f, 1.6f, stew ? C("#8A4A26") : C("#B08A52"));
        c.Ellipse(8f, 10.2f, 3.6f, 1.1f, stew ? C("#A0603A") : C("#C8A06A"));

        // nguyên liệu
        if (stew)
        {
            c.Set(6, 10, C("#B03A2E"));
            c.Set(9, 11, C("#8A4A26"));
            c.Set(7, 11, C("#4E7A3A"));
        }
        else
        {
            c.Set(6, 10, C("#8A5A34"));
            c.Set(9, 10, C("#EFE2C0"));
            c.Set(7, 11, C("#4E7A3A"));
        }

        // hơi
        c.Set(5, 13, C("#C8C8C8"));
        c.Set(8, 14, C("#A0A0A0"));
        c.Set(11, 13, C("#C8C8C8"));

        return c;
    }

    // ==================================================================
    //  ART TỪ PACK NGOÀI (FreePixelFood 16x16, Pixel Mart 32x32)
    // ==================================================================
    /// <summary>Đọc PNG trong Assets/, cắt viền trong suốt, thu/phóng nearest cho vừa ô size×size.</summary>
    static Canvas LoadPng(string assetPath, int size, int margin = 1)
    {
        var full = Path.Combine(Application.dataPath, assetPath);
        if (!File.Exists(full))
        {
            Debug.LogWarning("[GameArt] Không thấy file pack: " + full);
            return null;
        }

        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(full));
        int w = tex.width, h = tex.height;
        var px = tex.GetPixels32();
        Object.DestroyImmediate(tex);

        int x0 = w, y0 = h, x1 = -1, y1 = -1;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (px[y * w + x].a <= 8) continue;
                if (x < x0) x0 = x;
                if (x > x1) x1 = x;
                if (y < y0) y0 = y;
                if (y > y1) y1 = y;
            }
        if (x1 < 0) return null;

        int cw = x1 - x0 + 1, ch = y1 - y0 + 1;
        int inner = Mathf.Max(1, size - margin * 2);
        float sc = Mathf.Min(inner / (float)cw, inner / (float)ch);
        int dw = Mathf.Max(1, Mathf.RoundToInt(cw * sc));
        int dh = Mathf.Max(1, Mathf.RoundToInt(ch * sc));

        var c = New(size, size);
        int ox = (size - dw) / 2, oy = (size - dh) / 2;
        for (int y = 0; y < dh; y++)
            for (int x = 0; x < dw; x++)
            {
                int sx = x0 + Mathf.Min(cw - 1, Mathf.FloorToInt((x + 0.5f) * cw / dw));
                int sy = y0 + Mathf.Min(ch - 1, Mathf.FloorToInt((y + 0.5f) * ch / dh));
                var col = px[sy * w + sx];
                if (col.a > 8) c.Set(ox + x, oy + y, col);
            }
        return c;
    }

    static Canvas Scale(Canvas src, int w, int h)
    {
        var c = New(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = src.Get(src.W * x / w, src.H * y / h);
                if (p.a > 0) c.Set(x, y, p);
            }
        return c;
    }

    static Canvas Tint(Canvas src, Color32 mult)
    {
        var c = New(src.W, src.H);
        for (int i = 0; i < src.P.Length; i++)
        {
            var p = src.P[i];
            if (p.a == 0) continue;
            c.P[i] = new Color32(
                (byte)(p.r * mult.r / 255),
                (byte)(p.g * mult.g / 255),
                (byte)(p.b * mult.b / 255),
                p.a);
        }
        return c;
    }

    /// <summary>Nấm đã thái: 2 miếng + 1 miếng nhỏ, mặt cắt sáng.</summary>
    static Canvas SlicedPair(Canvas src)
    {
        var c = New(16, 16);
        var piece = Scale(src, 8, 8);
        c.Blit(piece, 0, 2);
        c.Blit(piece, 8, 2);
        c.Blit(Scale(src, 6, 6), 5, 9);
        for (int i = 0; i < 8; i++)
        {
            c.Set(1 + i, 2, C("#EFE2C0"));
            c.Set(9 + i, 2, C("#EFE2C0"));
        }
        return c;
    }

    static Canvas PlateDish2(Canvas food, string garnishHex)
    {
        var c = New(16, 16);
        c.Ellipse(8f, 4f, 7f, 2.8f, C("#C8C2B0"));
        c.Ellipse(8f, 4.6f, 6.4f, 2.2f, C("#EFEAD8"));
        c.Ellipse(8f, 4.8f, 4.6f, 1.4f, C("#DCD6C4"));

        c.Blit(food, (16 - food.W) / 2, 3);

        var g = C(garnishHex);
        c.Set(3, 7, g);
        c.Set(2, 8, g);
        c.Set(13, 5, g);
        c.Set(12, 4, g);
        return c;
    }

    /// <summary>Ghi đè icon nguyên liệu / món ăn bằng art của pack FreePixelFood (16x16).</summary>
    static void ApplyFoodPack()
    {
        const string fp = "Art/Free/FreePixelFood/";

        var steak = LoadPng(fp + "Steak.png", 16);
        var bacon = LoadPng(fp + "Bacon.png", 16);
        var ribs = LoadPng(fp + "Ribs.png", 16);
        var bread = LoadPng(fp + "Bread.png", 16);
        var roll = LoadPng(fp + "Roll.png", 16);
        var apple = LoadPng(fp + "Apple.png", 16);
        var pie = LoadPng(fp + "PieApple.png", 16);

        if (steak == null)
        {
            Debug.LogWarning("[GameArt] Không có pack FreePixelFood — giữ art tự sinh.");
            return;
        }

        // --- nguyên liệu (nấm giữ art tự sinh: pack không có nấm 16x16) ---
        Save("food_meat_raw", steak);
        if (bacon != null) Save("food_meat_chop", bacon);
        if (ribs != null) Save("food_meat_cook", ribs);

        if (bread != null)
        {
            Save("food_bread_raw", bread);
            Save("food_bread_chop", bread);
        }
        if (roll != null) Save("food_bread_cook", roll);

        if (apple != null)
        {
            Save("food_apple_raw", apple);
            Save("food_apple_chop", apple);
        }
        if (pie != null) Save("food_apple_cook", pie);

        // --- món ăn (đĩa trắng + món) ---
        if (ribs != null) Save("dish_grilled_meat", PlateDish2(Scale(ribs, 11, 11), "#6E4527"));
        if (roll != null) Save("dish_toast", PlateDish2(Scale(roll, 10, 10), "#E8B13C"));
        if (pie != null) Save("dish_baked_apple", PlateDish2(Scale(pie, 11, 11), "#E8B13C"));

        Debug.Log("[GameArt] Đã áp art pack FreePixelFood cho nguyên liệu / món ăn.");
    }

    // ==================================================================
    //  NHÂN VẬT MINIFOLKS (ô 32x32: hàng 0 = idle, hàng 1 = walk)
    // ==================================================================
    /// <summary>Cắt frame animation cho đầu bếp + 4 loại khách từ pack Minifolks.</summary>
    static void ApplyVillagerPack()
    {
        // xoá frame cũ để không sót frame lệch số lượng / kích thước
        foreach (var f in Directory.GetFiles(Folder, "*.png"))
        {
            var n = Path.GetFileNameWithoutExtension(f);
            bool anim = n.StartsWith("chef_idle_") || n.StartsWith("chef_walk_") ||
                        (n.StartsWith("customer_") && (n.Contains("_idle_") || n.Contains("_walk_")));
            if (!anim) continue;
            File.Delete(f);
            if (File.Exists(f + ".meta")) File.Delete(f + ".meta");
        }

        const string mp = "Art/Free/Minifolks/";
        // Hàng 1 = đi bộ; hàng 2 của các sheet này là động tác chặt/cầm đồ,
        // nên tuyệt đối không dùng làm walk (nhân vật sẽ vung rìu khi đi).
        SaveCharacter("chef", mp + "MiniWorker.png", 1);
        SaveCharacter("customer_knight", mp + "MiniLumberjack.png", 1);
        SaveCharacter("customer_mage", mp + "MiniSuspiciousMerchantB.png", 1);
        SaveCharacter("customer_archer", mp + "MiniHunter.png", 1);
        SaveCharacter("customer_dwarf", mp + "MiniMiner.png", 1);
    }

    /// <summary>Chỉ cắt lại frame nhân vật (dùng khi tinh chỉnh nhanh).</summary>
    public static void GenerateVillagersOnly()
    {
        Directory.CreateDirectory(Folder);
        ApplyVillagerPack();
        AssetDatabase.Refresh();
        ApplyImportSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[GameArt] Đã cắt lại frame nhân vật Minifolks");
    }

    static void SaveCharacter(string key, string sheetPath, int walkRow = 1)
    {
        var sheet = LoadPngFull(sheetPath);
        if (sheet == null) return;

        var idle = SliceRow(sheet, 0, 4);
        var walk = SliceRow(sheet, walkRow, 8);
        if (idle.Length == 0 || walk.Length == 0)
        {
            Debug.LogWarning("[GameArt] Sheet thiếu frame idle/walk: " + sheetPath);
            return;
        }

        // --- khung cắt chung cho mọi frame ---
        // Tâm khung = tâm bàn chân (trung bình x của 3 hàng pixel thấp nhất) để khi
        // lật flipX nhân vật không bị giật ngang; đáy khung = hàng pixel thấp nhất
        // để chân luôn chạm đất.
        var frames = new List<Canvas>(idle);
        frames.AddRange(walk);

        int maxH = 0, bottom = -1;
        int minX = 999, maxX = -1;
        float sumCx = 0f;
        int counted = 0;

        foreach (var f in frames)
        {
            int fx0 = 999, fy0 = 999, fx1 = -1, fy1 = -1;
            Include(f, ref fx0, ref fy0, ref fx1, ref fy1);
            if (fx1 < 0) continue;

            maxH = Mathf.Max(maxH, fy1 - fy0 + 1);
            bottom = Mathf.Max(bottom, fy1);
            minX = Mathf.Min(minX, fx0);
            maxX = Mathf.Max(maxX, fx1);

            float sx = 0f;
            int n = 0;
            for (int y = Mathf.Max(fy0, fy1 - 2); y <= fy1; y++)
                for (int x = fx0; x <= fx1; x++)
                    if (f.Get(x, y).a > 8) { sx += x; n++; }
            if (n > 0) { sumCx += sx / n; counted++; }
        }

        float anchorX = counted > 0 ? sumCx / counted : 16f;
        float reach = Mathf.Max(anchorX - minX, maxX - anchorX);
        int cw = Mathf.CeilToInt(reach) * 2 + 1;      // đối xứng quanh tâm bàn chân
        int ch = Mathf.Max(maxH + 1, 12);
        int x0 = Mathf.RoundToInt(anchorX - cw * 0.5f);
        int y0 = bottom - ch + 1;

        for (int i = 0; i < idle.Length; i++)
            Save(key + "_idle_" + i, Big(CropPixels(idle[i], x0, y0, cw, ch)));
        for (int i = 0; i < walk.Length; i++)
            Save(key + "_walk_" + i, Big(CropPixels(walk[i], x0, y0, cw, ch)));

        Debug.Log($"[GameArt] {key}: {idle.Length} idle + {walk.Length} walk ({cw}x{ch})");
    }

    /// <summary>Phóng 2x (nearest) để nhân vật cao ~26px, khớp tỉ lệ tile 16px.</summary>
    static Canvas Big(Canvas c) => Scale(c, c.W * 2, c.H * 2);

    /// <summary>Cắt 1 hàng của sheet thành các ô 32x32 (dừng ở ô trống đầu tiên).</summary>
    static Canvas[] SliceRow(Canvas sheet, int row, int maxFrames)
    {
        int cols = sheet.W / 32;
        int yBase = sheet.H - (row + 1) * 32;   // ảnh: hàng 0 ở trên cùng
        var list = new List<Canvas>();

        for (int col = 0; col < cols && list.Count < maxFrames; col++)
        {
            var f = New(32, 32);
            bool any = false;
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    var p = sheet.Get(col * 32 + x, yBase + y);
                    if (p.a <= 8) continue;
                    f.Set(x, y, p);
                    any = true;
                }
            if (!any) break;
            list.Add(f);
        }
        return list.ToArray();
    }

    static void Include(Canvas f, ref int x0, ref int y0, ref int x1, ref int y1)
    {
        for (int y = 0; y < f.H; y++)
            for (int x = 0; x < f.W; x++)
            {
                if (f.Get(x, y).a <= 8) continue;
                if (x < x0) x0 = x;
                if (y < y0) y0 = y;
                if (x > x1) x1 = x;
                if (y > y1) y1 = y;
            }
    }

    static Canvas CropPixels(Canvas src, int x0, int y0, int w, int h)
    {
        var c = New(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                c.Set(x, y, src.Get(x0 + x, y0 + y));
        return c;
    }

    static Canvas LoadPngFull(string assetPath)
    {
        var full = Path.Combine(Application.dataPath, assetPath);
        if (!File.Exists(full))
        {
            Debug.LogWarning("[GameArt] Không thấy file: " + full);
            return null;
        }

        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(full));
        var c = New(tex.width, tex.height);
        c.P = tex.GetPixels32();
        Object.DestroyImmediate(tex);
        return c;
    }

    // ==================================================================
    //  ẢNH MẪU CHO MENU (rồng + quán) — tách nền trắng, thu nhỏ kiểu pixel
    // ==================================================================
    static bool BlitSampleDragon(Canvas c)
    {
        var img = LoadPngFull("Art/Free/Menu/dragon.jpg");
        if (img == null) return false;

        RemoveWhiteBackground(img);
        var crop = CropOpaque(img);
        if (crop == null) return false;

        int w = 190;
        int h = Mathf.Max(1, Mathf.RoundToInt(crop.H * w / (float)crop.W));
        c.Blit(Scale(crop, w, h), 640 - w + 6, 10);
        return true;
    }

    static bool BlitSampleHouse(Canvas c)
    {
        var img = LoadPngFull("Art/Free/Menu/house.png");
        if (img == null) return false;

        var crop = CropOpaque(img);
        if (crop == null) return false;

        int w = 158;
        int h = Mathf.Max(1, Mathf.RoundToInt(crop.H * w / (float)crop.W));
        c.Blit(Scale(crop, w, h), 16, 20);
        return true;
    }

    /// <summary>Tách nền trắng/xám nhạt bằng flood-fill từ viền ảnh.</summary>
    static void RemoveWhiteBackground(Canvas c)
    {
        int w = c.W, h = c.H;
        var bg = new bool[w * h];
        var stack = new Stack<int>();

        System.Func<Color32, bool> isBg = p =>
        {
            int lo = Mathf.Min(p.r, Mathf.Min(p.g, p.b));
            int hi = Mathf.Max(p.r, Mathf.Max(p.g, p.b));
            return (lo > 236) || (hi - lo < 26 && lo > 140);
        };

        System.Action<int> seed = i =>
        {
            if (bg[i]) return;
            var p = c.P[i];
            if (p.a <= 8 || !isBg(p)) return;
            bg[i] = true;
            stack.Push(i);
        };

        for (int x = 0; x < w; x++)
        {
            seed(x);
            seed((h - 1) * w + x);
        }
        for (int y = 0; y < h; y++)
        {
            seed(y * w);
            seed(y * w + w - 1);
        }

        while (stack.Count > 0)
        {
            int i = stack.Pop();
            int x = i % w, y = i / w;
            if (x > 0) seed(i - 1);
            if (x < w - 1) seed(i + 1);
            if (y > 0) seed(i - w);
            if (y < h - 1) seed(i + w);
        }

        for (int i = 0; i < c.P.Length; i++)
            if (bg[i]) c.P[i] = Clear;

        // Xoá 2 lớp viền sáng còn sót (rìa JPEG) để không bị quầng trắng trên nền tối.
        for (int pass = 0; pass < 2; pass++)
        {
            var kill = new List<int>();
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                {
                    int i = y * w + x;
                    var p = c.P[i];
                    if (p.a <= 8) continue;
                    if (Mathf.Min(p.r, Mathf.Min(p.g, p.b)) < 185) continue;
                    if (c.P[i - 1].a <= 8 || c.P[i + 1].a <= 8 ||
                        c.P[i - w].a <= 8 || c.P[i + w].a <= 8)
                        kill.Add(i);
                }
            for (int i = 0; i < kill.Count; i++) c.P[kill[i]] = Clear;
        }
    }

    static Canvas CropOpaque(Canvas src)
    {
        int x0 = src.W, y0 = src.H, x1 = -1, y1 = -1;
        for (int y = 0; y < src.H; y++)
            for (int x = 0; x < src.W; x++)
            {
                if (src.P[y * src.W + x].a <= 8) continue;
                if (x < x0) x0 = x;
                if (x > x1) x1 = x;
                if (y < y0) y0 = y;
                if (y > y1) y1 = y;
            }
        if (x1 < 0) return null;
        return CropPixels(src, x0, y0, x1 - x0 + 1, y1 - y0 + 1);
    }

    // ==================================================================
    //  UI / FX
    // ==================================================================
    // ==================================================================
    //  HUD MỚI: thẻ giấy da viền gỗ + chỉ đồng
    //  (mỗi sprite vẽ ở 1x, HUD phóng đúng 3x -> 1 pixel art = 3 pixel UI)
    // ==================================================================

    /// <summary>
    /// Thẻ giấy da: viền nâu đen → gỗ sẫm → gỗ → chỉ đồng → lòng giấy phẳng.
    /// Khung chỉ 4px và lòng phẳng tuyệt đối để 9-slice kéo giãn không lộ vệt.
    /// </summary>
    static Canvas UiCard()
    {
        var c = New(48, 48);

        c.Rect(0, 0, 48, 48, C("#1B1008"));   // viền nâu đen
        c.Rect(1, 1, 46, 46, C("#2E1C0F"));   // gỗ rất sẫm
        c.Rect(2, 2, 44, 44, C("#5A3A20"));   // gỗ
        c.Rect(3, 3, 42, 42, C("#C9922F"));   // chỉ đồng
        c.Rect(4, 4, 40, 40, C("#F0E2BE"));   // giấy da

        return c;
    }

    /// <summary>Ô lõm sẫm: nền icon, rãnh thanh tiến trình (9-slice 4px).</summary>
    static Canvas UiPanel()
    {
        var c = New(16, 16);
        c.Rect(0, 0, 16, 16, C("#0D0803"));   // viền
        c.Rect(1, 1, 14, 14, C("#251708"));   // lòng
        c.Rect(1, 13, 14, 2, C("#150D06"));   // bóng đổ phía trên
        c.Rect(1, 1, 14, 2, C("#3A2414"));    // hắt sáng phía dưới
        return c;
    }

    /// <summary>Nền tối bo góc cho gợi ý tương tác (9-slice 6px).</summary>
    static Canvas UiPill()
    {
        var c = New(24, 24);

        c.Rect(0, 0, 24, 24, C("#0A0502"));
        c.Rect(1, 1, 22, 22, C("#8A5F1C"));
        c.Rect(2, 2, 20, 20, C("#170E07"));
        c.Rect(2, 19, 20, 2, C("#3A2414"));

        // bo 4 góc
        c.Set(0, 22, Clear); c.Set(0, 23, Clear); c.Set(1, 23, Clear);
        c.Set(23, 22, Clear); c.Set(23, 23, Clear); c.Set(22, 23, Clear);
        c.Set(0, 0, Clear); c.Set(0, 1, Clear); c.Set(1, 0, Clear);
        c.Set(23, 0, Clear); c.Set(23, 1, Clear); c.Set(22, 0, Clear);

        return c;
    }

    /// <summary>Phím bấm kiểu bàn phím cơ (16x16, không 9-slice).</summary>
    static Canvas UiKey()
    {
        var c = New(16, 16);

        c.Rect(1, 1, 14, 14, C("#0D0803"));   // viền
        c.Rect(2, 2, 12, 11, C("#EFE1BC"));   // mặt phím
        c.Rect(2, 11, 12, 2, C("#FBF5E2"));   // hắt sáng trên
        c.Rect(2, 2, 12, 2, C("#B9A377"));    // bóng dưới
        c.Rect(3, 0, 10, 2, C("#0D0803"));    // đế phím

        return c;
    }

    /// <summary>Đinh ghim đồng nhỏ (8x8) ghim vé lên bảng.</summary>
    static Canvas UiPin()
    {
        var c = New(8, 8);
        c.Ellipse(4f, 3.4f, 3.4f, 3.4f, C("#0D0803"));
        c.Ellipse(4f, 3.8f, 2.4f, 2.4f, C("#C9922F"));
        c.Ellipse(3.2f, 4.6f, 1.1f, 1.1f, C("#F8DE9A"));
        return c;
    }

    static Canvas BarBg()
    {
        var c = New(16, 4);
        c.Rect(0, 0, 16, 4, new Color32(255, 255, 255, 255));
        c.Rect(0, 0, 16, 1, new Color32(105, 105, 105, 255));
        c.Rect(0, 3, 16, 1, new Color32(140, 140, 140, 255));
        return c;
    }

    static Canvas BarFill()
    {
        var c = New(16, 4);
        c.Rect(0, 0, 16, 4, new Color32(255, 255, 255, 255));
        c.Rect(0, 2, 16, 1, new Color32(238, 238, 238, 255));
        c.Rect(0, 0, 16, 1, new Color32(200, 200, 200, 255));
        return c;
    }

    /// <summary>Đóng dấu các hàng pixel (mỗi hàng 1-2 đoạn) — dùng để vẽ tim/ngôi sao có viền.</summary>
    static void StampRows(Canvas c, int[,] rows, int dx, int dy, Color32 col)
    {
        for (int i = 0; i < rows.GetLength(0); i++)
        {
            int y = rows[i, 0] + dy;
            c.Rect(rows[i, 1] + dx, y, rows[i, 2] - rows[i, 1] + 1, 1, col);
            if (rows[i, 3] >= 0)
                c.Rect(rows[i, 3] + dx, y, rows[i, 4] - rows[i, 3] + 1, 1, col);
        }
    }

    static Canvas UiHeart(bool filled)
    {
        var c = New(16, 16);

        int[,] rows =
        {
            { 2, 7, 8, -1, -1 },
            { 3, 6, 9, -1, -1 },
            { 4, 5, 10, -1, -1 },
            { 5, 4, 11, -1, -1 },
            { 6, 3, 12, -1, -1 },
            { 7, 2, 13, -1, -1 },
            { 8, 2, 13, -1, -1 },
            { 9, 2, 13, -1, -1 },
            { 10, 2, 6, 9, 13 },
            { 11, 2, 6, 9, 13 },
            { 12, 3, 6, 9, 12 },
            { 13, 4, 6, 9, 11 },
        };

        Color32 edge = C("#1A0A0C");
        StampRows(c, rows, -1, 0, edge);
        StampRows(c, rows, 1, 0, edge);
        StampRows(c, rows, 0, -1, edge);
        StampRows(c, rows, 0, 1, edge);

        Color32 body = filled ? C("#E0454A") : C("#33202A");
        StampRows(c, rows, 0, 0, body);

        if (filled)
        {
            // bóng bên phải
            for (int i = 0; i < rows.GetLength(0); i++)
            {
                int y = rows[i, 0];
                int x0 = rows[i, 1], x1 = rows[i, 2];
                int mid = (x0 + x1) / 2 + 1;
                c.Rect(mid, y, x1 - mid + 1, 1, C("#A32B32"));
                if (rows[i, 3] >= 0)
                {
                    int b0 = rows[i, 3], b1 = rows[i, 4];
                    int bmid = (b0 + b1) / 2 + 1;
                    c.Rect(bmid, y, b1 - bmid + 1, 1, C("#A32B32"));
                }
            }
            // ánh sáng
            c.Rect(3, 8, 3, 2, C("#F58A8A"));
            c.Rect(3, 10, 2, 2, C("#F58A8A"));
            c.Set(4, 12, C("#FBC0C0"));
        }
        else
        {
            c.Rect(3, 8, 3, 2, C("#4A2E3A"));
        }

        return c;
    }

    static Canvas UiStar()
    {
        var c = New(16, 16);

        int[,] rows =
        {
            { 0, 7, 8, -1, -1 }, { 1, 7, 8, -1, -1 },
            { 2, 6, 9, -1, -1 }, { 3, 6, 9, -1, -1 },
            { 4, 5, 10, -1, -1 }, { 5, 5, 10, -1, -1 },
            { 6, 2, 13, -1, -1 }, { 7, 2, 13, -1, -1 },
            { 8, 2, 13, -1, -1 }, { 9, 2, 13, -1, -1 },
            { 10, 5, 10, -1, -1 }, { 11, 5, 10, -1, -1 },
            { 12, 6, 9, -1, -1 }, { 13, 6, 9, -1, -1 },
            { 14, 7, 8, -1, -1 }, { 15, 7, 8, -1, -1 },
        };

        Color32 edge = C("#2A1A06");
        StampRows(c, rows, -1, 0, edge);
        StampRows(c, rows, 1, 0, edge);
        StampRows(c, rows, 0, -1, edge);
        StampRows(c, rows, 0, 1, edge);

        StampRows(c, rows, 0, 0, C("#F2C14E"));

        // nửa trên-trái sáng, nửa dưới-phải tối
        for (int i = 0; i < rows.GetLength(0); i++)
        {
            int y = rows[i, 0];
            int x0 = rows[i, 1], x1 = rows[i, 2];
            if (y >= 8) c.Rect(x0, y, x0 + (x1 - x0) / 2 - x0 + 1, 1, C("#FFF1C4"));
            else c.Rect(x0 + (x1 - x0) / 2, y, x1 - (x0 + (x1 - x0) / 2) + 1, 1, C("#D9A331"));
        }
        c.Rect(6, 8, 2, 2, C("#FFF1C4"));

        return c;
    }

    static Canvas UiClock()
    {
        var c = New(16, 16);

        c.Ellipse(8f, 8f, 7.2f, 7.2f, C("#120A04"));
        c.Ellipse(8f, 8f, 6.2f, 6.2f, C("#8A5F1C"));
        c.Ellipse(8f, 8f, 5.2f, 5.2f, C("#EFE2C2"));
        c.Ellipse(8f, 8.4f, 4.2f, 4.2f, C("#FBF3DE"));

        // kim
        c.Rect(7, 8, 2, 4, C("#3A2414"));
        c.Rect(8, 7, 4, 2, C("#3A2414"));
        c.Rect(6, 6, 2, 2, C("#E0454A"));

        // vạch 12h
        c.Set(7, 4, C("#8A5F1C"));
        c.Set(8, 4, C("#8A5F1C"));

        return c;
    }

    static Canvas UiCoin()
    {
        var c = New(16, 16);

        c.Ellipse(8f, 8f, 7.2f, 7.2f, C("#120A04"));
        c.Ellipse(8f, 8f, 6.2f, 6.2f, C("#8A5F1C"));
        c.Ellipse(8f, 8.2f, 5.2f, 5.2f, C("#F2C14E"));
        c.Ellipse(7.4f, 8.8f, 3.6f, 3.6f, C("#FFD86B"));

        // chữ V khắc
        c.Rect(6, 6, 1, 4, C("#B8811F"));
        c.Rect(9, 6, 1, 4, C("#B8811F"));
        c.Set(7, 5, C("#B8811F"));
        c.Set(8, 5, C("#B8811F"));

        // ánh sáng
        c.Set(5, 11, C("#FFF1C4"));
        c.Set(6, 11, C("#FFF1C4"));
        c.Set(5, 10, C("#FFF1C4"));

        return c;
    }

    static Canvas UiSun()
    {
        var c = New(16, 16);

        // tia
        Color32 ray = C("#F2C14E");
        c.Rect(7, 14, 2, 2, ray);
        c.Rect(7, 0, 2, 2, ray);
        c.Rect(14, 7, 2, 2, ray);
        c.Rect(0, 7, 2, 2, ray);
        c.Set(2, 12, ray); c.Set(3, 13, ray);
        c.Set(13, 12, ray); c.Set(12, 13, ray);
        c.Set(2, 3, ray); c.Set(3, 2, ray);
        c.Set(13, 3, ray); c.Set(12, 2, ray);

        c.Ellipse(8f, 8f, 5.2f, 5.2f, C("#8A5F1C"));
        c.Ellipse(8f, 8f, 4.4f, 4.4f, C("#F2C14E"));
        c.Ellipse(7.4f, 8.6f, 2.6f, 2.6f, C("#FFE9A8"));

        return c;
    }

    static Canvas Flame() => FlameFrame(0);

    static Canvas FlameFrame(int frame)
    {
        var c = New(16, 16);
        float lift = frame == 1 ? 1f : (frame == 2 ? -0.5f : 0f);
        float lean = frame == 1 ? 0.7f : (frame == 2 ? -0.7f : 0f);
        c.Ellipse(8f + lean * 0.35f, 5f + lift * 0.35f, 4.5f, 4f, Fire3);
        c.Ellipse(8f + lean * 0.55f, 6f + lift * 0.65f, 3.2f, 3.2f, Fire2);
        c.Ellipse(8f + lean * 0.8f, 7f + lift, 1.8f, 2.2f, Fire1);
        c.Set(8 + (frame == 1 ? 1 : 0), 12, Fire2);
        c.Set(7 + (frame == 2 ? 1 : 0), 11, Fire3);
        return c;
    }

    static Canvas Spark()
    {
        var c = New(16, 16);
        c.Line(8, 3, 8, 13, Gold);
        c.Line(3, 8, 13, 8, Gold);
        c.Line(5, 5, 11, 11, C("#F7D65A"));
        c.Line(11, 5, 5, 11, C("#F7D65A"));
        c.Set(8, 8, White);
        return c;
    }

    static Canvas Smoke()
    {
        var c = New(16, 16);
        c.Ellipse(8f, 4f, 4f, 3f, new Color32(180, 180, 180, 190));
        c.Ellipse(5f, 9f, 3f, 2.5f, new Color32(150, 150, 150, 150));
        c.Ellipse(10f, 12f, 2.5f, 2f, new Color32(120, 120, 120, 120));
        return c;
    }
}
#endif
