using System.Collections.Generic;
using UnityEngine;

// 스테이지 맵 생성 (순수 C#): 외벽 → 스폰 2곳(상하좌우 중앙 후보 4곳 중 랜덤) → 시드 기반 심장 배치.
// 같은 seed면 항상 같은 스폰·심장·보유 블록이 재현된다.
public static class StageGenerator
{
    public const int ActiveSpawnCount = 2;

    // 스폰 후보 4곳: 상단 중앙, 하단 중앙, 좌측 중앙, 우측 중앙 (외벽 위의 뚫린 칸)
    public static Vector2Int[] SpawnCandidates(GridData g)
    {
        return new[]
        {
            new Vector2Int(g.Width / 2, g.Height - 1),
            new Vector2Int(g.Width / 2, 0),
            new Vector2Int(0, g.Height / 2),
            new Vector2Int(g.Width - 1, g.Height / 2),
        };
    }

    // 스폰에서 맵 안쪽을 향하는 방향
    public static Vector2Int Inward(GridData g, Vector2Int spawn)
    {
        if (spawn.x == 0) return Vector2Int.right;
        if (spawn.x == g.Width - 1) return Vector2Int.left;
        if (spawn.y == 0) return Vector2Int.up;
        return Vector2Int.down;
    }

    // 스폰 바로 안쪽 칸 F (블록 배치 금지 칸)
    public static Vector2Int EntranceFront(GridData g, Vector2Int spawn) { return spawn + Inward(g, spawn); }

    // 활성 스폰 전체의 F 목록
    public static List<Vector2Int> EntranceFronts(GridData g)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        foreach (Vector2Int s in g.Spawns) list.Add(EntranceFront(g, s));
        return list;
    }

    // 심장 제외 칸: 스폰마다 F + F의 이웃 중 스폰 쪽을 뺀 3칸 = 스폰당 내부 4칸
    public static List<Vector2Int> ExcludedCells(GridData g)
    {
        List<Vector2Int> list = new List<Vector2Int>();
        foreach (Vector2Int s in g.Spawns)
        {
            Vector2Int inward = Inward(g, s);
            Vector2Int f = s + inward;
            list.Add(f);
            foreach (Vector2Int d in FlowField.Dirs)
                if (d != -inward) list.Add(f + d);
        }
        return list;
    }

    // 맵 생성. 이후 보유 블록 생성에 같은 난수 흐름을 쓰도록 Random을 반환한다.
    public static System.Random Generate(GridData g, int seed, out List<Vector2Int> excluded)
    {
        g.Clear();
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                if (g.IsBorder(p)) g.SetType(p, CellType.Wall);
            }

        System.Random rng = new System.Random(seed);
        g.Spawns = PickSpawns(g, rng);
        foreach (Vector2Int s in g.Spawns) g.SetType(s, CellType.Spawn);

        excluded = ExcludedCells(g);
        g.Heart = PickHeart(g, rng, excluded);
        g.SetType(g.Heart, CellType.Heart);
        return rng;
    }

    // 후보 4곳 중 중복 없이 2곳 (부분 Fisher-Yates)
    static Vector2Int[] PickSpawns(GridData g, System.Random rng)
    {
        Vector2Int[] c = SpawnCandidates(g);
        for (int i = 0; i < ActiveSpawnCount; i++)
        {
            int j = rng.Next(i, c.Length);
            Vector2Int tmp = c[i]; c[i] = c[j]; c[j] = tmp;
        }
        return new[] { c[0], c[1] };
    }

    // 내부 Empty 칸 중 제외 목록을 뺀 후보에서 균등하게 1칸 선택
    static Vector2Int PickHeart(GridData g, System.Random rng, List<Vector2Int> excluded)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        for (int y = 1; y < g.Height - 1; y++)
            for (int x = 1; x < g.Width - 1; x++)
            {
                Vector2Int p = new Vector2Int(x, y);
                if (g.TypeAt(p) == CellType.Empty && !excluded.Contains(p)) candidates.Add(p);
            }
        return candidates[rng.Next(candidates.Count)];
    }
}
