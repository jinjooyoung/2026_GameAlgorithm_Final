// 게임 진행 단계 (기획서 2장). GameOver/Clear 진입은 8단계에서 연결.
public enum GamePhase
{
    Init,       // 맵 생성 중 (즉시 MazeBuild로)
    MazeBuild,  // 테트로미노 배치
    TowerBuild, // 타워 배치 (미로 확정 후, 되돌릴 수 없음)
    Battle,     // 전투 관전
    GameOver,   // 심장 HP 0
    Clear       // 모든 웨이브 처치
}
