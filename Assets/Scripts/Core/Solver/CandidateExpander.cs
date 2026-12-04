using System.Collections.Generic;

// 백트래킹 한 노드의 '자식 후보 펼치기' (순수 C#). MazeSolver 100줄 제한으로 분리.
// 남은 모든 종류의 후보 생성(가지치기 ①) → 후보마다 가상 배치 + BFS 1회 → ② 길막 폐기 ③ 경로 합 엄격 증가 아니면 폐기
// → 통과분만 남겨 경로 합 큰 순 정렬 (자르지 않고 순서만 바꿈: 상한에 걸려도 좋은 해부터 탐색)
public class CandidateExpander
{
    readonly MoveGenerator generator = new MoveGenerator();
    static readonly ScoreDesc ByScoreDesc = new ScoreDesc();

    // 경로 합 큰 순 → 같으면 짧은 쪽 경로가 긴 순 (비교자 재사용, 할당 없음)
    class ScoreDesc : IComparer<Candidate>
    {
        public int Compare(Candidate a, Candidate b) { return a.sum != b.sum ? b.sum.CompareTo(a.sum) : b.min.CompareTo(a.min); }
    }

    public void Expand(SolverState state, int[] dist, int sum, int[] scratch, List<Candidate> list, SolveResult stats, SearchBudget budget)
    {
        list.Clear();
        generator.CollectRoutes(state, dist);
        foreach (PieceType t in SolverState.Order)
            if (state.Counts[(int)t] > 0) stats.SkippedFit += generator.AddCandidates(state, t, list);
        int keep = 0;
        for (int i = 0; i < list.Count && !budget.Stopped(); i++)
        {
            Candidate c = list[i];
            state.Place(c.placement);
            stats.Evaluations++;
            budget.Used++;
            bool ok = state.Evaluate(scratch, out c.sum, out c.min);
            state.Undo(c.placement);
            if (!ok) stats.PrunedBlocked++;
            else if (c.sum <= sum) stats.PrunedNoGain++;
            else list[keep++] = c;
        }
        list.RemoveRange(keep, list.Count - keep);
        list.Sort(ByScoreDesc);
    }
}

// 하위 트리 1개의 시도 예산 + 공유 취소 플래그 확인
public class SearchBudget
{
    public int Limit = 20000;
    public int Used;
    public bool HitLimit;
    public CancelFlag Cancel;

    public void Reset() { Used = 0; HitLimit = false; }

    public bool Stopped()
    {
        if (Cancel != null && Cancel.Requested) return true;
        if (Used < Limit) return false;
        HitLimit = true;
        return true;
    }
}
