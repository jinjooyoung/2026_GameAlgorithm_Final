using TMPro;
using UnityEngine;
using UnityEngine.UI;

// [11단계] 검증 씬(AlgorithmTest) 파사드 (MonoBehaviour, 씬의 빈 오브젝트 "TestRunner"에 부착).
// 실행 버튼 → AlgorithmTestRunner가 백그라운드에서 섹션 1~6 실행 → 진행 상태·결과를 텍스트로 갱신.
// 씬을 떠나면(OnDisable) 실행 중인 검증을 취소한다.
public class AlgorithmTestScene : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI statusText;                 // 상단 진행 상태
    [SerializeField] TextMeshProUGUI resultText;                 // 스크롤 영역 안 결과
    [SerializeField] Button runButton;                           // "실행" / "다시 실행"
    [SerializeField] TextMeshProUGUI runButtonLabel;             // 버튼 글자 (선택)
    [SerializeField] int[] benchmarkSeeds = { 0, 1, 2 };         // 섹션 6 벤치마크 시드

    readonly AlgorithmTestRunner runner = new AlgorithmTestRunner();
    int shownVersion = -1;
    bool started;

    void Start()
    {
        if (runButton != null) runButton.onClick.AddListener(Run);
        SetStatus("실행 버튼을 누르면 알고리즘 검증을 시작합니다 (BFS · B/T 완전탐색 비교 · 경계 사례 · 재현성 · 벤치마크)");
        if (resultText != null) resultText.text = "";
    }

    public void Run()
    {
        if (runner.Running) return;
        started = true;
        shownVersion = -1;
        runner.Start(benchmarkSeeds);
        if (runButton != null) runButton.interactable = false;
    }

    void Update()
    {
        if (!started) return;
        TestReport report = runner.Report;
        if (report.Version != shownVersion && resultText != null)
        {
            resultText.text = report.ToRichText();
            shownVersion = report.Version;
        }
        string summary = "통과 " + report.Passed + " / 실패 " + report.Failed;
        SetStatus(runner.Status + "  ·  " + runner.ElapsedSeconds.ToString("0.0") + "초  ·  " + summary);
        if (runner.Running) return;
        if (runButton != null) runButton.interactable = true;
        if (runButtonLabel != null) runButtonLabel.text = "다시 실행";
    }

    void OnDisable() { runner.Cancel(); }

    void SetStatus(string text) { if (statusText != null) statusText.text = text; }
}
