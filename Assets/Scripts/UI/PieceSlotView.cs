using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 미노 슬롯 1칸의 표시 (MonoBehaviour, 1~7번 미노 UI 프리팹 각각에 부착).
// 표시만 담당하고, 값은 HandSlotPanel이 Refresh()로 넣어준다.
// [9단계] 보유량 텍스트 복원 (8-1 무제한 설치 롤백) → countText를 인스펙터에서 다시 연결해야 한다.
public class PieceSlotView : MonoBehaviour
{
    [SerializeField] PieceType pieceType;               // 이 슬롯이 담당하는 미노
    [SerializeField] Image background;                  // BG 이미지 (기본: 반투명 검정)
    [SerializeField] TextMeshProUGUI countText;         // "보유량 : N"
    [SerializeField] Color selectedColor = Color.yellow; // 선택 중일 때 BG 색

    Color normalColor; // 프리팹에서 지정한 BG 원래 색

    public PieceType PieceType => pieceType;

    void Awake()
    {
        if (background != null) normalColor = background.color;
    }

    public void Refresh(int count, bool selected)
    {
        if (countText != null) countText.text = "보유량 : " + count;
        if (background != null) background.color = selected ? selectedColor : normalColor;
    }
}
