using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 우상단 Stage Seed 입력 UI (MonoBehaviour, 우상단 패널 오브젝트에 부착).
// 빌드에서도 시드를 바꿔 같은 맵을 재현할 수 있게 한다. UI 요소는 인스펙터에서 할당.
public class SeedPanel : MonoBehaviour
{
    public GameManager gameManager;     // 비워두면 씬에서 자동 탐색
    public TMP_InputField seedInput;    // 정수 시드 입력 (Enter = 적용)
    public Button applyButton;          // 적용/재시작 (선택)
    public Button newSeedButton;        // 새 시드 (선택)

    int shownSeed = int.MinValue;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (seedInput != null)
        {
            seedInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            seedInput.onSubmit.AddListener(_ => Apply());
        }
        if (applyButton != null) applyButton.onClick.AddListener(Apply);
        if (newSeedButton != null) newSeedButton.onClick.AddListener(NewSeed);
    }

    // 입력 중이 아닐 때 현재 시드를 입력칸에 반영 (R키/새 시드 후 동기화)
    void Update()
    {
        if (gameManager == null || seedInput == null || seedInput.isFocused) return;
        if (gameManager.stageSeed != shownSeed)
        {
            shownSeed = gameManager.stageSeed;
            seedInput.SetTextWithoutNotify(shownSeed.ToString());
        }
    }

    void Apply()
    {
        if (gameManager == null || seedInput == null) return;
        if (int.TryParse(seedInput.text, out int seed)) gameManager.ApplySeed(seed);
        shownSeed = int.MinValue; // 다음 Update에서 실제 시드로 다시 표시 (잘못된 입력 복구 포함)
        Deselect();
    }

    void NewSeed()
    {
        if (gameManager == null) return;
        gameManager.NewSeed();
        Deselect();
    }

    // 포커스를 풀어 R 등 단축키가 다시 동작하도록
    static void Deselect()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}
