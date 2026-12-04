using System.Collections.Generic;
using UnityEngine;

// 백트래킹 가상 상태 (순수 C#). 실제 GameObject·실제 그리드는 건드리지 않는다.
// 그리드를 1차원 배열(칸 번호 = x + y*W)로 복사해 두고, 블록 4칸을 직접 막았다가(Place) 되돌린다(Undo).
// BFS는 게임과 같은 규칙(심장에서 역방향, 우→상→하→좌)이지만 dist만 계산하는 경량판 → 탐색 중 할당 0.
public class SolverState
{
    public int W { get; private set; }
    public int H { get; private set; }
    public bool[] Free;                                                 // 블록을 놓을 수 있는 칸 (Empty && 입구 앞 칸 아님)
    public int[][] Dists = new int[0][];                                // [깊이] = 그 깊이 상태의 dist (스크래치)
    public readonly List<PieceType> Pieces = new List<PieceType>(16);   // 탐색 순서로 펼친 남은 블록
    public int Heart;
    public int[] Spawns = new int[0];

    // 9단계 탐색 순서: 길막 효율이 큰 I → T, L, J → S, Z → O
    static readonly PieceType[] Order = { PieceType.I, PieceType.T, PieceType.L, PieceType.J, PieceType.S, PieceType.Z, PieceType.O };
    bool[] walkable; // 몬스터가 지나갈 수 있는 칸 (Empty / Spawn / Heart)
    int[] queue;
    int[] step;      // 우 → 상 → 하 → 좌 (FlowField.Dirs와 같은 순서 = 같은 경로 추출 규칙)

    // 실행 시작 시 1회: 실제 그리드를 배열로 복사 + 남은 보유량을 탐색 순서대로 펼침
    public void Begin(GridData grid, Hand hand)
    {
        Allocate(grid.Width, grid.Height, hand.Total + 2);
        List<Vector2Int> fronts = StageGenerator.EntranceFronts(grid);
        for (int x = 0; x < W; x++)
            for (int y = 0; y < H; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                walkable[Index(p)] = grid.IsWalkable(p);
                Free[Index(p)] = grid.TypeAt(p) == CellType.Empty && !fronts.Contains(p);
            }
        Heart = Index(grid.Heart);
        Spawns = new int[grid.Spawns.Length];
        for (int i = 0; i < Spawns.Length; i++) Spawns[i] = Index(grid.Spawns[i]);
        Pieces.Clear();
        foreach (PieceType t in Order)
            for (int i = 0; i < hand.Count(t); i++) Pieces.Add(t);
    }

    public int Index(Vector2Int p) { return p.x + p.y * W; }
    public bool InBounds(Vector2Int p) { return p.x >= 0 && p.y >= 0 && p.x < W && p.y < H; }
    // cur의 dir 방향 이웃 칸 번호 (배열 밖이면 -1)
    public int Neighbor(int cur, int dir)
    {
        int n = cur + step[dir];
        return n < 0 || n >= W * H ? -1 : n;
    }

    public void Place(Placement p) { Write(p, false); }
    public void Undo(Placement p) { Write(p, true); }

    // 역방향 BFS 1회 → 두 스폰 경로 합/최솟값. 하나라도 도달 불가(길막)면 false
    public bool Evaluate(int[] dist, out int sum, out int min)
    {
        for (int i = 0; i < dist.Length; i++) dist[i] = -1;
        int head = 0, tail = 0;
        dist[Heart] = 0;
        queue[tail++] = Heart;
        while (head < tail)
        {
            int cur = queue[head++];
            for (int d = 0; d < 4; d++)
            {
                int n = cur + step[d]; // 외곽 스폰 칸의 바깥쪽 이웃은 배열 밖이거나 반대편 벽 칸 → 아래에서 걸러짐
                if (n < 0 || n >= dist.Length || !walkable[n] || dist[n] >= 0) continue;
                dist[n] = dist[cur] + 1;
                queue[tail++] = n;
            }
        }
        sum = 0;
        min = int.MaxValue;
        foreach (int s in Spawns)
        {
            if (dist[s] < 0) return false;
            sum += dist[s];
            if (dist[s] < min) min = dist[s];
        }
        return true;
    }

    void Write(Placement p, bool open)
    {
        foreach (Vector2Int c in TetrominoData.Cells(p.type, p.rotation))
        {
            int i = Index(p.anchor + c);
            walkable[i] = open;
            Free[i] = open;
        }
    }

    void Allocate(int w, int h, int depths)
    {
        if (W != w || H != h) { W = w; H = h; Dists = new int[0][]; }
        walkable = new bool[w * h];
        Free = new bool[w * h];
        queue = new int[w * h];
        step = new[] { 1, w, -w, -1 };
        if (Dists.Length >= depths) return;
        Dists = new int[depths][];
        for (int i = 0; i < depths; i++) Dists[i] = new int[w * h];
    }
}
