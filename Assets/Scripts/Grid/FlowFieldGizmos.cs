using System.Collections.Generic;
using UnityEngine;

// 플로우 필드 Scene 뷰 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출.
// 칸마다 flow 방향 화살표(심장에 가까울수록 진한 파랑) + 현재 최단 경로(노란 선).
public static class FlowFieldGizmos
{
    static readonly Color Near = new Color(0.1f, 0.45f, 1f, 1f);
    static readonly Color Far = new Color(0.6f, 0.85f, 1f, 0.5f);

    public static void Draw(FlowField f, List<List<Vector2Int>> routes)
    {
        if (f == null) return;
        int max = 1;
        for (int x = 0; x < f.Width; x++)
            for (int y = 0; y < f.Height; y++) max = Mathf.Max(max, f.dist[x, y]);

        float h = GridCoord.TopY + 0.06f;
        for (int x = 0; x < f.Width; x++)
            for (int y = 0; y < f.Height; y++)
            {
                int d = f.flow[x, y];
                if (d < 0) continue;
                Vector2Int dir2 = FlowField.Dirs[d];
                Vector3 dir = new Vector3(dir2.x, 0f, dir2.y);
                Vector3 center = GridCoord.TileToWorld(new Vector2Int(x, y), h);
                Gizmos.color = Color.Lerp(Near, Far, (float)f.dist[x, y] / max);
                Arrow(center - dir * 0.25f, center + dir * 0.35f, dir);
            }

        if (routes == null) return;
        Gizmos.color = Color.yellow; // 스폰별 현재 최단 경로
        foreach (List<Vector2Int> path in routes)
            for (int i = 0; i + 1 < path.Count; i++)
                Gizmos.DrawLine(GridCoord.TileToWorld(path[i], h + 0.05f), GridCoord.TileToWorld(path[i + 1], h + 0.05f));
    }

    static void Arrow(Vector3 from, Vector3 tip, Vector3 dir)
    {
        Vector3 side = new Vector3(-dir.z, 0f, dir.x) * 0.12f;
        Gizmos.DrawLine(from, tip);
        Gizmos.DrawLine(tip, tip - dir * 0.15f + side);
        Gizmos.DrawLine(tip, tip - dir * 0.15f - side);
    }
}
