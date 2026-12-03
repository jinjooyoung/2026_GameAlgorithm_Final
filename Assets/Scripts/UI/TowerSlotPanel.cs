using UnityEngine;

// 타워 슬롯 3개 총괄 컨트롤러 (MonoBehaviour, 슬롯들의 부모 패널에 부착 — TowerBuildGroup 안).
// GameManager에서 선택 타워/골드를 읽고, 이전 표시값과 달라진 슬롯만 Refresh()한다.
public class TowerSlotPanel : MonoBehaviour
{
    [SerializeField] GameManager gameManager; // 비워두면 씬에서 자동 탐색
    [SerializeField] TowerSlotView[] slots;   // 비워두면 자식에서 자동 수집

    bool[] shownSelected;
    bool[] shownAffordable;
    bool initialized;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (slots == null || slots.Length == 0) slots = GetComponentsInChildren<TowerSlotView>(true);
        shownSelected = new bool[slots.Length];
        shownAffordable = new bool[slots.Length];
    }

    // 다시 켜질 때(TowerBuild 재진입) 전체 갱신
    void OnEnable() { initialized = false; }

    void LateUpdate()
    {
        if (gameManager == null || gameManager.TowerBuilder == null || shownSelected == null) return;
        TowerBuilder tb = gameManager.TowerBuilder;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            TowerType t = slots[i].TowerType;
            bool selected = tb.HasSelection && tb.Selected == t;
            bool affordable = gameManager.Player.Gold >= TowerData.Get(t).cost;
            if (initialized && selected == shownSelected[i] && affordable == shownAffordable[i]) continue;
            slots[i].Refresh(selected, affordable);
            shownSelected[i] = selected;
            shownAffordable[i] = affordable;
        }
        initialized = true;
    }
}
