using System.Collections.Generic;

// T키 백트래킹 한 노드의 '자식 후보 펼치기' (순수 C#). TowerSolver 100줄 제한으로 분리. (B키 CandidateExpander 대응)
// 빈 칸의 후보마다: ② 골드 부족 폐기 → 한계 점수 계산(시도 1회) → ③ 한계 점수 > 0 → 한계 점수/가격 큰 순 정렬
// 정렬 1순위만 따라가면 기획서 8.2의 탐욕 알고리즘과 같다 (첫 딥다이브 = 탐욕해).
public class TowerExpander
{
    static readonly RatioDesc ByRatioDesc = new RatioDesc();

    // 한계 점수/가격 큰 순 → 같으면 후보 번호 작은 순 (결정적 결과)
    class RatioDesc : IComparer<TowerCandidate>
    {
        public int Compare(TowerCandidate a, TowerCandidate b) { return a.ratio != b.ratio ? b.ratio.CompareTo(a.ratio) : a.id.CompareTo(b.id); }
    }

    public void Expand(TowerPlanState s, List<TowerCandidate> list, TowerPlanResult stats, SearchBudget budget)
    {
        list.Clear();
        foreach (int id in s.Model.CandidateIds)
        {
            if (!s.Free[s.Model.CellOf(id)]) continue;                       // 이미 타워가 놓인 칸 (같은 칸의 다른 종류 포함)
            int cost = s.Model.CostOf(id);
            if (cost > s.Gold) { stats.PrunedGold++; continue; }           // ② 골드 부족
            if (budget.Stopped()) break;
            stats.Evaluations++;
            budget.Used++;
            float m = s.Marginal(id);
            if (m <= 0f) continue;                                          // ③ 점수가 늘지 않음
            list.Add(new TowerCandidate { id = id, cost = cost, marginal = m, ratio = m / cost });
        }
        list.Sort(ByRatioDesc);
    }

    // 탐욕해: 매번 정렬 1순위만 고르는 딥다이브 (기획서 8.2 기본 알고리즘). 점수·개수·남은 골드를 잰 뒤 상태 복원
    public void Greedy(TowerPlanState s, List<TowerCandidate>[] lists, TowerPlanResult stats, SearchBudget budget,
                       out float score, out int count, out int goldLeft)
    {
        count = 0;
        while (count < lists.Length)
        {
            Expand(s, lists[count], stats, budget);
            if (lists[count].Count == 0) break;
            s.Place(lists[count][0].id, lists[count][0].marginal);
            count++;
        }
        score = s.Score;
        goldLeft = s.Gold;
        for (int d = count - 1; d >= 0; d--) s.Undo(lists[d][0].id, lists[d][0].marginal);
    }

    // ④ 분수 배낭 상한 (기획서 8.2): 남은 골드로 한계 점수/가격 큰 순으로 담고, 마지막 후보는 비율만큼 분수로.
    // 부분모듈러라 이후 한계 점수는 지금보다 커지지 않고, 칸당 1개 제약도 완화했으므로 낙관적(= 유효한) 상한.
    public static float FractionalBound(List<TowerCandidate> sortedByRatio, int gold)
    {
        float bound = 0f;
        foreach (TowerCandidate c in sortedByRatio)
        {
            if (c.cost <= gold) { bound += c.marginal; gold -= c.cost; }
            else { bound += c.ratio * gold; break; }
        }
        return bound;
    }
}
