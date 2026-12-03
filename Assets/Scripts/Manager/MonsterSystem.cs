using System.Collections.Generic;
using UnityEngine;

public enum BattleResult { Running, GameOver, Clear }

// 전투 몬스터 파사드 (순수 C#): 몬스터 데이터 풀 + 웨이브 스포너 + 뷰 풀.
// 매 프레임 스폰 → 플로우 필드 이동 → 심장 피해 → 뷰 동기화 → 종료 판정.
public class MonsterSystem
{
    readonly List<MonsterAgent> agents = new List<MonsterAgent>(); // 활성/비활성 모두 (풀)
    readonly WaveSpawner spawner = new WaveSpawner();
    readonly MonsterViewPool views;
    int nextOrder;

    public IReadOnlyList<MonsterAgent> Agents => agents; // HUD·8단계 타워 타깃용 (active만 유효)
    public WaveSpawner Spawner => spawner;
    public int AliveCount { get; private set; }
    public bool Running { get; private set; }

    public MonsterSystem(MonsterViewPool views) { this.views = views; }

    // 전투 시작/재시작: 몬스터 전부 풀로 반환 후 웨이브 1부터
    public void Begin()
    {
        Clear();
        spawner.Restart();
        Running = true;
    }

    // 전부 풀로 반환 + 정지
    public void Clear()
    {
        foreach (MonsterAgent a in agents) a.active = false;
        views.HideAll();
        AliveCount = 0;
        nextOrder = 0;
        Running = false;
    }

    public BattleResult Tick(float dt, FlowField field, GridData grid, PlayerState player)
    {
        if (!Running) return BattleResult.Running;
        if (spawner.Tick(dt, AliveCount, out MonsterType type)) Spawn(type, grid.Spawn);

        int alive = 0;
        foreach (MonsterAgent a in agents)
        {
            if (!a.active) continue;
            if (MonsterMover.Step(a, field, grid.Heart, dt))
            {
                player.Damage(MonsterData.Get(a.type).heartDamage); // 심장 도달 → 피해 후 풀로 반환
                a.active = false;
                continue;
            }
            alive++;
        }
        AliveCount = alive;
        views.Sync(agents);

        if (player.HeartHp <= 0) { Running = false; return BattleResult.GameOver; } // 몬스터는 그 자리에 정지
        if (spawner.Finished(AliveCount)) { Running = false; return BattleResult.Clear; }
        return BattleResult.Running;
    }

    // 비활성 슬롯 재사용, 없으면 새로 추가
    void Spawn(MonsterType type, Vector2Int spawn)
    {
        MonsterAgent a = null;
        foreach (MonsterAgent m in agents) if (!m.active) { a = m; break; }
        if (a == null)
        {
            a = new MonsterAgent { id = agents.Count };
            agents.Add(a);
        }
        a.Init(nextOrder++, type, spawn);
    }
}
