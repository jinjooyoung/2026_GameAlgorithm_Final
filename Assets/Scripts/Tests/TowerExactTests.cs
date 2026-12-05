using System.Collections.Generic;
using UnityEngine;

// [11단계] 섹션 3: T키 완전탐색 비교 (순수 C#). 기획서 13.3을 T키에 적용.
// 실제 스테이지(블록 없음)에서 골드 150으로 가능한 모든 조합(최대 3기)을 무차별 나열해 최적 점수를 구하고,
// 백트래킹(상한 없음, 분수 배낭 상한 포함)이 같은 점수를 내는지 확인 → 분수 배낭 상한이 최적해를 자르지 않음을 검증.
public static class TowerExactTests
{
    const int Gold = 150;

    public static void Run(TestReport r)
    {
        r.Section("T키 백트래킹 — 타워 자동 배치가 최적인지 (완전탐색과 비교)");
        foreach (int seed in new[] { 0, 3, 7 })
        {
            GridData g = new GridData(19, 13);
            StageGenerator.Generate(g, seed, out _);
            ExposureModel m = new ExposureModel();
            m.Build(g, Routes(g), new List<TowerPick>());
            double brute = Brute(m, new List<int>(), 0, Gold, out long combos);
            TowerSolver s = new TowerSolver();
            s.Budget.Limit = int.MaxValue;
            s.Begin(m, Gold);
            s.SearchAll();
            double found = m.SetScore(s.Best);
            r.Check("시드 " + seed + " 백트래킹 = 전수 최적", System.Math.Abs(found - brute) < 1e-3,
                    "전수 " + brute.ToString("0.000") + " (" + combos + "개 조합) / 백트래킹 " + found.ToString("0.000")
                    + "  ·  상한 가지치기 " + s.Stats.PrunedBound);
        }
    }

    public static List<List<Vector2Int>> Routes(GridData g)
    {
        FlowField f = TestGrids.Field(g);
        List<List<Vector2Int>> routes = new List<List<Vector2Int>>();
        foreach (Vector2Int s in g.Spawns)
        {
            List<Vector2Int> path = new List<Vector2Int>();
            f.ExtractPath(s, g.Heart, path);
            routes.Add(path);
        }
        return routes;
    }

    // 후보 번호 오름차순으로 조합 나열 (같은 칸에 2기 금지, 골드 이내)
    static double Brute(ExposureModel m, List<int> chosen, int from, int gold, out long combos)
    {
        combos = 1;
        double best = m.SetScore(chosen);
        for (int i = from; i < m.CandidateIds.Count; i++)
        {
            int id = m.CandidateIds[i];
            if (m.CostOf(id) > gold || chosen.Exists(c => m.CellOf(c) == m.CellOf(id))) continue;
            chosen.Add(id);
            best = System.Math.Max(best, Brute(m, chosen, i + 1, gold - m.CostOf(id), out long sub));
            combos += sub;
            chosen.RemoveAt(chosen.Count - 1);
        }
        return best;
    }
}
