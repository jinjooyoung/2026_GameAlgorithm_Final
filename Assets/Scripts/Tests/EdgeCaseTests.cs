using System.Collections.Generic;
using UnityEngine;

// [11단계] 섹션 4: 경계 사례 (순수 C#). 기획서 13.4.
public static class EdgeCaseTests
{
    public static void Run(TestReport r)
    {
        r.Section("경계 상황 — 배치 불가·골드 부족 등 예외 처리");
        AllPlacementsBlock(r);
        CannotUseAll(r);
        NoGold(r);
        OccupiedTile(r);
    }

    // 7×3(내부 1줄 통로): 어떤 블록도 길을 막지 않고는 놓을 수 없음 → B는 아무것도 놓지 않고 그리드도 그대로
    static void AllPlacementsBlock(TestReport r)
    {
        GridData g = TestGrids.Small(7, 3);
        int before = TestGrids.PathSum(g);
        MazeSolver s = new MazeSolver();
        s.Begin(g, TestGrids.HandOf(PieceType.I, PieceType.O, PieceType.T));
        s.SearchAll();
        r.Check("모든 배치가 길을 막는 맵", s.Best.Count == 0 && TestGrids.PathSum(g) == before,
                "배치 " + s.Best.Count + "개, 경로 " + before + " → " + TestGrids.PathSum(g) + " (변경 없음이어야 함)");
    }

    // 7×5에 블록 7개: 다 못 놓음 → 가능한 만큼만, 결과는 유효
    static void CannotUseAll(TestReport r)
    {
        PieceType[] pieces = { PieceType.O, PieceType.O, PieceType.O, PieceType.O, PieceType.O, PieceType.I, PieceType.I };
        GridData g = TestGrids.Small();
        MazeSolver s = new MazeSolver();
        s.Begin(g, TestGrids.HandOf(pieces));
        s.SearchAll();
        bool valid = TestGrids.ApplyAndValidate(g.Clone(), TestGrids.HandOf(pieces), s.Best);
        r.Check("블록을 다 쓸 수 없는 경우", valid && s.Best.Count < pieces.Length,
                pieces.Length + "개 중 " + s.Best.Count + "개 배치, 경로 " + s.BestSum + ", 결과 유효 " + valid);
    }

    // 골드 40 (가장 싼 타워 50G 미만) → T는 설치 0기
    static void NoGold(TestReport r)
    {
        GridData g = Stage(0);
        ExposureModel m = Model(g, new List<TowerPick>());
        TowerSolver s = new TowerSolver();
        s.Begin(m, 40);
        s.SearchAll();
        r.Check("골드 부족 (40G)", s.Best.Count == 0, "설치 " + s.Best.Count + "기 (0이어야 함)");
    }

    // 이미 타워가 있는 칸은 후보에서 빠지고, 결과에 같은 칸이 두 번 나오지 않음
    static void OccupiedTile(TestReport r)
    {
        GridData g = Stage(0);
        Vector2Int tile = Model(g, new List<TowerPick>()).PickOf(Model(g, new List<TowerPick>()).CandidateIds[0]).tile;
        Cell c = g.Get(tile);
        c.towerId = 0;
        g.Set(tile, c);
        ExposureModel m = Model(g, new List<TowerPick> { new TowerPick(TowerType.Arrow, tile) });
        TowerSolver s = new TowerSolver();
        s.Begin(m, 300);
        s.SearchAll();
        bool excluded = !m.CandidateIds.Exists(id => m.PickOf(id).tile == tile);
        HashSet<Vector2Int> used = new HashSet<Vector2Int>();
        bool distinct = true;
        foreach (int id in s.Best) distinct &= m.PickOf(id).tile != tile && used.Add(m.PickOf(id).tile);
        r.Check("이미 타워가 있는 칸 제외", excluded && distinct, "칸 " + tile + " 후보 제외 " + excluded + ", 중복 설치 없음 " + distinct);
    }

    static GridData Stage(int seed)
    {
        GridData g = new GridData(19, 13);
        StageGenerator.Generate(g, seed, out _);
        return g;
    }

    static ExposureModel Model(GridData g, List<TowerPick> existing)
    {
        ExposureModel m = new ExposureModel();
        m.Build(g, TowerExactTests.Routes(g), existing);
        return m;
    }
}
