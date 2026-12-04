using System.Text;

// HUD 9단계 B키 자동 배치 결과 섹션 (순수 C#, static). DebugHudFormatter 100줄 제한으로 분리.
// 시도 횟수 · 가지치기 횟수(사유별) · 최적 결과(경로 합) · 사용 블록 · 소요 시간 · 상한 도달 여부.
public static class HudSolverSection
{
    public static void Append(StringBuilder sb, GameManager gm, string offColor)
    {
        SolveResult r = gm.AutoMaze.Last;
        if (!r.HasRun)
        {
            sb.Append(" <color=").Append(offColor).Append(">아직 실행 안 함 (미로 배치 단계에서 B)</color>\n");
            return;
        }
        int gain = r.BestSum - r.StartSum;
        sb.Append(" 최적 결과 : 두 경로 합 ").Append(r.StartSum).Append(" → ").Append(r.BestSum)
          .Append(" (+").Append(gain).Append(")칸  ·  짧은 쪽 ").Append(r.BestMin).Append("칸")
          .Append("  ·  블록 ").Append(r.Placements.Count).Append('/').Append(r.PiecesAvailable).Append("개 사용\n");
        sb.Append(" 시도(BFS) ").Append(r.Evaluations).Append("회  ·  탐색 노드 ").Append(r.Nodes)
          .Append("  ·  ").Append(r.Milliseconds.ToString("0.0")).Append("ms  ·  ")
          .Append(r.HitLimit ? "시도 상한 도달(상한 내 최선해)" : "탐색 완료").Append('\n');
        sb.Append(" 가지치기 ").Append(r.PrunedTotal).Append("회 = 증가 없음 ").Append(r.PrunedNoGain)
          .Append(" / 길막 ").Append(r.PrunedBlocked).Append(" / 동종 중복 ").Append(r.PrunedDuplicate)
          .Append("  ·  배치 불가 제외 ").Append(r.SkippedFit).Append("회\n");
    }
}
