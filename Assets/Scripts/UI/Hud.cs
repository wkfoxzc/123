using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD mới — dựng hoàn toàn bằng code (uGUI + Text legacy).
/// Ngôn ngữ hình ảnh: thẻ giấy da viền gỗ + chỉ đồng, icon pixel 16x16 phóng 3x
/// (1 pixel art = 3 pixel UI ở độ phân giải 1920x1080, khớp đúng pixel của game).
/// Gồm: hàng trạng thái, vé gọi món, thẻ "đang cầm", gợi ý tương tác,
/// thông báo và màn hình chờ.
/// </summary>
public class Hud : MonoBehaviour
{
    public static Hud I;

    // ---- bảng màu ----
    static readonly Color Ink = new Color32(0x3A, 0x24, 0x14, 255);
    static readonly Color SoftInk = new Color32(0x6B, 0x4F, 0x33, 255);
    static readonly Color Gold = new Color32(0xA8, 0x6E, 0x14, 255);
    static readonly Color Cream = new Color32(0xF3, 0xE6, 0xC8, 255);
    static readonly Color Good = new Color32(0x5E, 0xA8, 0x3C, 255);
    static readonly Color Warm = new Color32(0xD9, 0x92, 0x1E, 255);
    static readonly Color Bad = new Color32(0xB8, 0x3A, 0x2A, 255);

    // ---- bố cục (theo 1920x1080) ----
    const float Pad = 24f;      // lề màn hình
    const float Top = -8f;      // lề trên
    const float CardH = 84f;    // cao thẻ trạng thái
    const float UiScale = 2.0833f; // 9-slice: 1 pixel art = 3 pixel UI (16 PPU sprite)

    static Font font;

    Canvas canvas;
    Text dayText, daySubText, timeText, moneyText, scoreText;
    Image[] hearts = new Image[3];
    Image timeFill;
    int shownHearts = -1;

    RectTransform ticketRoot, carryRoot, promptRoot, overlayRoot, toastRoot;
    Text promptText, toastText;
    Image carryIcon;
    Text carryName, carryHint;
    Text overlayTitle, overlayBody, overlayHint;

    readonly List<TicketView> tickets = new List<TicketView>();
    float toastTimer;
    int ticketCount;

    class TicketView
    {
        public Order Order;
        public Image Fill;
        public Text Label;
    }

    void Awake()
    {
        I = this;
        if (font == null)
        {
            // font pixel VT323 (có đủ dấu tiếng Việt) — dự phòng font hệ thống
            font = Resources.Load<Font>("Fonts/VT323-Regular");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        Font.textureRebuilt += PointFilter;
        PointFilter(font);
        Build();
    }

    /// <summary>Giữ atlas chữ sắc nét (không nội suy) để đúng chất pixel.</summary>
    static void PointFilter(Font f)
    {
        if (f == null) return;
        var mat = f.material;
        if (mat != null && mat.mainTexture != null)
            mat.mainTexture.filterMode = FilterMode.Point;
    }

    void Start()
    {
        var gm = GameManager.I;
        if (gm != null)
        {
            gm.StatsChanged += RefreshStats;
            gm.OrdersChanged += RebuildTickets;
        }
        RefreshStats();
        RebuildTickets();
    }

    void OnDestroy()
    {
        Font.textureRebuilt -= PointFilter;
        var gm = GameManager.I;
        if (gm != null)
        {
            gm.StatsChanged -= RefreshStats;
            gm.OrdersChanged -= RebuildTickets;
        }
    }

    void Update()
    {
        var gm = GameManager.I;
        if (gm == null) return;

        // ---- đồng hồ ----
        int total = Mathf.Max(0, Mathf.CeilToInt(gm.TimeLeft));
        timeText.text = string.Format("{0:00}:{1:00}", total / 60, total % 60);

        bool low = gm.TimeLeft < 20f;
        timeText.color = low ? Bad : Ink;

        float left = gm.DayLength > 0.01f ? Mathf.Clamp01(gm.TimeLeft / gm.DayLength) : 0f;
        timeFill.fillAmount = left;
        timeFill.color = low ? Bad : (left > 0.45f ? Good : Warm);

        // ---- kiên nhẫn của từng vé ----
        for (int i = 0; i < tickets.Count; i++)
        {
            var t = tickets[i];
            if (t.Order == null || t.Fill == null) continue;
            float p = t.Order.Remaining;
            t.Fill.fillAmount = Mathf.Max(0.001f, p);
            t.Fill.color = p > 0.5f ? Good : (p > 0.22f ? Warm : Bad);
        }

        // ---- thông báo ----
        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            var c = toastText.color;
            c.a = Mathf.Clamp01(toastTimer * 1.8f);
            toastText.color = c;
            if (toastTimer <= 0f)
            {
                toastText.text = "";
                toastRoot.gameObject.SetActive(false);
            }
        }

        UpdateCarry();
        ShowOverlayFor(gm);
    }

    void UpdateCarry()
    {
        var pc = PlayerController.I;
        bool has = pc != null && pc.Carried != null;

        if (carryRoot.gameObject.activeSelf != has)
            carryRoot.gameObject.SetActive(has);
        if (!has) return;

        var item = pc.Carried;
        carryIcon.sprite = Art.Get(item.SpriteName);
        carryName.text = item.DisplayName;

        if (item.Burnt)
        {
            carryHint.text = "Đồ cháy — vứt vào thùng rác!";
            carryHint.color = Bad;
        }
        else if (item.IsComplete)
        {
            carryHint.text = "Món xong — bày ra quầy cho khách.";
            carryHint.color = Good;
        }
        else
        {
            var names = new List<string>();
            foreach (var s in item.PossibleNextSteps()) names.Add(Recipe.StepName(s));
            carryHint.text = "Bước tiếp: " + string.Join(", ", names);
            carryHint.color = SoftInk;
        }
    }

    // ============================================================
    // API
    // ============================================================
    public void SetPrompt(string text)
    {
        if (promptText == null) return;
        promptRoot.gameObject.SetActive(!string.IsNullOrEmpty(text));
        if (!string.IsNullOrEmpty(text)) promptText.text = text;
    }

    public void Toast(string message)
    {
        if (toastText == null) return;
        toastRoot.gameObject.SetActive(true);
        toastText.text = message;
        toastText.color = Ink;
        toastTimer = 2.4f;
    }

    // ============================================================
    // BUILD
    // ============================================================
    void Build()
    {
        var canvasGo = new GameObject("Canvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;
        scaler.referencePixelsPerUnit = 100f;

        canvasGo.AddComponent<GraphicRaycaster>();

        BuildStatusRow(canvasGo.transform);
        BuildTickets(canvasGo.transform);
        BuildCarry(canvasGo.transform);
        BuildPrompt(canvasGo.transform);
        BuildToast(canvasGo.transform);
        BuildOverlay(canvasGo.transform);
    }

    // ------------------------------------------------------------
    //  HÀNG TRẠNG THÁI: ngày · giờ · vàng · điểm · tim
    // ------------------------------------------------------------
    void BuildStatusRow(Transform parent)
    {
        // ---------- NGÀY ----------
        var day = Card(parent, "DayCard", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(Pad, Top), new Vector2(322f, CardH));
        Icon(day, "ui_icon_sun", 12f, 18f, 48f);
        dayText = Label(day, "Day", "NGÀY 1/5", 34, TextAnchor.MiddleLeft, Ink,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(70f, -12f), new Vector2(240f, 34f), FontStyle.Normal);
        daySubText = Label(day, "DaySub", "chỉ tiêu 40 vàng", 20, TextAnchor.MiddleLeft, SoftInk,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(70f, -46f), new Vector2(240f, 24f));

        // ---------- GIỜ ----------
        var clock = Card(parent, "ClockCard", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(358f, Top), new Vector2(226f, CardH));
        Icon(clock, "ui_icon_clock", 8f, 18f, 48f);
        timeText = Label(clock, "Time", "02:30", 40, TextAnchor.MiddleLeft, Ink,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(62f, -10f), new Vector2(156f, 42f), FontStyle.Normal);

        var track = Rect(clock, "TimeTrack", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(12f, 16f), new Vector2(-24f, 8f));
        var trackImg = track.gameObject.AddComponent<Image>();
        trackImg.color = new Color(0.13f, 0.08f, 0.04f, 1f);
        trackImg.raycastTarget = false;

        var fillRt = Rect(track, "Fill", Vector2.zero, Vector2.one, new Vector2(0f, 0f), new Vector2(2f, 2f), new Vector2(-4f, -4f));
        timeFill = fillRt.gameObject.AddComponent<Image>();
        timeFill.sprite = Art.Get("ui_bar_fill");
        timeFill.type = Image.Type.Filled;
        timeFill.fillMethod = Image.FillMethod.Horizontal;
        timeFill.fillOrigin = 0;
        timeFill.fillAmount = 1f;
        timeFill.color = Good;
        timeFill.raycastTarget = false;

        // ---------- VÀNG / ĐIỂM / TIM (bám mép phải) ----------
        var gold = Card(parent, "GoldCard", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-Pad - 168f - 12f - 150f - 12f, Top), new Vector2(176f, CardH));
        Icon(gold, "ui_icon_coin", 10f, 18f, 48f);
        moneyText = Label(gold, "Money", "0", 40, TextAnchor.MiddleLeft, Gold,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(62f, -18f), new Vector2(106f, 44f), FontStyle.Normal);

        var score = Card(parent, "ScoreCard", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-Pad - 168f - 12f, Top), new Vector2(150f, CardH));
        Icon(score, "ui_icon_star", 8f, 18f, 48f);
        scoreText = Label(score, "Score", "0", 36, TextAnchor.MiddleLeft, Ink,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(58f, -18f), new Vector2(84f, 44f), FontStyle.Normal);

        var heart = Card(parent, "HeartCard", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-Pad, Top), new Vector2(168f, CardH));
        for (int i = 0; i < hearts.Length; i++)
        {
            var rt = Rect(heart, "Heart" + (i + 1), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(6f + i * 52f, -18f), new Vector2(48f, 48f));
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Art.Get("ui_icon_heart");
            img.preserveAspect = true;
            img.raycastTarget = false;
            hearts[i] = img;
        }
    }

    // ------------------------------------------------------------
    //  VÉ GỌI MÓN: cột trái, ngay dưới khu nguyên liệu
    // ------------------------------------------------------------
    void BuildTickets(Transform parent)
    {
        ticketRoot = Rect(parent, "Tickets", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(Pad, -430f), new Vector2(236f, 510f));

        var layout = ticketRoot.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
    }

    // ------------------------------------------------------------
    //  ĐANG CẦM: góc dưới-trái
    // ------------------------------------------------------------
    void BuildCarry(Transform parent)
    {
        carryRoot = Card(parent, "Carry", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(Pad, Pad), new Vector2(256f, 100f));

        var box = Inset(carryRoot, "IconBox", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(10f, -20f), new Vector2(60f, 60f));

        var iconRt = Rect(box, "Icon", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(52f, 52f));
        carryIcon = iconRt.gameObject.AddComponent<Image>();
        carryIcon.preserveAspect = true;
        carryIcon.raycastTarget = false;

        carryName = Label(carryRoot, "Name", "", 24, TextAnchor.UpperLeft, Ink,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(78f, -14f), new Vector2(168f, 30f), FontStyle.Normal);
        carryName.horizontalOverflow = HorizontalWrapMode.Wrap;

        carryHint = Label(carryRoot, "Hint", "", 19, TextAnchor.UpperLeft, SoftInk,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(78f, -46f), new Vector2(168f, 46f));
        carryHint.verticalOverflow = VerticalWrapMode.Truncate;

        carryRoot.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------
    //  GỢI Ý TƯƠNG TÁC: giữa dưới
    // ------------------------------------------------------------
    void BuildPrompt(Transform parent)
    {
        promptRoot = Rect(parent, "Prompt", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 20f), new Vector2(620f, 56f));

        var bg = promptRoot.gameObject.AddComponent<Image>();
        bg.sprite = Art.Get("ui_pill");
        bg.type = Image.Type.Sliced;
        bg.pixelsPerUnitMultiplier = UiScale;
        bg.raycastTarget = false;

        // phím E
        var key = Rect(promptRoot, "Key", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(40f, 40f));
        var keyImg = key.gameObject.AddComponent<Image>();
        keyImg.sprite = Art.Get("ui_key");
        keyImg.raycastTarget = false;

        Label(key, "KeyLabel", "E", 26, TextAnchor.MiddleCenter, Ink,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), Vector2.zero, FontStyle.Bold);

        promptText = Label(promptRoot, "PromptText", "", 28, TextAnchor.MiddleLeft, Cream,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f), new Vector2(64f, 0f), new Vector2(-76f, 40f), FontStyle.Normal, true);

        promptRoot.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------
    //  THÔNG BÁO: dưới đồng hồ
    // ------------------------------------------------------------
    void BuildToast(Transform parent)
    {
        toastRoot = Card(parent, "Toast", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -104f), new Vector2(640f, 56f));

        toastText = Label(toastRoot, "ToastText", "", 26, TextAnchor.MiddleCenter, Ink,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-30f, 0f), FontStyle.Bold);
        toastText.text = "";

        toastRoot.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------
    //  MÀN HÌNH CHỜ: tấm giấy da lớn
    // ------------------------------------------------------------
    void BuildOverlay(Transform parent)
    {
        overlayRoot = Rect(parent, "Overlay", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        var dim = overlayRoot.gameObject.AddComponent<Image>();
        dim.color = new Color(0.03f, 0.02f, 0.02f, 0.80f);
        dim.raycastTarget = false;

        var card = Card(overlayRoot, "Panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(1000f, 560f));

        overlayTitle = Label(card, "Title", "", 64, TextAnchor.MiddleCenter, Ink,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(-80f, 80f), FontStyle.Bold);

        var rule = Rect(card, "Rule", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -136f), new Vector2(560f, 3f));
        var ruleImg = rule.gameObject.AddComponent<Image>();
        ruleImg.color = new Color(0.66f, 0.43f, 0.18f, 0.55f);
        ruleImg.raycastTarget = false;

        overlayBody = Label(card, "Body", "", 36, TextAnchor.MiddleCenter, Ink,
            new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -156f), new Vector2(-120f, 250f));

        overlayHint = Label(card, "Hint", "", 26, TextAnchor.MiddleCenter, SoftInk,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(-80f, 60f));

        overlayRoot.gameObject.SetActive(true);
    }

    // ============================================================
    void ShowOverlayFor(GameManager gm)
    {
        bool show = gm.State != GameState.Playing;
        if (overlayRoot.gameObject.activeSelf != show)
            overlayRoot.gameObject.SetActive(show);
        if (!show) return;

        switch (gm.State)
        {
            case GameState.Title:
                overlayTitle.text = "BẾP TRƯỞNG GIỮA RỪNG THẲM";
                overlayTitle.fontSize = 56;
                overlayBody.text =
                    "Con rồng Ignarok đòi món nợ 5 ngày.\n" +
                    "Nấu ăn, bày món ra quầy và để khách tự lấy.\n\n" +
                    "Chỉ tiêu ngày 1: " + gm.QuotaForDay(1) + " vàng";
                overlayHint.text = "WASD di chuyển  ·  E tương tác  ·  SPACE bắt đầu";
                break;

            case GameState.DayOver:
                overlayTitle.text = "HẾT NGÀY " + gm.Day;
                overlayTitle.fontSize = 66;
                overlayBody.text =
                    "Doanh thu: " + gm.EarnedToday + " / " + gm.QuotaToday + " vàng\n" +
                    (gm.LastDayCleared
                        ? "<color=#4E8A34>Đạt chỉ tiêu! Ignarok hài lòng.</color>"
                        : "<color=#B83A2A>Không đạt chỉ tiêu — mất 1 trái tim.</color>") +
                    "\n\nTổng tiền: " + gm.Money + " vàng  ·  " + gm.Score + " điểm";
                overlayHint.text = "SPACE để sang ngày " + Mathf.Min(5, gm.Day + 1);
                break;

            case GameState.GameOver:
                overlayTitle.text = "CON NỢ KHÔNG TRẢ NỔI";
                overlayTitle.fontSize = 62;
                overlayBody.text =
                    "Ignarok thiêu rụi quán ăn giữa rừng thẳm.\n" +
                    "Tổng tiền: " + gm.Money + " vàng  ·  " + gm.Score + " điểm";
                overlayHint.text = "SPACE để chơi lại từ ngày 1";
                break;

            case GameState.Victory:
                overlayTitle.text = "ĐÃ TRẢ XONG MÓN NỢ!";
                overlayTitle.fontSize = 62;
                overlayBody.text =
                    "Ignarok phun lửa chúc mừng (suýt cháy quán).\n" +
                    "Tổng tiền: " + gm.Money + " vàng  ·  " + gm.Score + " điểm";
                overlayHint.text = "SPACE để chơi lại";
                break;
        }
    }

    void RefreshStats()
    {
        var gm = GameManager.I;
        if (gm == null) return;

        dayText.text = "NGÀY " + gm.Day + "/5";
        daySubText.text = "chỉ tiêu " + gm.QuotaForDay(gm.Day) + " vàng";
        moneyText.text = gm.Money.ToString();
        scoreText.text = gm.Score.ToString();

        if (gm.Hearts != shownHearts)
        {
            shownHearts = gm.Hearts;
            for (int i = 0; i < hearts.Length; i++)
            {
                bool on = i < gm.Hearts;
                hearts[i].sprite = Art.Get(on ? "ui_icon_heart" : "ui_icon_heart_empty");
                hearts[i].color = on ? Color.white : new Color(1f, 1f, 1f, 0.9f);
            }
        }
    }

    // ============================================================
    //  VÉ GỌI MÓN
    // ============================================================
    void RebuildTickets()
    {
        foreach (var t in tickets)
            if (t.Label != null) Destroy(t.Label.transform.parent.gameObject);
        tickets.Clear();
        ticketCount = 0;

        var gm = GameManager.I;
        if (gm == null) return;

        // ưu tiên đơn sắp hết giờ để vé luôn nằm trong vùng nhìn thấy (tối đa 5)
        var list = new List<Order>(gm.Orders);
        list.Sort((a, b) => a.Remaining.CompareTo(b.Remaining));

        const int MaxVisible = 5;
        int shown = Mathf.Min(MaxVisible, list.Count);
        for (int i = 0; i < shown; i++) CreateTicket(list[i]);
        ticketCount = list.Count;

        if (list.Count > MaxVisible)
        {
            var more = Rect(ticketRoot, "More", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(236f, 34f));
            var t = more.gameObject.AddComponent<Text>();
            t.font = font;
            t.text = "+" + (list.Count - MaxVisible) + " đơn khác…";
            t.fontSize = 22;
            t.color = Cream;
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
        }
    }

    void CreateTicket(Order order)
    {
        var card = Card(ticketRoot, "Ticket", new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(236f, 96f));

        // đinh ghim
        var pin = Rect(card, "Pin", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -4f), new Vector2(24f, 24f));
        var pinImg = pin.gameObject.AddComponent<Image>();
        pinImg.sprite = Art.Get("ui_pin");
        pinImg.raycastTarget = false;

        // icon món trong ô lõm
        var box = Inset(card, "IconBox", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(10f, -16f), new Vector2(52f, 52f));
        var iconRt = Rect(box, "Icon", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(44f, 44f));
        var icon = iconRt.gameObject.AddComponent<Image>();
        icon.sprite = Art.Get(order.Recipe.DishSprite);
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        // tên món
        var name = Label(card, "Name", order.Recipe.dishName, 22, TextAnchor.UpperLeft, Ink,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(72f, -14f), new Vector2(154f, 34f), FontStyle.Normal);
        name.verticalOverflow = VerticalWrapMode.Truncate;

        // giá
        Label(card, "Price", "+" + order.Recipe.price + " vàng", 19, TextAnchor.UpperLeft, Gold,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(72f, -48f), new Vector2(154f, 22f));

        // thanh kiên nhẫn
        var track = Rect(card, "BarTrack", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(10f, 18f), new Vector2(-20f, 8f));
        var trackImg = track.gameObject.AddComponent<Image>();
        trackImg.color = new Color(0.13f, 0.08f, 0.04f, 1f);
        trackImg.raycastTarget = false;

        var fillRt = Rect(track, "BarFill", Vector2.zero, Vector2.one, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(-2f, -2f));
        var fill = fillRt.gameObject.AddComponent<Image>();
        fill.sprite = Art.Get("ui_bar_fill");
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        fill.color = Good;
        fill.raycastTarget = false;

        tickets.Add(new TicketView { Order = order, Fill = fill, Label = name });
    }

    // ============================================================
    // helper
    // ============================================================
    static RectTransform Rect(Transform parent, string name, Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = amin;
        rt.anchorMax = amax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static RectTransform Card(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var rt = Rect(parent, name, anchor, anchor, pivot, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Art.Get("ui_card");
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = UiScale;
        img.raycastTarget = false;
        return rt;
    }

    static RectTransform Inset(Transform parent, string name, Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var rt = Rect(parent, name, amin, amax, pivot, pos, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Art.Get("ui_panel");
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = UiScale;
        img.raycastTarget = false;
        return rt;
    }

    static Image Icon(RectTransform parent, string spriteName, float x, float y, float size)
    {
        var rt = Rect(parent, "Icon_" + spriteName, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(size, size));
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = Art.Get(spriteName);
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    static Text Label(Transform parent, string name, string content, int fontSize, TextAnchor anchor, Color color,
        Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 size,
        FontStyle style = FontStyle.Normal, bool shadow = false)
    {
        var rt = Rect(parent, name, amin, amax, pivot, pos, size);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font;
        t.fontSize = fontSize;
        t.fontStyle = style;
        t.text = content;
        t.alignment = anchor;
        t.color = color;
        t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.lineSpacing = 1.02f;
        t.raycastTarget = false;

        if (shadow)
        {
            var sh = rt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sh.effectDistance = new Vector2(2f, -2f);
        }

        return t;
    }
}
