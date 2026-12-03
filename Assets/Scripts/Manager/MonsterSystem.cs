using System.Collections.Generic;
using UnityEngine;

public enum BattleResult { Running, GameOver, Clear }

// 전투 몬스터 파사드 (순수 C#): 몬스터 데이터 풀 + 웨이브 스포너 + 뷰 풀.
// GameManager가 Step(스폰·이동·심장 피해) → TowerAttackSystem(공격·넉백·처치) → SyncViews → Evaluate 순서로 호출한다.
public class MonsterSystem
{
    readonly List<MonsterAgent> agents = new List<MonsterAgent>(); // 활성/비활성 모두 (풀)
    readonly WaveSpawner spawner = new WaveSpawner();
    readonly MonsterViewPool views;
    int nextOrder;
    int nextSpawnIndex; // 활성 스폰 지점을 번갈아 사용

    public IReadOnlyList<MonsterAgent> Agents => agents; // HUD·타워 타깃용 (active만 유효)
    public WaveSpawner Spawner => spawner;
    public int AliveCount { get; private set; }
    public int KillCount { get; private set; }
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
        KillCount = 0;
        nextOrder = 0;
        nextSpawnIndex = 0;
        Running = false;
    }

    // 스폰 → 플로우 필드 이동 → 심장 도달 시 피해 + 풀 반환
    public void Step(float dt, FlowField field, GridData grid, PlayerState player)
    {
        if (!Running) return;
        if (spawner.Tick(dt, AliveCount, out MonsterType type)) Spawn(type, grid);

        foreach (MonsterAgent a in agents)
        {
            if (!a.active || !MonsterMover.Step(a, field, grid.Heart, dt)) continue;
            player.Damage(MonsterData.Get(a.type).heartDamage);
            a.active = false;
        }
        CountAlive();
    }

    // 타워 공격으로 처치: 보상 골드 + 풀 반환
    public void Kill(MonsterAgent a, PlayerState player)
    {
        if (!a.active) return;
        a.active = false;
        player.AddGold(MonsterData.Get(a.type).reward);
        KillCount++;
    }

    public void SyncViews(Quaternion cameraRotation) { views.Sync(agents, cameraRotation); }

    // 종료 판정 (공격 처리 후 호출): HP 0 → GameOver(정지), 마지막 웨이브 전멸 → Clear
    public BattleResult Evaluate(PlayerState player)
    {
        if (!Running) return BattleResult.Running;
        CountAlive();
        if (player.HeartHp <= 0) { Running = false; return BattleResult.GameOver; }
        if (spawner.Finished(AliveCount)) { Running = false; return BattleResult.Clear; }
        return BattleResult.Running;
    }

    void CountAlive()
    {
        int alive = 0;
        foreach (MonsterAgent a in agents) if (a.active) alive++;
        AliveCount = alive;
    }

    // 활성 스폰을 번갈아 사용, 비활성 슬롯 재사용 (없으면 새로 추가)
    void Spawn(MonsterType type, GridData grid)
    {
        Vector2Int spawn = grid.Spawns[nextSpawnIndex++ % grid.Spawns.Length];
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
