using System.Collections.Generic;
using UnityEngine;

// Scene 뷰 디버그 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출.
// 셀 타입 외곽선, Spawn/Heart, 심장 제외 칸, 마우스 호버 칸을 표시한다.
public static class GridGizmos
{
    public static void Draw(GridData g, List<Vector2Int> excluded, bool hasHover, Vector2Int hover)
    {
        if (g == null) return;
        Vector3 flat = new Vector3(0.95f, 0.01f, 0.95f);

        // 셀 타입별 외곽선
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                Gizmos.color = ColorOf(g.TypeAt(p));
                Gizmos.DrawWireCube(GridCoord.TileToWorld(p, GridCoord.TopY + 0.01f), flat);
            }

        // 심장 제외 칸 (반투명 하늘색)
        if (excluded != null)
        {
            Gizmos.color = new Color(0f, 1f, 1f, 0.35f);
            foreach (Vector2Int p in excluded)
                Gizmos.DrawCube(GridCoord.TileToWorld(p, GridCoord.TopY + 0.02f), flat);
        }

        // 활성 Spawn들(초록) / Heart(주황)
        Gizmos.color = Color.green;
        foreach (Vector2Int s in g.Spawns) Gizmos.DrawSphere(GridCoord.TileToWorld(s, 1f), 0.3f);
        Gizmos.color = new Color(1f, 0.55f, 0f);
        Gizmos.DrawWireSphere(GridCoord.TileToWorld(g.Heart, 1f), 0.5f);

        // 호버 칸 (노랑)
        if (hasHover)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(GridCoord.TileToWorld(hover, GridCoord.TopY + 0.05f), new Vector3(1f, 0.1f, 1f));
        }
    }

    static Color ColorOf(CellType t)
    {
        switch (t)
        {
            case CellType.Wall: return Color.black;
            case CellType.Block: return Color.white;
            case CellType.Spawn: return Color.green;
            case CellType.Heart: return new Color(1f, 0.55f, 0f);
            default: return Color.gray;
        }
    }
}
