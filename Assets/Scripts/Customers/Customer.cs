using System.Collections.Generic;
using UnityEngine;

public enum CustomerType { Knight, Mage, Archer, Dwarf }

public enum CustomerState { ToSeat, Ordering, Waiting, ToSlot, ToSeatWithDish, Eating, Leaving }

/// <summary>
/// Khách: vào cửa -> ngồi -> gọi món -> đợi -> tự ra quầy lấy món đúng đơn -> về bàn ăn -> trả tiền -> đi về.
/// </summary>
public class Customer : MonoBehaviour
{
    public CustomerType Type = CustomerType.Knight;
    public float walkSpeed = 2.8f;
    public float patienceBonus = 0f;

    public Order CurrentOrder => order;

    TableSeat seat;
    Order order;
    CustomerState state;
    List<Vector2> path;
    int pathIndex;
    float timer;
    float checkTimer;
    SpriteRenderer sr;
    SpriteRenderer carry;
    CharacterAnimator anim;
    Transform doorPoint;
    Vector2 lastPos;
    bool atSeat;
    bool leavingSeat;
    Vector2 pendingTarget;

    public Vector2 SitPoint => seat != null ? seat.SitPosition : (Vector2)transform.position;

    void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr == null)
        {
            var go = new GameObject("Body");
            go.transform.SetParent(transform, false);
            sr = go.AddComponent<SpriteRenderer>();
        }
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 0;

        anim = GetComponent<CharacterAnimator>();
        if (anim == null) anim = gameObject.AddComponent<CharacterAnimator>();
        anim.target = sr;

        var c = new GameObject("Carried");
        c.transform.SetParent(transform, false);
        c.transform.localPosition = new Vector3(0f, 1.05f, 0f);
        carry = c.AddComponent<SpriteRenderer>();
        carry.sortingLayerName = "Default";
        carry.sortingOrder = 6;
        carry.enabled = false;

        lastPos = transform.position;
    }

    public void Init(TableSeat sitSeat, CustomerType type, Transform door)
    {
        seat = sitSeat;
        seat.Taken = true;
        Type = type;
        doorPoint = door;

        var key = "customer_" + type.ToString().ToLowerInvariant();
        var idle = CharacterAnimator.LoadFrames(key + "_idle");
        if (idle.Length > 0) anim.Play(idle, CharacterAnimator.LoadFrames(key + "_walk"));
        else sr.sprite = Art.Get(key);

        state = CustomerState.ToSeat;
        // đi tới ô cạnh ghế trước, rồi mới bước lên ghế — không cắt chéo bàn/ghế
        GoTo(seat.ApproachPosition);
    }

    void Update()
    {
        var gm = GameManager.I;
        if (gm == null) return;

        switch (state)
        {
            case CustomerState.ToSeat:
                if (TickMove(Time.deltaTime) && SitDown(Time.deltaTime))
                {
                    transform.position = new Vector3(SitPoint.x, SitPoint.y, 0f);
                    atSeat = true;
                    if (seat != null) seat.SetChairVisible(false);
                    state = CustomerState.Ordering;
                    timer = 0.6f;
                }
                break;

            case CustomerState.Ordering:
                timer -= Time.deltaTime;
                if (timer <= 0f) PlaceOrder();
                break;

            case CustomerState.Waiting:
                if (order != null)
                {
                    order.TimeLeft -= Time.deltaTime;
                    if (order.TimeLeft <= 0f)
                    {
                        Angry();
                        break;
                    }
                }

                checkTimer -= Time.deltaTime;
                if (checkTimer <= 0f)
                {
                    checkTimer = 0.4f;
                    var slot = FindDishSlot();
                    if (slot != null)
                    {
                        GoTo(slot.CustomerPoint != null ? (Vector2)slot.CustomerPoint.position : (Vector2)slot.transform.position);
                        state = CustomerState.ToSlot;
                    }
                }
                break;

            case CustomerState.ToSlot:
                if (order != null) order.TimeLeft -= Time.deltaTime;
                if (TickMove(Time.deltaTime))
                {
                    var slot = FindDishSlot();
                    if (slot != null)
                    {
                        var dish = slot.TakeDish();
                        if (dish != null)
                        {
                            carry.sprite = Art.Get(dish.SpriteName);
                            carry.enabled = true;
                            GoTo(seat.ApproachPosition);
                            state = CustomerState.ToSeatWithDish;
                            break;
                        }
                    }
                    state = CustomerState.Waiting;
                }
                break;

            case CustomerState.ToSeatWithDish:
                if (TickMove(Time.deltaTime) && SitDown(Time.deltaTime))
                {
                    transform.position = new Vector3(SitPoint.x, SitPoint.y, 0f);
                    atSeat = true;
                    if (seat != null) seat.SetChairVisible(false);
                    carry.enabled = false;
                    timer = 1.6f;
                    state = CustomerState.Eating;
                }
                break;

            case CustomerState.Eating:
                timer -= Time.deltaTime;
                if (timer <= 0f) FinishAndPay();
                break;

            case CustomerState.Leaving:
                if (TickMove(Time.deltaTime))
                {
                    Destroy(gameObject);
                    return;
                }
                break;
        }

        UpdateFacing();
    }

    void PlaceOrder()
    {
        var gm = GameManager.I;
        var recipe = RecipeBook.All[Random.Range(0, RecipeBook.All.Length)];

        float patience = Mathf.Max(16f, 42f - (gm.Day - 1) * 5f) + patienceBonus;

        order = new Order
        {
            Recipe = recipe,
            Customer = this,
            Total = patience,
            TimeLeft = patience,
        };

        gm.AddOrder(order);
        state = CustomerState.Waiting;
        checkTimer = 0f;
    }

    ServiceSlot FindDishSlot()
    {
        if (order == null) return null;
        foreach (var slot in ServiceSlot.Slots)
        {
            if (slot == null || slot.Dish == null) continue;
            if (!slot.Dish.IsComplete) continue;
            if (slot.Dish.Dish.id == order.Recipe.id) return slot;
        }
        return null;
    }

    void FinishAndPay()
    {
        var gm = GameManager.I;
        if (order != null)
        {
            gm.CompleteOrder(order, order.Recipe.price);
            order = null;
        }

        if (seat != null) seat.Taken = false;
        state = CustomerState.Leaving;
        GoTo(doorPoint != null ? (Vector2)doorPoint.position : (Vector2)transform.position);
    }

    void Angry()
    {
        var gm = GameManager.I;
        if (order != null)
        {
            gm.FailOrder(order);
            order = null;
        }

        if (seat != null) seat.Taken = false;
        state = CustomerState.Leaving;
        GoTo(doorPoint != null ? (Vector2)doorPoint.position : (Vector2)transform.position);
    }

    public void ForceLeave()
    {
        if (order != null && GameManager.I != null)
            GameManager.I.Orders.Remove(order);
        if (seat != null) seat.Taken = false;
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (seat != null)
        {
            seat.Taken = false;
            seat.SetChairVisible(true);
        }
    }

    // ------------------------------------------------------------
    void GoTo(Vector2 target)
    {
        if (atSeat && seat != null)
        {
            // đang ngồi: đứng dậy, bước ra ô cạnh ghế trước khi tìm đường
            // (ghế vẫn ẩn tới khi khách bước ra khỏi ghế)
            atSeat = false;
            leavingSeat = true;
            pendingTarget = target;
            path = null;
            pathIndex = 0;
            return;
        }

        var nav = NavGridRef.I;
        path = nav != null ? nav.FindPath(transform.position, target) : null;
        pathIndex = 0;
    }

    /// <summary>Đi theo path; nếu đang rời ghế thì bước ra ô cạnh ghế trước.</summary>
    bool TickMove(float dt)
    {
        if (leavingSeat)
        {
            if (seat != null && !WalkTo(seat.ApproachPosition, dt)) return false;

            if (seat != null) seat.SetChairVisible(true);
            leavingSeat = false;
            var nav = NavGridRef.I;
            path = nav != null ? nav.FindPath(transform.position, pendingTarget) : null;
            pathIndex = 0;
            return false;
        }

        return MoveAlong(dt);
    }

    /// <summary>Bước lên/khỏi ghế bằng một đoạn đi ngắn, không teleport.</summary>
    bool WalkTo(Vector2 target, float dt)
    {
        Vector2 pos = Vector2.MoveTowards(transform.position, target, walkSpeed * dt);
        transform.position = new Vector3(pos.x, pos.y, 0f);
        return (pos - target).sqrMagnitude < 0.0004f;
    }

    bool SitDown(float dt)
    {
        return WalkTo(SitPoint, dt);
    }

    bool MoveAlong(float dt)
    {
        if (path == null || pathIndex >= path.Count) return true;

        Vector2 pos = transform.position;
        Vector2 target = path[pathIndex];
        pos = Vector2.MoveTowards(pos, target, walkSpeed * dt);
        transform.position = new Vector3(pos.x, pos.y, 0f);

        if ((pos - target).sqrMagnitude < 0.02f)
            pathIndex++;

        return pathIndex >= path.Count;
    }

    void UpdateFacing()
    {
        Vector2 pos = transform.position;
        float dx = pos.x - lastPos.x;
        if (Mathf.Abs(dx) > 0.001f) sr.flipX = dx < 0f;
        if (anim != null) anim.SetMoving((pos - lastPos).sqrMagnitude > 0.000001f);
        lastPos = pos;
    }
}

/// <summary>Truy cập nhanh NavGrid trong scene.</summary>
public static class NavGridRef
{
    static NavGrid cached;
    public static NavGrid I
    {
        get
        {
            if (cached == null) cached = Object.FindAnyObjectByType<NavGrid>();
            return cached;
        }
    }
}
