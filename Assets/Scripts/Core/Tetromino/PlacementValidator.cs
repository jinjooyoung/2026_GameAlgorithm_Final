using System.Collections.Generic;

// 테트로미노 배치 판정 (순수 C#). 기획서 4.3의 1)~3)단계.
// 1) 범위/겹침 → 2) 임시 복사본 그리드에 Block 반영 → 3) 심장에서 BFS 1회 → 활성 스폰 전부 도달 여부 확인.
// 스폰이 여러 개여도 역방향 BFS는 1회면 충분하다(모든 스폰이 같은 필드를 공유). 실제 그리드는 수정하지 않는다.
// 전투 중(monsters != null, 8-1): ① 몬스터 현재·진입 칸과 겹치면 MonsterOccupied
//                               ② 같은 임시 필드에서 모든 몬스터 현재 칸 dist ≥ 0 확인, 아니면 MonsterTrapped (추가 BFS 없음)
public class PlacementValidator
{
    GridData scratch;       // 재사용하는 임시 복사본 그리드
    FlowField scratchField; // 임시 그리드의 BFS 결과

    // 마지막 판정이 BFS까지 갔을 때의 임시 필드 (경로 미리보기용)
    public FlowField PreviewField => scratchField;

    // 마지막 판정의 스폰별 배치 후 경로 길이 dist[spawn] (Spawns 순서, BFS 전 실패/차단이면 -1)
    public int[] PreviewLengths { get; private set; } = new int[0];

    public FitResult Validate(GridData grid, List<UnityEngine.Vector2Int> cells, IReadOnlyList<MonsterAgent> monsters = null)
    {
        if (PreviewLengths.Length != grid.Spawns.Length) PreviewLengths = new int[grid.Spawns.Length];
        for (int i = 0; i < PreviewLengths.Length; i++) PreviewLengths[i] = -1;

        FitResult fit = PiecePlacement.CheckFit(grid, cells, StageGenerator.EntranceFronts(grid));
        if (fit != FitResult.Ok) return fit;
        if (monsters != null && MonsterOccupancy.Overlaps(cells, monsters)) return FitResult.MonsterOccupied;

        EnsureScratch(grid);
        scratch.CopyFrom(grid);
        foreach (UnityEngine.Vector2Int p in cells) scratch.SetType(p, CellType.Block);
        BfsFlowFieldSolver.Compute(scratch, scratchField);

        bool blocked = false; // 스폰 중 하나라도 도달 불가면 차단
        for (int i = 0; i < grid.Spawns.Length; i++)
        {
            PreviewLengths[i] = scratchField.DistAt(grid.Spawns[i]);
            if (PreviewLengths[i] < 0) blocked = true;
        }
        if (blocked) return FitResult.Blocked;
        if (monsters != null && !MonsterOccupancy.AllReachable(monsters, scratchField)) return FitResult.MonsterTrapped;
        return FitResult.Ok;
    }

    void EnsureScratch(GridData g)
    {
        if (scratch != null && scratch.Width == g.Width && scratch.Height == g.Height) return;
        scratch = new GridData(g.Width, g.Height);
        scratchField = new FlowField(g.Width, g.Height);
    }
}
