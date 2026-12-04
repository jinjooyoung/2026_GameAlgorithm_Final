using System.Collections.Generic;
using UnityEngine;

// 9단계 B키 자동 배치 결과 Scene 뷰 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출. (지침 2-4)
// 배치 순서대로 색이 초록 → 자홍으로 변하는 테두리 + 블록마다 순서만큼 쌓인 작은 구(1번째 = 1개 …).
public static class SolverGizmos
{
    static readonly List<Vector2Int> cells = new List<Vector2Int>(4);

    public static void Draw(IReadOnlyList<Placement> placements)
    {
        if (placements == null) return;
        for (int i = 0; i < placements.Count; i++)
        {
            Placement p = placements[i];
            float t = placements.Count > 1 ? (float)i / (placements.Count - 1) : 0f;
            Gizmos.color = Color.Lerp(Color.green, Color.magenta, t);
            PiecePlacement.GetCells(p.type, p.rotation, p.anchor, cells);
            foreach (Vector2Int c in cells)
            {
                Vector3 center = GridCoord.TileToWorld(c, GridCoord.TopY + 0.6f);
                Gizmos.DrawWireCube(center, new Vector3(0.9f, 0.05f, 0.9f));
            }
            // 순서 표시: 첫 칸 위에 (i+1)개의 구를 세로로 쌓음 (Handles 없이 번호 대신)
            Vector3 top = GridCoord.TileToWorld(cells[0], GridCoord.TopY + 0.8f);
            for (int k = 0; k <= i; k++) Gizmos.DrawSphere(top + Vector3.up * (0.15f * k), 0.06f);
        }
    }
}
