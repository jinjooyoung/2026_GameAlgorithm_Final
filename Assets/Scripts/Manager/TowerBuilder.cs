using UnityEngine;

// 타워 배치 담당 (순수 C#). 선택 상태, 설치 판정, 설치(골드 차감)·철거(환불)를 데이터와 뷰에 반영한다.
// 입력 처리는 TowerModeController, 결과 출력(토스트)은 GameManager가 담당.
public class TowerBuilder
{
    readonly TowerRegistry registry;
    readonly TowerViewSet views;

    public bool HasSelection { get; private set; }
    public TowerType Selected { get; private set; }
    public TowerFit LastFit { get; private set; }

    public TowerBuilder(TowerRegistry registry, TowerViewSet views)
    {
        this.registry = registry;
        this.views = views;
    }

    // 같은 종류를 다시 고르면 해제
    public void Select(TowerType type)
    {
        if (HasSelection && Selected == type) { Deselect(); return; }
        Selected = type;
        HasSelection = true;
    }

    public void Deselect() { HasSelection = false; }

    public TowerFit Evaluate(GridData grid, PlayerState player, Vector2Int tile)
    {
        LastFit = TowerPlacementRules.Check(grid, player.Gold, tile, Selected);
        return LastFit;
    }

    // 설치: 판정 Ok → 골드 차감 → 목록 등록 → 칸 towerId 기록 → 뷰 생성. 선택은 유지(연속 설치)
    public TowerFit TryPlace(GridData grid, PlayerState player, Vector2Int tile)
    {
        if (!HasSelection) return TowerFit.NotWall;
        if (Evaluate(grid, player, tile) != TowerFit.Ok) return LastFit;
        player.TrySpend(TowerData.Get(Selected).cost);
        int id = registry.Add(Selected, tile);
        SetTowerId(grid, tile, id);
        views.Create(id, Selected, tile);
        return TowerFit.Ok;
    }

    // 10단계 T키 결과 설치 (선택 상태와 무관). 규칙 재확인 후 골드 차감·등록·뷰 생성
    public bool PlaceDirect(GridData grid, PlayerState player, TowerType type, Vector2Int tile)
    {
        if (TowerPlacementRules.Check(grid, player.Gold, tile, type) != TowerFit.Ok) return false;
        player.TrySpend(TowerData.Get(type).cost);
        int id = registry.Add(type, tile);
        SetTowerId(grid, tile, id);
        views.Create(id, type, tile);
        return true;
    }

    // 철거: 칸의 타워 제거 + 가격 × 환불 비율 반환
    public bool TryRemove(GridData grid, PlayerState player, Vector2Int tile)
    {
        if (!grid.InBounds(tile)) return false;
        int id = grid.Get(tile).towerId;
        if (id < 0 || !registry.TryGet(id, out TowerRecord record)) return false;
        registry.Remove(id);
        SetTowerId(grid, tile, -1);
        views.Destroy(id);
        player.AddGold(TowerData.Refund(record.type));
        return true;
    }

    // 12단계 되돌리기: id 타워를 철거하고 설치 가격 전액 환불 (우클릭 철거의 환불 비율과 다름). 이미 없는 타워면 false
    public bool UndoPlace(GridData grid, PlayerState player, int id, out TowerType type)
    {
        type = TowerType.Arrow;
        if (!registry.TryGet(id, out TowerRecord record)) return false;
        type = record.type;
        registry.Remove(id);
        SetTowerId(grid, record.tile, -1);
        views.Destroy(id);
        player.AddGold(TowerData.Get(type).cost);
        return true;
    }

    // R(TowerBuild): 설치된 타워 칸의 towerId 해제 + 목록·뷰·선택 초기화. 환불 없음(골드는 체크포인트로 복원)
    public void ClearAll(GridData grid)
    {
        foreach (TowerRecord t in registry.All) SetTowerId(grid, t.tile, -1);
        ResetState();
    }

    // Shift+R 전체 리셋: 타워 데이터·뷰·선택 초기화 (그리드는 새로 만들어지므로 towerId 해제 불필요)
    public void ResetState()
    {
        registry.Clear();
        views.Clear();
        Deselect();
    }

    static void SetTowerId(GridData grid, Vector2Int tile, int id)
    {
        Cell c = grid.Get(tile);
        c.towerId = id;
        grid.Set(tile, c);
    }
}
