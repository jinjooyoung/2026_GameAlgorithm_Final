using System.Collections.Generic;
using UnityEngine;

// [11단계] 검증용 맵 도우미 (순수 C#, static). 기획서 13.3: 7×5, 외곽 Wall, Spawn (0,2), Heart (6,2).
public static class TestGrids
{
    public static readonly Vector2Int Spawn = new Vector2Int(0, 2);
    public static readonly Vector2Int Heart = new Vector2Int(6, 2);

    // 외곽 벽 + 스폰 + 심장. 내부 5×3은 빈 칸
    public static GridData Small(int width = 7, int height = 5)
    {
        GridData g = new GridData(width, height);
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                if (g.IsBorder(p)) g.SetType(p, CellType.Wall);
            }
        Vector2Int spawn = new Vector2Int(0, height / 2), heart = new Vector2Int(width - 1, height / 2);
        g.SetType(spawn, CellType.Spawn);
        g.SetType(heart, CellType.Heart);
        g.Spawns = new[] { spawn };
        g.Heart = heart;
        return g;
    }

    public static void Block(GridData g, params Vector2Int[] cells)
    {
        foreach (Vector2Int c in cells) g.SetType(c, CellType.Block);
    }

    public static FlowField Field(GridData g)
    {
        FlowField f = new FlowField(g.Width, g.Height);
        BfsFlowFieldSolver.Compute(g, f);
        return f;
    }

    // 두 스폰 경로 합 (스폰 하나면 그 dist). 하나라도 막히면 -1
    public static int PathSum(GridData g)
    {
        FlowField f = Field(g);
        int sum = 0;
        foreach (Vector2Int s in g.Spawns)
        {
            int d = f.DistAt(s);
            if (d < 0) return -1;
            sum += d;
        }
        return sum;
    }

    public static Hand HandOf(params PieceType[] pieces)
    {
        Hand h = new Hand();
        foreach (PieceType t in pieces) h.Return(t);
        return h;
    }

    // 배치 목록을 그리드에 실제로 놓아 보며 유효성 검사 (겹침·입구 앞·보유량 초과·길막). 모두 통과하면 true
    public static bool ApplyAndValidate(GridData g, Hand hand, IEnumerable<Placement> placements)
    {
        List<Vector2Int> cells = new List<Vector2Int>(4);
        foreach (Placement p in placements)
        {
            PiecePlacement.GetCells(p.type, p.rotation, p.anchor, cells);
            if (PiecePlacement.CheckFit(g, cells, StageGenerator.EntranceFronts(g)) != FitResult.Ok) return false;
            if (!hand.Take(p.type)) return false;
            BlockEditor.Place(g, cells, p.type, -1);
            if (PathSum(g) < 0) return false;
        }
        return true;
    }
}
