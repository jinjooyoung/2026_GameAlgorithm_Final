using System.Text;

// HUD 타워 판정 줄 조합 (순수 C#, static). DebugHudFormatter 100줄 제한으로 분리.
// 예: " 타워 판정 : 화살탑 (사거리 3.5) — 설치 가능"
public static class HudTowerSection
{
    public static void AppendVerdict(StringBuilder sb, GameManager gm)
    {
        sb.Append(" 타워 판정 : ");
        TowerBuilder tb = gm.TowerBuilder;
        if (gm.TowerMode == null || !gm.TowerMode.PreviewVisible) { sb.Append("-\n"); return; }

        TowerStats s = TowerData.Get(tb.Selected);
        sb.Append(s.name).Append(" (사거리 ").Append(s.range).Append(") — ").Append(Label(tb.LastFit)).Append('\n');
    }

    static string Label(TowerFit fit)
    {
        switch (fit)
        {
            case TowerFit.Ok: return "설치 가능";
            case TowerFit.NotWall: return "벽 위에만 설치 가능";
            case TowerFit.Occupied: return "이미 타워 있음";
            default: return "골드 부족";
        }
    }
}
