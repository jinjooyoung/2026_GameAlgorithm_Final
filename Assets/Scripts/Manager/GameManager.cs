using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 게임 전체의 중앙 파사드 (MonoBehaviour, 빈 오브젝트 "GameManager"에 부착).
// 세부 기능(GridData, StageGenerator, GridView, GridGizmos)은 서로 모르고, 여기서만 조율한다.
public class GameManager : MonoBehaviour
{
    [Header("Grid")]
    public int width = 19;
    public int height = 13;

    [Header("Stage")]
    public int stageSeed = 0;
    public bool randomSeedOnStart = true;
    public int initialGold = 300;
    public int initialHeartHp = 20;

    [Header("Refs (비워두면 Main Camera에서 자동 탐색)")]
    public CameraController cameraController;

    public GridData Grid { get; private set; }
    public int Gold { get; private set; }
    public int HeartHp { get; private set; }
    public bool HasHover { get; private set; }
    public Vector2Int HoverTile { get; private set; }

    GridView view;
    List<Vector2Int> excluded;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (cameraController == null && cam != null) cameraController = cam.GetComponent<CameraController>();
        if (randomSeedOnStart) stageSeed = Random.Range(0, 1000000);
        view = new GridView(transform);
        ResetStage();
        if (cameraController != null)
            cameraController.Setup(new Vector3((width - 1) * 0.5f, GridCoord.TopY, (height - 1) * 0.5f), width, height);
    }

    // 현재 stageSeed로 맵 재생성 (R키). 같은 시드 → 같은 맵.
    public void ResetStage()
    {
        Grid = new GridData(width, height);
        excluded = StageGenerator.DefaultExcluded(Grid);
        StageGenerator.Generate(Grid, stageSeed, excluded);
        Gold = initialGold;
        HeartHp = initialHeartHp;
        view.Build(Grid);
        Debug.Log($"[Stage] seed={stageSeed} size={width}x{height} spawn={Grid.Spawn} heart={Grid.Heart}");
    }

    // 새 랜덤 시드로 재생성 (SeedPanel '새 시드' 버튼)
    public void NewSeed()
    {
        ApplySeed(Random.Range(0, 1000000));
    }

    // 지정한 시드로 재생성 (SeedPanel 입력칸/적용 버튼)
    public void ApplySeed(int seed)
    {
        stageSeed = seed;
        ResetStage();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        bool typing = UIInputGuard.IsTyping(); // 시드 입력 중에는 단축키 무시
        if (kb != null && !typing && kb.rKey.wasPressedThisFrame) ResetStage();
        UpdateHover();
    }

    // 마우스 → 타일. 카메라 이동/회전 중에는 숨김.
    void UpdateHover()
    {
        Mouse mouse = Mouse.current;
        bool dragging = cameraController != null && cameraController.IsDragging;
        Vector2Int tile = Vector2Int.zero;
        HasHover = mouse != null && cam != null && !dragging
                   && GridCoord.ScreenToTile(cam, mouse.position.ReadValue(), Grid, out tile);
        HoverTile = tile;
        view.SetHover(HasHover, HoverTile);
    }

    void OnDrawGizmos()
    {
        GridGizmos.Draw(Grid, excluded, HasHover, HoverTile);
    }
}
