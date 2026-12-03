using System.Collections.Generic;
using UnityEngine;

// 타워 타깃 선택 (순수 C#, static). 기획서 7.4.
// 사거리 안(타워 칸 중심 ↔ 몬스터 위치, sqrMagnitude 비교) 몬스터 중
//  1) 현재 소속 타일의 BFS dist가 가장 작은 몬스터 (= 심장에 가장 가까운 몬스터, BFS 거리장 재활용)
//  2) 동점이면 다음 타일 중심까지 남은 거리(sqr)가 짧은 몬스터 (다음 타일 = flow[currentTile])
//  3) 그래도 같으면 스폰 순번이 빠른 몬스터 → 결과가 항상 결정적
public static class TargetSelector
{
    public static MonsterAgent Select(Vector2 towerPos, float range, IReadOnlyList<MonsterAgent> agents, FlowField field)
    {
        MonsterAgent best = null;
        int bestDist = int.MaxValue;
        float bestRemain = float.MaxValue;
        float range2 = range * range;

        foreach (MonsterAgent a in agents)
        {
            if (!a.active || (a.pos - towerPos).sqrMagnitude > range2) continue;
            int d = field.DistAt(a.tile);
            if (d < 0) continue; // 도달 불가 칸의 몬스터는 정상 상황에선 없음
            float remain = RemainingSqr(a, field);
            bool better = best == null || d < bestDist
                          || (d == bestDist && (remain < bestRemain
                              || (remain == bestRemain && a.spawnOrder < best.spawnOrder)));
            if (!better) continue;
            best = a;
            bestDist = d;
            bestRemain = remain;
        }
        return best;
    }

    static float RemainingSqr(MonsterAgent a, FlowField field)
    {
        if (!field.TryNext(a.tile, out Vector2Int next)) return 0f;
        Vector2 n = next;
        return (n - a.pos).sqrMagnitude;
    }
}
