using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 맵 중심을 바라보는 궤도(orbit) 카메라 (MonoBehaviour, Main Camera에 부착).
// 휠클릭 드래그 = 이동, 우클릭 드래그 = 회전, 휠 = 줌, Home = 시점 초기화.
// 상태는 focus / yaw / pitch / distance 4개뿐이다.
[DefaultExecutionOrder(-10)] // GameManager보다 먼저 실행 → 같은 프레임에 IsDragging/우클릭 판정 사용
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public float minPitch = 25f, maxPitch = 89f;
    public float minDistance = 6f, maxDistance = 40f;
    public float rotateSpeed = 0.2f;   // 마우스 px당 각도
    public float zoomStep = 0.1f;      // 휠 한 칸당 거리 비율
    public float dragThreshold = 5f;   // 우클릭: 이 px 넘게 움직이면 회전, 아니면 클릭

    public Vector3 focus;
    public float yaw, pitch = 60f, distance = 20f;

    public System.Func<bool> canRotate; // 우클릭을 누른 순간 false면 회전 금지(블록 위 = 회수). GameManager가 설정
    public bool IsDragging => panning || rotating;     // 이동/회전 중이면 고스트·미리보기 숨김용
    public bool RightClickedThisFrame { get; private set; } // 5px 이하로 뗀 우클릭

    Camera cam;
    Vector3 homeFocus, boundsMin, boundsMax;
    float homeDistance;
    bool panning, rightHeld, rotating, rotateLocked;
    Vector3 panAnchor;
    Vector2 rightStart;

    void Awake() { cam = GetComponent<Camera>(); }

    // GameManager가 맵 생성 후 호출: 초기 시점과 이동 범위 설정
    public void Setup(Vector3 center, int width, int height)
    {
        homeFocus = center;
        homeDistance = Mathf.Clamp(Mathf.Max(width, height), minDistance, maxDistance);
        boundsMin = new Vector3(-3f, center.y, -3f);
        boundsMax = new Vector3(width - 1 + 3f, center.y, height - 1 + 3f);
        ResetView();
    }

    public void ResetView()
    {
        focus = homeFocus; yaw = 0f; pitch = 60f; distance = homeDistance;
        Apply();
    }

    void Update()
    {
        RightClickedThisFrame = false;
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 pos = mouse.position.ReadValue();
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        HandlePan(mouse, pos, overUI);
        HandleRotate(mouse, pos, overUI);

        float scroll = mouse.scroll.ReadValue().y; // 플랫폼마다 단위가 달라 부호만 사용
        if (!overUI && Mathf.Abs(scroll) > 0.01f)
            distance = Mathf.Clamp(distance * (1f - Mathf.Sign(scroll) * zoomStep), minDistance, maxDistance);

        if (Keyboard.current != null && !UIInputGuard.IsTyping() && Keyboard.current.homeKey.wasPressedThisFrame) ResetView();
        Apply();
    }

    // 누른 순간 커서 아래 평면 교점 P0를 잡고, 매 프레임 focus += P0 - P1
    void HandlePan(Mouse mouse, Vector2 pos, bool overUI)
    {
        if (mouse.middleButton.wasPressedThisFrame && !overUI)
            panning = GridCoord.ScreenToPlane(cam, pos, out panAnchor);
        if (!mouse.middleButton.isPressed) panning = false;
        if (panning && GridCoord.ScreenToPlane(cam, pos, out Vector3 now))
        {
            focus += panAnchor - now;
            focus = Vector3.Max(boundsMin, Vector3.Min(boundsMax, focus));
            Apply(); // 다음 프레임 교점 계산이 갱신된 카메라 기준이 되도록
        }
    }

    // 5px 넘게 움직이면 회전, 이하로 떼면 클릭(RightClickedThisFrame)
    void HandleRotate(Mouse mouse, Vector2 pos, bool overUI)
    {
        if (mouse.rightButton.wasPressedThisFrame && !overUI)
        {
            rightHeld = true; rotating = false; rightStart = pos;
            rotateLocked = canRotate != null && !canRotate(); // 누른 지점 기준으로 판정
        }
        if (rightHeld && mouse.rightButton.isPressed)
        {
            if (!rotating && !rotateLocked && (pos - rightStart).magnitude > dragThreshold) rotating = true;
            if (rotating)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * rotateSpeed;
                pitch = Mathf.Clamp(pitch - d.y * rotateSpeed, minPitch, maxPitch);
            }
        }
        if (rightHeld && !mouse.rightButton.isPressed)
        {
            RightClickedThisFrame = !rotating;
            rightHeld = false; rotating = false;
        }
    }

    void Apply()
    {
        transform.position = focus + Quaternion.Euler(pitch, yaw, 0f) * new Vector3(0f, 0f, -distance);
        transform.LookAt(focus);
    }
}
