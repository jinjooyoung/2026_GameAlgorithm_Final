using System.Text;
using UnityEngine;

// 좌상단 통합 HUD 문자열 조합 (순수 C#). 정보 수집 + 문자열 조합만 담당하고 출력은 DebugHud가 한다.
// 전투 전에는 웨이브/몬스터를 '-'로 표시한다.
public class DebugHudFormatter
{
    const string Off = "#777777"; // 지금 사용할 수 없는 키 색
    const string Head = "#FFD54A"; // 섹션 제목 색

    readonly StringBuilder sb = new StringBuilder(768);

    public string Build(GameManager gm)
    {
        sb.Clear();
        AppendStage(gm);
        AppendKeys(gm);
        AppendState(gm);
        AppendPath(gm);
        AppendMonsters(gm);
        AppendAlgorithm(gm);
        AppendSolver(gm);
        return sb.ToString();
    }

    void AppendStage(GameManager gm)
    {
        Title("Stage");
        sb.Append(" Seed ").Append(gm.stageSeed)
          .Append("  |  ").Append(gm.Grid.Width).Append('x').Append(gm.Grid.Height).Append('\n');
    }

    // 키 목록과 Phase별 활성/회색 판단은 HudKeySection에서 (100줄 제한 분리)
    void AppendKeys(GameManager gm)
    {
        Title("단축키");
        HudKeySection.Append(sb, gm, Off);
    }

    void AppendState(GameManager gm)
    {
        Title("게임 상태");
        sb.Append(" Phase ").Append(PhaseLabel(gm.Phase)).Append("  |  웨이브 ").Append(HudMonsterSection.WaveLabel(gm))
          .Append("  |  골드 ").Append(gm.Player.Gold)
          .Append("  |  심장 HP ").Append(gm.Player.HeartHp).Append("  |  타워 ").Append(gm.Towers.Count).Append("개")
          .Append("  |  처치 ").Append(gm.Monsters.KillCount).Append("  |  넉백 ").Append(gm.Attack.KnockbackCount).Append('\n');
    }

    static string PhaseLabel(GamePhase p)
    {
        switch (p)
        {
            case GamePhase.MazeBuild: return "미로 배치";
            case GamePhase.TowerBuild: return "타워 배치";
            case GamePhase.Battle: return "전투";
            case GamePhase.GameOver: return "게임오버";
            case GamePhase.Clear: return "클리어";
            default: return "초기화";
        }
    }

    // 스폰별 최단 경로 길이 dist[spawn] (+ 배치 후 길이) — HudPathSection (100줄 제한 분리)
    void AppendPath(GameManager gm)
    {
        Title("경로 (스폰별 dist[spawn], BFS 1회 공유)");
        HudPathSection.Append(sb, gm);
    }

    // 웨이브 진행 + 몬스터별 현재 소속 타일 dist (심장 가까운 순 최대 8줄) — HudMonsterSection (100줄 제한 분리)
    void AppendMonsters(GameManager gm)
    {
        Title("몬스터 (현재 타일 dist, 심장 가까운 순)");
        HudMonsterSection.Append(sb, gm);
    }

    void AppendAlgorithm(GameManager gm)
    {
        Title("알고리즘");
        sb.Append(" Flow Field : 갱신 ").Append(gm.Paths.Version).Append("회 (마지막: ").Append(gm.Paths.Reason)
          .Append(")  |  BFS 방문 ").Append(gm.Paths.Field.VisitedCount).Append("칸\n");
        sb.Append(" 호버 타일 : ");
        if (gm.HasHover)
        {
            Vector2Int t = gm.HoverTile;
            sb.Append('(').Append(t.x).Append(", ").Append(t.y).Append(") ").Append(gm.Grid.TypeAt(t))
              .Append("  dist ").Append(gm.Paths.Field.DistAt(t));
        }
        else sb.Append('-');
        sb.Append("\n 고스트 판정 : ");
        MazeBuilder mb = gm.MazeBuilder;
        sb.Append(mb.GhostVisible ? PiecePlacement.Label(mb.LastFit) : "-"); // 전투 중: 몬스터 있음 / 몬스터 고립 포함
        sb.Append('\n');
        HudTowerSection.AppendVerdict(sb, gm); // 타워 판정 줄 (100줄 제한 분리)
    }

    // 9단계 B키 백트래킹 결과 — HudSolverSection (100줄 제한 분리)
    void AppendSolver(GameManager gm)
    {
        Title("B 자동 배치 (백트래킹)");
        HudSolverSection.Append(sb, gm, Off);
    }

    void Title(string name)
    {
        sb.Append("<color=").Append(Head).Append(">[").Append(name).Append("]</color>\n");
    }
}
