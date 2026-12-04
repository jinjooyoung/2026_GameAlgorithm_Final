// 10-1 경로 칸별 '덮는 타워 기여' 목록 (순수 C#). 칸마다 기여를 큰 순으로 정렬해 두고 1, 1/2, 1/3 … 할인 합산.
// 칸 점수 = Σ v_j / (j+1)  (v 내림차순). 할인 가중치가 감소하므로 집합 함수 + 단조 부분모듈러(분수 배낭 상한 유효).
// 고정 크기 배열만 사용 → 탐색 중 할당 0. 스레드마다 하나씩 소유.
public class TileStacks
{
    public const int Max = 128; // 한 칸을 덮을 수 있는 타워 수 상한
    readonly float[] values;
    readonly int[] counts;
    public int Tiles { get; }

    public TileStacks(int tiles)
    {
        Tiles = tiles;
        values = new float[tiles * Max];
        counts = new int[tiles];
    }

    public void CopyFrom(TileStacks o)
    {
        System.Array.Copy(o.values, values, values.Length);
        System.Array.Copy(o.counts, counts, counts.Length);
    }

    public float Score(int p)
    {
        float s = 0f;
        for (int j = 0; j < counts[p]; j++) s += values[p * Max + j] / (j + 1);
        return s;
    }

    // x를 넣었을 때 칸 점수 증가량 = x/(r+1) − (뒤로 밀리는 기여들의 할인 증가분)
    public float Gain(int p, float x)
    {
        int n = counts[p], r = Rank(p, x);
        if (n >= Max) return 0f;
        float g = x / (r + 1);
        for (int j = r; j < n; j++) g -= values[p * Max + j] * (1f / (j + 1) - 1f / (j + 2));
        return g;
    }

    public void Insert(int p, float x)
    {
        int n = counts[p], r = Rank(p, x);
        if (n >= Max) return;
        for (int j = n; j > r; j--) values[p * Max + j] = values[p * Max + j - 1];
        values[p * Max + r] = x;
        counts[p] = n + 1;
    }

    public void Remove(int p, float x)
    {
        int n = counts[p];
        for (int j = 0; j < n; j++)
        {
            if (values[p * Max + j] != x) continue;
            for (int k = j; k < n - 1; k++) values[p * Max + k] = values[p * Max + k + 1];
            counts[p] = n - 1;
            return;
        }
    }

    // 같은 값이면 뒤에 넣음 (내림차순 유지)
    int Rank(int p, float x)
    {
        int r = 0;
        while (r < counts[p] && values[p * Max + r] >= x) r++;
        return r;
    }
}
