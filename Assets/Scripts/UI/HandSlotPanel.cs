using UnityEngine;

// 미노 슬롯 7개 총괄 컨트롤러 (MonoBehaviour, 슬롯들의 부모 패널에 부착).
// GameManager에서 보유량/선택 미노를 읽고, 이전 표시값과 달라진 슬롯만 Refresh()한다.
// 수동 배치·회수·B키 자동 배치·리셋·전투 복원 모두 Hand 값이 바뀌므로 여기서 자동 동기화된다.
public class HandSlotPanel : MonoBehaviour
{
    [SerializeField] GameManager gameManager;   // 비워두면 씬에서 자동 탐색
    [SerializeField] PieceSlotView[] slots;     // 비워두면 자식에서 자동 수집

    int[] shownCounts;
    bool[] shownSelected;
    bool initialized;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (slots == null || slots.Length == 0) slots = GetComponentsInChildren<PieceSlotView>(true);
        shownCounts = new int[slots.Length];
        shownSelected = new bool[slots.Length];
    }

    // 다시 켜질 때(MazeBuild·Battle 진입) 전체 갱신
    void OnEnable() { initialized = false; }

    // GameManager.Update(선택/배치/리셋) 이후에 읽도록 LateUpdate 사용
    void LateUpdate()
    {
        if (gameManager == null || gameManager.Hand == null || gameManager.MazeBuilder == null || shownCounts == null) return;
        MazeBuilder mb = gameManager.MazeBuilder;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            PieceType t = slots[i].PieceType;
            int count = gameManager.Hand.Count(t);
            bool selected = mb.HasSelection && mb.Selected == t;
            if (initialized && count == shownCounts[i] && selected == shownSelected[i]) continue;
            slots[i].Refresh(count, selected);
            shownCounts[i] = count;
            shownSelected[i] = selected;
        }
        initialized = true;
    }
}
