using System.Text;
using UnityEngine;

// 좌상단 통합 HUD 문자열 조합 (순수 C#). 정보 수집 + 문자열 조합만 담당하고 출력은 DebugHud가 한다.
// 아직 구현되지 않은 시스템(Phase, BFS, 몬스터)은 '-'로 표시하고, 해당 단계에서 섹션에 줄을 추가한다.
public class DebugHudFormatter
{
    const string Off = "#777777"; // 지금 사용할 수 없는 키 색
    const string Head = "#FFD54A"; // 섹션 제목 색

    readonly StringBuilder sb = new StringBuilder(512);

    public string Build(GameManager gm)
    {
        sb.Clear();
        AppendStage(gm);
        AppendKeys();
        AppendState(gm);
        AppendPath();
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
        Key("Q / E", "블록 회전", false);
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

    void AppendPath()
    {
        Title("경로");
        sb.Append(" 최단 경로 길이 dist[spawn] : -\n"); // 3단계(BFS)에서 연결
    }

    void AppendMonsters()
    {
        Title("몬스터 (현재 타일 dist)");
        sb.Append(" -\n"); // 7단계에서 몬스터별 '타일 (x,y) dist N' 최대 8줄 + '…외 N마리'
    }

    void AppendAlgorithm(GameManager gm)
    {
        Title("알고리즘");
        sb.Append(" Flow Field : -\n"); // 3단계에서 버전/갱신 시각 연결
        sb.Append(" 호버 타일 : ");
        if (gm.HasHover)
        {
            Vector2Int t = gm.HoverTile;
            sb.Append('(').Append(t.x).Append(", ").Append(t.y).Append(") ").Append(gm.Grid.TypeAt(t));
        }
        else sb.Append('-');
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
