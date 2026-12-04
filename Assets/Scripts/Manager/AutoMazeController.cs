using System.Collections.Generic;

// 9단계 B키 자동 미로 배치 파사드 (순수 C#). GameManager가 MazeBuild에서만 호출한다.
// Start: 실제 그리드·보유량 복사본으로 ParallelMazeSearch를 백그라운드 스레드에서 시작 (프레임 멈춤 없음)
// Poll : 매 프레임 완료 확인 → 끝났으면 확정된 최적 배치만 실제 그리드에 일괄 기록 + 쓴 만큼 보유량 차감
// 기존 블록은 그대로 두고 남은 보유량으로만 추가 배치한다 (회수 없음). 필드 재계산·뷰 갱신은 GameManager가 한다.
public class AutoMazeController : IAutoSearch
{
    public SolverLimits Limits { get; } = new SolverLimits();
    ParallelMazeSearch search;
    SolveResult last = new SolveResult();

    public bool Running => search != null;
    public SolveResult Last => last;                                // 마지막 완료(또는 취소) 결과 — HUD·Gizmo
    public IReadOnlyList<Placement> LastPlacements => last.Placements;

    // 진행 상황 (로딩 UI·HUD)
    public int RootsDone => search != null ? search.RootsDone : 0;
    public int RootsTotal => search != null ? search.RootsTotal : 0;
    public int CurrentBest => search != null ? search.CurrentBest : 0;
    public double ElapsedSeconds => search != null ? search.ElapsedSeconds : 0;
    public float Progress => RootsTotal > 0 ? (float)RootsDone / RootsTotal : 0f;
    public string Title => "미로 백트래킹 탐색 중…";
    public string BestLabel => "현재 최선 " + CurrentBest + "칸";

    public void Start(GridData grid, Hand hand, MazeBuilder builder)
    {
        Cancel();
        builder.Deselect(); // 고스트가 결과를 가리지 않도록
        search = new ParallelMazeSearch();
        search.Start(grid.Clone(), hand.Clone(), Limits);
    }

    // 끝났으면 결과 반영 후 true (탐색 중에는 입력이 막혀 있어 그리드가 B 누른 시점 그대로임)
    public bool Poll(GridData grid, Hand hand, MazeBuilder builder)
    {
        if (search == null || !search.IsDone) return false;
        last = search.Result;
        search = null;
        foreach (Placement p in last.Placements)
        {
            hand.Take(p.type);
            builder.PlaceDirect(grid, p.type, p.rotation, p.anchor);
        }
        return true;
    }

    // R키 취소 / 리셋 / 플레이 종료: 스레드에 중단 신호만 보내고 결과는 버림 (스레드는 곧 스스로 끝남)
    public void Cancel()
    {
        if (search == null) return;
        search.Cancel();
        search = null;
        last = new SolveResult { HasRun = true, Cancelled = true };
    }

    // 리셋·시드 변경 시 이전 결과 표시 지우기
    public void Clear()
    {
        Cancel();
        last = new SolveResult();
    }

    // 토스트 문구
    public static string Summary(SolveResult r)
    {
        if (r.Error != null) return "자동 배치 오류: " + r.Error;
        if (r.Placements.Count == 0) return "자동 배치: 경로를 더 늘릴 수 있는 배치가 없습니다";
        return "자동 배치: 블록 " + r.Placements.Count + "개, 경로 합 " + r.StartSum + " → " + r.BestSum
               + " (시도 " + r.Evaluations.ToString("N0") + "회, " + (r.Milliseconds / 1000.0).ToString("0.0") + "초)";
    }
}
