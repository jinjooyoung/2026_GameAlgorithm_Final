using System.Collections.Generic;
using UnityEngine;

// [11단계] 섹션 2: B키 소형 맵 완전탐색 비교 (순수 C#). 기획서 13.3.
// 무차별 전수 나열(블록마다 '모든 유효 위치 또는 안 놓기')로 진짜 최적값을 구하고,
//  ⓐ 정확 모드 백트래킹(가지치기 ①③ 해제)은 같아야 PASS  ⓑ 일반 모드(게임 설정)는 최적값 대비 차이(gap)를 기록.
// 결과 배치는 실제로 놓아 보며 겹침·보유량 초과·길막을 다시 검사한다.
public static class MazeExactTests
{
    // 7×5(기획서) 4가지 + 9×7(조금 더 넓은 맵) 3가지
    static readonly (int w, int h, PieceType[] pieces)[] Cases =
    {
        (7, 5, new[] { PieceType.I, PieceType.O }),
        (7, 5, new[] { PieceType.T, PieceType.L, PieceType.S }),
        (7, 5, new[] { PieceType.O, PieceType.O, PieceType.Z }),
        (7, 5, new[] { PieceType.J, PieceType.I, PieceType.T }),
        (9, 7, new[] { PieceType.I, PieceType.L }),
        (9, 7, new[] { PieceType.O, PieceType.O, PieceType.O }),
        (9, 7, new[] { PieceType.I, PieceType.I, PieceType.O }),
    };

    public static void Run(TestReport r)
    {
        r.Section("B키 백트래킹 — 미로 자동 배치가 최적인지 (완전탐색과 비교)");
        foreach (var c in Cases)
        {
            PieceType[] pieces = c.pieces;
            GridData g = TestGrids.Small(c.w, c.h);
            string name = c.w + "×" + c.h + " 블록 " + string.Join("·", pieces);
            int optimum = BruteForce(g, new List<PieceType>(pieces), 0, out long states);
            int exact = Solve(g, pieces, true, out bool exactValid);
            int normal = Solve(g, pieces, false, out bool normalValid);
            r.Check(name + " 정확 모드 = 전수 최적", exact == optimum && exactValid,
                    "전수 " + optimum + " (" + states + "개 상태) / 정확 모드 " + exact);
            r.Check(name + " 일반 모드 결과 유효", normalValid,
                    "일반 모드 " + normal + "  ·  gap " + (optimum - normal) + "칸");
        }
    }

    // 정확/일반 모드 백트래킹 (상한 없음) → 최선 경로 길이, 결과 배치 재검증 여부
    static int Solve(GridData g, PieceType[] pieces, bool exact, out bool valid)
    {
        MazeSolver s = new MazeSolver { Exact = exact };
        s.Budget.Limit = int.MaxValue;
        s.Begin(g, TestGrids.HandOf(pieces));
        s.SearchAll();
        GridData check = g.Clone();
        valid = TestGrids.ApplyAndValidate(check, TestGrids.HandOf(pieces), s.Best) && TestGrids.PathSum(check) == s.BestSum;
        return s.BestSum;
    }

    // 블록 i를 '안 놓기' 또는 '모든 유효 위치'에 놓아 보는 완전 나열 (그리드를 직접 바꾸고 되돌림)
    static int BruteForce(GridData g, List<PieceType> pieces, int i, out long states)
    {
        states = 1;
        int best = TestGrids.PathSum(g);
        if (i == pieces.Count) return best;
        best = System.Math.Max(best, BruteForce(g, pieces, i + 1, out long skip));
        states += skip;
        List<Vector2Int> cells = new List<Vector2Int>(4);
        for (int rot = 0; rot < TetrominoData.RotationCount(pieces[i]); rot++)
            for (int x = 0; x < g.Width; x++)
                for (int y = 0; y < g.Height; y++)
                {
                    PiecePlacement.GetCells(pieces[i], rot, new Vector2Int(x, y), cells);
                    if (PiecePlacement.CheckFit(g, cells, StageGenerator.EntranceFronts(g)) != FitResult.Ok) continue;
                    BlockEditor.Place(g, cells, pieces[i], 1000 + i);
                    if (TestGrids.PathSum(g) >= 0)
                    {
                        best = System.Math.Max(best, BruteForce(g, pieces, i + 1, out long sub));
                        states += sub;
                    }
                    BlockEditor.Remove(g, 1000 + i, out _);
                }
        return best;
    }
}
