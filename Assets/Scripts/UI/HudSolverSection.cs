using System.Text;

// HUD 9단계 B키 자동 배치 결과 섹션 (순수 C#, static). DebugHudFormatter 100줄 제한으로 분리.
// 탐색 중: 진행도. 완료 후: 최적 결과(경로 합) · 시도 · 가지치기(사유별) · 첫 수 분기 · 스레드 · 마무리 재탐색 · 시간.
public static class HudSolverSection
{
    public static void Append(StringBuilder sb, GameManager gm, string offColor)
    {
        AutoMazeController auto = gm.AutoMaze;
        if (auto.Running)
        {
            sb.Append(" 탐색 중 : 분기 ").Append(auto.RootsDone).Append('/').Append(auto.RootsTotal)
              .Append("  ·  현재 최선 ").Append(auto.CurrentBest).Append("칸  ·  ").Append(auto.ElapsedSeconds.ToString("0.0"))
              .Append("초  ·  스레드 ").Append(auto.Limits.ThreadCount).Append("  (R 취소)\n");
            return;
        }
        SolveResult r = auto.Last;
        if (!r.HasRun || r.Cancelled)
        {
            sb.Append(" <color=").Append(offColor).Append('>').Append(r.Cancelled ? "탐색 취소됨" : "아직 실행 안 함")
              .Append(" (미로 배치 단계에서 B)</color>\n");
            return;
        }
        sb.Append(" 최적 결과 : 두 경로 합 ").Append(r.StartSum).Append(" → ").Append(r.BestSum)
          .Append(" (+").Append(r.BestSum - r.StartSum).Append(")칸  ·  짧은 쪽 ").Append(r.BestMin).Append("칸")
          .Append("  ·  블록 ").Append(r.Placements.Count).Append('/').Append(r.PiecesAvailable).Append("개 사용")
          .Append("  ·  마무리 재탐색 +").Append(r.FinalPassGain).Append('\n');
        sb.Append(" 시도(BFS) ").Append(r.Evaluations.ToString("N0")).Append("회  ·  탐색 노드 ").Append(r.Nodes.ToString("N0"))
          .Append("  ·  첫 수 분기 ").Append(r.RootsDone).Append('/').Append(r.RootsTotal)
          .Append(" (분기당 상한 도달 ").Append(r.RootsHitLimit).Append(")  ·  스레드 ").Append(r.Threads)
          .Append("  ·  ").Append((r.Milliseconds / 1000.0).ToString("0.00")).Append("초\n");
        sb.Append(" 가지치기 ").Append(r.PrunedTotal.ToString("N0")).Append("회 = 증가 없음 ").Append(r.PrunedNoGain.ToString("N0"))
          .Append(" / 길막 ").Append(r.PrunedBlocked.ToString("N0")).Append(" / 중복 상태 ").Append(r.PrunedDuplicate.ToString("N0"))
          .Append("  ·  배치 불가 제외 ").Append(r.SkippedFit.ToString("N0")).Append("회\n");
    }
}
