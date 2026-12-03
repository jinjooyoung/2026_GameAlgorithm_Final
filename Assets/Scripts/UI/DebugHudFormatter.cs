using System.Text;
using UnityEngine;

// 좌상단 통합 HUD 문자열 조합 (순수 C#). 정보 수집 + 문자열 조합만 담당하고 출력은 DebugHud가 한다.
// 아직 구현되지 않은 시스템(Phase, BFS, 몬스터)은 '-'로 표시하고, 해당 단계에서 섹션에 줄을 추가한다.
public class DebugHudFormatter
{
    const string Off = "#777777"; // 지금 사용할 수 없는 키 색
    const string Head = "#FFD54A"; // 섹션 제목 색

    readonly StringBuilder sb = new StringBuilder(768);

    public string Build(GameManager gm)
    {
        sb.Clear();
        AppendStage(gm);
        AppendKeys();
        AppendState(gm);
        AppendPath(gm);
        AppendMonsters();
        AppendAlgorithm(gm);
        return sb.ToString();
    }

    void AppendStage(GameManager gm)
    {
        Title("Stage");
        sb.Append(" Seed ").Append(gm.stageSeed)
          .Append("  |  ").Append(gm.Grid.Width).Append('x').Append(gm.Grid.Height).Append('\n');
    }

    // on=false 인 키는 회색. Phase 연동은 5단계에서 추가.
    void AppendKeys()
    {
        Title("단축키");
        Key("R", "맵 리셋 (현재 시드)", true);
        Key("1~7", "블록 선택 (1 I / 2 O / 3 T / 4 S / 5 Z / 6 J / 7 L)", true);
        Key("Q / E", "블록 회전 (반시계 / 시계)", true);
        Key("좌클릭", "블록 배치", true);
        Key("우클릭", "선택 해제 / 블록 위: 회수", true);
        Key("Space", "미로 확정 / 전투 시작", false);
        Key("G", "BFS 거리·화살표 표시", false);
        Key("B", "[자동] 최적 미로 배치", false);
        Key("T", "[자동] 최적 타워 배치", false);
        Key("휠클릭 드래그", "화면 이동", true);
        Key("우클릭 드래그", "화면 회전", true);
        Key("휠 / Home", "줌 / 시점 초기화", true);
    }

    void AppendState(GameManager gm)
    {
        Title("게임 상태");
        sb.Append(" Phase -  |  웨이브 -  |  골드 ").Append(gm.Gold)
          .Append("  |  심장 HP ").Append(gm.HeartHp).Append('\n');
    }

    // 경로 길이 = 간선 수 dist[spawn], 타일 수 = dist + 1
    void AppendPath(GameManager gm)
    {
        Title("경로");
        int len = gm.Field.DistAt(gm.Grid.Spawn);
        sb.Append(" 최단 경로 길이 dist[spawn] : ");
        if (len < 0) sb.Append("차단됨\n");
        else sb.Append(len).Append("  (경로 타일 ").Append(gm.Path.Count).Append(")\n");
    }

    void AppendMonsters()
    {
        Title("몬스터 (현재 타일 dist)");
        sb.Append(" -\n"); // 7단계에서 몬스터별 '타일 (x,y) dist N' 최대 8줄 + '…외 N마리'
    }

    void AppendAlgorithm(GameManager gm)
    {
        Title("알고리즘");
        sb.Append(" Flow Field : 갱신 ").Append(gm.FieldVersion).Append("회 (마지막: ").Append(gm.FieldReason)
          .Append(")  |  BFS 방문 ").Append(gm.Field.VisitedCount).Append("칸\n");
        sb.Append(" 호버 타일 : ");
        if (gm.HasHover)
        {
            Vector2Int t = gm.HoverTile;
            sb.Append('(').Append(t.x).Append(", ").Append(t.y).Append(") ").Append(gm.Grid.TypeAt(t))
              .Append("  dist ").Append(gm.Field.DistAt(t));
        }
        else sb.Append('-');
        sb.Append("\n 고스트 판정 : ");
        MazeBuilder mb = gm.MazeBuilder;
        if (!mb.GhostVisible) sb.Append('-');
        else if (mb.LastFit == FitResult.Ok) sb.Append("배치 가능 (배치 후 길이 ").Append(mb.PreviewLength).Append(')');
        else sb.Append(mb.LastFit == FitResult.Blocked ? "경로 차단" : "겹침 / 범위 밖");
        sb.Append('\n');
    }

    void Title(string name)
    {
        sb.Append("<color=").Append(Head).Append(">[").Append(name).Append("]</color>\n");
    }

    void Key(string key, string desc, bool on)
    {
        if (!on) sb.Append("<color=").Append(Off).Append('>');
        sb.Append(' ').Append(key).Append(" : ").Append(desc);
        if (!on) sb.Append("</color>");
        sb.Append('\n');
    }
}
