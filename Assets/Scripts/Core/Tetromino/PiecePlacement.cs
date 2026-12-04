using System.Collections.Generic;
using UnityEngine;

// 배치 판정 결과: Ok / Overlap(겹침·범위 밖) / Blocked(활성 스폰 중 하나라도 Heart까지 경로 차단, BFS 판정)
// 전투 중(8-1): MonsterOccupied(몬스터 현재·진입 칸과 겹침) / MonsterTrapped(배치 후 몬스터가 고립, dist<0)
// 9단계: OutOfStock(선택한 블록 보유량 0)
public enum FitResult { Ok, Overlap, Blocked, MonsterOccupied, MonsterTrapped, OutOfStock }

// 테트로미노 배치 좌표 계산과 범위/겹침 검사 (순수 C#, static). 기획서 4.3의 1)단계.
public static class PiecePlacement
{
    // 회전형 셀 + anchor(마우스가 가리키는 타일) → 실제 그리드 좌표 4개
    public static void GetCells(PieceType type, int rotation, Vector2Int anchor, List<Vector2Int> result)
    {
        result.Clear();
        foreach (Vector2Int c in TetrominoData.Cells(type, rotation)) result.Add(anchor + c);
    }

    // 배치 실패 토스트 문구 (Ok면 null)
    public static string Message(FitResult r)
    {
        switch (r)
        {
            case FitResult.Overlap: return "배치할 수 없는 위치입니다";
            case FitResult.Blocked: return "경로를 막는 배치는 불가능합니다";
            case FitResult.MonsterOccupied: return "몬스터가 있는 칸에는 놓을 수 없습니다";
            case FitResult.MonsterTrapped: return "몬스터를 가두는 배치는 불가능합니다";
            case FitResult.OutOfStock: return "보유량이 없습니다";
            default: return null;
        }
    }

    // HUD 고스트 판정 표기
    public static string Label(FitResult r)
    {
        switch (r)
        {
            case FitResult.Ok: return "배치 가능";
            case FitResult.Blocked: return "경로 차단";
            case FitResult.MonsterOccupied: return "몬스터 있음";
            case FitResult.MonsterTrapped: return "몬스터 고립";
            case FitResult.OutOfStock: return "보유량 없음";
            default: return "겹침 / 범위 밖";
        }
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
