using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 타워 슬롯 1칸의 표시 (MonoBehaviour, 상단 타워 슬롯 UI 3개 각각에 부착). 블록 슬롯(PieceSlotView)과 같은 방식.
// 표시만 담당하고, 값은 TowerSlotPanel이 Refresh()로 넣어준다.
public class TowerSlotView : MonoBehaviour
{
    [SerializeField] TowerType towerType;                 // 이 슬롯이 담당하는 타워 (1 Arrow / 2 Cannon / 3 Sniper)
    [SerializeField] Image background;                    // BG 이미지
    [SerializeField] TextMeshProUGUI label;               // "화살탑 50G"
    [SerializeField] Color selectedColor = Color.yellow;  // 선택 중일 때 BG 색
    [SerializeField] Color unaffordableColor = new Color(1f, 1f, 1f, 0.35f); // 골드 부족 시 라벨 색

    Color normalBg;
    Color normalText;

    public TowerType TowerType => towerType;

    void Awake()
    {
        if (background != null) normalBg = background.color;
        if (label != null) normalText = label.color;
    }

    public void Refresh(bool selected, bool affordable)
    {
        if (label != null)
        {
            TowerStats s = TowerData.Get(towerType);
            label.text = s.name + " " + s.cost + "G";
            label.color = affordable ? normalText : unaffordableColor;
        }
        if (background != null) background.color = selected ? selectedColor : normalBg;
    }
}
