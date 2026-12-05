using System.Text;

// HUD 단축키 섹션 조합 (순수 C#, static). 현재 Phase에서 쓸 수 없는 키는 회색.
// DebugHudFormatter 100줄 제한으로 분리.
public static class HudKeySection
{
    // "1 화살 50G / 2 대포 100G / 3 저격 120G" (TowerData에서 생성 → 수치 변경 시 자동 반영)
    static readonly string TowerKeys = BuildTowerKeys();

    public static void Append(StringBuilder sb, GameManager gm, string offColor)
    {
        bool maze = gm.Phase == GamePhase.MazeBuild;
        bool tower = gm.Phase == GamePhase.TowerBuild;
        bool battle = gm.Phase == GamePhase.Battle;
        bool blocks = maze || battle; // 8-1: 전투 중에도 블록 배치 가능 (회수는 MazeBuild만)
        string leftDesc = tower ? "타워 설치" : battle ? "블록 배치 (전투 중, 경로 실시간 갱신)" : "블록 배치";
        string rightDesc = tower ? "선택 해제 / 타워 위: 철거" : battle ? "선택 해제 (전투 중 회수 불가)" : "선택 해제 / 블록 위: 회수";
        string space = maze ? "미로 확정 → 타워 단계" : tower ? "전투 시작" : "미로 확정 / 전투 시작";
        string overlay = gm.OverlayVisible ? "BFS 거리·화살표 표시 (켜짐)" : "BFS 거리·화살표 표시 (꺼짐)";

        Key(sb, offColor, "R", ResetDesc(gm.Phase), true);
        Key(sb, offColor, "Shift+R", "전체 초기화 (현재 시드, 미로 배치부터)", true);
        Key(sb, offColor, "Backspace", BackDesc(gm.Phase), !maze && gm.Phase != GamePhase.Init);
        Key(sb, offColor, "1~7", "블록 선택 (1 I / 2 O / 3 T / 4 S / 5 Z / 6 J / 7 L, 보유량 차감)", blocks);
        Key(sb, offColor, "1~3", "타워 선택 (" + TowerKeys + ")", tower);
        Key(sb, offColor, "Q / E", "블록 회전 (반시계 / 시계)", blocks);
        Key(sb, offColor, "좌클릭", leftDesc, blocks || tower);
        Key(sb, offColor, "우클릭", rightDesc, blocks || tower);
        Key(sb, offColor, "Space", space, maze || tower);
        Key(sb, offColor, "G", overlay, true);
        Key(sb, offColor, "B", "[자동] 백트래킹 최적 미로 배치 (남은 보유량, 병렬 탐색 · R 취소)", maze);
        Key(sb, offColor, "T", "[자동] 백트래킹 최적 타워 배치 (현재 골드, 병렬 탐색 · R 취소)", tower);
        Key(sb, offColor, HotkeyInput.UndoKeyLabel, "되돌리기 (스택 " + gm.Undo.Count + "개, 마지막 배치부터 취소)", maze || tower);
        Key(sb, offColor, "휠클릭 드래그", "화면 이동", true);
        Key(sb, offColor, "우클릭 드래그", "화면 회전", true);
        Key(sb, offColor, "휠 / Home", "줌 / 시점 초기화", true);
        sb.Append('\n'); // 다른 섹션과 한 줄 띄우기
    }

    // R = 현재 단계 초기화 설명 (단계별)
    static string ResetDesc(GamePhase p)
    {
        if (p == GamePhase.TowerBuild) return "타워 단계 초기화 (타워 전부 철거·골드 복원, 블록 유지)";
        if (p == GamePhase.MazeBuild || p == GamePhase.Init) return "미로 초기화 (블록 전부 회수)";
        return "전투 재시작 (골드·HP 복원, 블록·타워 유지)";
    }

    // Backspace = 이전 단계 설명 (단계별)
    static string BackDesc(GamePhase p)
    {
        if (p == GamePhase.TowerBuild) return "이전 단계로 → 미로 배치 (타워 전부 철거·골드 복구)";
        if (p == GamePhase.MazeBuild || p == GamePhase.Init) return "이전 단계로 (미로 배치는 첫 단계)";
        return "이전 단계로 → 타워 배치 (타워 재배치)";
    }

    static string BuildTowerKeys()
    {
        StringBuilder b = new StringBuilder();
        for (int i = 0; i < TowerData.TypeCount; i++)
        {
            TowerStats s = TowerData.Get((TowerType)i);
            if (i > 0) b.Append(" / ");
            b.Append(i + 1).Append(' ').Append(s.shortName).Append(' ').Append(s.cost).Append('G');
        }
        return b.ToString();
    }

    static void Key(StringBuilder sb, string offColor, string key, string desc, bool on)
    {
        if (!on) sb.Append("<color=").Append(offColor).Append('>');
        sb.Append(' ').Append(key).Append(" : ").Append(desc);
        if (!on) sb.Append("</color>");
        sb.Append('\n');
    }
}
