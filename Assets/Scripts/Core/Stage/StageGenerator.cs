using System.Collections.Generic;
using UnityEngine;

// 스테이지 맵 생성 (순수 C#): 외벽 → Spawn → 시드 기반 심장 배치.
// 같은 seed면 항상 같은 심장 위치가 재현된다.
public static class StageGenerator
{
    // 입구 바로 앞 내부 칸 F = (1, H/2)
    public static Vector2Int EntranceFront(GridData g)
    {
        return new Vector2Int(1, g.Height / 2);
    }

    // 심장 제외 칸: F와 내부 방향 이웃 3칸(오른쪽·위·아래) = 내부 4칸
    public static List<Vector2Int> DefaultExcluded(GridData g)
    {
        Vector2Int f = EntranceFront(g);
        return new List<Vector2Int> { f, f + Vector2Int.right, f + Vector2Int.up, f + Vector2Int.down };
    }

    // 맵 생성. 이후 손패 생성 등에 같은 난수 흐름을 쓰도록 Random을 반환한다.
    public static System.Random Generate(GridData g, int seed, List<Vector2Int> excluded)
    {
        g.Clear();

        // 1) 외곽 한 겹을 Wall로
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                if (g.IsBorder(p)) g.SetType(p, CellType.Wall);
            }

        // 2) 좌측 중앙을 Spawn(뚫린 칸)으로
        g.Spawn = new Vector2Int(0, g.Height / 2);
        g.SetType(g.Spawn, CellType.Spawn);

        // 3) 시드 기반 심장 배치
        System.Random rng = new System.Random(seed);
        g.Heart = PickHeart(g, rng, excluded);
        g.SetType(g.Heart, CellType.Heart);
        return rng;
    }

    // 내부 Empty 칸 중 제외 목록을 뺀 후보에서 균등하게 1칸 선택
    static Vector2Int PickHeart(GridData g, System.Random rng, List<Vector2Int> excluded)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int y = 1; y < g.Height - 1; y++)
            for (int x = 1; x < g.Width - 1; x++)
            {
                Vector2Int p = new Vector2Int(x, y);
                if (g.TypeAt(p) == CellType.Empty && !excluded.Contains(p))
                    candidates.Add(p);
            }
        return candidates[rng.Next(candidates.Count)];
    }
}
