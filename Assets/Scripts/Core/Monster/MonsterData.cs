public enum MonsterType { Basic, Fast, Tank }

// 몬스터 1종의 스탯 (기획서 7.1 임시값)
public struct MonsterStats
{
    public string name;
    public int hp;
    public float speed;     // 타일/초
    public int reward;      // 처치 보상 골드 (8단계)
    public int heartDamage; // 심장 도달 시 피해
}

// 몬스터 정적 데이터 테이블 (순수 C#, static)
public static class MonsterData
{
    public const int TypeCount = 3;

    static readonly MonsterStats[] Table =
    {
        new MonsterStats { name = "기본", hp = 100,  speed = 2.0f, reward = 10, heartDamage = 1 },
        new MonsterStats { name = "빠른", hp = 60,  speed = 3.5f, reward = 12, heartDamage = 1 },
        new MonsterStats { name = "탱크", hp = 200, speed = 1.2f, reward = 25, heartDamage = 2 },
    };

    public static MonsterStats Get(MonsterType t) { return Table[(int)t]; }
}
