using System.Collections.Generic;
using UnityEngine;

// 타워 공격 (순수 C#). 타워별 쿨다운 → 타깃 선택 → 즉시 명중(이펙트 없음) → 범위 피해 → 넉백 → 처치·보상.
// 데이터(TowerRegistry, MonsterAgent)만 다루고 GameObject는 건드리지 않는다.
public class TowerAttackSystem
{
    readonly Dictionary<int, float> cooldowns = new Dictionary<int, float>();          // 타워 id → 남은 쿨다운
    readonly Dictionary<int, MonsterAgent> lastTargets = new Dictionary<int, MonsterAgent>(); // Gizmo용
    readonly List<MonsterAgent> hits = new List<MonsterAgent>();

    public IReadOnlyDictionary<int, MonsterAgent> LastTargets => lastTargets;
    public int KnockbackCount { get; private set; } // 실제로 1칸 이상 밀린 횟수 (HUD)

    // 전투 시작/재시작
    public void Reset()
    {
        cooldowns.Clear();
        lastTargets.Clear();
        KnockbackCount = 0;
    }

    public void Tick(float dt, TowerRegistry towers, MonsterSystem monsters, GridData grid, FlowField field, PlayerState player)
    {
        foreach (TowerRecord t in towers.All)
        {
            TowerStats s = TowerData.Get(t.type);
            cooldowns.TryGetValue(t.id, out float cd);
            cd -= dt;
            if (cd > 0f) { cooldowns[t.id] = cd; continue; }

            Vector2 towerPos = t.tile;
            MonsterAgent target = TargetSelector.Select(towerPos, s.range, monsters.Agents, field);
            if (target == null) { cooldowns[t.id] = 0f; lastTargets.Remove(t.id); continue; } // 대상 없음 → 즉시 발사 대기

            lastTargets[t.id] = target;
            CollectHits(target, s.splashRadius, monsters.Agents);
            foreach (MonsterAgent h in hits) Hit(h, towerPos, s, monsters, grid, field, player);
            cooldowns[t.id] = s.interval;
        }
    }

    // 단일 공격이면 타깃만, 대포(splashRadius > 0)면 타깃 위치 반경 안 몬스터 전부
    void CollectHits(MonsterAgent target, float radius, IReadOnlyList<MonsterAgent> agents)
    {
        hits.Clear();
        if (radius <= 0f) { hits.Add(target); return; }
        float r2 = radius * radius;
        foreach (MonsterAgent a in agents)
            if (a.active && (a.pos - target.pos).sqrMagnitude <= r2) hits.Add(a);
    }

    // 피해 → 처치면 보상, 살아있으면 넉백 (맞은 몬스터 전부 각자 타워 기준 방향으로)
    void Hit(MonsterAgent m, Vector2 towerPos, TowerStats s, MonsterSystem monsters, GridData grid, FlowField field, PlayerState player)
    {
        m.hp -= s.damage;
        if (m.hp <= 0) { monsters.Kill(m, player); return; }
        Vector2Int dir = KnockbackSolver.Direction(towerPos, m.pos);
        if (KnockbackSolver.Apply(m, dir, s.knockback, grid, field) > 0) KnockbackCount++;
    }
}
