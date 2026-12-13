using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lưới đi được 40x22 (1 ô = 1 tile). Builder ghi các ô bị chặn vào đây,
/// khách hàng dùng A* để tìm đường (không cần NavMesh).
/// </summary>
public class NavGrid : MonoBehaviour
{
    public const int W = 40;
    public const int H = 22;

    public bool[] blocked = new bool[W * H];

    public bool Walkable(int x, int y)
    {
        return x >= 0 && y >= 0 && x < W && y < H && !blocked[y * W + x];
    }

    public void Block(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < W && y < H) blocked[y * W + x] = true;
    }

    public void BlockRect(int x0, int y0, int w, int h)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
                Block(x, y);
    }

    public void ClearAll()
    {
        for (int i = 0; i < blocked.Length; i++) blocked[i] = false;
    }

    public static Vector2 CellCenter(int x, int y) => new Vector2(x + 0.5f, y + 0.5f);

    /// <summary>Tìm đường (A* 8 hướng). Trả về danh sách điểm world, không gồm điểm xuất phát.</summary>
    public List<Vector2> FindPath(Vector2 from, Vector2 to)
    {
        int sx = Mathf.FloorToInt(from.x);
        int sy = Mathf.FloorToInt(from.y);
        int tx = Mathf.FloorToInt(to.x);
        int ty = Mathf.FloorToInt(to.y);

        if (!Walkable(sx, sy) && !NearestWalkable(sx, sy, out sx, out sy)) return null;
        if (!Walkable(tx, ty) && !NearestWalkable(tx, ty, out tx, out ty)) return null;

        int start = sy * W + sx;
        int goal = ty * W + tx;

        var g = new float[W * H];
        var f = new float[W * H];
        var came = new int[W * H];
        var closed = new bool[W * H];
        for (int i = 0; i < g.Length; i++) { g[i] = float.MaxValue; f[i] = float.MaxValue; came[i] = -1; }

        var open = new List<int>(128);
        g[start] = 0f;
        f[start] = Heuristic(sx, sy, tx, ty);
        open.Add(start);

        int guard = 0;
        while (open.Count > 0 && guard++ < 20000)
        {
            int best = 0;
            for (int i = 1; i < open.Count; i++)
                if (f[open[i]] < f[open[best]]) best = i;

            int cur = open[best];
            open.RemoveAt(best);

            if (cur == goal) return Reconstruct(came, cur, sx, sy);

            closed[cur] = true;
            int cx = cur % W;
            int cy = cur / W;

            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = cx + dx;
                    int ny = cy + dy;
                    if (!Walkable(nx, ny)) continue;

                    // không cắt chéo góc
                    if (dx != 0 && dy != 0 && (!Walkable(cx + dx, cy) || !Walkable(cx, cy + dy))) continue;

                    int ni = ny * W + nx;
                    if (closed[ni]) continue;

                    float cost = g[cur] + ((dx != 0 && dy != 0) ? 1.4142f : 1f);
                    if (cost >= g[ni]) continue;

                    g[ni] = cost;
                    f[ni] = cost + Heuristic(nx, ny, tx, ty);
                    came[ni] = cur;

                    if (!open.Contains(ni)) open.Add(ni);
                }
            }
        }

        return null;
    }

    static float Heuristic(int x, int y, int tx, int ty)
    {
        int dx = Mathf.Abs(x - tx);
        int dy = Mathf.Abs(y - ty);
        return dx + dy + (1.4142f - 2f) * Mathf.Min(dx, dy);
    }

    List<Vector2> Reconstruct(int[] came, int cur, int sx, int sy)
    {
        var cells = new List<Vector2>();
        int guard = 0;
        while (cur != -1 && guard++ < 2000)
        {
            int x = cur % W;
            int y = cur / W;
            if (!(x == sx && y == sy)) cells.Add(CellCenter(x, y));
            cur = came[cur];
        }
        cells.Reverse();
        return cells;
    }

    bool NearestWalkable(int x, int y, out int ox, out int oy)
    {
        for (int r = 1; r <= 6; r++)
        {
            for (int dy = -r; dy <= r; dy++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    if (Mathf.Abs(dx) != r && Mathf.Abs(dy) != r) continue;
                    int nx = x + dx, ny = y + dy;
                    if (Walkable(nx, ny)) { ox = nx; oy = ny; return true; }
                }
            }
        }
        ox = x; oy = y;
        return false;
    }
}
