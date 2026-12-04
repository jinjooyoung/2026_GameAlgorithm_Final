using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

// 10단계 T키 병렬 탐색 (순수 C#). B키 ParallelMazeSearch와 같은 구조:
// 조율 스레드 = 노출 모델 생성 → 탐욕해 → 첫 수(루트 분기) 목록 → 워커들이 하위 트리를 나눠 백트래킹 → 마무리 재탐색.
// 워커마다 자기 TowerSolver를 가져 공유 상태가 없고, 분기 하나가 끝날 때만 lock으로 최선해·통계를 합친다. 시간 상한 없음.
public class ParallelTowerSearch
{
    public TowerPlanResult Result { get; } = new TowerPlanResult();
    public bool IsDone => done;
    public int RootsDone => Volatile.Read(ref rootsDone);
    public int RootsTotal => Volatile.Read(ref rootsTotal);
    public float CurrentBest => currentBest;
    public double ElapsedSeconds => watch.Elapsed.TotalSeconds;

    readonly CancelFlag cancel = new CancelFlag();
    readonly object gate = new object();
    readonly ExposureModel model = new ExposureModel();
    readonly List<TowerCandidate> roots = new List<TowerCandidate>(512);
    readonly Stopwatch watch = new Stopwatch();
    GridData grid;
    List<List<Vector2Int>> routes;
    List<TowerPick> existing;
    int perRoot, nextRoot, rootsDone, rootsTotal, bestRoot;
    volatile float currentBest;
    volatile bool done;

    // 모든 인자는 호출 측이 만든 복사본 (탐색 중 읽기 전용)
    public void Start(GridData snapshot, List<List<Vector2Int>> routeCopies, List<TowerPick> towers, int gold, TowerPlanLimits limits)
    {
        grid = snapshot;
        routes = routeCopies;
        existing = towers;
        perRoot = limits.PerRootEvaluations;
        Result.HasRun = true;
        Result.Threads = limits.ThreadCount;
        Result.GoldStart = Result.GoldLeft = gold;
        watch.Start();
        new Thread(Run) { IsBackground = true, Name = "TowerSearch" }.Start();
    }

    public void Cancel() { cancel.Requested = true; }

    void Run()
    {
        try
        {
            model.Build(grid, routes, existing);
            model.Describe(Result);
            TowerSolver main = NewSolver(Result.GoldStart);
            main.Greedy(out Result.GreedyScore, out Result.GreedyCount, out Result.GreedyGoldLeft);
            main.BuildRoots(roots);
            Result.Add(main.Stats);
            bestRoot = int.MaxValue;
            Volatile.Write(ref rootsTotal, roots.Count);
            Thread[] workers = new Thread[Result.Threads];
            for (int i = 0; i < workers.Length; i++) { workers[i] = new Thread(Work) { IsBackground = true }; workers[i].Start(); }
            foreach (Thread w in workers) w.Join();
            if (!cancel.Requested) new TowerPolisher().Polish(model, Result, NewSolver(Result.GoldLeft));
        }
        catch (System.Exception e) { Result.Error = e.Message; }
        Result.Cancelled = cancel.Requested;
        Result.RootsTotal = rootsTotal;
        Result.RootsDone = rootsDone;
        Result.Milliseconds = watch.Elapsed.TotalMilliseconds;
        done = true;
    }

    void Work()
    {
        TowerSolver s = NewSolver(Result.GoldStart);
        while (!cancel.Requested)
        {
            int i = Interlocked.Increment(ref nextRoot) - 1;
            if (i >= roots.Count) break;
            s.SearchRoot(roots[i]);
            lock (gate)
            {
                Offer(s, i);
                Result.Add(s.Stats);
            }
            s.Stats.ResetStats();
            Interlocked.Increment(ref rootsDone);
        }
    }

    // 더 높은 점수 → 같으면 남은 골드가 많은 쪽 → 같으면 첫 수 번호가 작은 쪽 (실행마다 같은 결과)
    // 점수는 SetScore로 다시 계산한 정확한 값으로 비교 (부동소수 누적 오차로 실행 순서마다 달라지지 않게)
    void Offer(TowerSolver s, int root)
    {
        if (s.Best.Count == 0) return;
        float score = (float)model.SetScore(s.Best);
        bool better = score > Result.BestScore || (score == Result.BestScore &&
                      (s.BestGold > Result.GoldLeft || (s.BestGold == Result.GoldLeft && root < bestRoot)));
        if (!better) return;
        Result.BestScore = score;
        Result.GoldLeft = s.BestGold;
        Result.Picks.Clear();
        foreach (int id in s.Best) Result.Picks.Add(model.PickOf(id));
        bestRoot = root;
        currentBest = score;
    }

    TowerSolver NewSolver(int gold)
    {
        TowerSolver s = new TowerSolver();
        s.Budget.Limit = perRoot;
        s.Budget.Cancel = cancel;
        s.Begin(model, gold);
        return s;
    }
}
