using System.Collections.Generic;
using UnityEngine;

// 게임 전체의 중앙 파사드 (MonoBehaviour, 빈 오브젝트 "GameManager"에 부착).
// 세부 기능(GridData, StageGenerator, Hand, MazeBuilder, BFS, 뷰들)은 서로 모르고, 여기서만 조율한다.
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
    public Hand Hand { get; private set; }
    public MazeBuilder MazeBuilder { get; private set; }
    public FlowField Field { get; private set; }         // 확정된 실제 그리드의 BFS 플로우 필드
    public List<Vector2Int> Path { get; } = new List<Vector2Int>(); // 현재 최단 경로 (ExtractPath)
    public int FieldVersion { get; private set; }         // 필드 재계산 횟수
    public string FieldReason { get; private set; } = "-"; // 마지막 재계산 사유
    public int Gold { get; private set; }
    public int HeartHp { get; private set; }
    public bool HasHover { get; private set; }
    public Vector2Int HoverTile { get; private set; }
    public event System.Action<string> Toast;              // ToastView가 구독
    public bool OverlayVisible => pathVisualizer != null && pathVisualizer.OverlayVisible; // G키 상태(HUD)

    GridView view;
    PathVisualizer pathVisualizer;
    List<Vector2Int> excluded;
    Camera cam;
    readonly MazeMouseInput mouseInput = new MazeMouseInput();

    void Start()
    {
        cam = Camera.main;
        if (cameraController == null && cam != null) cameraController = cam.GetComponent<CameraController>();
        if (randomSeedOnStart) stageSeed = Random.Range(0, 1000000);
        MaterialLibrary materials = new MaterialLibrary();
        view = new GridView(transform, materials);
        pathVisualizer = new PathVisualizer(transform, materials, width, height); // ResetStage 전에 생성
        MazeBuilder = new MazeBuilder(new PieceGhostView(transform, materials));
        Hand = new Hand();
        ResetStage();
        if (cameraController == null) return;
        cameraController.Setup(new Vector3((width - 1) * 0.5f, GridCoord.TopY, (height - 1) * 0.5f), width, height);
        cameraController.canRotate = () => !IsBlockUnderCursor(); // 블록 위 우클릭 = 회수
    }

    // 현재 stageSeed로 맵·손패 재생성 (R키). 같은 시드 → 같은 맵, 같은 손패.
    public void ResetStage()
    {
        Grid = new GridData(width, height);
        Field = new FlowField(width, height);
        excluded = StageGenerator.DefaultExcluded(Grid);
        Hand.Generate(StageGenerator.Generate(Grid, stageSeed, excluded)); // 맵과 같은 난수 흐름
        MazeBuilder.ResetState();
        Gold = initialGold;
        HeartHp = initialHeartHp;
        view.Build(Grid);
        RecomputeField("리셋");
        Debug.Log($"[Stage] seed={stageSeed} size={width}x{height} spawn={Grid.Spawn} heart={Grid.Heart} path={Field.DistAt(Grid.Spawn)}");
    }

    public void NewSeed() { ApplySeed(Random.Range(0, 1000000)); }   // SeedPanel '새 시드'
    public void ApplySeed(int seed) { stageSeed = seed; ResetStage(); } // SeedPanel 입력/적용
    public void SelectPiece(PieceType type) { MazeBuilder.Select(type, Hand); } // 숫자키 1~7

    // 실제 그리드 기준 BFS 거리장·flow·최단 경로 재계산 (배치/회수/리셋 시)
    void RecomputeField(string reason)
    {
        BfsFlowFieldSolver.Compute(Grid, Field);
        Field.ExtractPath(Grid.Spawn, Grid.Heart, Path);
        FieldVersion++;
        FieldReason = reason;
        pathVisualizer.OnFieldChanged(Field, Path); // 현재 경로 선 + G 오버레이 갱신
    }

    void Update()
    {
        if (HotkeyInput.ResetPressed()) ResetStage();
        if (HotkeyInput.TryGetPieceKey(out PieceType piece)) SelectPiece(piece);
        int rot = HotkeyInput.RotateDelta();
        if (rot != 0) MazeBuilder.Rotate(rot);
        if (HotkeyInput.OverlayTogglePressed()) pathVisualizer.ToggleOverlay();

        mouseInput.RecordPress(Grid, HasHover, HoverTile); // 호버 갱신 전 = 카메라와 같은 기준
        HasHover = HoverPicker.Pick(cam, Grid, cameraController != null && cameraController.IsDragging, out Vector2Int tile);
        HoverTile = tile;
        view.SetHover(HasHover, HoverTile);

        bool rightClicked = cameraController != null && cameraController.RightClickedThisFrame;
        MazeClick click = mouseInput.Handle(Grid, Hand, MazeBuilder, HasHover, HoverTile, rightClicked, out string toast);
        if (click != MazeClick.None) OnGridChanged(click == MazeClick.Placed ? "배치" : "회수");
        if (toast != null) Toast?.Invoke(toast);
        MazeBuilder.Tick(Grid, HasHover, HoverTile);
        pathVisualizer.UpdatePreview(Grid, MazeBuilder); // Tick 판정 결과로 노란 미리보기 선
    }

    void OnGridChanged(string reason) { RecomputeField(reason); view.Refresh(Grid); }
    bool IsBlockUnderCursor() { return HasHover && Grid.TypeAt(HoverTile) == CellType.Block; }

    void OnDrawGizmos()
    {
        GridGizmos.Draw(Grid, excluded, HasHover, HoverTile);
        FlowFieldGizmos.Draw(Field, Path);
    }
}
