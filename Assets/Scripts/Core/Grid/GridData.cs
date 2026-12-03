using UnityEngine;

// 그리드의 단일 진실 원천 (순수 C#). 렌더링/알고리즘은 모두 이 데이터를 읽는다.
// 좌표: x = 오른쪽, y = 위쪽(월드 z).
public class GridData
{
    public readonly int Width;
    public readonly int Height;
    public Vector2Int[] Spawns = new Vector2Int[0]; // 활성 스폰 지점들 (8단계: 상하좌우 중앙 후보 중 2곳)
    public Vector2Int Heart;

    readonly Cell[,] cells;

    public GridData(int width, int height)
    {
        Width = width;
        Height = height;
        cells = new Cell[width, height];
        Clear();
    }

    // 모든 칸을 Empty로 초기화
    public void Clear()
    {
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                cells[x, y] = Cell.Make(CellType.Empty);
    }

    public bool InBounds(Vector2Int p)
    {
        return p.x >= 0 && p.y >= 0 && p.x < Width && p.y < Height;
    }

    public bool IsBorder(Vector2Int p)
    {
        return p.x == 0 || p.y == 0 || p.x == Width - 1 || p.y == Height - 1;
    }

    public Cell Get(Vector2Int p) { return cells[p.x, p.y]; }
    public void Set(Vector2Int p, Cell c) { cells[p.x, p.y] = c; }
    public CellType TypeAt(Vector2Int p) { return cells[p.x, p.y].type; }

    public void SetType(Vector2Int p, CellType type)
    {
        Cell c = cells[p.x, p.y];
        c.type = type;
        cells[p.x, p.y] = c;
    }

    // 몬스터가 지나갈 수 있는 칸인가? (BFS 탐색 대상)
    public bool IsWalkable(Vector2Int p)
    {
        if (!InBounds(p)) return false;
        CellType t = TypeAt(p);
        return t == CellType.Empty || t == CellType.Spawn || t == CellType.Heart;
    }

    // 타워를 올릴 수 있는 칸인가? (벽/블록 + 타워 없음)
    public bool CanHoldTower(Vector2Int p)
    {
        if (!InBounds(p)) return false;
        Cell c = cells[p.x, p.y];
        return (c.type == CellType.Wall || c.type == CellType.Block) && c.towerId < 0;
    }

    // 같은 크기 그리드의 내용을 그대로 복사 (임시 판정 그리드 재사용용, 할당 없음)
    public void CopyFrom(GridData other)
    {
        System.Array.Copy(other.cells, cells, cells.Length);
        Spawns = other.Spawns; // 스테이지 동안 바뀌지 않으므로 배열 공유
        Heart = other.Heart;
    }

    // 깊은 복사본: BFS 임시 판정·솔버 탐색용 (실제 그리드를 건드리지 않기 위함)
    public GridData Clone()
    {
        GridData g = new GridData(Width, Height);
        System.Array.Copy(cells, g.cells, cells.Length);
        g.Spawns = Spawns;
        g.Heart = Heart;
        return g;
    }
}
