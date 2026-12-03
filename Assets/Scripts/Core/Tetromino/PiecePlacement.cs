using System.Collections.Generic;
using UnityEngine;

// 배치 판정 결과: Ok / Overlap(겹침·범위 밖) / Blocked(배치 시 활성 스폰 중 하나라도 Heart까지 경로 차단, BFS 판정)
public enum FitResult { Ok, Overlap, Blocked }

// 테트로미노 배치 좌표 계산과 범위/겹침 검사 (순수 C#, static). 기획서 4.3의 1)단계.
public static class PiecePlacement
{
    // 회전형 셀 + anchor(마우스가 가리키는 타일) → 실제 그리드 좌표 4개
    public static void GetCells(PieceType type, int rotation, Vector2Int anchor, List<Vector2Int> result)
    {
        result.Clear();
        foreach (Vector2Int c in TetrominoData.Cells(type, rotation)) result.Add(anchor + c);
    }

    // 모든 칸이 맵 안이고 Empty이며, 어떤 활성 스폰의 입구 앞 칸 F도 아니어야 한다.
    // (Spawn/Heart/Wall/Block은 Empty가 아니므로 자동으로 불가)
    public static FitResult CheckFit(GridData g, List<Vector2Int> cells, List<Vector2Int> entranceFronts)
    {
        foreach (Vector2Int p in cells)
        {
            if (!g.InBounds(p) || g.TypeAt(p) != CellType.Empty || entranceFronts.Contains(p))
                return FitResult.Overlap;
        }
        return FitResult.Ok;
    }
}
