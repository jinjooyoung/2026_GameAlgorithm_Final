using UnityEngine;

// 타워 설치 판정 결과 (기획서 6.3)
public enum TowerFit { Ok, NotWall, Occupied, NoGold }

// 타워 설치 규칙 (순수 C#, static): Wall/Block 칸 + 타워 없음 + 골드 >= 가격.
// 타워는 벽/블록 위에만 서므로 경로에 영향이 없어 BFS 검증이 필요 없다.
public static class TowerPlacementRules
{
    public static TowerFit Check(GridData g, int gold, Vector2Int tile, TowerType type)
    {
        if (!g.InBounds(tile)) return TowerFit.NotWall;
        Cell c = g.Get(tile);
        if (c.type != CellType.Wall && c.type != CellType.Block) return TowerFit.NotWall;
        if (c.towerId >= 0) return TowerFit.Occupied;
        if (gold < TowerData.Get(type).cost) return TowerFit.NoGold;
        return TowerFit.Ok;
    }

    // 설치 실패 토스트 문구 (Ok면 null)
    public static string Message(TowerFit fit)
    {
        switch (fit)
        {
            case TowerFit.NotWall: return "벽 위에만 설치할 수 있습니다";
            case TowerFit.Occupied: return "이미 타워가 있습니다";
            case TowerFit.NoGold: return "골드가 부족합니다";
            default: return null;
        }
    }
}
