using System.Collections.Generic;

// 9단계 B키 자동 미로 배치 파사드 (순수 C#). GameManager가 MazeBuild에서만 호출한다.
// 1) MazeSolver로 가상 상태에서 백트래킹 → 2) 확정된 최적 배치만 실제 그리드에 일괄 기록 → 3) 쓴 만큼 보유량 차감.
// 기존 블록은 그대로 두고 남은 보유량으로만 추가 배치한다 (회수 없음). 필드 재계산·뷰 갱신은 GameManager가 한다.
public class AutoMazeController
{
    readonly MazeSolver solver = new MazeSolver();

    public SolveResult Last => solver.Result;               // HUD·Gizmo가 읽는 마지막 탐색 결과
    public IReadOnlyList<Placement> LastPlacements => solver.Result.Placements;

    public SolveResult Run(GridData grid, Hand hand, MazeBuilder builder)
    {
        builder.Deselect(); // 고스트가 자동 배치 결과를 가리지 않도록
        SolveResult r = solver.Solve(grid, hand);
        foreach (Placement p in r.Placements)
        {
            hand.Take(p.type);
            builder.PlaceDirect(grid, p.type, p.rotation, p.anchor);
        }
        return r;
    }

    // 리셋·시드 변경 시 이전 결과 표시 지우기
    public void Clear() { solver.Result.Reset(); }

    // 토스트 문구
    public static string Summary(SolveResult r)
    {
        if (r.PiecesAvailable == 0) return "자동 배치: 남은 보유 블록이 없습니다";
        if (r.Placements.Count == 0) return "자동 배치: 경로를 더 늘릴 수 있는 배치가 없습니다";
        return "자동 배치: 블록 " + r.Placements.Count + "개, 경로 합 " + r.StartSum + " → " + r.BestSum
               + " (시도 " + r.Evaluations + "회, " + r.Milliseconds.ToString("0") + "ms)";
    }
}
