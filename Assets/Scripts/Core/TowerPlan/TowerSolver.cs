using System.Collections.Generic;

// 10단계 T키: 순서 자유 순수 백트래킹 탐색기 (순수 C#). B키 MazeSolver와 같은 모양, 스레드마다 1개 소유.
// Search(depth) = 남은 모든 (칸, 종류) 후보 → 평가·가지치기 → 한계 점수/가격 큰 순 → 하나씩 [설치 → 재귀 → 복원].
// 가지치기: ① 경로를 사거리에 넣는 후보만(ExposureModel) ② 골드 부족 ③ 한계 점수 > 0
//          ④ 분수 배낭 상한 ≤ 최선이면 가지 전체 컷 ⑤ 이미 본 상태 건너뜀(StateHasher, 같은 타워 묶음)
public class TowerSolver
{
    public readonly TowerPlanResult Stats = new TowerPlanResult();
    public readonly List<int> Best = new List<int>(32); // 마지막 탐색의 최선 조합 (후보 번호, 설치 순서)
    public float BestScore { get; private set; }
    public int BestGold { get; private set; }
    public readonly SearchBudget Budget = new SearchBudget();

    const float Eps = 1e-4f;
    readonly TowerPlanState state = new TowerPlanState();
    readonly TowerExpander expander = new TowerExpander();
    readonly StateHasher hasher = new StateHasher();
    readonly List<int> stack = new List<int>(32);
    List<TowerCandidate>[] lists = new List<TowerCandidate>[0];

    public void Begin(ExposureModel model, int gold, List<int> preplaced = null)
    {
        state.Begin(model, gold, preplaced);
        int depth = state.Gold / 50 + 2; // 가장 싼 타워(50G)로 채울 때의 최대 깊이
        if (lists.Length >= depth) return;
        lists = new List<TowerCandidate>[depth];
        for (int i = 0; i < depth; i++) lists[i] = new List<TowerCandidate>(512);
    }

    public void BuildRoots(List<TowerCandidate> roots)
    {
        int saved = BeginUnlimited();
        expander.Expand(state, roots, Stats, Budget);
        Budget.Limit = saved;
    }

    // 탐욕해: 매번 정렬 1순위만 고르는 딥다이브 (기획서 8.2 기본 알고리즘). 끝나면 상태 복원
    public void Greedy(out float score, out int count, out int goldLeft)
    {
        int saved = BeginUnlimited();
        expander.Greedy(state, lists, Stats, Budget, out score, out count, out goldLeft);
        Budget.Limit = saved;
    }

    public void SearchRoot(TowerCandidate root)
    {
        BeginTree();
        Descend(0, root, 0UL);
        if (Budget.HitLimit) Stats.RootsHitLimit++;
    }

    public void SearchAll()
    {
        BeginTree();
        Search(0, 0UL);
    }

    void Search(int depth, ulong key)
    {
        Stats.Nodes++;
        if (state.Score > BestScore + Eps || (state.Score > BestScore - Eps && state.Gold > BestGold)) Record();
        if (depth >= lists.Length || Budget.Stopped()) return;
        List<TowerCandidate> list = lists[depth];
        expander.Expand(state, list, Stats, Budget);
        if (list.Count == 0) return;
        if (state.Score + TowerExpander.FractionalBound(list, state.Gold) <= BestScore + Eps) { Stats.PrunedBound++; return; }
        foreach (TowerCandidate c in list)
        {
            if (Budget.Stopped()) return;
            Descend(depth, c, key);
        }
    }

    // 선택 → 재귀 → 상태 복원 (이미 본 타워 묶음이면 건너뜀)
    void Descend(int depth, TowerCandidate c, ulong key)
    {
        ulong next = key ^ hasher.KeyOf(c.id);
        if (!hasher.Add(next)) { Stats.PrunedDuplicate++; return; }
        state.Place(c.id, c.marginal);
        stack.Add(c.id);
        Search(depth + 1, next);
        stack.RemoveAt(stack.Count - 1);
        state.Undo(c.id, c.marginal);
    }

    void Record()
    {
        BestScore = state.Score;
        BestGold = state.Gold;
        Best.Clear();
        Best.AddRange(stack);
    }

    void BeginTree()
    {
        hasher.Clear();
        stack.Clear();
        Best.Clear();
        BestScore = 0f;
        BestGold = state.Gold;
        Budget.Reset();
    }

    // 첫 수 목록·탐욕해는 상한 없이 끝까지 (호출 측이 반환값으로 상한 복원)
    int BeginUnlimited()
    {
        int saved = Budget.Limit;
        Budget.Limit = int.MaxValue;
        Budget.Reset();
        return saved;
    }
}
