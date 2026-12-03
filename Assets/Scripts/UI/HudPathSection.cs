using System.Text;
using UnityEngine;

// HUD 경로 섹션 (순수 C#, static). DebugHudFormatter 100줄 제한으로 분리.
// 스폰마다 한 줄: " A (9, 12) : 현재 21 → 배치 후 23 (+2)  (타일 22)" / 도달 불가면 "차단됨".
// 길이 = 간선 수 dist[spawn], 타일 수 = dist + 1. 모든 스폰이 심장 기준 BFS 1회 결과를 공유한다.
public static class HudPathSection
{
    public static void Append(StringBuilder sb, GameManager gm)
    {
        GridData g = gm.Grid;
        FlowField f = gm.Paths.Field;
        MazeBuilder mb = gm.MazeBuilder;
        bool preview = mb.GhostVisible && mb.LastFit == FitResult.Ok;

        for (int i = 0; i < g.Spawns.Length; i++)
        {
            Vector2Int s = g.Spawns[i];
            int len = f.DistAt(s);
            sb.Append(' ').Append((char)('A' + i)).Append(" (").Append(s.x).Append(", ").Append(s.y).Append(") : ");
            if (len < 0) { sb.Append("차단됨\n"); continue; }

            sb.Append("현재 ").Append(len);
            if (preview && i < mb.PreviewLengths.Length)
            {
                int after = mb.PreviewLengths[i];
                int delta = after - len;
                sb.Append(" → 배치 후 ").Append(after).Append(" (").Append(delta >= 0 ? "+" : "").Append(delta).Append(')');
            }
            sb.Append("  (타일 ").Append(len + 1).Append(")\n");
        }
    }
}
