using System.Collections.Generic;
using UnityEngine;

// 전투 중 블록 배치의 몬스터 관련 검사 (순수 C#, static). 8-1 예외 규칙 ①②.
public static class MonsterOccupancy
{
    // 규칙 ①: 블록 칸이 몬스터의 현재 소속 칸 또는 '이동해 들어가는 칸'과 겹치는가
    //  이동 중이면 위치가 칸 중심에서 한 축 방향으로 어긋나 있으므로 그 방향의 이웃 칸이 진입 칸이다.
    public static bool Overlaps(List<Vector2Int> cells, IReadOnlyList<MonsterAgent> agents)
    {
        foreach (MonsterAgent a in agents)
        {
            if (!a.active) continue;
            if (cells.Contains(a.tile)) return true;
            Vector2 offset = a.pos - (Vector2)a.tile;
            if (offset.sqrMagnitude < 1e-6f) continue; // 칸 중심에 정지 → 진입 칸 없음
            Vector2Int step = new Vector2Int(StepOf(offset.x), StepOf(offset.y));
            if (cells.Contains(a.tile + step)) return true;
        }
        return false;
    }

    // 규칙 ②: 배치 후 임시 필드에서 모든 몬스터의 현재 칸이 심장까지 도달 가능한가 (고립 방지)
    public static bool AllReachable(IReadOnlyList<MonsterAgent> agents, FlowField field)
    {
        foreach (MonsterAgent a in agents)
            if (a.active && field.DistAt(a.tile) < 0) return false;
        return true;
    }

    static int StepOf(float v)
    {
        if (v > 1e-3f) return 1;
        if (v < -1e-3f) return -1;
        return 0;
    }
}
