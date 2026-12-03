// 웨이브 내 한 그룹: 같은 종류를 일정 간격으로 count마리 스폰
public struct WaveGroup
{
    public MonsterType type;
    public int count;
    public float interval; // 스폰 간격(초)

    public WaveGroup(MonsterType type, int count, float interval)
    {
        this.type = type;
        this.count = count;
        this.interval = interval;
    }
}

// 웨이브 구성 테이블 (순수 C#, static). 그룹은 순서대로 스폰된다.
// 10단계 T키의 마릿수 가중 평균 속도/HP 계산에도 이 테이블을 사용한다.
public static class WaveData
{
    public const float WaveDelay = 3f;  // 웨이브 전멸 후 다음 웨이브까지 대기(초)
    public const float StartDelay = 1f; // 전투 시작 후 첫 스폰까지 대기(초)

    public static readonly WaveGroup[][] Waves =
    {
        new[] { new WaveGroup(MonsterType.Basic, 6, 1.0f) },
        new[] { new WaveGroup(MonsterType.Fast, 8, 0.6f) },
        new[] { new WaveGroup(MonsterType.Basic, 6, 0.8f), new WaveGroup(MonsterType.Tank, 2, 2.0f) },
        new[] { new WaveGroup(MonsterType.Fast, 6, 0.6f), new WaveGroup(MonsterType.Tank, 3, 1.5f) },
    };

    public static int WaveCount => Waves.Length;
}
