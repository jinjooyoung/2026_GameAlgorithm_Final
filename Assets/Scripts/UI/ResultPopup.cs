using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 게임오버 / 클리어 결과 팝업 (MonoBehaviour, 항상 켜져 있는 오브젝트에 부착 — 팝업 패널 자신이 아닌 곳).
// GameManager.PhaseChanged를 구독해 GameOver·Clear에서만 패널을 켠다. 재시작 버튼 = 현재 씬 다시 로드(기획서 7.6).
// R(전투 재시작)로 Battle에 돌아가면 패널은 자동으로 닫힌다.
public class ResultPopup : MonoBehaviour
{
    [SerializeField] GameManager gameManager;  // 비워두면 씬에서 자동 탐색
    [SerializeField] GameObject panel;         // 팝업 패널 (기본 비활성 권장)
    [SerializeField] TMP_Text message;         // 결과 문구
    [SerializeField] Button restartButton;     // 재시작 (씬 리로드)
    [SerializeField] string gameOverText = "게임오버";
    [SerializeField] string clearText = "클리어!";

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (gameManager == null) return;
        gameManager.PhaseChanged += Apply;
        Apply(gameManager.Phase);
    }

    void OnDestroy()
    {
        if (gameManager != null) gameManager.PhaseChanged -= Apply;
    }

    void Apply(GamePhase phase)
    {
        bool show = phase == GamePhase.GameOver || phase == GamePhase.Clear;
        if (panel != null && panel.activeSelf != show) panel.SetActive(show);
        if (show && message != null) message.text = phase == GamePhase.GameOver ? gameOverText : clearText;
    }

    void Restart()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // 씬이 Build Profiles 목록에 있어야 함
    }
}
