using System.Collections.Generic;
using UnityEngine;

// 9단계 마무리 재탐색 (순수 C#). 병렬 탐색의 최선해를 가상 그리드에 놓은 뒤,
// 남은 블록으로 같은 백트래킹(트리 전체)을 다시 돌려 더 늘어나면 덧붙인다 → 더 늘지 않을 때까지 반복.
// (B를 여러 번 누른 효과. 다 지어진 미로에서만 쓸모 있는 자투리 블록 자리를 놓치지 않기 위함)
public class SolutionPolisher
{
    readonly List<Vector2Int> cells = new List<Vector2Int>(4);

    public void Polish(GridData baseGrid, Hand baseHand, SolveResult result, MazeSolver solver)
    {
        GridData g = baseGrid.Clone();
        Hand h = baseHand.Clone();
        foreach (Placement p in result.Placements) Apply(g, h, p);
        int before = result.BestSum;
        while (h.Total > 0 && !(solver.Budget.Cancel != null && solver.Budget.Cancel.Requested))
        {
            if (!solver.Begin(g, h)) break;
            solver.SearchAll();
            result.Add(solver.Stats);
            solver.Stats.Reset();
            if (solver.Best.Count == 0) break;
            foreach (Placement p in solver.Best)
            {
                Apply(g, h, p);
                result.Placements.Add(p);
            }
            result.BestSum = solver.BestSum;
            result.BestMin = solver.BestMin;
        }
        result.FinalPassGain = result.BestSum - before;
    }

    void Apply(GridData g, Hand h, Placement p)
    {
        PiecePlacement.GetCells(p.type, p.rotation, p.anchor, cells);
        BlockEditor.Place(g, cells, p.type, -1);
        h.Take(p.type);
    }
}
