using System.Collections.Generic;
using System.Threading;
using UnityEngine;

// [11단계] 섹션 6: 벤치마크 + 무작위 기준선 (순수 C#). 기획서 13.1·13.2.
// 시드마다 게임과 같은 설정으로 B → (그 미로 위에서) T를 실행하고, 같은 조건의 무작위 100회와 비교한다.
public static class BenchmarkSuite
{
    public const int Gold = 1000, BaselineRuns = 100;

    public static void Run(TestReport r, int[] seeds, CancelFlag cancel)
    {
        r.Section("성능 비교 — 탐욕·무작위 배치보다 좋은지");
        PerformanceNotes notes = new PerformanceNotes();
        r.Info("<color=#FFD54A>무작위 배치(" + BaselineRuns + "회 평균) → 알고리즘 적용 최적 배치</color>");
        foreach (int seed in seeds)
        {
            if (cancel.Requested) break;
            GridData g = new GridData(19, 13);
            Hand hand = new Hand();
            hand.Generate(StageGenerator.Generate(g, seed, out _));
            SolveResult b = RunMaze(g, hand, new SolverLimits().ThreadCount, new SolverLimits().PerRootEvaluations, cancel);
            notes.Record(b);
            RandomBaseline.Run(g, hand, seed, BaselineRuns, out float bAvg, out int bMax);
            GridData built = g.Clone();
            bool bValid = TestGrids.ApplyAndValidate(built, hand.Clone(), b.Placements);
            r.Log("시드 " + seed + "  B 경로 합 : 시작 " + b.StartSum + " → 탐욕 " + b.GreedySum + " → 최종 " + b.BestSum
                   + "  ·  무작위 평균 " + bAvg.ToString("0.0") + " / 최대 " + bMax + "  ·  " + (b.Milliseconds / 1000).ToString("0.00") + "초");
            r.Log("        시도 " + b.Evaluations.ToString("N0") + " · 노드 " + b.Nodes.ToString("N0") + " · 가지치기 " + b.PrunedTotal.ToString("N0")
                   + " (증가 없음 " + b.PrunedNoGain.ToString("N0") + " / 길막 " + b.PrunedBlocked.ToString("N0") + " / 중복 " + b.PrunedDuplicate.ToString("N0") + ")");
            r.Check("시드 " + seed + " B 최종 ≥ 탐욕 · 결과 유효", b.BestSum >= b.GreedySum && bValid, "최종이 무작위 평균 대비 +" + Pct(b.BestSum, bAvg));
            float tBest = TowerBench(r, seed, built, cancel, notes, out float tAvg);
            r.Info("시드 " + seed + " : 미로 경로 " + bAvg.ToString("0.0") + " → " + b.BestSum + "칸  ·  타워 점수 "
                   + tAvg.ToString("0.0") + " → " + tBest.ToString("0.0"));
        }
        if (!cancel.Requested) notes.Append(r, new SolverLimits().ThreadCount, new SolverLimits().PerRootEvaluations);
    }

    // T 실행 + 무작위 기준선 → 최종 점수 반환 (무작위 평균은 out)
    static float TowerBench(TestReport r, int seed, GridData built, CancelFlag cancel, PerformanceNotes notes, out float tAvg)
    {
        TowerPlanResult t = RunTower(built, Gold, new TowerPlanLimits().ThreadCount, new TowerPlanLimits().PerRootEvaluations, cancel);
        notes.Record(t);
        ExposureModel m = new ExposureModel();
        m.Build(built, TowerExactTests.Routes(built), new List<TowerPick>());
        TowerRandomBaseline.Run(m, Gold, seed, BaselineRuns, out tAvg, out float tMax);
        int[] count = new int[TowerData.TypeCount];
        int cost = 0;
        HashSet<Vector2Int> tiles = new HashSet<Vector2Int>();
        bool valid = true;
        foreach (TowerPick p in t.Picks) { count[(int)p.type]++; cost += TowerData.Get(p.type).cost; valid &= built.CanHoldTower(p.tile) && tiles.Add(p.tile); }
        r.Log("        T 점수 : 탐욕 " + t.GreedyScore.ToString("0.0") + " (" + t.GreedyCount + "기) → 백트래킹 " + t.BestScore.ToString("0.0")
               + " (화살 " + count[0] + " / 대포 " + count[1] + " / 저격 " + count[2] + ", 남은 골드 " + t.GoldLeft + ")  ·  무작위 평균 "
               + tAvg.ToString("0.0") + " / 최대 " + tMax.ToString("0.0") + "  ·  " + (t.Milliseconds / 1000).ToString("0.00") + "초");
        r.Check("시드 " + seed + " T 백트래킹 ≥ 탐욕 · 결과 유효", t.BestScore >= t.GreedyScore - 1e-3f && valid && cost <= Gold,
                "무작위 평균 대비 +" + Pct(t.BestScore, tAvg) + ", 상한 가지치기 " + t.PrunedBound.ToString("N0"));
        return t.BestScore;
    }

    static string Pct(float value, float baseline) { return baseline > 0 ? ((value - baseline) / baseline * 100f).ToString("0") + "%" : "-"; }

    public static SolveResult RunMaze(GridData g, Hand hand, int threads, int perRoot, CancelFlag cancel)
    {
        ParallelMazeSearch ps = new ParallelMazeSearch();
        ps.Start(g.Clone(), hand.Clone(), new SolverLimits { ThreadCount = threads, PerRootEvaluations = perRoot });
        while (!ps.IsDone) { if (cancel.Requested) ps.Cancel(); Thread.Sleep(5); }
        return ps.Result;
    }

    public static TowerPlanResult RunTower(GridData g, int gold, int threads, int perRoot, CancelFlag cancel)
    {
        ParallelTowerSearch ps = new ParallelTowerSearch();
        ps.Start(g.Clone(), TowerExactTests.Routes(g), new List<TowerPick>(), gold, new TowerPlanLimits { ThreadCount = threads, PerRootEvaluations = perRoot });
        while (!ps.IsDone) { if (cancel.Requested) ps.Cancel(); Thread.Sleep(5); }
        return ps.Result;
    }
}
