using System.Collections.Generic;
using UnityEngine;

// 심장에서 시작하는 역방향 BFS로 거리장과 플로우 벡터를 계산 (순수 C#, static). 기획서 5.1~5.2.
// 복잡도 O(W×H): 각 칸을 최대 한 번 방문한다.
public static class BfsFlowFieldSolver
{
    static readonly Queue<Vector2Int> queue = new Queue<Vector2Int>(256);

    public static void Compute(GridData g, FlowField f)
    {
        for (int x = 0; x < f.Width; x++)
            for (int y = 0; y < f.Height; y++)
            {
                f.dist[x, y] = -1;
                f.flow[x, y] = -1;
            }

        // 1) 거리장: 심장 = 0, 이동 가능 칸(Empty/Spawn/Heart)만 4방향(우→상→하→좌) 확장
        queue.Clear();
        f.dist[g.Heart.x, g.Heart.y] = 0;
        queue.Enqueue(g.Heart);
        int visited = 1;
        while (queue.Count > 0)
        {
            Vector2Int cur = queue.Dequeue();
            int nextDist = f.dist[cur.x, cur.y] + 1;
            foreach (Vector2Int d in FlowField.Dirs)
            {
                Vector2Int n = cur + d;
                if (!g.IsWalkable(n) || f.dist[n.x, n.y] >= 0) continue;
                f.dist[n.x, n.y] = nextDist;
                visited++;
                queue.Enqueue(n);
            }
        }
        f.VisitedCount = visited;

        // 2) 플로우: 0 <= dist[이웃] < dist[t] 인 이웃 중 dist 최소 방향 (동점이면 먼저 열거된 방향)
        //    Heart(dist 0)와 도달 불가(dist -1) 칸은 flow 없음
        for (int x = 0; x < f.Width; x++)
            for (int y = 0; y < f.Height; y++)
            {
                int d = f.dist[x, y];
                if (d <= 0) continue;
                int best = -1, bestDist = d;
                for (int i = 0; i < FlowField.Dirs.Length; i++)
                {
                    int nd = f.DistAt(new Vector2Int(x, y) + FlowField.Dirs[i]);
                    if (nd >= 0 && nd < bestDist) { best = i; bestDist = nd; }
                }
                f.flow[x, y] = (sbyte)best;
            }
    }
}
