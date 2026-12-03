using System.Collections.Generic;
using UnityEngine;

// 경로 시각화 파사드 (순수 C#). PathLineView(선)와 FieldOverlayView(G키 오버레이)를 묶어
// GameManager에는 OnFieldChanged / UpdatePreview / ToggleOverlay 3개만 노출한다.
// 미리보기 선과 현재 선 모두 FlowField.ExtractPath 하나로 추출 → 몬스터 실제 이동 경로와 일치. 스폰마다 선 1개씩.
public class PathVisualizer
{
    readonly PathLineView lines;
    readonly FieldOverlayView overlay;
    readonly List<Vector2Int> previewPath = new List<Vector2Int>(); // 스폰별로 재사용

    public bool OverlayVisible => overlay.Visible;

    public PathVisualizer(Transform parent, MaterialLibrary materials, int width, int height)
    {
        lines = new PathLineView(parent, materials);
        overlay = new FieldOverlayView(parent, materials, width, height);
    }

    // 실제 필드가 바뀌었을 때(리셋/배치/회수): 현재 경로 선 + 오버레이 갱신
    public void OnFieldChanged(FlowField field, List<List<Vector2Int>> routes)
    {
        lines.SetCurrent(routes);
        overlay.Refresh(field);
    }

    // 매 프레임(MazeBuilder.Tick 이후): 고스트가 보이고 배치 가능일 때만 스폰별 배치 후 경로를 노란 선으로
    public void UpdatePreview(GridData grid, MazeBuilder mb)
    {
        lines.HidePreview();
        if (!mb.GhostVisible || mb.LastFit != FitResult.Ok || mb.PreviewField == null) return;
        for (int i = 0; i < grid.Spawns.Length; i++)
            if (mb.PreviewField.ExtractPath(grid.Spawns[i], grid.Heart, previewPath)) lines.SetPreview(i, previewPath);
    }

    public void HidePreview() { lines.HidePreview(); } // MazeBuild 이탈 시
    public void ToggleOverlay() { overlay.SetVisible(!overlay.Visible); }
}
