// 웨이브 진행 (순수 C#). 그룹 순서대로 간격에 맞춰 스폰할 종류를 알려준다.
// 웨이브의 스폰이 끝나고 생존 몬스터가 0이 되면 WaveDelay 후 다음 웨이브.
public class WaveSpawner
{
    int wave, group, spawnedInGroup;
    float timer;
    bool waitingNext;

    public int WaveIndex => wave; // 0부터

    public void Restart()
    {
        wave = 0; group = 0; spawnedInGroup = 0;
        timer = WaveData.StartDelay;
        waitingNext = false;
    }

    // 마지막 웨이브의 스폰이 끝났고 생존 몬스터가 없으면 클리어
    public bool Finished(int alive)
    {
        return wave == WaveData.WaveCount - 1 && group >= WaveData.Waves[wave].Length && alive == 0;
    }

    // 현재 웨이브에서 아직 스폰되지 않은 마릿수
    public int RemainingInWave()
    {
        WaveGroup[] groups = WaveData.Waves[wave];
        int sum = -spawnedInGroup;
        for (int g = group; g < groups.Length; g++) sum += groups[g].count;
        return group >= groups.Length ? 0 : sum;
    }

    // 이번 프레임에 스폰할 종류가 있으면 true. alive = 현재 생존 수
    public bool Tick(float dt, int alive, out MonsterType type)
    {
        type = MonsterType.Basic;
        WaveGroup[] groups = WaveData.Waves[wave];
        if (group >= groups.Length) // 이번 웨이브 스폰 완료 → 전멸 대기 → 대기 시간 → 다음 웨이브
        {
            if (alive > 0 || wave == WaveData.WaveCount - 1) return false;
            if (!waitingNext) { waitingNext = true; timer = WaveData.WaveDelay; }
            timer -= dt;
            if (timer > 0f) return false;
            waitingNext = false;
            wave++; group = 0; spawnedInGroup = 0;
            groups = WaveData.Waves[wave];
        }

        timer -= dt;
        if (timer > 0f) return false;
        type = groups[group].type;
        timer = groups[group].interval;
        if (++spawnedInGroup >= groups[group].count) { group++; spawnedInGroup = 0; }
        return true;
    }
}
