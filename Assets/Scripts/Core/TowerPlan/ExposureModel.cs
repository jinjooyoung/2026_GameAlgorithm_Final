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
    public float[] TowerValue;                                           // [후보 번호] 칸당 기여 = 기본 기여 × 포화 계수(10-1)
    public readonly List<Vector2Int> PathTiles = new List<Vector2Int>(128);
    public readonly List<float> Weights = new List<float>(128);
    public readonly List<int> CandidateIds = new List<int>(512);        // 후보 번호 = 칸 번호 × 3 + 종류
    public TileStacks Initial;                                           // 기존 타워가 덮는 칸별 기여 (초기 상태)
    public bool[] InitialFree;                                           // [칸] 새 타워를 놓을 수 있는가
    int[] covStart, covLen;
    readonly List<int> cov = new List<int>(4096);

    public void Build(GridData g, List<List<Vector2Int>> routes, List<TowerPick> existing)
    {
        W = g.Width;
        H = g.Height;
        TowerScoring.Averages(out SpeedAvg, out HpAvg);
        for (int k = 0; k < BaseValue.Length; k++)
            BaseValue[k] = TowerScoring.EffectiveDps((TowerType)k, HpAvg) * TowerScoring.SplashMultiplier((TowerType)k, SpeedAvg, routes.Count) / SpeedAvg;
        BuildPath(routes);
        int cells = W * H, ids = cells * TowerData.TypeCount;
        covStart = new int[ids];
        covLen = new int[ids];
        TowerValue = new float[ids];
        InitialFree = new bool[cells];
        Initial = new TileStacks(PathTiles.Count);
        for (int x = 0; x < W; x++)
            for (int y = 0; y < H; y++)
            {
                Vector2Int t = new Vector2Int(x, y);
                InitialFree[x + y * W] = g.CanHoldTower(t);
                for (int k = 0; k < TowerData.TypeCount; k++) AddCoverage(t, k, InitialFree[x + y * W]);
            }
        foreach (TowerPick p in existing) Insert(Initial, Id(p.tile, p.type));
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
        TileStacks stacks = new TileStacks(PathTiles.Count);
        stacks.CopyFrom(Initial);
        double before = 0, after = 0;
        for (int p = 0; p < PathTiles.Count; p++) before += stacks.Score(p);
        foreach (int id in ids) Insert(stacks, id);
        for (int p = 0; p < PathTiles.Count; p++) after += stacks.Score(p);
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
    public float ValueAt(int id, int index) { return TowerValue[id] * Weights[cov[index]]; } // 후보 id가 index번째 덮는 칸에 주는 기여

    public void Insert(TileStacks s, int id) { for (int i = covStart[id]; i < covStart[id] + covLen[id]; i++) s.Insert(cov[i], ValueAt(id, i)); }
    public void Remove(TileStacks s, int id) { for (int i = covStart[id]; i < covStart[id] + covLen[id]; i++) s.Remove(cov[i], ValueAt(id, i)); }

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
        float w = 0f;
        for (int i = covStart[id]; i < cov.Count; i++) w += Weights[cov[i]];
        TowerValue[id] = BaseValue[k] * TowerScoring.BusyFactor(w);
        if (candidate && covLen[id] > 0) CandidateIds.Add(id);
    }
}
