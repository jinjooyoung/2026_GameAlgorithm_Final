using System.Collections.Generic;

// 10단계 T키 마무리 재탐색 (순수 C#). B키 SolutionPolisher와 같은 역할:
// 병렬 탐색의 최선 조합을 가상 상태에 놓은 뒤, 남은 골드로 같은 백트래킹(트리 전체)을 다시 돌려 더 늘면 덧붙인다 → 반복.
public class TowerPolisher
{
    public void Polish(ExposureModel model, TowerPlanResult result, TowerSolver solver)
    {
        List<int> placed = new List<int>(32);
        foreach (TowerPick p in result.Picks) placed.Add(model.Id(p.tile, p.type));
        float before = result.BestScore;
        while (!(solver.Budget.Cancel != null && solver.Budget.Cancel.Requested))
        {
            solver.Begin(model, result.GoldLeft, placed);
            solver.SearchAll();
            result.Add(solver.Stats);
            solver.Stats.ResetStats();
            if (solver.Best.Count == 0) break;
            foreach (int id in solver.Best)
            {
                placed.Add(id);
                result.Picks.Add(model.PickOf(id));
            }
            result.GoldLeft = solver.BestGold;
            result.BestScore = (float)model.SetScore(placed);
        }
        result.FinalPassGain = result.BestScore - before;
    }
}
