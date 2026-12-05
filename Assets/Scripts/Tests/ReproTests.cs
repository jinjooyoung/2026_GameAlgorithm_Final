using System.Collections.Generic;
using UnityEngine;

// [11단계] 섹션 5: 재현성 (순수 C#). 기획서 13.5. 같은 시드 → 같은 맵·보유량, 스레드 수가 달라도 같은 B·T 결과.
// (빠른 검증을 위해 분기당 시도를 3,000회로 줄여 비교)
public static class ReproTests
{
    const int Seed = 5;

    public static void Run(TestReport r, CancelFlag cancel)
    {
        r.Section("재현성 — 같은 시드면 같은 결과가 나오는지");
        GridData a = new GridData(19, 13), b = new GridData(19, 13);
        Hand ha = new Hand(), hb = new Hand();
        ha.Generate(StageGenerator.Generate(a, Seed, out _));
        hb.Generate(StageGenerator.Generate(b, Seed, out _));
        bool sameMap = a.Heart == b.Heart && a.Spawns[0] == b.Spawns[0] && a.Spawns[1] == b.Spawns[1];
        bool sameHand = true;
        for (int t = 0; t < TetrominoData.TypeCount; t++) sameHand &= ha.Count((PieceType)t) == hb.Count((PieceType)t);
        r.Check("같은 시드 → 같은 맵·보유량", sameMap && sameHand, "심장 " + a.Heart + ", 스폰 " + a.Spawns[0] + " " + a.Spawns[1]);

        SolveResult m1 = BenchmarkSuite.RunMaze(a, ha, 1, 3000, cancel), m4 = BenchmarkSuite.RunMaze(a, ha, 4, 3000, cancel);
        r.Check("B 결과 스레드 1 = 스레드 4", Key(m1.Placements) == Key(m4.Placements), "경로 합 " + m1.BestSum + " / " + m4.BestSum);

        GridData built = a.Clone();
        TestGrids.ApplyAndValidate(built, ha.Clone(), m1.Placements);
        TowerPlanResult t1 = BenchmarkSuite.RunTower(built, 1000, 1, 3000, cancel), t4 = BenchmarkSuite.RunTower(built, 1000, 4, 3000, cancel);
        r.Check("T 결과 스레드 1 = 스레드 4", Key(t1.Picks) == Key(t4.Picks), "점수 " + t1.BestScore.ToString("0.0") + " / " + t4.BestScore.ToString("0.0"));
    }

    static string Key(List<Placement> list)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (Placement p in list) sb.Append(p.type).Append(p.rotation).Append(p.anchor);
        return sb.ToString();
    }

    static string Key(List<TowerPick> list)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (TowerPick p in list) sb.Append(p.type).Append(p.tile);
        return sb.ToString();
    }
}
