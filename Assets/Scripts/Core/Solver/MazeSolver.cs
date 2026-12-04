using System.Collections.Generic;
using System.Diagnostics;

// 9단계 B키: 남은 보유 블록으로 두 스폰 경로 합을 최대화하는 순수 백트래킹 (순수 C#).
// Search(depth) = 선택(배치) → 재귀 → 상태 복원(Undo). depth번째 블록마다 [후보 배치들 + 이 블록 건너뛰기] 분기.
// 가지치기: ① 경로를 덮는 후보만 생성(MoveGenerator) ② 길막이면 폐기 ③ 경로 합이 늘지 않으면 폐기(엄격 증가)
//          ④ 고유 회전만(TetrominoData) ⑤ 같은 종류 연속 블록은 정렬 키 오름차순만(순서만 다른 중복 배제)
// 후보는 경로 합이 큰 순서로 시도 → 상한에 걸려도 첫 해가 좋은 해. 상한 도달 시 그때까지의 최선해 반환.
public class MazeSolver
{
    const int SkipKey = int.MaxValue; // 직전 동종 블록을 건너뜀 → 이번 블록도 건너뛰기만 허용

    public SolveResult Result { get; } = new SolveResult();
    public SolverLimits Limits { get; } = new SolverLimits();

    readonly SolverState state = new SolverState();
    readonly MoveGenerator generator = new MoveGenerator();
    readonly List<Placement> stack = new List<Placement>(16);
    List<Candidate>[] lists = new List<Candidate>[0];
    static readonly ScoreDesc ByScoreDesc = new ScoreDesc(); // 정렬 비교자 재사용 (할당 없음)

    // 경로 합 큰 순 → 같으면 짧은 쪽 경로가 긴 순
    class ScoreDesc : IComparer<Candidate>
    {
        public int Compare(Candidate a, Candidate b) { return a.sum != b.sum ? b.sum.CompareTo(a.sum) : b.min.CompareTo(a.min); }
    }

    public SolveResult Solve(GridData grid, Hand hand)
    {
        Stopwatch watch = Stopwatch.StartNew();
        Result.Reset();
        Result.HasRun = true;
        state.Begin(grid, hand);
        EnsureLists(state.Pieces.Count + 1);
        stack.Clear();
        Result.PiecesAvailable = state.Pieces.Count;
        if (state.Evaluate(state.Dists[0], out int sum, out int min))
        {
            Result.StartSum = Result.BestSum = sum;
            Result.BestMin = min;
            Search(0, state.Dists[0], sum, min, -1);
        }
        Result.Milliseconds = watch.Elapsed.TotalMilliseconds;
        return Result;
    }

    void Search(int depth, int[] dist, int sum, int min, int lastKey)
    {
        Result.Nodes++;
        if (sum > Result.BestSum || (sum == Result.BestSum && min > Result.BestMin)) RecordBest(sum, min);
        if (depth == state.Pieces.Count) return;
        if (Result.Evaluations >= Limits.MaxEvaluations) { Result.HitLimit = true; return; }

        PieceType type = state.Pieces[depth];
        bool sameAsPrev = depth > 0 && state.Pieces[depth - 1] == type;
        if (!(sameAsPrev && lastKey == SkipKey))
        {
            List<Candidate> list = lists[depth];
            Result.SkippedFit += generator.Generate(state, dist, type, list);
            int[] next = state.Dists[depth + 1];
            ScoreCandidates(list, next, sum, sameAsPrev ? lastKey : -1);
            list.Sort(ByScoreDesc);
            foreach (Candidate c in list)
            {
                if (Result.Evaluations >= Limits.MaxEvaluations) { Result.HitLimit = true; break; }
                state.Place(c.placement);                    // 선택
                state.Evaluate(next, out _, out _);          // 자식 상태 dist 복원 (스크래치가 덮였으므로)
                stack.Add(c.placement);
                Search(depth + 1, next, c.sum, c.min, c.placement.Key); // 재귀
                stack.RemoveAt(stack.Count - 1);
                state.Undo(c.placement);                     // 상태 복원
            }
        }
        bool nextSame = depth + 1 < state.Pieces.Count && state.Pieces[depth + 1] == type;
        Search(depth + 1, dist, sum, min, nextSame ? SkipKey : -1); // 이 블록 건너뛰기
    }

    // 후보마다 가상 배치 → BFS 1회 → 가지치기 판정. 통과한 후보만 남기고 점수 기록
    void ScoreCandidates(List<Candidate> list, int[] scratch, int sum, int minKey)
    {
        int keep = 0;
        for (int i = 0; i < list.Count; i++)
        {
            Candidate c = list[i];
            if (c.placement.Key <= minKey) { Result.PrunedDuplicate++; continue; }
            if (Result.Evaluations >= Limits.MaxEvaluations) { Result.HitLimit = true; break; }
            state.Place(c.placement);
            Result.Evaluations++;
            bool ok = state.Evaluate(scratch, out c.sum, out c.min);
            state.Undo(c.placement);
            if (!ok) { Result.PrunedBlocked++; continue; }
            if (c.sum <= sum) { Result.PrunedNoGain++; continue; }
            list[keep++] = c;
        }
        list.RemoveRange(keep, list.Count - keep);
    }

    void RecordBest(int sum, int min)
    {
        Result.BestSum = sum;
        Result.BestMin = min;
        Result.Placements.Clear();
        Result.Placements.AddRange(stack);
    }

    void EnsureLists(int n)
    {
        if (lists.Length >= n) return;
        lists = new List<Candidate>[n];
        for (int i = 0; i < n; i++) lists[i] = new List<Candidate>(512);
    }
}
