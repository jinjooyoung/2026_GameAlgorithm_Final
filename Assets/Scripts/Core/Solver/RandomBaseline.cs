using UnityEngine;

// [11단계] B키 무작위 기준선 (순수 C#, static). 기획서 13.2.
// 같은 시작 그리드·보유량에서, 남은 블록 중 무작위 종류·회전·위치를 뽑아 '유효(겹침 없음 + 길막 없음)'할 때만 놓는다.
// 연속 실패가 MaxTries번 쌓이면 더 놓을 수 없다고 보고 종료. 회차 r의 시드 = baseSeed + r (재현 가능).
// 모든 배치를 나열하는 대신 표본 추출로 유효 배치를 찾는다 (100회 × 13블록 기준 수십 ms).
public static class RandomBaseline
{
    const int MaxTries = 300;

    public static void Run(GridData grid, Hand hand, int baseSeed, int runs, out float average, out int best)
    {
        SolverState s = new SolverState();
        long total = 0;
        best = 0;
        for (int r = 0; r < runs; r++)
        {
            int sum = OneRun(s, grid, hand, new System.Random(baseSeed + r));
            total += sum;
            if (sum > best) best = sum;
        }
        average = runs > 0 ? (float)total / runs : 0f;
    }

    static int OneRun(SolverState s, GridData grid, Hand hand, System.Random rng)
    {
        s.Begin(grid, hand);
        s.Evaluate(s.Dists[0], out int sum, out _);
        for (int fails = 0; s.Total > 0 && fails < MaxTries;)
        {
            PieceType type = PickType(s, rng);
            int rot = rng.Next(TetrominoData.RotationCount(type));
            Placement p = new Placement(type, rot, new Vector2Int(rng.Next(s.W), rng.Next(s.H)));
            if (!MoveGenerator.Fits(s, TetrominoData.Cells(type, rot), p.anchor)) { fails++; continue; }
            s.Place(p);
            if (!s.Evaluate(s.Dists[0], out int next, out _)) { s.Undo(p); fails++; continue; }
            sum = next;
            fails = 0;
        }
        return sum;
    }

    // 남은 블록 중 무작위 종류 (보유량 비례)
    static PieceType PickType(SolverState s, System.Random rng)
    {
        int k = rng.Next(s.Total);
        foreach (PieceType t in SolverState.Order)
        {
            if (k < s.Counts[(int)t]) return t;
            k -= s.Counts[(int)t];
        }
        return PieceType.O;
    }
}
