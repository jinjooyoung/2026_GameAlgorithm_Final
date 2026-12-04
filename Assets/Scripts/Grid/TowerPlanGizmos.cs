using System.Collections.Generic;
using UnityEngine;

// 10단계 T키 자동 배치 결과 Scene 뷰 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출. (지침 2-4)
// 자동 설치된 타워 칸마다 종류 색 이중 테두리 + 설치 순서만큼 쌓인 작은 구 (B키 SolverGizmos와 같은 표기)
public static class TowerPlanGizmos
{
    public static void Draw(IReadOnlyList<TowerPick> picks)
    {
        if (picks == null) return;
        for (int i = 0; i < picks.Count; i++)
        {
            TowerPick p = picks[i];
            Gizmos.color = TowerColors.Of(p.type);
            Vector3 center = GridCoord.TileToWorld(p.tile, GridCoord.TopY + 0.1f);
            Gizmos.DrawWireCube(center, new Vector3(0.95f, 0.02f, 0.95f));
            Gizmos.DrawWireCube(center, new Vector3(0.75f, 0.02f, 0.75f));
            Vector3 top = GridCoord.TileToWorld(p.tile, GridCoord.TopY + 1.6f);
            for (int k = 0; k <= i; k++) Gizmos.DrawSphere(top + Vector3.up * (0.12f * k), 0.05f);
        }
    }
}
