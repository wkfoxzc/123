using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { Title, Playing, DayOver, GameOver, Victory }

/// <summary>Đơn gọi món của một khách.</summary>
public class Order
{
    public Recipe Recipe;
    public Customer Customer;
    public float Total;
    public float TimeLeft;

    public float Remaining => Total <= 0f ? 0f : Mathf.Clamp01(TimeLeft / Total);
}

/// <summary>
/// Quản lý vòng chơi: 3 ngày, mỗi ngày có chỉ tiêu doanh thu, hết giờ thì tổng kết.
/// Con rồng Ignarok cho con nợ 3 ngày để trả món nợ.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager I;

    /// <summary>Menu chính đặt cờ này trước khi nạp scene để vào thẳng ngày 1.</summary>
    public static bool SkipTitle;

    public GameState State = GameState.Title;
    public int Day = 1;
    public int Money;
    public int Score;
    public int Hearts = 3;

    public float TimeLeft;
    public float DayLength = 150f;

    public int EarnedToday;
    public int QuotaToday;
    public bool LastDayCleared;

    public readonly List<Order> Orders = new List<Order>();
    public CustomerSpawner Spawner;

    public event Action StatsChanged;
    public event Action OrdersChanged;
    public event Action<string> Toast;

    const int MaxDay = 3;
    const string UnlockedDayKey = "BepTruong.UnlockedDay";

    static readonly int[] Quota = { 40, 60, 85 };
    static readonly float[] DaySeconds = { 150f, 155f, 165f };

    int moneyAtDayStart;

    void Awake() { I = this; }

    void Start()
    {
        State = GameState.Title;
        TimeLeft = DaySeconds[0];
        if (Spawner == null) Spawner = FindAnyObjectByType<CustomerSpawner>();
        RaiseAll();

        // Đi từ menu chính vào → bỏ qua màn tiêu đề, vào thẳng ngày 1.
        if (SkipTitle)
        {
            SkipTitle = false;
            State = GameState.Playing;
            StartCoroutine(StartFirstDaySoon(ReadUnlockedDay()));
        }
    }

    System.Collections.IEnumerator StartFirstDaySoon(int day)
    {
        yield return null;   // chờ HUD dựng xong trong Start của nó
        BeginDay(day);
    }

    void Update()
    {
        if (State == GameState.Playing)
        {
            TimeLeft -= Time.deltaTime;
            if (TimeLeft <= 0f)
            {
                TimeLeft = 0f;
                EndDay();
            }
            StatsChanged?.Invoke();
        }
        else if (KeyPressedThisFrame())
        {
            if (State == GameState.Title) BeginDay(1);
            else if (State == GameState.DayOver) BeginDay(Day + 1);
            else if (State == GameState.GameOver || State == GameState.Victory) RestartGame();
        }

        if (QuitPressed())
        {
#if !UNITY_EDITOR
            Application.Quit();
#endif
        }
    }

    static bool QuitPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        return kb != null && kb.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    static bool KeyPressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        return kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
#endif
    }

    // ------------------------------------------------------------
    public void RestartGame()
    {
        Money = 0;
        Score = 0;
        Hearts = 3;
        PlayerPrefs.SetInt(UnlockedDayKey, 1);
        PlayerPrefs.Save();
        BeginDay(1);
    }

    public void BeginDay(int day)
    {
        Day = Mathf.Clamp(day, 1, MaxDay);
        DayLength = DaySeconds[Day - 1];
        QuotaToday = Quota[Day - 1];
        TimeLeft = DayLength;
        moneyAtDayStart = Money;
        EarnedToday = 0;
        LastDayCleared = false;

        Orders.Clear();
        OrdersChanged?.Invoke();

        // dọn khách cũ (nếu có)
        foreach (var c in FindObjectsByType<Customer>())
            Destroy(c.gameObject);

        State = GameState.Playing;
        if (Spawner == null) Spawner = FindAnyObjectByType<CustomerSpawner>();
        if (Spawner != null) Spawner.ResetForDay(Day);

        Toast?.Invoke("Ngày " + Day + " — chỉ tiêu " + QuotaToday + " vàng");
        RaiseAll();
    }

    public void EndDay()
    {
        EarnedToday = Mathf.Max(0, Money - moneyAtDayStart);
        bool passed = EarnedToday >= QuotaToday;
        LastDayCleared = passed;

        State = GameState.DayOver;

        foreach (var c in FindObjectsByType<Customer>())
            c.ForceLeave();
        Orders.Clear();
        OrdersChanged?.Invoke();

        if (!passed) Hearts = Mathf.Max(0, Hearts - 1);

        if (Hearts <= 0) State = GameState.GameOver;
        else if (Day >= MaxDay)
        {
            State = passed ? GameState.Victory : GameState.GameOver;
            SaveUnlockedDay(MaxDay);
        }
        else if (passed)
        {
            SaveUnlockedDay(Day + 1);
        }
        else
        {
            SaveUnlockedDay(Day);
        }

        RaiseAll();
    }

    // ------------------------------------------------------------
    public void AddOrder(Order order)
    {
        Orders.Add(order);
        OrdersChanged?.Invoke();
    }

    public void CompleteOrder(Order order, int price)
    {
        Orders.Remove(order);
        Money += price;
        Score += 10;
        Toast?.Invoke("+" + price + " vàng — " + order.Recipe.dishName);
        OrdersChanged?.Invoke();
        StatsChanged?.Invoke();
    }

    public void FailOrder(Order order)
    {
        Orders.Remove(order);
        Score = Mathf.Max(0, Score - 5);
        Toast?.Invoke("Khách bỏ đi vì đợi lâu!");
        OrdersChanged?.Invoke();
        StatsChanged?.Invoke();
    }

    public int QuotaForDay(int day) => Quota[Mathf.Clamp(day - 1, 0, Quota.Length - 1)];

    static int ReadUnlockedDay()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedDayKey, 1), 1, MaxDay);
    }

    static void SaveUnlockedDay(int day)
    {
        int unlocked = ReadUnlockedDay();
        PlayerPrefs.SetInt(UnlockedDayKey, Mathf.Max(unlocked, Mathf.Clamp(day, 1, MaxDay)));
        PlayerPrefs.Save();
    }

    void RaiseAll()
    {
        StatsChanged?.Invoke();
        OrdersChanged?.Invoke();
    }
}
