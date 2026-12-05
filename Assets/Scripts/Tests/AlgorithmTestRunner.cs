using System.Diagnostics;
using System.Threading;

// [11단계] 검증 씬 실행기 (순수 C#). 섹션 1~6을 백그라운드 스레드에서 차례로 실행 → 화면이 멈추지 않음.
// 진행 상태(Status)와 결과(Report)를 공개하고, 씬을 떠나면 Cancel로 중단한다.
public class AlgorithmTestRunner
{
    public TestReport Report { get; private set; } = new TestReport();
    public bool Running { get; private set; }
    public string Status => status;
    public double ElapsedSeconds => watch.Elapsed.TotalSeconds;

    readonly CancelFlag cancel = new CancelFlag();
    readonly Stopwatch watch = new Stopwatch();
    volatile string status = "대기 중";
    int[] seeds;

    public void Start(int[] benchmarkSeeds)
    {
        if (Running) return;
        seeds = benchmarkSeeds;
        Report = new TestReport();
        cancel.Requested = false;
        Running = true;
        watch.Restart();
        new Thread(Run) { IsBackground = true, Name = "AlgorithmTests" }.Start();
    }

    public void Cancel() { cancel.Requested = true; }

    void Run()
    {
        try
        {
            Step("1/6 BFS 단위 테스트", () => BfsTests.Run(Report));
            Step("2/6 B키 소형 맵 완전탐색", () => MazeExactTests.Run(Report));
            Step("3/6 T키 완전탐색", () => TowerExactTests.Run(Report));
            Step("4/6 경계 사례", () => EdgeCaseTests.Run(Report));
            Step("5/6 재현성", () => ReproTests.Run(Report, cancel));
            Step("6/6 벤치마크 + 무작위 기준선", () => BenchmarkSuite.Run(Report, seeds, cancel));
            Report.SetHeader("알고리즘 검증 결과 : " + Report.Passed + " / " + (Report.Passed + Report.Failed) + " 통과 ("
                             + ElapsedSeconds.ToString("0.0") + "초)" + (cancel.Requested ? "  ·  취소됨" : ""));
            UnityEngine.Debug.Log("[AlgorithmTest] 상세 결과\n" + Report.DetailText()); // 상세 수치는 콘솔에서 확인
        }
        catch (System.Exception e) { Report.Check("예외 발생", false, e.GetType().Name + ": " + e.Message); }
        watch.Stop();
        status = cancel.Requested ? "취소됨" : "완료";
        Running = false;
    }

    void Step(string name, System.Action action)
    {
        if (cancel.Requested) return;
        status = name + " 실행 중…";
        action();
    }
}
