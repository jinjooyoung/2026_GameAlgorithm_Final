// 플레이어 자원 (순수 C#): 골드, 심장 HP. GameManager 100줄 제한으로 분리.
// TrySpend/AddGold(6·8단계 타워 구매·환불·처치 보상), Damage(7단계 심장 피해)에서 사용 예정.
public class PlayerState
{
    public int Gold { get; private set; }
    public int HeartHp { get; private set; }

    public void Reset(int gold, int heartHp)
    {
        Gold = gold;
        HeartHp = heartHp;
    }

    public bool TrySpend(int amount)
    {
        if (amount > Gold) return false;
        Gold -= amount;
        return true;
    }

    public void AddGold(int amount) { Gold += amount; }

    public void Damage(int amount) { HeartHp = System.Math.Max(0, HeartHp - amount); }

    // 단계 진입 시점 기록/복원 (R = 현재 단계 초기화: TowerBuild·Battle 시작 시점의 골드·HP로 되돌림)
    int checkpointGold;
    int checkpointHp;

    public void SaveCheckpoint()
    {
        checkpointGold = Gold;
        checkpointHp = HeartHp;
    }

    public void RestoreCheckpoint()
    {
        Gold = checkpointGold;
        HeartHp = checkpointHp;
    }
}
