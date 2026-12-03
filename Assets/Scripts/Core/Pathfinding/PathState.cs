using System.Collections.Generic;
using UnityEngine;

// 확정된 실제 그리드의 경로 상태 (순수 C#): BFS 플로우 필드 + 스폰별 현재 최단 경로 + 갱신 기록.
// 스폰이 여러 개여도 심장 기준 역방향 BFS 1회로 필드를 만들고, 각 스폰은 같은 flow를 따라 경로만 추출한다.
public class PathState
{
    public FlowField Field { get; private set; }
    public List<List<Vector2Int>> Routes { get; } = new List<List<Vector2Int>>(); // 스폰별 경로 (Spawns 순서)
    public int Version { get; private set; }          // 재계산 횟수
    public string Reason { get; private set; } = "-"; // 마지막 재계산 사유 (리셋/배치/회수)

    public void Reset(int width, int height) { Field = new FlowField(width, height); }

    // BFS 1회 → 스폰마다 공통 ExtractPath로 경로 추출
    public void Recompute(GridData grid, string reason)
    {
        BfsFlowFieldSolver.Compute(grid, Field);
        while (Routes.Count < grid.Spawns.Length) Routes.Add(new List<Vector2Int>());
        while (Routes.Count > grid.Spawns.Length) Routes.RemoveAt(Routes.Count - 1);
        for (int i = 0; i < grid.Spawns.Length; i++) Field.ExtractPath(grid.Spawns[i], grid.Heart, Routes[i]);
        Version++;
        Reason = reason;
    }
}
