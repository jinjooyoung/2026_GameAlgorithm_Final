using TMPro;
using UnityEngine;

// 하단 중앙 토스트 메시지 (MonoBehaviour). GameManager.Toast 이벤트를 구독해 일정 시간 표시 후 숨긴다.
// 애니메이션 없음. Text는 생성하지 않고 인스펙터에서 할당한 TMP_Text만 켜고 끈다.
public class ToastView : MonoBehaviour
{
    public TMP_Text text;            // 하단 중앙 TMP Text를 할당
    public GameManager gameManager;  // 비워두면 씬에서 자동 탐색
    public float duration = 1.5f;    // 표시 시간(초, 일시정지 영향 없음)

    float hideAt;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null) gameManager.Toast += Show;
        if (text != null)
        {
            text.raycastTarget = false;
            text.enabled = false; // 오브젝트가 아닌 컴포넌트만 꺼서, 같은 오브젝트에 붙여도 Update가 멈추지 않음
        }
    }

    void OnDestroy()
    {
        if (gameManager != null) gameManager.Toast -= Show;
    }

    public void Show(string message)
    {
        if (text == null) return;
        text.text = message;
        text.enabled = true;
        hideAt = Time.unscaledTime + duration;
    }

    void Update()
    {
        if (text != null && text.enabled && Time.unscaledTime >= hideAt) text.enabled = false;
    }
}
