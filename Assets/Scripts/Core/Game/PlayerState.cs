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

    // 단계별 진입 시점 기록/복원 — 칸 2개: [0] TowerBuild 진입, [1] Battle 진입
    // R(현재 단계 초기화)·Backspace(이전 단계)에서 해당 단계 시작 시점의 골드·HP로 되돌림
    readonly int[] checkpointGold = new int[2];
    readonly int[] checkpointHp = new int[2];

    public void SaveCheckpoint(GamePhase phase)
    {
        int i = Slot(phase);
        checkpointGold[i] = Gold;
        checkpointHp[i] = HeartHp;
    }

    public void RestoreCheckpoint(GamePhase phase)
    {
        int i = Slot(phase);
        Gold = checkpointGold[i];
        HeartHp = checkpointHp[i];
    }

    // TowerBuild → 0, 그 외(Battle/GameOver/Clear) → 1
    static int Slot(GamePhase phase) { return phase == GamePhase.TowerBuild ? 0 : 1; }
}
