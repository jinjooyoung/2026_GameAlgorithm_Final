using UnityEngine;

// 미노 슬롯 7개 총괄 컨트롤러 (MonoBehaviour, 슬롯들의 부모 패널에 부착).
// GameManager에서 보유량/선택 미노를 읽고, 이전 표시값과 달라진 슬롯만 Refresh()한다.
public class HandSlotPanel : MonoBehaviour
{
    [SerializeField] GameManager gameManager;   // 비워두면 씬에서 자동 탐색
    [SerializeField] PieceSlotView[] slots;     // 비워두면 자식에서 자동 수집

    int[] shownCounts;
    bool[] shownSelected;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (slots == null || slots.Length == 0) slots = GetComponentsInChildren<PieceSlotView>(true);
        shownCounts = new int[slots.Length];
        shownSelected = new bool[slots.Length];
        for (int i = 0; i < slots.Length; i++) shownCounts[i] = -1; // 첫 프레임에 반드시 갱신
    }

    // GameManager.Update(선택/리셋) 이후에 읽도록 LateUpdate 사용
    void LateUpdate()
    {
        if (gameManager == null || gameManager.Hand == null || gameManager.MazeBuilder == null) return;
        MazeBuilder mb = gameManager.MazeBuilder;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            PieceType t = slots[i].PieceType;
            int count = gameManager.Hand.Count(t);
            bool selected = mb.HasSelection && mb.Selected == t;
            if (count == shownCounts[i] && selected == shownSelected[i]) continue;
            slots[i].Refresh(count, selected);
            shownCounts[i] = count;
            shownSelected[i] = selected;
        }
    }
}
