using System.Collections.Generic;

// 9단계 B키: 순서 자유 순수 백트래킹 탐색기 (순수 C#). 스레드마다 1개씩 소유한다(공유 상태 없음).
// Search(depth) = 남은 블록 '모든 종류'의 후보 → 평가·가지치기 → 경로 합 큰 순 정렬 → 하나씩 [배치 → 재귀 → 복원].
//  (블록 순서를 고정하지 않으므로, 미로가 다 지어진 뒤에야 쓸모 있는 블록 자리도 트리 안에 들어온다)
// 가지치기: ① 경로를 덮는 후보만(MoveGenerator) ② 길막 폐기 ③ 경로 합 엄격 증가 아니면 폐기
//          ④ 고유 회전만(TetrominoData) ⑤ 이미 본 맵 상태 건너뜀(StateHasher, 순서만 다른 같은 배치 집합)
public class MazeSolver
{
    public readonly SolveResult Stats = new SolveResult();          // 이 탐색기의 누적 통계 (ParallelMazeSearch가 합산 후 Reset)
    public readonly List<Placement> Best = new List<Placement>(16); // 마지막 탐색의 최선 배치
    public int BestSum { get; private set; }
    public int BestMin { get; private set; }
    public int StartSum { get; private set; }
    public int StartMin { get; private set; }
    public readonly SearchBudget Budget = new SearchBudget(); // 하위 트리 1개당 시도 상한 + 공유 취소 플래그
    public bool Exact { set { expander.Exact = value; } }    // [11단계] 정확 모드 (검증 씬 완전탐색 비교 전용)

    readonly SolverState state = new SolverState();
    readonly CandidateExpander expander = new CandidateExpander();
    readonly StateHasher hasher = new StateHasher();
    readonly List<Placement> stack = new List<Placement>(16);
    List<Candidate>[] lists = new List<Candidate>[0];

    // 그리드·보유량 복사 + 시작 상태 평가 (시작부터 길막이면 false)
    public bool Begin(GridData grid, Hand hand)
    {
        state.Begin(grid, hand);
        if (lists.Length < state.Total + 1)
        {
            lists = new List<Candidate>[state.Total + 1];
            for (int i = 0; i < lists.Length; i++) lists[i] = new List<Candidate>(512);
        }
        bool ok = state.Evaluate(state.Dists[0], out int sum, out int min);
        StartSum = sum;
        StartMin = min;
        return ok;
    }

    // 첫 수(depth 0) 분기 목록: 평가·가지치기·정렬까지 끝낸 후보 (상한 없이 전부)
    public void BuildRoots(List<Candidate> roots)
    {
        int saved = Budget.Limit;
        Budget.Limit = int.MaxValue;
        Budget.Reset();
        expander.Expand(state, state.Dists[0], StartSum, state.Dists[1], roots, Stats, Budget);
        Budget.Limit = saved;
    }

    // 첫 수 root의 하위 트리만 탐색. 분기마다 중복 상태표·시도 예산을 초기화 → 결과가 스레드 실행 순서와 무관
    public void SearchRoot(Candidate root)
    {
        BeginTree();
        Descend(0, root, 0UL);
        if (Budget.HitLimit) Stats.RootsHitLimit++;
    }

    // [11단계] 초기 탐욕해 경로 합 (상한 없이, 상태 복원)
    public int Greedy(out int count)
    {
        int saved = Budget.Limit;
        Budget.Limit = int.MaxValue;
        Budget.Reset();
        int sum = expander.Greedy(state, lists, StartSum, Stats, Budget, out count);
        Budget.Limit = saved;
        return sum;
    }

    // 트리 전체 탐색 (마무리 재탐색용)
    public void SearchAll()
    {
        BeginTree();
        Search(0, state.Dists[0], StartSum, StartMin, 0UL);
    }

    void Search(int depth, int[] dist, int sum, int min, ulong key)
    {
        Stats.Nodes++;
        if (sum > BestSum || (sum == BestSum && min > BestMin)) { BestSum = sum; BestMin = min; Best.Clear(); Best.AddRange(stack); }
        if (depth == lists.Length - 1 || Budget.Stopped()) return;
        List<Candidate> list = lists[depth];
        expander.Expand(state, dist, sum, state.Dists[depth + 1], list, Stats, Budget);
        foreach (Candidate c in list)
        {
            if (Budget.Stopped()) return;
            Descend(depth, c, key);
        }
    }

    // 선택 → 재귀 → 상태 복원 (이미 본 맵 상태면 건너뜀)
    void Descend(int depth, Candidate c, ulong key)
    {
        ulong next = key ^ hasher.KeyOf(c.placement);
        if (!hasher.Add(next)) { Stats.PrunedDuplicate++; return; }
        int[] dist = state.Dists[depth + 1];
        state.Place(c.placement);
        state.Evaluate(dist, out _, out _); // 자식 상태 dist 복원 (후보 평가 때 스크래치가 덮였으므로)
        stack.Add(c.placement);
        Search(depth + 1, dist, c.sum, c.min, next);
        stack.RemoveAt(stack.Count - 1);
        state.Undo(c.placement);
    }

    void BeginTree()
    {
        hasher.Clear();
        stack.Clear();
        Best.Clear();
        BestSum = StartSum;
        BestMin = StartMin;
        Budget.Reset();
    }
}
