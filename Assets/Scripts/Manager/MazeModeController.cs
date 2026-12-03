using UnityEngine;

// MazeBuild 단계 동작 묶음 (순수 C#). GameManager는 MazeBuild일 때만 이 클래스를 호출한다.
// 숫자키/Q·E → 선택·회전, 마우스 → 배치·회수, 고스트 판정, 노란 미리보기까지 한 번에 처리.
// 필드 재계산·뷰 갱신·토스트 출력은 반환값을 받은 GameManager가 처리한다.
public class MazeModeController
{
    readonly MazeBuilder builder;
    readonly PathVisualizer visualizer;
    readonly MazeMouseInput mouse = new MazeMouseInput();

    public MazeModeController(MazeBuilder builder, PathVisualizer visualizer)
    {
        this.builder = builder;
        this.visualizer = visualizer;
    }

    // 호버 갱신 '전'에 호출 (우클릭 누른 지점 기록 — 카메라 canRotate와 같은 기준)
    public void BeforeHover(GridData grid, bool hasHover, Vector2Int hover)
    {
        mouse.RecordPress(grid, hasHover, hover);
    }

    // 호버 갱신 '후'에 호출. 반환: 그리드 변경 사유("배치"/"회수"), 변경 없으면 null
    public string Update(GridData grid, Hand hand, bool hasHover, Vector2Int hover, bool rightClicked, out string toast)
    {
        if (HotkeyInput.TryGetPieceKey(out PieceType piece)) builder.Select(piece, hand);
        int rot = HotkeyInput.RotateDelta();
        if (rot != 0) builder.Rotate(rot);

        MazeClick click = mouse.Handle(grid, hand, builder, hasHover, hover, rightClicked, out toast);
        builder.Tick(grid, hasHover, hover);
        visualizer.UpdatePreview(grid, builder);

        if (click == MazeClick.Placed) return "배치";
        if (click == MazeClick.Recovered) return "회수";
        return null;
    }

    // MazeBuild를 벗어날 때: 선택·고스트·노란 미리보기 끄기
    public void Suspend()
    {
        builder.Deselect();
        visualizer.HidePreview();
    }
}
