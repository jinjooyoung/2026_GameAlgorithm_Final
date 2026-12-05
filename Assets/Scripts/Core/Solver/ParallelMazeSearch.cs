using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

public class CancelFlag { public volatile bool Requested; }

// 9단계 B키 병렬 탐색 (순수 C#). 같은 백트래킹 트리를 첫 수(루트 분기)별 하위 트리로 나눠 워커 스레드들이 나눠 탐색한다.
// 워커마다 자기 MazeSolver(가상 상태·해시표)를 가져 공유 상태가 없고, 분기 하나가 끝날 때만 lock으로 최선해·통계를 합친다.
// 모든 분기가 끝나면 최선해 위에서 남은 블록으로 반복 재탐색(마무리)한 뒤 IsDone. 시간 상한 없음, Cancel로만 중단.
public class ParallelMazeSearch
{
    public SolveResult Result { get; } = new SolveResult();
    public bool IsDone => done;
    public int RootsDone => Volatile.Read(ref rootsDone);
    public int RootsTotal => Volatile.Read(ref rootsTotal);
    public int CurrentBest => Volatile.Read(ref currentBest);
    public double ElapsedSeconds => watch.Elapsed.TotalSeconds;

    readonly CancelFlag cancel = new CancelFlag();
    readonly object gate = new object();
    readonly List<Candidate> roots = new List<Candidate>(512);
    readonly Stopwatch watch = new Stopwatch();
    GridData grid;
    Hand hand;
    int perRoot, nextRoot, rootsDone, rootsTotal, currentBest, bestRoot;
    volatile bool done;

    // grid·hand는 호출 측이 넘긴 복사본 (탐색 중 읽기 전용으로 여러 스레드가 공유)
    public void Start(GridData snapshot, Hand handCopy, SolverLimits limits)
    {
        grid = snapshot;
        hand = handCopy;
        perRoot = limits.PerRootEvaluations;
        Result.Reset();
        Result.HasRun = true;
        Result.Threads = limits.ThreadCount;
        Result.PiecesAvailable = hand.Total;
        watch.Start();
        new Thread(Run) { IsBackground = true, Name = "MazeSearch" }.Start();
    }

    public void Cancel() { cancel.Requested = true; }

    // 조율 스레드: 첫 수 목록 → 워커 실행·대기 → 마무리 재탐색
    void Run()
    {
        try
        {
            MazeSolver main = NewSolver();
            if (main.Begin(grid, hand))
            {
                Result.StartSum = Result.BestSum = currentBest = main.StartSum;
                Result.BestMin = main.StartMin;
                bestRoot = int.MaxValue;
                Result.GreedySum = main.Greedy(out Result.GreedyCount); // 13.1 초기 탐욕해
                main.BuildRoots(roots);
                Result.Add(main.Stats);
                Volatile.Write(ref rootsTotal, roots.Count);
                Thread[] workers = new Thread[Result.Threads];
                for (int i = 0; i < workers.Length; i++) { workers[i] = new Thread(Work) { IsBackground = true }; workers[i].Start(); }
                foreach (Thread w in workers) w.Join();
                if (!cancel.Requested) new SolutionPolisher().Polish(grid, hand, Result, NewSolver());
            }
        }
        catch (System.Exception e) { Result.Error = e.Message; }
        Result.Cancelled = cancel.Requested;
        Result.RootsTotal = rootsTotal;
        Result.RootsDone = rootsDone;
        Result.Milliseconds = watch.Elapsed.TotalMilliseconds;
        done = true;
    }

    // 워커: 다음 첫 수 분기를 하나씩 가져가 하위 트리 탐색
    void Work()
    {
        MazeSolver s = NewSolver();
        s.Begin(grid, hand);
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
            s.Stats.Reset();
            Interlocked.Increment(ref rootsDone);
        }
    }

    // 더 좋은 해면 채택 (같으면 첫 수 번호가 작은 쪽 → 실행할 때마다 같은 결과)
    void Offer(MazeSolver s, int root)
    {
        bool better = s.BestSum > Result.BestSum || (s.BestSum == Result.BestSum &&
                      (s.BestMin > Result.BestMin || (s.BestMin == Result.BestMin && root < bestRoot)));
        if (!better || s.Best.Count == 0) return;
        Result.BestSum = s.BestSum;
        Result.BestMin = s.BestMin;
        Result.Placements.Clear();
        Result.Placements.AddRange(s.Best);
        bestRoot = root;
        Volatile.Write(ref currentBest, s.BestSum);
    }

    MazeSolver NewSolver()
    {
        MazeSolver s = new MazeSolver();
        s.Budget.Limit = perRoot;
        s.Budget.Cancel = cancel;
        return s;
    }
}
