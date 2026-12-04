// 10단계 T키 점수 공식 (순수 C#, static). 기획서 8.2 + 10-1 보정(DPS 반영 강화, 테스트로 Cap 결정).
// · speedAvg / avgHP = 전체 웨이브 마릿수 가중 평균
// · effectiveDPS_k = min(damage_k, avgHP) / interval_k  (오버킬 보정, 대포 범위 피해는 점수에서 제외)
// · 기본 기여 = effectiveDPS / speedAvg  (경로 칸 1칸을 지나는 몬스터에게 주는 기대 피해)
// · [10-1] 단일 대상 포화: 타워 1기는 한 번에 한 마리만 쏘므로, 사거리 안 경로(가중 칸 수 W)가 길어져도
//   실제로 낼 수 있는 피해는 DPS × (계속 쏠 수 있는 시간)으로 포화한다.
//   타워 총 기여 = 기본 기여 × Cap × (1 − e^(−W/Cap))  → W가 작으면 ≈ 기본 기여 × W (기존과 같음),
//   W가 크면 ≈ 기본 기여 × Cap (사거리보다 DPS가 지배). 칸별 기여에는 포화 계수 BusyFactor(W)를 곱한다.
// · 수확 체감(순서 무관): 같은 칸을 덮는 타워들의 칸별 기여를 큰 순으로 1, 1/2, 1/3 … 할인해 합산 (TileStacks)
public static class TowerScoring
{
    public static float BusyCapTiles = 30f; // 포화 길이 Cap (가중 경로 칸). 키우면 사거리(저격)↑, 줄이면 DPS(화살·대포)↑
    public static float SplashWeight = 0f;  // 범위 피해 반영 비율. 0 = 기획서 8.2대로 제외 (대포는 공격력 36으로 보정)

    // 범위 피해 배율 = 1 + SplashWeight × (경로 1칸당 몬스터 밀도 × 범위 지름 칸 수). 밀도 = 1 / (평균 스폰 간격 × 평균 속도 × 경로 수)
    public static float SplashMultiplier(TowerType t, float speedAvg, int routes)
    {
        float r = TowerData.Get(t).splashRadius;
        if (SplashWeight <= 0f || r <= 0f) return 1f;
        float count = 0, interval = 0;
        foreach (WaveGroup[] wave in WaveData.Waves)
            foreach (WaveGroup g in wave) { count += g.count; interval += g.count * g.interval; }
        float density = 1f / (interval / count * speedAvg * System.Math.Max(1, routes));
        return 1f + SplashWeight * density * 2f * r;
    }

    public static void Averages(out float speedAvg, out float hpAvg)
    {
        float count = 0, speed = 0, hp = 0;
        foreach (WaveGroup[] wave in WaveData.Waves)
            foreach (WaveGroup g in wave)
            {
                MonsterStats m = MonsterData.Get(g.type);
                count += g.count;
                speed += g.count * m.speed;
                hp += g.count * m.hp;
            }
        speedAvg = count > 0 ? speed / count : 1f;
        hpAvg = count > 0 ? hp / count : 1f;
    }

    public static float EffectiveDps(TowerType t, float hpAvg)
    {
        TowerStats s = TowerData.Get(t);
        return System.Math.Min(s.damage, hpAvg) / s.interval;
    }

    // 포화 계수 = Cap × (1 − e^(−W/Cap)) / W   (W = 타워가 덮는 경로 칸 가중치 합, 0 < 계수 ≤ 1)
    public static float BusyFactor(float coveredWeight)
    {
        if (coveredWeight <= 0f) return 0f;
        float cap = BusyCapTiles;
        return cap * (1f - (float)System.Math.Exp(-coveredWeight / cap)) / coveredWeight;
    }
}
