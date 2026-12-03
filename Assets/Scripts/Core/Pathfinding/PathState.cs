using System.Collections.Generic;
using UnityEngine;

// 확정된 실제 그리드의 경로 상태 (순수 C#): BFS 플로우 필드 + 현재 최단 경로 + 갱신 기록.
// GameManager 100줄 제한으로 분리. 7단계 몬스터 이동도 이 Field를 참조한다.
public class PathState
{
    public FlowField Field { get; private set; }
    public List<Vector2Int> Path { get; } = new List<Vector2Int>();
    public int Version { get; private set; }          // 재계산 횟수
    public string Reason { get; private set; } = "-"; // 마지막 재계산 사유 (리셋/배치/회수)

    public void Reset(int width, int height) { Field = new FlowField(width, height); }

    // BFS 거리장·flow 재계산 → 공통 ExtractPath로 현재 최단 경로 추출
    public void Recompute(GridData grid, string reason)
    {
        BfsFlowFieldSolver.Compute(grid, Field);
        Field.ExtractPath(grid.Spawn, grid.Heart, Path);
        Version++;
        Reason = reason;
    }
}
