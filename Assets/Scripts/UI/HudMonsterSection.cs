using System.Collections.Generic;
using System.Text;

// HUD 웨이브/몬스터 표시 (순수 C#, static). DebugHudFormatter 100줄 제한으로 분리.
// 몬스터별 '현재 소속 타일'의 BFS dist를 심장에 가까운 순(dist 오름차순, 동점은 스폰 순)으로 최대 8줄.
public static class HudMonsterSection
{
    const int MaxLines = 8;
    static readonly List<MonsterAgent> buffer = new List<MonsterAgent>();

    static bool InBattle(GameManager gm)
    {
        return gm.Phase == GamePhase.Battle || gm.Phase == GamePhase.GameOver || gm.Phase == GamePhase.Clear;
    }

    // 게임 상태 줄의 "웨이브 2/4" (전투 전이면 "-")
    public static string WaveLabel(GameManager gm)
    {
        if (gm.Monsters == null || !InBattle(gm)) return "-";
        return (gm.Monsters.Spawner.WaveIndex + 1) + "/" + WaveData.WaveCount;
    }

    public static void Append(StringBuilder sb, GameManager gm)
    {
        MonsterSystem ms = gm.Monsters;
        if (ms == null || !InBattle(gm)) { sb.Append(" -\n"); return; }
        sb.Append(" 웨이브 ").Append(WaveLabel(gm)).Append("  ·  남은 스폰 ").Append(ms.Spawner.RemainingInWave())
          .Append("  ·  생존 ").Append(ms.AliveCount).Append('\n');

        buffer.Clear();
        foreach (MonsterAgent a in ms.Agents) if (a.active) buffer.Add(a);
        FlowField f = gm.Paths.Field;
        buffer.Sort((x, y) =>
        {
            int c = f.DistAt(x.tile).CompareTo(f.DistAt(y.tile));
            return c != 0 ? c : x.spawnOrder.CompareTo(y.spawnOrder);
        });

        int lines = System.Math.Min(MaxLines, buffer.Count);
        for (int i = 0; i < lines; i++)
        {
            MonsterAgent a = buffer[i];
            sb.Append(" #").Append(a.spawnOrder).Append(' ').Append(MonsterData.Get(a.type).name)
              .Append(" (").Append(a.tile.x).Append(", ").Append(a.tile.y).Append(")  dist ").Append(f.DistAt(a.tile))
              .Append("  HP ").Append(a.hp).Append('/').Append(a.maxHp).Append('\n');
        }
        if (buffer.Count > MaxLines) sb.Append(" ... 외 ").Append(buffer.Count - MaxLines).Append("마리\n");
    }
}
