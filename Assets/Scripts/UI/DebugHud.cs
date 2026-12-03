using TMPro;
using UnityEngine;

// 좌상단 통합 HUD 출력 (MonoBehaviour, 별도 GameObject "DebugHud"에 부착).
// Text는 생성하지 않고, 인스펙터에서 할당한 TMP_Text의 내용만 갱신한다.
public class DebugHud : MonoBehaviour
{
    public TMP_Text text;              // 개발자가 배치한 좌상단 TMP Text를 할당
    public GameManager gameManager;    // 비워두면 씬에서 자동 탐색

    readonly DebugHudFormatter formatter = new DebugHudFormatter();
    string last;

    void Start()
    {
        if (gameManager == null) gameManager = FindAnyObjectByType<GameManager>();
        if (text != null)
        {
            text.richText = true;       // 회색 키/섹션 제목 색 표시용
            text.raycastTarget = false; // HUD가 마우스를 가려 맵 호버가 끊기지 않도록
        }
    }

    // GameManager.Update(호버 갱신) 이후에 읽도록 LateUpdate 사용
    void LateUpdate()
    {
        if (text == null || gameManager == null || gameManager.Grid == null) return;
        string s = formatter.Build(gameManager);
        if (s != last)
        {
            text.text = s;
            last = s;
        }
    }
}
