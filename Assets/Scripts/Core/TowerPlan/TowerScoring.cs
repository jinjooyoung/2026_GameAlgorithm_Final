// 10단계 T키 점수 공식 (순수 C#, static). 기획서 8.2.
// · speedAvg / avgHP = 전체 웨이브 마릿수 가중 평균
// · effectiveDPS_k = min(damage_k, avgHP) / interval_k  (오버킬 보정, 대포 범위 피해는 점수에서 제외)
// · 경로 칸 p를 지나는 몬스터 1마리에게 타워 k가 주는 기대 피해 ≈ effectiveDPS_k / speedAvg  (= 기본 기여)
// · 수확 체감(순서 무관 보정): 칸 p를 덮는 타워들을 기본 기여가 큰 순으로 1, 1/2, 1/3 … 할인해 합산
//   → 한 종류만 쓰면 기획서의 1/(1+coverCount)와 완전히 같고, 어떤 순서로 골라도 같은 점수(집합 함수)
//   → 할인 가중치가 감소하므로 단조 부분모듈러 → 이후 한계 점수는 지금보다 커지지 않음(분수 배낭 상한이 유효)
public static class TowerScoring
{
    public const int MaxStack = 128;                    // 한 칸을 덮을 수 있는 타워 수 상한 (조화수 표 크기)
    static readonly float[] Harmonic = BuildHarmonic(); // Harmonic[n] = 1 + 1/2 + … + 1/n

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

    // 칸 p 점수: counts[p*3 + k] = 종류 k 타워 수, order = 기본 기여 큰 순 종류, baseValue[k] = 기본 기여
    public static float TileScore(int[] counts, int p, float weight, int[] order, float[] baseValue)
    {
        float sum = 0f;
        int start = 0;
        foreach (int k in order)
        {
            int n = counts[p * TowerData.TypeCount + k];
            if (n == 0) continue;
            sum += baseValue[k] * (Harmonic[start + n] - Harmonic[start]);
            start += n;
        }
        return sum * weight;
    }

    static float[] BuildHarmonic()
    {
        float[] h = new float[MaxStack + 1];
        for (int i = 1; i <= MaxStack; i++) h[i] = h[i - 1] + 1f / i;
        return h;
    }
}
