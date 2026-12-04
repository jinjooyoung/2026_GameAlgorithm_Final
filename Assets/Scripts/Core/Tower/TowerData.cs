public enum TowerType { Arrow, Cannon, Sniper }

// 타워 1종의 스탯 (기획서 6.1 임시값). 10-1: 대포 공격력 30 → 36 (DPS 20 → 24), 저격 사거리 6 → 4.5·가격 120 → 130 (T키 조합 균형)
public struct TowerStats
{
    public string name;        // HUD/슬롯 표시 이름
    public string shortName;   // 단축키 안내용 짧은 이름
    public int cost;           // 가격(골드)
    public float range;        // 사거리(타일)
    public int damage;         // 공격력 (8단계)
    public float interval;     // 공격 간격(초) (8단계)
    public float splashRadius; // 범위 피해 반경(타일), 0 = 단일
    public int knockback;      // 피격 시 넉백 칸 수 (8단계: 화살 0 / 대포 1 / 저격 2)
}

// 타워 정적 데이터 테이블 (순수 C#, static). SO/프리팹 대신 상수 테이블 사용.
public static class TowerData
{
    public const int TypeCount = 3;
    public const float RefundRate = 1f; // 철거 환불 비율 (기획서 6.5, 기본 100%)

    static readonly TowerStats[] Table =
    {
        new TowerStats { name = "화살탑", shortName = "화살", cost = 50,  range = 3.5f, damage = 8,  interval = 0.5f, splashRadius = 0f, knockback = 0 },
        new TowerStats { name = "대포탑", shortName = "대포", cost = 100, range = 3.0f, damage = 36, interval = 1.5f, splashRadius = 1f, knockback = 1 },
        new TowerStats { name = "저격탑", shortName = "저격", cost = 130, range = 4.5f, damage = 50, interval = 2.0f, splashRadius = 0f, knockback = 2 },
    };

    public static TowerStats Get(TowerType t) { return Table[(int)t]; }

    public static int Refund(TowerType t) { return (int)System.Math.Round(Get(t).cost * RefundRate); }
}
