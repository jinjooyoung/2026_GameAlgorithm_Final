using System.Collections.Generic;
using UnityEngine;

// [11단계] 섹션 1: BFS 단위 테스트 (순수 C#). 기획서 13.3 표 그대로 (7×5, Spawn (0,2), Heart (6,2)).
public static class BfsTests
{
    public static void Run(TestReport r)
    {
        r.Section("BFS 플로우 필드 — 몬스터 최단 경로·차단 판정");

        GridData straight = TestGrids.Small();
        int d = TestGrids.Field(straight).DistAt(TestGrids.Spawn);
        r.Check("직선 경로", d == 6, "dist[spawn] = " + d + " (기대 6)");

        GridData detour = TestGrids.Small();
        TestGrids.Block(detour, new Vector2Int(3, 2));
        FlowField fd = TestGrids.Field(detour);
        d = fd.DistAt(TestGrids.Spawn);
        r.Check("중앙 우회", d == 8, "(3,2) 막음 → dist = " + d + " (기대 8)");

        GridData blocked = TestGrids.Small();
        TestGrids.Block(blocked, new Vector2Int(3, 1), new Vector2Int(3, 2), new Vector2Int(3, 3));
        d = TestGrids.Field(blocked).DistAt(TestGrids.Spawn);
        r.Check("완전 차단", d == -1, "x=3 내부 3칸 막음 → dist = " + d + " (기대 -1)");

        // 동점: (3,2)를 막으면 (2,2)에서 위·아래 우회 길이가 같음 → 방향 순서 우→상→하→좌에서 '상'을 골라야 함
        bool tieOk = fd.TryNext(new Vector2Int(2, 2), out Vector2Int next) && next == new Vector2Int(2, 3);
        r.Check("동점 경로 우선순위", tieOk, "(2,2)의 다음 칸 = " + next + " (기대 (2, 3) = 상)");

        CheckExtractPath(r, fd);
    }

    // ExtractPath: 타일 수 = dist + 1, 다음 칸마다 dist가 정확히 1 감소, 심장 칸에는 flow 없음
    static void CheckExtractPath(TestReport r, FlowField f)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        bool ok = f.ExtractPath(TestGrids.Spawn, TestGrids.Heart, path);
        int d = f.DistAt(TestGrids.Spawn);
        r.Check("ExtractPath 타일 수", ok && path.Count == d + 1, "타일 " + path.Count + " / dist+1 = " + (d + 1));
        bool decreasing = ok;
        for (int i = 1; i < path.Count; i++) decreasing &= f.DistAt(path[i]) == f.DistAt(path[i - 1]) - 1;
        r.Check("ExtractPath dist 1씩 감소", decreasing);
        r.Check("심장 칸 flow 없음", f.flow[TestGrids.Heart.x, TestGrids.Heart.y] < 0);
    }
}
