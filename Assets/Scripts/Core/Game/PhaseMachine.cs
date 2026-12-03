// Phase 상태 머신 (순수 C#). 정해진 전이만 허용한다.
//  Reset      : (아무 Phase) → Init → MazeBuild
//  TryAdvance : MazeBuild → TowerBuild → Battle  (한 칸씩, 되돌아가기 없음)
//  EndGame    : Battle → GameOver / Clear  (8단계에서 사용)
//  RestartBattle : GameOver / Clear → Battle  (R 현재 단계 초기화)
//  TryGoBack  : Battle·GameOver·Clear → TowerBuild, TowerBuild → MazeBuild  (Backspace 이전 단계)
public class PhaseMachine
{
    public GamePhase Current { get; private set; } = GamePhase.Init;

    // (이전 Phase, 새 Phase)
    public event System.Action<GamePhase, GamePhase> Changed;

    public bool AllowsMazeEdit => Current == GamePhase.MazeBuild;   // 블록 선택/회전/배치/회수
    public bool AllowsTowerEdit => Current == GamePhase.TowerBuild; // 타워 설치/철거 (6단계)

    public void Reset()
    {
        Set(GamePhase.Init);
        Set(GamePhase.MazeBuild);
    }

    public bool TryAdvance()
    {
        if (Current == GamePhase.MazeBuild) { Set(GamePhase.TowerBuild); return true; }
        if (Current == GamePhase.TowerBuild) { Set(GamePhase.Battle); return true; }
        return false;
    }

    // R(현재 단계 초기화) 시 전투 재시작: GameOver/Clear → Battle (이미 Battle이면 그대로)
    public bool RestartBattle()
    {
        if (Current == GamePhase.GameOver || Current == GamePhase.Clear) Set(GamePhase.Battle);
        return Current == GamePhase.Battle;
    }

    // Backspace: 이전 단계로 한 칸 (MazeBuild에서는 false)
    public bool TryGoBack()
    {
        if (Current == GamePhase.TowerBuild) { Set(GamePhase.MazeBuild); return true; }
        if (Current == GamePhase.Battle || Current == GamePhase.GameOver || Current == GamePhase.Clear)
        {
            Set(GamePhase.TowerBuild);
            return true;
        }
        return false;
    }

    public void EndGame(bool cleared)
    {
        if (Current == GamePhase.Battle) Set(cleared ? GamePhase.Clear : GamePhase.GameOver);
    }

    void Set(GamePhase next)
    {
        GamePhase prev = Current;
        Current = next;
        Changed?.Invoke(prev, next);
    }
}
