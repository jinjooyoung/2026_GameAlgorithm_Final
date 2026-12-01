using TMPro;
using UnityEngine.EventSystems;

// 입력칸에 타이핑 중인지 검사 (순수 C#, static).
// 시드 입력 중 'R' 등을 눌러도 단축키가 발동하지 않도록 GameManager/CameraController가 사용.
public static class UIInputGuard
{
    public static bool IsTyping()
    {
        EventSystem es = EventSystem.current;
        if (es == null || es.currentSelectedGameObject == null) return false;
        TMP_InputField field = es.currentSelectedGameObject.GetComponent<TMP_InputField>();
        return field != null && field.isFocused;
    }
}
