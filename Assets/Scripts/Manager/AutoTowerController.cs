using System.Collections.Generic;
using UnityEngine;

// 10단계 T키 자동 타워 배치 파사드 (순수 C#). GameManager가 TowerBuild에서만 호출한다. (B키 AutoMazeController와 같은 구조)
// Start: 그리드·경로·기존 타워·골드 복사본으로 ParallelTowerSearch를 백그라운드 스레드에서 시작
// Poll : 끝났으면 확정된 조합만 실제로 설치(골드 차감) 후 true. 기존 타워는 유지하고 남은 골드만 사용한다.
public class AutoTowerController : IAutoSearch
{
    public TowerPlanLimits Limits { get; } = new TowerPlanLimits();
    ParallelTowerSearch search;
    TowerPlanResult last = new TowerPlanResult();

    public TowerPlanResult Last => last;                     // 마지막 완료(또는 취소) 결과 — HUD·Gizmo
    public IReadOnlyList<TowerPick> LastPicks => last.Picks;

    public bool Running => search != null;
    public int RootsDone => search != null ? search.RootsDone : 0;
    public int RootsTotal => search != null ? search.RootsTotal : 0;
    public double ElapsedSeconds => search != null ? search.ElapsedSeconds : 0;
    public float Progress => RootsTotal > 0 ? (float)RootsDone / RootsTotal : 0f;
    public string Title => "타워 백트래킹 탐색 중…";
    public string BestLabel => "현재 최선 점수 " + (search != null ? search.CurrentBest : 0f).ToString("0.0");

    public void Start(GridData grid, List<List<Vector2Int>> routes, TowerRegistry towers, int gold, TowerBuilder builder)
    {
        Cancel();
        builder.Deselect();
        List<List<Vector2Int>> routeCopies = new List<List<Vector2Int>>();
        foreach (List<Vector2Int> r in routes) routeCopies.Add(new List<Vector2Int>(r));
        List<TowerPick> existing = new List<TowerPick>();
        foreach (TowerRecord t in towers.All) existing.Add(new TowerPick(t.type, t.tile));
        search = new ParallelTowerSearch();
        search.Start(grid.Clone(), routeCopies, existing, gold, Limits);
    }

    // 끝났으면 결과 설치 후 true (탐색 중에는 입력이 막혀 있어 그리드·골드가 T 누른 시점 그대로임)
    public bool Poll(GridData grid, PlayerState player, TowerBuilder builder)
    {
        if (search == null || !search.IsDone) return false;
        last = search.Result;
        search = null;
        foreach (TowerPick p in last.Picks) builder.PlaceDirect(grid, player, p.type, p.tile);
        return true;
    }

    public void Cancel()
    {
        if (search == null) return;
        search.Cancel();
        search = null;
        last = new TowerPlanResult { HasRun = true, Cancelled = true };
    }

    public void Clear()
    {
        Cancel();
        last = new TowerPlanResult();
    }

    public static string Summary(TowerPlanResult r)
    {
        if (r.Error != null) return "자동 타워 배치 오류: " + r.Error;
        if (r.Picks.Count == 0) return "자동 타워 배치: 설치할 수 있는 타워가 없습니다";
        return "자동 타워 배치: 타워 " + r.Picks.Count + "개, 점수 " + r.BestScore.ToString("0.0") + " (탐욕 " + r.GreedyScore.ToString("0.0")
               + "), 남은 골드 " + r.GoldLeft + " (" + (r.Milliseconds / 1000.0).ToString("0.0") + "초)";
    }
}
