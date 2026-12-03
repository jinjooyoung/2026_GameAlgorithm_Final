using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 마우스가 가리키는 그리드 타일 계산 (순수 C#, static).
// 카메라 이동/회전 중이거나 마우스가 UI 위에 있으면 호버 없음.
public static class HoverPicker
{
    public static bool Pick(Camera cam, GridData grid, bool cameraDragging, out Vector2Int tile)
    {
        tile = Vector2Int.zero;
        Mouse mouse = Mouse.current;
        if (mouse == null || cam == null || grid == null || cameraDragging) return false;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return false;
        return GridCoord.ScreenToTile(cam, mouse.position.ReadValue(), grid, out tile);
    }
}
