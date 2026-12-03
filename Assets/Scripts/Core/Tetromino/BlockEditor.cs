using System.Collections.Generic;
using UnityEngine;

// 실제 그리드에 블록을 기록/삭제 (순수 C#, static). 판정은 하지 않는다(PlacementValidator 담당).
public static class BlockEditor
{
    // 4칸을 같은 blockId의 Block으로 기록 (종류도 저장: 색칠·회수용)
    public static void Place(GridData g, List<Vector2Int> cells, PieceType piece, int blockId)
    {
        foreach (Vector2Int p in cells)
        {
            Cell c = Cell.Make(CellType.Block);
            c.blockId = blockId;
            c.piece = piece;
            g.Set(p, c);
        }
    }

    // blockId가 같은 칸을 모두 Empty로 되돌리고 그 블록 종류를 반환 (지운 칸이 없으면 false)
    public static bool Remove(GridData g, int blockId, out PieceType piece)
    {
        piece = PieceType.I;
        bool found = false;
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                Cell c = g.Get(p);
                if (c.type != CellType.Block || c.blockId != blockId) continue;
                piece = c.piece;
                g.Set(p, Cell.Make(CellType.Empty));
                found = true;
            }
        return found;
    }
}
