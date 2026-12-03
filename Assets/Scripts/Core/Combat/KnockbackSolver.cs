using UnityEngine;

// 내적(Dot Product) 기반 그리드 넉백 (순수 C#, static). 기획 변경 ②·③.
//  방향: D = Normalize(몬스터 위치 − 타워 위치), 상하좌우 4방향과 Vector2.Dot → 최댓값 방향 K
//        (= 타워 정반대에 가장 가까운 그리드 축, 동점은 FlowField.Dirs 순서 우→상→하→좌)
//  이동: 순간이동하지 않고 1칸씩 검사 → 맵 밖 / 벽·블록 / 심장 / 도달 불가(dist<0) 칸이면 즉시 중단
//  동기화: 밀린 경우 CurrentTile = 새 타일, 위치 = 새 타일 중심.
//         NextTile은 저장값이 아니라 MonsterMover가 매 이동마다 flow[CurrentTile]로 계산하므로
//         넉백 직후 다음 이동에서 자동으로 새 타일 기준으로 재설정된다 (경로 재탐색 없음 = 플로우 필드의 장점).
public static class KnockbackSolver
{
    public static Vector2Int Direction(Vector2 towerPos, Vector2 monsterPos)
    {
        Vector2 d = monsterPos - towerPos;
        if (d.sqrMagnitude < 1e-6f) return Vector2Int.zero;
        d.Normalize();

        Vector2Int best = Vector2Int.zero;
        float bestDot = float.MinValue;
        foreach (Vector2Int dir in FlowField.Dirs)
        {
            float dot = Vector2.Dot(d, dir);
            if (dot > bestDot) { bestDot = dot; best = dir; }
        }
        return best;
    }

    // 최대 cells칸 밀기. 반환: 실제로 밀린 칸 수 (0 = 첫 칸부터 막힘)
    public static int Apply(MonsterAgent a, Vector2Int dir, int cells, GridData grid, FlowField field)
    {
        if (cells <= 0 || dir == Vector2Int.zero) return 0;
        int moved = 0;
        for (int i = 0; i < cells; i++)
        {
            Vector2Int next = a.tile + dir;
            if (!CanEnter(next, grid, field)) break; // 2칸 넉백이어도 두 번째 칸이 막히면 1칸만
            a.tile = next;
            moved++;
        }
        if (moved > 0) a.pos = a.tile; // 넉백 완료 위치 = 새 CurrentTile 중심
        return moved;
    }

    // 몬스터가 밀려 들어갈 수 있는 칸: 맵 안 + 이동 가능(Empty/Spawn) + 심장 아님 + 심장까지 도달 가능
    static bool CanEnter(Vector2Int p, GridData grid, FlowField field)
    {
        return grid.InBounds(p) && grid.IsWalkable(p) && grid.TypeAt(p) != CellType.Heart && field.DistAt(p) >= 0;
    }
}
