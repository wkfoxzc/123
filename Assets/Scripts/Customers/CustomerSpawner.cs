using System.Collections.Generic;
using UnityEngine;

/// <summary>Sinh khách theo lịch của từng ngày.</summary>
public class CustomerSpawner : MonoBehaviour
{
    public Customer customerPrefab;
    public Transform doorPoint;

    readonly List<TableSeat> seats = new List<TableSeat>();
    float spawnTimer;
    float interval;
    int spawnedToday;
    int maxToday;
    int maxAlive;

    void Start()
    {
        seats.Clear();
        seats.AddRange(FindObjectsByType<TableSeat>());
    }

    public void ResetForDay(int day)
    {
        if (seats.Count == 0)
        {
            seats.Clear();
            seats.AddRange(FindObjectsByType<TableSeat>());
        }
        foreach (var s in seats) s.Taken = false;

        spawnedToday = 0;
        maxToday = 6 + day * 2;
        interval = Mathf.Max(6.5f, 15f - day * 1.2f);
        maxAlive = 2 + day / 2;
        spawnTimer = 3.5f;
    }

    void Update()
    {
        var gm = GameManager.I;
        if (gm == null || gm.State != GameState.Playing) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;
        spawnTimer = 0.6f;

        if (spawnedToday >= maxToday) return;
        if (gm.TimeLeft < 12f) return;
        if (CountAlive() >= maxAlive) return;

        var seat = FreeSeat();
        if (seat == null) return;

        Spawn(seat);
        spawnedToday++;
        spawnTimer = interval;
    }

    int CountAlive()
    {
        return FindObjectsByType<Customer>().Length;
    }

    TableSeat FreeSeat()
    {
        foreach (var s in seats)
            if (s != null && !s.Taken) return s;
        return null;
    }

    void Spawn(TableSeat seat)
    {
        if (customerPrefab == null) return;

        var type = (CustomerType)Random.Range(0, 4);
        var c = Instantiate(customerPrefab, doorPoint != null ? doorPoint.position : Vector3.zero, Quaternion.identity);
        c.Init(seat, type, doorPoint);
    }
}
