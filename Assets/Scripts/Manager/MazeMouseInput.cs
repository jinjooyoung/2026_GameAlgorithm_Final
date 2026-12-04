using UnityEngine;
using UnityEngine.InputSystem;

public enum MazeClick { None, Placed, Recovered }

// 블록 배치 마우스 클릭 처리 (순수 C#). MazeBuild와 Battle(8-1)에서 사용.
// 좌클릭 = 배치 시도, 우클릭(드래그 없이) = 누른 지점이 블록이고 회수 허용이면 회수 / 아니면 선택 해제.
public class MazeMouseInput
{
    bool rightPressOnBlock;
    Vector2Int rightPressTile;

    // 호버 갱신 '전'에 호출: 우클릭을 누른 순간의 지점 기록 (카메라 canRotate와 같은 직전 프레임 호버 기준)
    public void RecordPress(GridData grid, bool hasHover, Vector2Int hover)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.rightButton.wasPressedThisFrame) return;
        rightPressOnBlock = hasHover && grid.TypeAt(hover) == CellType.Block;
        rightPressTile = hover;
    }

    // 호버 갱신 '후'에 호출. 그리드가 바뀌었으면 Placed/Recovered 반환, 실패 메시지는 toast로 반환
    // allowRecover: MazeBuild = true, Battle = false (전투 중 회수 불가)
    public MazeClick Handle(GridData grid, Hand hand, MazeBuilder mb, bool hasHover, Vector2Int hover,
                            bool rightClicked, bool allowRecover, out string toast)
    {
        toast = null;
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && hasHover && mb.HasSelection)
        {
            FitResult r = mb.TryPlace(grid, hand, hover);
            if (r == FitResult.Ok) return MazeClick.Placed;
            toast = PiecePlacement.Message(r);
            return MazeClick.None;
        }
        if (!rightClicked) return MazeClick.None;
        if (!rightPressOnBlock || !allowRecover) { rightPressOnBlock = false; mb.Deselect(); return MazeClick.None; }
        rightPressOnBlock = false;
        return mb.TryRecover(grid, hand, rightPressTile) ? MazeClick.Recovered : MazeClick.None;
    }
}
