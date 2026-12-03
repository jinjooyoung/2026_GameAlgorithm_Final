// 손패 (순수 C#): 종류별 남은 개수.
// 규칙(기획서 3.5): 7종 각각 1~2개, 총 13개 → 6종 x2, 1종 x1.
// 숫자키 1~7은 PieceType 순서(I,O,T,S,Z,J,L)로 고정 매핑되므로 별도 표시 순서는 두지 않는다.
public class Hand
{
    readonly int[] counts = new int[TetrominoData.TypeCount];

    public int Count(PieceType t) { return counts[(int)t]; }

    public int Total
    {
        get
        {
            int sum = 0;
            foreach (int c in counts) sum += c;
            return sum;
        }
    }

    // 같은 rng(= 같은 stageSeed)면 같은 손패가 나온다.
    public void Generate(System.Random rng)
    {
        int single = rng.Next(TetrominoData.TypeCount); // 1개짜리 종류
        for (int i = 0; i < TetrominoData.TypeCount; i++)
            counts[i] = i == single ? 1 : 2;
    }

    public bool Take(PieceType t)
    {
        if (counts[(int)t] <= 0) return false;
        counts[(int)t]--;
        return true;
    }

    public void Return(PieceType t) { counts[(int)t]++; }
}
