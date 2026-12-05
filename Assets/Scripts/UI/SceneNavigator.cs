using UnityEngine;
using UnityEngine.SceneManagement;

// [11단계] 씬 이동 (MonoBehaviour, 각 씬의 빈 오브젝트 "SceneNavigator"에 부착).
// 버튼 OnClick → Load("씬 이름"). 이동할 씬은 Build Profiles(Build Settings) 씬 목록에 있어야 한다.
// 메인 씬을 떠나면 GameManager.OnDisable이 자동 배치 탐색 스레드를, 검증 씬을 떠나면 AlgorithmTestScene이 검증을 취소한다.
public class SceneNavigator : MonoBehaviour
{
    public void Load(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) { Debug.LogWarning("[SceneNavigator] 씬 이름이 비어 있습니다"); return; }
        SceneManager.LoadScene(sceneName);
    }
}
