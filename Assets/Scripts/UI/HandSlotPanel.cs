using UnityEngine;

// 미노 슬롯 7개 총괄 컨트롤러 (MonoBehaviour, 슬롯들의 부모 패널에 부착).
// 블록 수 제한 없음(8-1): 선택 중인 미노만 읽어 이전 표시와 달라진 슬롯만 Refresh()한다.
public class HandSlotPanel : MonoBehaviour
{
    [SerializeField] GameManager gameManager;   // 비워두면 씬에서 자동 탐색
    [SerializeField] PieceSlotView[] slots;     // 비워두면 자식에서 자동 수집

    bool[] shownSelected;
    bool initialized;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (slots == null || slots.Length == 0) slots = GetComponentsInChildren<PieceSlotView>(true);
        shownSelected = new bool[slots.Length];
    }

    // 다시 켜질 때(MazeBuild·Battle 진입) 전체 갱신
    void OnEnable() { initialized = false; }

    // GameManager.Update(선택/리셋) 이후에 읽도록 LateUpdate 사용
    void LateUpdate()
    {
        if (gameManager == null || gameManager.MazeBuilder == null || shownSelected == null) return;
        MazeBuilder mb = gameManager.MazeBuilder;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            bool selected = mb.HasSelection && mb.Selected == slots[i].PieceType;
            if (initialized && selected == shownSelected[i]) continue;
            slots[i].Refresh(selected);
            shownSelected[i] = selected;
        }
        initialized = true;
    }
}
