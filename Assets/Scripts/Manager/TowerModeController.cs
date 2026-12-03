using UnityEngine;
using UnityEngine.InputSystem;

// TowerBuild 단계 동작 묶음 (순수 C#). MazeModeController와 같은 구조.
// 숫자키 1~3 → 선택, 좌클릭 → 설치, 우클릭(드래그 없이) → 누른 지점이 타워면 철거 / 아니면 선택 해제,
// 호버 프리뷰(사거리 원 + 고스트). 실패 메시지는 toast로 반환하고 출력은 GameManager가 한다.
public class TowerModeController
{
    readonly TowerBuilder builder;
    readonly TowerPreviewView preview;
    bool rightPressOnTower;
    Vector2Int rightPressTile;

    public bool PreviewVisible { get; private set; } // HUD '타워 판정' 표시용

    public TowerModeController(TowerBuilder builder, TowerPreviewView preview)
    {
        this.builder = builder;
        this.preview = preview;
    }

    // 호버 갱신 '전'에 호출: 우클릭 누른 지점이 타워인지 기록 (카메라 canRotate와 같은 기준)
    public void BeforeHover(GridData grid, bool hasHover, Vector2Int hover)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.rightButton.wasPressedThisFrame) return;
        rightPressOnTower = hasHover && grid.Get(hover).towerId >= 0;
        rightPressTile = hover;
    }

    // 호버 갱신 '후'에 호출
    public void Update(GridData grid, PlayerState player, bool hasHover, Vector2Int hover, bool rightClicked, out string toast)
    {
        toast = null;
        if (HotkeyInput.TryGetTowerKey(out TowerType type)) builder.Select(type);

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame && hasHover && builder.HasSelection)
            toast = TowerPlacementRules.Message(builder.TryPlace(grid, player, hover));

        if (rightClicked)
        {
            if (rightPressOnTower) builder.TryRemove(grid, player, rightPressTile);
            else builder.Deselect();
            rightPressOnTower = false;
        }

        PreviewVisible = builder.HasSelection && hasHover;
        if (!PreviewVisible) { preview.Hide(); return; }
        builder.Evaluate(grid, player, hover);
        preview.Show(hover, TowerData.Get(builder.Selected).range, builder.LastFit == TowerFit.Ok);
    }

    // TowerBuild를 벗어날 때: 선택·프리뷰 끄기
    public void Suspend()
    {
        builder.Deselect();
        PreviewVisible = false;
        rightPressOnTower = false;
        preview.Hide();
    }
}
