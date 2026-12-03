using System.Collections.Generic;

// 테트로미노 배치 판정 (순수 C#). 기획서 4.3의 1)~3)단계.
// 1) 범위/겹침 → 2) 임시 복사본 그리드에 Block 반영 → 3) BFS로 Spawn 도달 여부 확인.
// 실제 그리드는 절대 수정하지 않는다.
public class PlacementValidator
{
    GridData scratch;       // 재사용하는 임시 복사본 그리드
    FlowField scratchField; // 임시 그리드의 BFS 결과

    // 마지막 판정이 BFS까지 갔을 때의 임시 필드 (4단계 경로 미리보기용)
    public FlowField PreviewField => scratchField;

    // 마지막 판정의 배치 후 경로 길이 dist[spawn] (BFS 전 실패/차단이면 -1)
    public int PreviewLength { get; private set; } = -1;

    public FitResult Validate(GridData grid, List<UnityEngine.Vector2Int> cells)
    {
        PreviewLength = -1;
        FitResult fit = PiecePlacement.CheckFit(grid, cells, StageGenerator.EntranceFront(grid));
        if (fit != FitResult.Ok) return fit;

        EnsureScratch(grid);
        scratch.CopyFrom(grid);
        foreach (UnityEngine.Vector2Int p in cells) scratch.SetType(p, CellType.Block);
        BfsFlowFieldSolver.Compute(scratch, scratchField);

        PreviewLength = scratchField.DistAt(grid.Spawn);
        return PreviewLength < 0 ? FitResult.Blocked : FitResult.Ok;
    }

    void EnsureScratch(GridData g)
    {
        if (scratch != null && scratch.Width == g.Width && scratch.Height == g.Height) return;
        scratch = new GridData(g.Width, g.Height);
        scratchField = new FlowField(g.Width, g.Height);
    }
}
