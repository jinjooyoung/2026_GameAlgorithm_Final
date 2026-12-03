using UnityEngine;

// 플로우 필드 추종 이동 (순수 C#, static). 기획서 7.2.
//  현재 타일 t에서 flow[t]로 다음 타일 n 결정 → n 중심을 향해 speed*dt 이동
//  → 중심 도착 시 현재 타일을 n으로 갱신하고 다시 flow 조회 → 현재 타일이 Heart면 도달.
// 몬스터별 길찾기 없이 배열 조회만 하므로 개체 수가 늘어도 비용이 거의 늘지 않는다.
// 8-1 규칙 ③: 칸 사이 이동 중 필드가 갱신되어 새 방향이 진행 방향과 다르면, 먼저 현재 칸 중심으로 돌아간 뒤 꺾는다.
//            → 몬스터는 항상 칸 중심선 위로만 움직여 블록 모서리를 파고들지 않는다.
public static class MonsterMover
{
    // 반환: 이번 이동으로 심장에 도달했는가
    public static bool Step(MonsterAgent a, FlowField field, Vector2Int heart, float dt)
    {
        float remaining = MonsterData.Get(a.type).speed * dt;
        while (remaining > 0f)
        {
            if (a.tile == heart) return true;
            if (!field.TryNext(a.tile, out Vector2Int next)) return false; // flow 없음 (정상 미로에선 발생하지 않음)

            Vector2 center = a.tile;
            Vector2 offset = a.pos - center;
            Vector2 dir = next - a.tile;
            bool toCenter = offset.sqrMagnitude > 1e-6f && Vector2.Dot(offset.normalized, dir) < 0.999f; // 방향 바뀜
            Vector2 target = toCenter ? center : (Vector2)next;

            Vector2 delta = target - a.pos;
            float d = delta.magnitude;
            if (d <= remaining)
            {
                a.pos = target;               // 중심 복귀 또는 다음 타일 중심 도착
                if (!toCenter) a.tile = next; // 다음 타일 도착 시에만 소속 타일 갱신
                remaining -= d;
            }
            else
            {
                a.pos += delta / d * remaining; // 이동 중: tile은 그대로
                remaining = 0f;
            }
        }
        return a.tile == heart;
    }
}
