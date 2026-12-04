using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 9단계 B키 탐색 중 로딩 UI (MonoBehaviour, 항상 켜진 오브젝트에 부착 — 패널 자신에 붙이면 꺼진 뒤 다시 켤 수 없음).
// 구조: 화면 전체를 덮는 반투명 Panel(Image raycast로 뒤쪽 UI 클릭 차단) > Slider(진행도) + 그 아래 Text.
// 진행도 = 끝난 첫 수 분기 / 전체 분기. 시간 상한 없음, R키로 취소(GameManager가 처리).
public class AutoMazeLoadingView : MonoBehaviour
{
    [SerializeField] GameManager gameManager;   // 비워두면 씬에서 자동 탐색
    [SerializeField] GameObject panel;          // 화면 전체 반투명 패널
    [SerializeField] Slider slider;             // 패널 하위 진행도 슬라이더
    [SerializeField] TextMeshProUGUI label;     // 슬라이더 아래 텍스트
    [SerializeField] string cancelHint = "R 키를 누르면 탐색을 취소합니다";

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (slider != null)
        {
            slider.interactable = false;
            slider.minValue = 0f;
            slider.maxValue = 1f;
        }
        if (panel != null) panel.SetActive(false);
    }

    void LateUpdate()
    {
        AutoMazeController auto = gameManager != null ? gameManager.AutoMaze : null;
        bool running = auto != null && auto.Running;
        if (panel != null && panel.activeSelf != running) panel.SetActive(running);
        if (!running) return;
        if (slider != null) slider.value = auto.Progress;
        if (label != null)
            label.text = "백트래킹 탐색 중…  분기 " + auto.RootsDone + " / " + auto.RootsTotal
                         + "  ·  현재 최선 " + auto.CurrentBest + "칸  ·  " + auto.ElapsedSeconds.ToString("0.0") + "초\n" + cancelHint;
    }
}
