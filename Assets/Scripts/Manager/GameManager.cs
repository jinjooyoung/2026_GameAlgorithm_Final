using System.Collections.Generic;
using UnityEngine;

// 게임 전체의 중앙 파사드 (MonoBehaviour, 빈 오브젝트 "GameManager"에 부착).
// 세부 기능(GridData, StageGenerator, Hand, PhaseMachine, AutoMaze, AutoTower, MazeMode, PathState, 뷰들)은 서로 모르고, 여기서만 조율한다.
public class GameManager : MonoBehaviour
{
    [Header("Grid")]
    public int width = 19;
    public int height = 13;

    [Header("Stage")]
    public int stageSeed = 0;
    public bool randomSeedOnStart = true;
    public int initialGold = 1000; // 7단계: 타워 설치 테스트를 위해 300 → 1000 (밸런스보다 구현 우선)
    public int initialHeartHp = 20;

    [Header("Refs (비워두면 Main Camera에서 자동 탐색)")]
    public CameraController cameraController;

    public GridData Grid { get; private set; }
    public Hand Hand { get; private set; }                     // 보유 블록 (9단계: 8-1 무제한 롤백으로 복원)
    public AutoMazeController AutoMaze { get; private set; }   // 9단계 B키 백트래킹 자동 배치 (HUD·Gizmo가 읽음)
    public AutoTowerController AutoTower { get; private set; } // 10단계 T키 백트래킹 자동 타워 배치
    public UndoController Undo { get; } = new UndoController(); // 12단계 되돌리기 (Stack LIFO, HUD가 개수를 읽음)
    public IAutoSearch ActiveSearch => AutoMaze != null && AutoMaze.Running ? AutoMaze
                                     : AutoTower != null && AutoTower.Running ? AutoTower : (IAutoSearch)null; // 로딩 UI가 읽음
    public MazeBuilder MazeBuilder { get; private set; }
    public PathState Paths { get; } = new PathState();     // BFS 필드·현재 경로·갱신 기록
    public RecomputeStats BattleRecompute { get; } = new RecomputeStats(); // 8-1: 전투 중 재계산 통계 (HUD)
    public PlayerState Player { get; } = new PlayerState(); // 골드·심장 HP
    public TowerRegistry Towers { get; } = new TowerRegistry(); // 설치된 타워 목록 (8단계 전투·10단계 T키)
    public TowerBuilder TowerBuilder { get; private set; }      // 타워 선택/설치/철거 (슬롯 UI·HUD가 읽음)
    public TowerModeController TowerMode { get; private set; }  // TowerBuild 입력·프리뷰
    public MonsterSystem Monsters { get; private set; }         // 전투 몬스터·웨이브 (HUD·타워 타깃이 읽음)
    public TowerAttackSystem Attack { get; private set; }       // 타워 공격·넉백 (8단계)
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
    string searchLogContext = ""; // 11단계 13.5: 자동 배치 로그에 남길 시드·맵·보유량·설정값 (시작 시점 기록)
    GridData battleSnapshot; // 8-1: 전투 진입 시점 그리드 (R/Backspace 시 전투 중 배치 블록 되돌림)
    Hand battleHandSnapshot;  // 9단계: 전투 진입 시점 보유량 (전투 중 배치로 차감된 만큼 되돌림)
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
        TowerBuilder = new TowerBuilder(Towers, new TowerViewSet(transform, materials));
        TowerMode = new TowerModeController(TowerBuilder, new TowerPreviewView(transform, materials));
        Monsters = new MonsterSystem(new MonsterViewPool(transform, materials));
        Attack = new TowerAttackSystem();
        Hand = new Hand();
        AutoMaze = new AutoMazeController();
        AutoTower = new AutoTowerController();
        phases.Changed += OnPhaseChanged;
        ResetStage();
        if (cameraController == null) return;
        cameraController.Setup(new Vector3((width - 1) * 0.5f, GridCoord.TopY, (height - 1) * 0.5f), width, height);
        // 우클릭 회전 잠금: MazeBuild 블록 위(= 회수) / TowerBuild 타워 위(= 철거)
        cameraController.canRotate = () => !((phases.AllowsMazeEdit && IsBlockUnderCursor())
                                            || (phases.AllowsTowerEdit && IsTowerUnderCursor()));
    }

    // 현재 stageSeed로 맵·보유 블록 재생성 (Shift+R / MazeBuild의 R / 시드 변경). 같은 시드 → 같은 맵, 같은 보유량. 타워 전부 제거. Phase는 MazeBuild로.
    public void ResetStage()
    {
        Grid = new GridData(width, height);
        Paths.Reset(width, height);
        Hand.Generate(StageGenerator.Generate(Grid, stageSeed, out excluded)); // 스폰 2곳·심장과 같은 난수 흐름
        battleSnapshot = null;
        battleHandSnapshot = null;
        AutoMaze.Clear();
        AutoTower.Clear();
        Undo.Clear();
        BattleRecompute.Reset();
        MazeBuilder.ResetState();
        TowerBuilder.ResetState();
        Monsters.Clear();
        Player.Reset(initialGold, initialHeartHp);
        view.Build(Grid);
        RecomputeField("리셋");
        phases.Reset();
        Debug.Log($"[Stage] seed={stageSeed} size={width}x{height} spawns={string.Join(",", Grid.Spawns)} heart={Grid.Heart}");
    }

    // R: 현재 단계의 시작 상태로만 되돌림 (각 단계 진입 시 저장한 체크포인트 기준)
    //  MazeBuild  → 블록 전부 회수·보유량 초기값 (= 전체 초기화와 동일, 단계 유지)
    //  TowerBuild → 타워 전부 철거·골드 복원, 블록 유지, 단계 유지
    //  Battle/GameOver/Clear → 전투 중 배치 블록 되돌림(전투 진입 시점 그리드) + 골드·HP 복원 후 전투 재시작 (타워 유지)
    public void ResetCurrentPhase()
    {
        switch (phases.Current)
        {
            case GamePhase.TowerBuild:
                TowerMode.Suspend();
                TowerBuilder.ClearAll(Grid);
                Player.RestoreCheckpoint(GamePhase.TowerBuild);
                AutoTower.Clear(); // 철거된 자동 배치 결과 표시도 지움
                Undo.Clear();      // 기록된 타워가 모두 사라졌으므로 스택도 비움
                Toast?.Invoke("타워를 모두 철거했습니다");
                break;
            case GamePhase.Battle:
            case GamePhase.GameOver:
            case GamePhase.Clear:
                RestoreBattleSnapshot();
                view.Refresh(Grid, true);
                BattleRecompute.Reset();
                Player.RestoreCheckpoint(GamePhase.Battle);
                phases.RestartBattle();
                StartBattle(); // 몬스터 전부 풀로 반환 + 웨이브 1부터 + 공격 쿨다운 초기화
                Toast?.Invoke("전투를 다시 시작합니다");
                break;
            default:
                ResetStage();
                Toast?.Invoke("미로를 초기화했습니다");
                break;
        }
    }

    // Backspace: 이전 단계로 돌아가기
    //  Battle/GameOver/Clear → TowerBuild : 몬스터 제거(단계 전환 시 자동), 골드·HP = 전투 진입 시점(처치 보상 취소), 전투 중 배치 블록 되돌림, 타워 유지
    //  TowerBuild → MazeBuild : 타워 전부 철거, 골드 = 타워 배치 진입 시점(전액 복구), 블록·남은 보유량 유지(재배치·회수 가능)
    public void GoBackPhase()
    {
        GamePhase current = phases.Current;
        if (current == GamePhase.TowerBuild)
        {
            TowerMode.Suspend();
            TowerBuilder.ClearAll(Grid);
            Player.RestoreCheckpoint(GamePhase.TowerBuild);
            AutoTower.Clear();
            phases.TryGoBack();
            Toast?.Invoke("미로 배치 단계로 돌아갑니다 (타워 전부 철거)");
        }
        else if (current == GamePhase.Battle || current == GamePhase.GameOver || current == GamePhase.Clear)
        {
            RestoreBattleSnapshot();
            Player.RestoreCheckpoint(GamePhase.Battle);
            phases.TryGoBack();
            Toast?.Invoke("타워 배치 단계로 돌아갑니다");
        }
        else Toast?.Invoke("첫 단계입니다");
    }

    // Shift+R: 전체 초기화 (맵·블록·타워·골드·HP 모두 처음으로, MazeBuild로)
    public void FullReset()
    {
        ResetStage();
        Toast?.Invoke("전체 초기화");
    }

    public void NewSeed() { ApplySeed(Random.Range(0, 1000000)); }   // SeedPanel '새 시드'
    public void ApplySeed(int seed) { stageSeed = seed; ResetStage(); } // SeedPanel 입력/적용
    public void AdvancePhase() { if (ActiveSearch == null) phases.TryAdvance(); } // Space / Phase 전환 버튼 (자동 배치 탐색 중에는 무시)

    // 실제 그리드 기준 BFS 재계산 (배치/회수/리셋 시) → 현재 경로 선 + G 오버레이 갱신
    void RecomputeField(string reason)
    {
        Paths.Recompute(Grid, reason);
        pathVisualizer.OnFieldChanged(Paths.Field, Paths.Routes);
    }

    // 8-1: 전투 진입 시점 그리드로 복원 (전투 중 배치한 블록 제거) → BFS 재계산. 9단계: 보유량도 함께 복원
    void RestoreBattleSnapshot()
    {
        if (battleSnapshot == null) return;
        Grid = battleSnapshot.Clone();
        if (battleHandSnapshot != null) Hand.CopyFrom(battleHandSnapshot);
        MazeBuilder.Invalidate();
        RecomputeField("전투 복원");
    }

    void Update()
    {
        if (ActiveSearch != null) { UpdateAutoSearch(); return; } // 9·10단계: 탐색 중에는 R(취소) 외 입력 차단
        if (HotkeyInput.BackPressed()) GoBackPhase();             // Backspace
        else if (HotkeyInput.FullResetPressed()) FullReset();     // Shift+R
        else if (HotkeyInput.ResetPressed()) ResetCurrentPhase(); // R
        if (HotkeyInput.AdvancePressed()) AdvancePhase();
        if (HotkeyInput.OverlayTogglePressed()) pathVisualizer.ToggleOverlay();

        bool maze = phases.AllowsMazeEdit;
        bool tower = phases.AllowsTowerEdit;
        bool battle = phases.Current == GamePhase.Battle;
        // 호버 갱신 전 = 카메라 canRotate와 같은 기준으로 우클릭 누른 지점 기록
        if (maze || battle) mazeMode.BeforeHover(Grid, HasHover, HoverTile);
        else if (tower) TowerMode.BeforeHover(Grid, HasHover, HoverTile);
        HasHover = HoverPicker.Pick(cam, Grid, cameraController != null && cameraController.IsDragging, out Vector2Int tile);
        HoverTile = tile;
        view.SetHover(HasHover, HoverTile);

        bool rightClicked = cameraController != null && cameraController.RightClickedThisFrame;
        string toast = null;
        if (maze)
        {
            int blockBefore = MazeBuilder.NextBlockId;
            string changed = mazeMode.Update(Grid, Hand, HasHover, HoverTile, rightClicked, false, out toast);
            Undo.Record(UndoKind.Blocks, blockBefore, MazeBuilder.NextBlockId); // 12단계: 수동 배치 1개 Push
            if (changed != null) OnGridChanged(changed);
            if (HotkeyInput.AutoMazePressed()) StartAutoMaze(out toast); // 9단계 B키 (MazeBuild 전용)
            if (HotkeyInput.UndoPressed()) toast = UndoLast();            // 12단계 되돌리기
        }
        else if (tower)
        {
            int towerBefore = Towers.NextId;
            TowerMode.Update(Grid, Player, HasHover, HoverTile, rightClicked, out toast); // 타워는 경로 영향 없음 → BFS 재계산 없음
            Undo.Record(UndoKind.Towers, towerBefore, Towers.NextId);  // 12단계: 수동 설치 1기 Push
            if (HotkeyInput.AutoTowerPressed()) StartAutoTower(out toast); // 10단계 T키 (TowerBuild 전용)
            if (HotkeyInput.UndoPressed()) toast = UndoLast();             // 12단계 되돌리기
        }
        else if (battle)
        {
            // 8-1: 전투 중 블록 배치 → 역방향 BFS 1회 재계산 → 모든 몬스터가 같은 Paths.Field를 즉시 참조 (개별 경로 탐색 없음)
            string placed = mazeMode.Update(Grid, Hand, HasHover, HoverTile, rightClicked, true, out toast);
            if (placed != null)
            {
                RecomputeField("전투 중 배치");
                view.Refresh(Grid, true);
                BattleRecompute.Record(Paths.Field.VisitedCount, Monsters.AliveCount);
            }
            // 순서: (블록 배치) → 스폰·이동·심장 피해 → 타워 공격(피해·넉백·처치) → 뷰 동기화 → 종료 판정 (결과 팝업은 ResultPopup)
            float dt = Time.deltaTime;
            Monsters.Step(dt, Paths.Field, Grid, Player);
            Attack.Tick(dt, Towers, Monsters, Grid, Paths.Field, Player);
            Monsters.SyncViews(cam != null ? cam.transform.rotation : Quaternion.identity);
            BattleResult result = Monsters.Evaluate(Player);
            if (result == BattleResult.GameOver) phases.EndGame(false);
            else if (result == BattleResult.Clear) phases.EndGame(true);
        }
        if (toast != null) Toast?.Invoke(toast);
    }

    // Phase 전환 시: 해당 단계를 벗어나면 그 단계의 선택·프리뷰 끄기, MazeBuild 외에는 블록 저채도
    // TowerBuild·Battle 진입 시 골드·HP 체크포인트 저장 (R 현재 단계 초기화용)
    void OnPhaseChanged(GamePhase prev, GamePhase next)
    {
        // 체크포인트는 '앞으로 진행'할 때만 저장 (Backspace로 돌아올 때 덮어쓰지 않도록)
        if (prev == GamePhase.MazeBuild && next == GamePhase.TowerBuild) Player.SaveCheckpoint(GamePhase.TowerBuild);
        if (prev == GamePhase.TowerBuild && next == GamePhase.Battle)
        {
            Player.SaveCheckpoint(GamePhase.Battle);
            battleSnapshot = Grid.Clone(); // 8-1: 전투 중 배치 블록 되돌림용
            battleHandSnapshot = Hand.Clone(); // 9단계: 전투 중 배치로 차감된 보유량 되돌림용
            BattleRecompute.Reset();
        }
        if (next == GamePhase.Battle) StartBattle();                                      // 전투 진입 → 웨이브 1 시작
        else if (next != GamePhase.GameOver && next != GamePhase.Clear) Monsters.Clear(); // 게임오버·클리어는 그 자리에 정지
        if (next != GamePhase.MazeBuild && next != GamePhase.Battle) mazeMode.Suspend(); // 8-1: 전투 중에도 블록 선택 유지
        if (next == GamePhase.Battle) MazeBuilder.SetBattleContext(Monsters.Agents);     // 몬스터 점유·고립 검사 활성화
        else MazeBuilder.ClearBattleContext();
        if (next != GamePhase.TowerBuild) TowerMode.Suspend();
        Undo.Clear(); // 12단계: 되돌리기는 현재 단계의 배치만 (Backspace 포함 모든 단계 전환에서 비움)
        view.Refresh(Grid, next != GamePhase.MazeBuild && next != GamePhase.Init);
        PhaseChanged?.Invoke(next);
    }

    void OnGridChanged(string reason) { RecomputeField(reason); view.Refresh(Grid); }

    // 12단계 되돌리기: 스택에서 마지막 배치를 Pop해 취소. 블록이면 BFS 재계산 (타워는 경로 영향 없음)
    string UndoLast()
    {
        string msg = Undo.Undo(Grid, Hand, Player, TowerBuilder, out bool blocksRemoved);
        if (msg == null) return "되돌릴 배치가 없습니다";
        if (blocksRemoved) { MazeBuilder.Invalidate(); OnGridChanged("되돌리기"); }
        return msg;
    }

    // 9단계 B키: 남은 보유량으로 병렬 백트래킹 탐색 시작 (백그라운드 스레드, 로딩 UI는 AutoMazeLoadingView)
    void StartAutoMaze(out string toast)
    {
        toast = null;
        if (Hand.Total == 0) { toast = "자동 배치: 남은 보유 블록이 없습니다"; return; }
        searchLogContext = $"seed {stageSeed}, 맵 {width}x{height}, 보유 {HandText()}, 분기당 시도 {AutoMaze.Limits.PerRootEvaluations}, 스레드 {AutoMaze.Limits.ThreadCount}";
        AutoMaze.Start(Grid, Hand, MazeBuilder);
        mazeMode.Suspend();
    }

    // 10단계 T키: 현재 골드로 병렬 백트래킹 타워 배치 탐색 시작 (같은 로딩 UI 사용)
    void StartAutoTower(out string toast)
    {
        toast = null;
        if (Player.Gold < TowerData.Get(TowerType.Arrow).cost) { toast = "자동 타워 배치: 골드가 부족합니다"; return; }
        searchLogContext = $"seed {stageSeed}, 맵 {width}x{height}, 골드 {Player.Gold}, 기존 타워 {Towers.Count}, 분기당 시도 {AutoTower.Limits.PerRootEvaluations}, "
                           + $"스레드 {AutoTower.Limits.ThreadCount}, Cap {TowerScoring.BusyCapTiles}, 범위 반영 {TowerScoring.SplashWeight}";
        AutoTower.Start(Grid, Paths.Routes, Towers, Player.Gold, TowerBuilder);
        TowerMode.Suspend();
    }

    // 탐색 중 매 프레임: R = 취소, 끝났으면 결과 반영
    void UpdateAutoSearch()
    {
        if (HotkeyInput.ResetPressed())
        {
            ActiveSearch.Cancel();
            Toast?.Invoke("자동 배치 탐색을 취소했습니다");
            return;
        }
        if (AutoTower.Running) { PollAutoTower(); return; }
        int blockBefore = MazeBuilder.NextBlockId;
        if (!AutoMaze.Poll(Grid, Hand, MazeBuilder)) return;
        Undo.Record(UndoKind.Blocks, blockBefore, MazeBuilder.NextBlockId, "B 자동 배치"); // 12단계: 결과 전체를 기록 1개로
        SolveResult r = AutoMaze.Last;
        if (r.Placements.Count > 0) OnGridChanged("B 자동 배치");
        Toast?.Invoke(AutoMazeController.Summary(r));
        Debug.Log($"[AutoMaze] {AutoMazeController.Summary(r)} 분기 {r.RootsDone}/{r.RootsTotal}, 노드 {r.Nodes}, 가지치기 {r.PrunedTotal} (증가없음 {r.PrunedNoGain}/길막 {r.PrunedBlocked}/중복 {r.PrunedDuplicate}), 마무리 +{r.FinalPassGain}, 탐욕 {r.GreedySum} | {searchLogContext}");
    }

    void PollAutoTower()
    {
        int towerBefore = Towers.NextId;
        if (!AutoTower.Poll(Grid, Player, TowerBuilder)) return;
        Undo.Record(UndoKind.Towers, towerBefore, Towers.NextId, "T 자동 배치"); // 12단계: 결과 전체를 기록 1개로
        TowerPlanResult r = AutoTower.Last;
        Toast?.Invoke(AutoTowerController.Summary(r));
        Debug.Log($"[AutoTower] {AutoTowerController.Summary(r)} 분기 {r.RootsDone}/{r.RootsTotal}, 시도 {r.Evaluations}, 노드 {r.Nodes}, 가지치기 상한 {r.PrunedBound}/중복 {r.PrunedDuplicate}, 마무리 +{r.FinalPassGain:0.0} | {searchLogContext}");
    }

    // 로그용 보유량 구성 "I2 O2 T1 …"
    string HandText()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int t = 0; t < TetrominoData.TypeCount; t++) sb.Append((PieceType)t).Append(Hand.Count((PieceType)t)).Append(' ');
        return sb.ToString().TrimEnd();
    }

    // 플레이 종료·오브젝트 비활성화 시 탐색 스레드 중단 (에디터에 스레드가 남지 않도록)
    void OnDisable()
    {
        if (AutoMaze != null) AutoMaze.Cancel();
        if (AutoTower != null) AutoTower.Cancel();
    }

    void StartBattle() { Monsters.Begin(); Attack.Reset(); }
    bool IsBlockUnderCursor() { return HasHover && Grid.TypeAt(HoverTile) == CellType.Block; }
    bool IsTowerUnderCursor() { return HasHover && Grid.Get(HoverTile).towerId >= 0; }

    void OnDrawGizmos()
    {
        GridGizmos.Draw(Grid, excluded, HasHover, HoverTile);
        FlowFieldGizmos.Draw(Paths.Field, Paths.Routes);
        TowerGizmos.Draw(Towers); // 설치된 타워 사거리 (지침 2-4)
        MonsterGizmos.Draw(Monsters, Paths.Field); // 몬스터 소속 타일 + 다음 타일 방향
        CombatGizmos.Draw(Towers, Attack);         // 타워 → 현재 타깃 선 (8단계)
        if (AutoMaze != null) SolverGizmos.Draw(AutoMaze.LastPlacements); // B키 자동 배치 결과 (9단계)
        if (AutoTower != null) TowerPlanGizmos.Draw(AutoTower.LastPicks); // T키 자동 배치 결과 (10단계)
    }
}
