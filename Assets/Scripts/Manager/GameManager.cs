using System.Collections.Generic;
using UnityEngine;

// 게임 전체의 중앙 파사드 (MonoBehaviour, 빈 오브젝트 "GameManager"에 부착).
// 세부 기능(GridData, StageGenerator, Hand, PhaseMachine, MazeMode, PathState, 뷰들)은 서로 모르고, 여기서만 조율한다.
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
    public PathState Paths { get; } = new PathState();     // BFS 필드·현재 경로·갱신 기록
    public PlayerState Player { get; } = new PlayerState(); // 골드·심장 HP
    public bool HasHover { get; private set; }
    public Vector2Int HoverTile { get; private set; }
    public GamePhase Phase => phases.Current;
    public bool OverlayVisible => pathVisualizer != null && pathVisualizer.OverlayVisible; // G키 상태(HUD)
    public event System.Action<string> Toast;          // ToastView가 구독
    public event System.Action<GamePhase> PhaseChanged; // PhaseUIController가 구독

    readonly PhaseMachine phases = new PhaseMachine();
    GridView view;
    PathVisualizer pathVisualizer;
    MazeModeController mazeMode;
    List<Vector2Int> excluded;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (cameraController == null && cam != null) cameraController = cam.GetComponent<CameraController>();
        if (randomSeedOnStart) stageSeed = Random.Range(0, 1000000);
        MaterialLibrary materials = new MaterialLibrary();
        view = new GridView(transform, materials);
        pathVisualizer = new PathVisualizer(transform, materials, width, height); // ResetStage 전에 생성
        MazeBuilder = new MazeBuilder(new PieceGhostView(transform, materials));
        mazeMode = new MazeModeController(MazeBuilder, pathVisualizer);
        Hand = new Hand();
        phases.Changed += OnPhaseChanged;
        ResetStage();
        if (cameraController == null) return;
        cameraController.Setup(new Vector3((width - 1) * 0.5f, GridCoord.TopY, (height - 1) * 0.5f), width, height);
        cameraController.canRotate = () => !(phases.AllowsMazeEdit && IsBlockUnderCursor()); // 블록 위 우클릭 = 회수
    }

    // 현재 stageSeed로 맵·손패 재생성 (R키, 모든 Phase). 같은 시드 → 같은 맵, 같은 손패. Phase는 MazeBuild로.
    public void ResetStage()
    {
        Grid = new GridData(width, height);
        Paths.Reset(width, height);
        excluded = StageGenerator.DefaultExcluded(Grid);
        Hand.Generate(StageGenerator.Generate(Grid, stageSeed, excluded)); // 맵과 같은 난수 흐름
        MazeBuilder.ResetState();
        Player.Reset(initialGold, initialHeartHp);
        view.Build(Grid);
        RecomputeField("리셋");
        phases.Reset();
        Debug.Log($"[Stage] seed={stageSeed} size={width}x{height} spawn={Grid.Spawn} heart={Grid.Heart} path={Paths.Field.DistAt(Grid.Spawn)}");
    }

    public void NewSeed() { ApplySeed(Random.Range(0, 1000000)); }   // SeedPanel '새 시드'
    public void ApplySeed(int seed) { stageSeed = seed; ResetStage(); } // SeedPanel 입력/적용
    public void AdvancePhase() { phases.TryAdvance(); }               // Space / Phase 전환 버튼

    // 실제 그리드 기준 BFS 재계산 (배치/회수/리셋 시) → 현재 경로 선 + G 오버레이 갱신
    void RecomputeField(string reason)
    {
        Paths.Recompute(Grid, reason);
        pathVisualizer.OnFieldChanged(Paths.Field, Paths.Path);
    }

    void Update()
    {
        if (HotkeyInput.ResetPressed()) ResetStage();
        if (HotkeyInput.AdvancePressed()) AdvancePhase();
        if (HotkeyInput.OverlayTogglePressed()) pathVisualizer.ToggleOverlay();

        bool maze = phases.AllowsMazeEdit;
        if (maze) mazeMode.BeforeHover(Grid, HasHover, HoverTile); // 호버 갱신 전 = 카메라와 같은 기준
        HasHover = HoverPicker.Pick(cam, Grid, cameraController != null && cameraController.IsDragging, out Vector2Int tile);
        HoverTile = tile;
        view.SetHover(HasHover, HoverTile);
        if (!maze) return; // 6단계: TowerBuild 처리 추가 예정

        bool rightClicked = cameraController != null && cameraController.RightClickedThisFrame;
        string changed = mazeMode.Update(Grid, Hand, HasHover, HoverTile, rightClicked, out string toast);
        if (changed != null) OnGridChanged(changed);
        if (toast != null) Toast?.Invoke(toast);
    }

    // Phase 전환 시: MazeBuild 이탈이면 선택·고스트·미리보기 끄기, MazeBuild 외에는 블록 저채도
    void OnPhaseChanged(GamePhase prev, GamePhase next)
    {
        if (next != GamePhase.MazeBuild) mazeMode.Suspend();
        view.Refresh(Grid, next != GamePhase.MazeBuild && next != GamePhase.Init);
        PhaseChanged?.Invoke(next);
    }

    void OnGridChanged(string reason) { RecomputeField(reason); view.Refresh(Grid); }
    bool IsBlockUnderCursor() { return HasHover && Grid.TypeAt(HoverTile) == CellType.Block; }

    void OnDrawGizmos()
    {
        GridGizmos.Draw(Grid, excluded, HasHover, HoverTile);
        FlowFieldGizmos.Draw(Paths.Field, Paths.Path);
    }
}
