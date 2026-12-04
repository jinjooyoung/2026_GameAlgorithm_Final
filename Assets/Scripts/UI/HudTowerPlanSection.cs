using System.Text;

// HUD 10단계 T키 결과 섹션 (순수 C#, static). DebugHudFormatter 100줄 제한으로 분리. 기획서 13.1:
// 탐욕 점수 vs 백트래킹 점수 · 각 설치 수 · 남은 골드 · 시도 · 가지치기(사유별) · 분기 · 스레드 · 시간 + 점수 모델 요약.
public static class HudTowerPlanSection
{
    public static void Append(StringBuilder sb, GameManager gm, string offColor)
    {
        AutoTowerController auto = gm.AutoTower;
        if (auto.Running)
        {
            sb.Append(" 탐색 중 : 분기 ").Append(auto.RootsDone).Append('/').Append(auto.RootsTotal).Append("  ·  ")
              .Append(auto.BestLabel).Append("  ·  ").Append(auto.ElapsedSeconds.ToString("0.0"))
              .Append("초  ·  스레드 ").Append(auto.Limits.ThreadCount).Append("  (R 취소)\n");
            return;
        }
        TowerPlanResult r = auto.Last;
        if (!r.HasRun || r.Cancelled)
        {
            sb.Append(" <color=").Append(offColor).Append('>').Append(r.Cancelled ? "탐색 취소됨" : "아직 실행 안 함")
              .Append(" (타워 배치 단계에서 T)</color>\n");
            return;
        }
        float gainPct = r.GreedyScore > 0f ? (r.BestScore - r.GreedyScore) / r.GreedyScore * 100f : 0f;
        sb.Append(" 탐욕 : 점수 ").Append(r.GreedyScore.ToString("0.0")).Append("  ·  타워 ").Append(r.GreedyCount)
          .Append("개  ·  남은 골드 ").Append(r.GreedyGoldLeft).Append('\n');
        sb.Append(" 백트래킹 : 점수 ").Append(r.BestScore.ToString("0.0")).Append(" (탐욕 대비 +").Append(gainPct.ToString("0.00"))
          .Append("%)  ·  타워 ").Append(r.Picks.Count).Append("개  ·  남은 골드 ").Append(r.GoldLeft)
          .Append("  ·  마무리 재탐색 +").Append(r.FinalPassGain.ToString("0.0")).Append('\n');
        sb.Append(" 시도 ").Append(r.Evaluations.ToString("N0")).Append("회  ·  탐색 노드 ").Append(r.Nodes.ToString("N0"))
          .Append("  ·  첫 수 분기 ").Append(r.RootsDone).Append('/').Append(r.RootsTotal)
          .Append(" (분기당 상한 도달 ").Append(r.RootsHitLimit).Append(")  ·  스레드 ").Append(r.Threads)
          .Append("  ·  ").Append((r.Milliseconds / 1000.0).ToString("0.00")).Append("초\n");
        sb.Append(" 가지치기 ").Append(r.PrunedTotal.ToString("N0")).Append("회 = 분수 배낭 상한 ").Append(r.PrunedBound.ToString("N0"))
          .Append(" / 중복 상태 ").Append(r.PrunedDuplicate.ToString("N0"))
          .Append("  ·  골드 부족 제외 ").Append(r.PrunedGold.ToString("N0")).Append("회\n");
        sb.Append(" 모델 : 평균 속도 ").Append(r.SpeedAvg.ToString("0.00")).Append("  ·  평균 HP ").Append(r.HpAvg.ToString("0.0"))
          .Append("  ·  유효 DPS 화살 ").Append(r.EffectiveDps[0].ToString("0.0")).Append(" / 대포 ").Append(r.EffectiveDps[1].ToString("0.0"))
          .Append(" / 저격 ").Append(r.EffectiveDps[2].ToString("0.0")).Append("  ·  경로 칸 ").Append(r.PathTiles)
          .Append("  ·  후보 ").Append(r.Candidates).Append("개  ·  포화 Cap ").Append(TowerScoring.BusyCapTiles)
          .Append("칸  ·  대포 범위 배율 x").Append(TowerScoring.SplashMultiplier(TowerType.Cannon, r.SpeedAvg, gm.Grid.Spawns.Length).ToString("0.00")).Append('\n');
    }
}
