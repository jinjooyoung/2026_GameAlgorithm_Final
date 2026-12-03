using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Phase별 UI 묶음 표시 + Phase 전환 버튼 (MonoBehaviour, Canvas 아래 빈 오브젝트에 부착).
// 현재 Phase의 묶음만 켜고, 버튼은 Space와 같은 GameManager.AdvancePhase()를 호출한다.
public class PhaseUIController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;      // 비워두면 씬에서 자동 탐색
    [SerializeField] GameObject mazeBuildGroup;    // MazeBuild에서만 보임 (손패 슬롯, 미로 완료 버튼 등)
    [SerializeField] GameObject towerBuildGroup;   // TowerBuild에서만 보임 (타워 버튼, 전투 시작 버튼 등)
    [SerializeField] GameObject battleGroup;       // Battle에서만 보임 (선택)
    [SerializeField] GameObject blockUiGroup;      // MazeBuild + Battle에서 보임 (상단 보유량/블록 슬롯 UI, 8-1)
    [SerializeField] Button mazeDoneButton;        // "미로 배치 완료"
    [SerializeField] Button battleStartButton;     // "전투 시작"

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (mazeDoneButton != null) mazeDoneButton.onClick.AddListener(Advance);
        if (battleStartButton != null) battleStartButton.onClick.AddListener(Advance);
        if (gameManager == null) return;
        gameManager.PhaseChanged += Apply;
        Apply(gameManager.Phase); // GameManager.Start가 먼저 실행된 경우 대비
    }

    void OnDestroy()
    {
        if (gameManager != null) gameManager.PhaseChanged -= Apply;
    }

    void Advance()
    {
        if (gameManager != null) gameManager.AdvancePhase();
        // 버튼 선택을 풀어 Space가 버튼 재클릭(Submit)으로 처리되지 않게 함
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    void Apply(GamePhase phase)
    {
        SetActive(mazeBuildGroup, phase == GamePhase.MazeBuild);
        SetActive(towerBuildGroup, phase == GamePhase.TowerBuild);
        SetActive(battleGroup, phase == GamePhase.Battle);
        SetActive(blockUiGroup, phase == GamePhase.MazeBuild || phase == GamePhase.Battle);
    }

    static void SetActive(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active) go.SetActive(active);
    }
}
