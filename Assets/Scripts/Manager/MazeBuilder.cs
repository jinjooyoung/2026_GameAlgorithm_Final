using System.Collections.Generic;
using UnityEngine;

// 미로 배치 담당 (순수 C#). 선택 종류/회전 상태, 고스트 판정, 블록 확정/회수를 처리한다.
// 보유량(Hand) 제한(9단계 복원): 배치 시 1개 차감, 회수 시 1개 반환, 0개면 OutOfStock. 필드 재계산·뷰 갱신·토스트는 GameManager가 처리.
// 전투 중(SetBattleContext)에는 몬스터 정보를 판정에 넘겨 '몬스터 칸 금지 / 몬스터 고립 금지'까지 검사한다.
public class MazeBuilder
{
    readonly PieceGhostView ghost;
    readonly PlacementValidator validator = new PlacementValidator();
    readonly List<Vector2Int> cells = new List<Vector2Int>(4);
    int nextBlockId;
    IReadOnlyList<MonsterAgent> battleMonsters; // 전투 중에만 설정 (null = 몬스터 검사 안 함)

    // 직전 판정 조합 (같은 조합이면 BFS를 다시 돌리지 않음). 그리드가 바뀌면 Invalidate()
    bool memoValid;
    PieceType memoPiece;
    int memoRotation;
    Vector2Int memoAnchor;

    public bool HasSelection { get; private set; }
    public PieceType Selected { get; private set; }
    public int Rotation { get; private set; }
    public bool GhostVisible { get; private set; }
    public FitResult LastFit { get; private set; }
    public int[] PreviewLengths => validator.PreviewLengths; // 스폰별 배치 후 dist[spawn] (Spawns 순서)
    public FlowField PreviewField => validator.PreviewField; // 배치 후 임시 필드 (4단계 미리보기)
    public int NextBlockId => nextBlockId;                   // 12단계 되돌리기: 배치 전후 값으로 새 블록 ID 범위를 기록

    public MazeBuilder(PieceGhostView ghost) { this.ghost = ghost; }

    // 같은 종류를 다시 고르면 해제 (보유량 0이어도 선택은 가능, 배치만 불가)
    public void Select(PieceType type)
    {
        if (HasSelection && Selected == type) { Deselect(); return; }
        Selected = type;
        Rotation = 0;
        HasSelection = true;
    }

    public void Deselect()
    {
        HasSelection = false;
        GhostVisible = false;
        ghost.Hide();
    }

    // dir: +1 = 반시계(Q), -1 = 시계(E). 고유 회전 수 안에서 순환
    public void Rotate(int dir)
    {
        if (!HasSelection) return;
        int n = TetrominoData.RotationCount(Selected);
        Rotation = ((Rotation + dir) % n + n) % n;
    }

    // R 리셋: blockId·판정 기억·선택 초기화
    public void ResetState() { nextBlockId = 0; Invalidate(); Deselect(); }
    public void Invalidate() { memoValid = false; }

    // 전투 진입/이탈: 판정에 몬스터 목록을 넘길지 결정
    public void SetBattleContext(IReadOnlyList<MonsterAgent> monsters) { battleMonsters = monsters; Invalidate(); }
    public void ClearBattleContext() { battleMonsters = null; Invalidate(); }

    // 매 프레임: 호버 타일을 anchor로 판정 → 고스트 색 갱신
    public void Tick(GridData grid, Hand hand, bool hasHover, Vector2Int tile)
    {
        GhostVisible = HasSelection && hasHover;
        if (!GhostVisible) { ghost.Hide(); return; }
        Evaluate(grid, hand, tile);
        ghost.Show(cells, LastFit == FitResult.Ok);
    }

    // 좌클릭: 판정 Ok면 실제 그리드에 확정 + 보유량 1 차감 (선택 유지 → 연속 배치)
    public FitResult TryPlace(GridData grid, Hand hand, Vector2Int anchor)
    {
        if (!HasSelection) return FitResult.Overlap;
        Evaluate(grid, hand, anchor);
        if (LastFit != FitResult.Ok) return LastFit;
        hand.Take(Selected);
        BlockEditor.Place(grid, cells, Selected, nextBlockId++);
        Invalidate();
        return FitResult.Ok;
    }

    // B키 자동 배치 결과 기록 (판정·차감은 AutoMazeController가 끝낸 상태)
    public void PlaceDirect(GridData grid, PieceType type, int rotation, Vector2Int anchor)
    {
        PiecePlacement.GetCells(type, rotation, anchor, cells);
        BlockEditor.Place(grid, cells, type, nextBlockId++);
        Invalidate();
    }

    // 우클릭: 블록 통째로 회수 + 보유량 1 반환 (회수는 경로를 막지 않으므로 검증 불필요, MazeBuild 전용)
    public bool TryRecover(GridData grid, Hand hand, Vector2Int tile)
    {
        if (!grid.InBounds(tile) || grid.TypeAt(tile) != CellType.Block) return false;
        if (!BlockEditor.Remove(grid, grid.Get(tile).blockId, out PieceType piece)) return false;
        hand.Return(piece);
        Invalidate();
        return true;
    }

    void Evaluate(GridData grid, Hand hand, Vector2Int anchor)
    {
        if (memoValid && memoPiece == Selected && memoRotation == Rotation && memoAnchor == anchor) return;
        PiecePlacement.GetCells(Selected, Rotation, anchor, cells);
        LastFit = hand.Count(Selected) <= 0 ? FitResult.OutOfStock : validator.Validate(grid, cells, battleMonsters);
        memoValid = true; memoPiece = Selected; memoRotation = Rotation; memoAnchor = anchor;
    }
}
