using System.Collections.Generic;
using UnityEngine;

// 10단계 T키 노출 모델 (순수 C#). 탐색 시작 때 1번 만들고 이후 읽기 전용 → 여러 스레드가 공유해도 안전.
// · 경로 칸 P = 두 스폰 경로의 합집합. 가중치 = 지나는 경로 수 / 경로 수 (함께 지나면 1, 한쪽만 지나면 0.5)
// · 후보 = (설치 가능 칸, 종류) 중 사거리(타일 유클리드 거리) 안에 경로 칸이 1칸 이상 있는 것 (가지치기 ①)
// · (칸, 종류)마다 덮는 경로 칸 목록을 미리 만들어 둠 → 탐색 중에는 덧셈·할인만 (BFS 불필요: 타워는 경로를 바꾸지 않음)
public class ExposureModel
{
    public int W, H;
    public float SpeedAvg, HpAvg;
    public readonly float[] BaseValue = new float[TowerData.TypeCount]; // 기본 기여 = effectiveDPS / speedAvg
    public int[] Order;                                                  // 기본 기여 큰 순 종류
    public readonly List<Vector2Int> PathTiles = new List<Vector2Int>(128);
    public readonly List<float> Weights = new List<float>(128);
    public readonly List<int> CandidateIds = new List<int>(512);        // 후보 번호 = 칸 번호 × 3 + 종류
    public int[] InitialCounts;                                          // [경로 칸 × 3 + 종류] 기존 타워 커버 수
    public bool[] InitialFree;                                           // [칸] 새 타워를 놓을 수 있는가
    int[] covStart, covLen;
    readonly List<int> cov = new List<int>(4096);

    public void Build(GridData g, List<List<Vector2Int>> routes, List<TowerPick> existing)
    {
        W = g.Width;
        H = g.Height;
        TowerScoring.Averages(out SpeedAvg, out HpAvg);
        for (int k = 0; k < BaseValue.Length; k++) BaseValue[k] = TowerScoring.EffectiveDps((TowerType)k, HpAvg) / SpeedAvg;
        Order = new[] { 0, 1, 2 };
        System.Array.Sort(Order, (a, b) => BaseValue[b].CompareTo(BaseValue[a]));
        BuildPath(routes);
        int cells = W * H, ids = cells * TowerData.TypeCount;
        covStart = new int[ids];
        covLen = new int[ids];
        InitialFree = new bool[cells];
        InitialCounts = new int[PathTiles.Count * TowerData.TypeCount];
        for (int x = 0; x < W; x++)
            for (int y = 0; y < H; y++)
            {
                Vector2Int t = new Vector2Int(x, y);
                InitialFree[x + y * W] = g.CanHoldTower(t);
                for (int k = 0; k < TowerData.TypeCount; k++) AddCoverage(t, k, InitialFree[x + y * W]);
            }
        foreach (TowerPick p in existing)
            ForEachCovered(Id(p.tile, p.type), i => InitialCounts[i * TowerData.TypeCount + (int)p.type]++);
    }

    // HUD 표시용 모델 요약
    public void Describe(TowerPlanResult r)
    {
        r.SpeedAvg = SpeedAvg;
        r.HpAvg = HpAvg;
        for (int k = 0; k < TowerData.TypeCount; k++) r.EffectiveDps[k] = TowerScoring.EffectiveDps((TowerType)k, HpAvg);
        r.PathTiles = PathTiles.Count;
        r.Candidates = CandidateIds.Count;
    }

    // 조합의 점수를 처음부터 다시 계산 (기존 타워 대비 증가분, double). 경로 칸 순서로 더하므로 어떤 순서로 고른
    // 조합이든 같은 묶음이면 비트 단위로 같은 값 → 스레드 간 최선해 비교가 실행 순서와 무관해진다.
    public double SetScore(IEnumerable<int> ids)
    {
        int[] counts = (int[])InitialCounts.Clone();
        double before = 0, after = 0;
        for (int p = 0; p < PathTiles.Count; p++) before += TowerScoring.TileScore(counts, p, Weights[p], Order, BaseValue);
        foreach (int id in ids)
            for (int i = 0; i < covLen[id]; i++) counts[cov[covStart[id] + i] * TowerData.TypeCount + (int)TypeOf(id)]++;
        for (int p = 0; p < PathTiles.Count; p++) after += TowerScoring.TileScore(counts, p, Weights[p], Order, BaseValue);
        return after - before;
    }

    public int Id(Vector2Int tile, TowerType t) { return (tile.x + tile.y * W) * TowerData.TypeCount + (int)t; }
    public int CellOf(int id) { return id / TowerData.TypeCount; }
    public TowerType TypeOf(int id) { return (TowerType)(id % TowerData.TypeCount); }
    public int CostOf(int id) { return TowerData.Get(TypeOf(id)).cost; }
    public TowerPick PickOf(int id) { int c = CellOf(id); return new TowerPick(TypeOf(id), new Vector2Int(c % W, c / W)); }
    public int CovStart(int id) { return covStart[id]; }
    public int CovLen(int id) { return covLen[id]; }
    public int Covered(int index) { return cov[index]; }

    void ForEachCovered(int id, System.Action<int> action)
    {
        for (int i = 0; i < covLen[id]; i++) action(cov[covStart[id] + i]);
    }

    // 두 경로 합집합 + 가중치
    void BuildPath(List<List<Vector2Int>> routes)
    {
        float share = routes.Count > 0 ? 1f / routes.Count : 1f;
        foreach (List<Vector2Int> route in routes)
            foreach (Vector2Int p in route)
            {
                int i = PathTiles.IndexOf(p);
                if (i < 0) { PathTiles.Add(p); Weights.Add(share); }
                else Weights[i] += share;
            }
    }

    // (칸, 종류)가 사거리 안에 두는 경로 칸 목록 (기존 타워 칸은 후보가 아니어도 커버 계산은 필요)
    void AddCoverage(Vector2Int t, int k, bool candidate)
    {
        int id = Id(t, (TowerType)k);
        float r = TowerData.Get((TowerType)k).range;
        covStart[id] = cov.Count;
        for (int i = 0; i < PathTiles.Count; i++)
        {
            Vector2Int d = PathTiles[i] - t;
            if (d.x * d.x + d.y * d.y <= r * r) cov.Add(i);
        }
        covLen[id] = cov.Count - covStart[id];
        if (candidate && covLen[id] > 0) CandidateIds.Add(id);
    }
}
