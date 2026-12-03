using System.Collections.Generic;
using UnityEngine;

// BFS가 새겨진 플로우 필드 데이터 (순수 C#).
// dist[x,y] = 심장까지 최단 간선 수(도달 불가 -1), flow[x,y] = 다음 이동 방향 번호(없음 -1).
// 경로 미리보기와 몬스터 이동은 반드시 이 flow와 ExtractPath 규칙을 공통으로 사용한다.
public class FlowField
{
    // 방향 순서 고정: 우 → 상 → 하 → 좌 (BFS 이웃 열거 순서 = flow 동점 우선순위)
    public static readonly Vector2Int[] Dirs = { Vector2Int.right, Vector2Int.up, Vector2Int.down, Vector2Int.left };

    public readonly int Width;
    public readonly int Height;
    public readonly int[,] dist;
    public readonly sbyte[,] flow;
    public int VisitedCount; // 마지막 BFS에서 방문한 칸 수 (디버그 표시용)

    public FlowField(int width, int height)
    {
        Width = width;
        Height = height;
        dist = new int[width, height];
        flow = new sbyte[width, height];
    }

    public bool InBounds(Vector2Int p) { return p.x >= 0 && p.y >= 0 && p.x < Width && p.y < Height; }
    public int DistAt(Vector2Int p) { return InBounds(p) ? dist[p.x, p.y] : -1; }

    // p에서 flow를 따라 한 칸 이동한 좌표 (flow 없으면 false)
    public bool TryNext(Vector2Int p, out Vector2Int next)
    {
        next = p;
        if (!InBounds(p) || flow[p.x, p.y] < 0) return false;
        next = p + Dirs[flow[p.x, p.y]];
        return true;
    }

    // 공통 경로 추출 (기획서 5.2): Spawn에서 flow를 따라 Heart까지.
    // 범위 밖 / flow 미설정 / dist가 정확히 1씩 줄지 않음(= 잘못된 필드, 반복 방문 포함) 이면 실패.
    public bool ExtractPath(Vector2Int spawn, Vector2Int heart, List<Vector2Int> path)
    {
        path.Clear();
        if (DistAt(spawn) < 0) return false;
        Vector2Int cur = spawn;
        path.Add(cur);
        while (cur != heart)
        {
            if (!TryNext(cur, out Vector2Int n) || DistAt(n) != DistAt(cur) - 1 || path.Count > Width * Height)
            {
                path.Clear();
                return false;
            }
            cur = n;
            path.Add(cur);
        }
        return true;
    }
}
