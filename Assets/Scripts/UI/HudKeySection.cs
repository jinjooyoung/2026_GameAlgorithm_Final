using System.Text;

// HUD 단축키 섹션 조합 (순수 C#, static). 현재 Phase에서 쓸 수 없는 키는 회색.
// DebugHudFormatter 100줄 제한으로 분리.
public static class HudKeySection
{
    public static void Append(StringBuilder sb, GameManager gm, string offColor)
    {
        bool maze = gm.Phase == GamePhase.MazeBuild;
        bool tower = gm.Phase == GamePhase.TowerBuild;
        string space = maze ? "미로 확정 → 타워 단계" : tower ? "전투 시작" : "미로 확정 / 전투 시작";
        string overlay = gm.OverlayVisible ? "BFS 거리·화살표 표시 (켜짐)" : "BFS 거리·화살표 표시 (꺼짐)";

        Key(sb, offColor, "R", "맵 리셋 (현재 시드)", true);
        Key(sb, offColor, "1~7", "블록 선택 (1 I / 2 O / 3 T / 4 S / 5 Z / 6 J / 7 L)", maze);
        Key(sb, offColor, "Q / E", "블록 회전 (반시계 / 시계)", maze);
        Key(sb, offColor, "좌클릭", "블록 배치", maze);
        Key(sb, offColor, "우클릭", "선택 해제 / 블록 위: 회수", maze);
        Key(sb, offColor, "Space", space, maze || tower);
        Key(sb, offColor, "G", overlay, true);
        Key(sb, offColor, "B", "[자동] 최적 미로 배치 (예정)", false);
        Key(sb, offColor, "T", "[자동] 최적 타워 배치 (예정)", false);
        Key(sb, offColor, "휠클릭 드래그", "화면 이동", true);
        Key(sb, offColor, "우클릭 드래그", "화면 회전", true);
        Key(sb, offColor, "휠 / Home", "줌 / 시점 초기화", true);
    }

    static void Key(StringBuilder sb, string offColor, string key, string desc, bool on)
    {
        if (!on) sb.Append("<color=").Append(offColor).Append('>');
        sb.Append(' ').Append(key).Append(" : ").Append(desc);
        if (!on) sb.Append("</color>");
        sb.Append('\n');
    }
}
