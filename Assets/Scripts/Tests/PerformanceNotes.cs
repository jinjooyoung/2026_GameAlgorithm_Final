using System.Collections.Generic;

// [11-2] 검증 씬 하단 '탐색 시간 이유 + 최적화 기존 → 적용' 안내 (순수 C#).
// "현재" 줄은 벤치마크에서 실제로 잰 시도 횟수·시간으로 채우고, 최악·단계별 숫자는 시드 0 측정 고정값이다.
public class PerformanceNotes
{
    readonly List<double> mazeEvals = new List<double>(), mazeSec = new List<double>();
    readonly List<double> towerEvals = new List<double>(), towerSec = new List<double>();
    readonly List<double> mazeRoots = new List<double>(), towerRoots = new List<double>();

    public void Record(SolveResult b)
    {
        mazeEvals.Add(b.Evaluations); mazeSec.Add(b.Milliseconds / 1000); mazeRoots.Add(b.RootsTotal);
    }

    public void Record(TowerPlanResult t)
    {
        towerEvals.Add(t.Evaluations); towerSec.Add(t.Milliseconds / 1000); towerRoots.Add(t.RootsTotal);
    }

    public void Append(TestReport r, int threads, int perRoot)
    {
        if (mazeEvals.Count == 0) return;
        r.Info("");
        r.Info("<color=#FFD54A>[탐색에 10초 정도 걸리는 이유]</color>");
        r.Info("최악(최적화 없음) : 블록 13개 × 놓을 자리 약 3,950곳을 모든 순서로 → 약 10<sup>46</sup>회 BFS (약 10<sup>35</sup>년, 시드 0 측정)");
        r.Info("현재 : 미로 " + Range(mazeEvals, 10000, "0") + "만 회(" + Range(mazeSec, 1, "0.0") + "초) · 타워 "
               + Range(towerEvals, 10000, "0") + "만 회(" + Range(towerSec, 1, "0.0") + "초) / 시드 1개, 스레드 " + threads + "개 기준");
        r.Info("→ 첫 수 분기마다 시도 상한 " + (perRoot / 10000) + "만 회를 끝까지 쓰며 더 좋은 해를 찾기 때문 (미로 "
               + Range(mazeRoots, 1, "0") + "분기, 타워 " + Range(towerRoots, 1, "0") + "분기)");
        r.Info("");
        r.Info("<color=#FFD54A>[최적화 : 기존 → 적용]</color> (숫자는 시드 0 측정)");
        r.Info("1. 회전 : 4방향 모두 시도 → 모양이 다른 회전만 (3,950곳 → 2,661곳)");
        r.Info("2. 후보 : 맵 전체 → 현재 경로 칸을 덮는 자리만 (2,661곳 → 764곳)");
        r.Info("3. 길막 배치 : 끝까지 탐색 → BFS 1회로 즉시 폐기");
        r.Info("4. 경로가 늘지 않는 배치 : 계속 탐색 → 즉시 폐기 (첫 수 764개 → 44개)");
        r.Info("5. 순서만 다른 같은 배치 : 순서 수만큼 반복 → 해시(Zobrist)로 1번만");
        r.Info("6. BFS : 게임용 플로우 필드 1회 51마이크로초 → 거리만 구하는 경량 BFS 2.2마이크로초 (약 23배)");
        r.Info("7. 타워 : 모든 조합 → 남은 골드로 낼 수 있는 최대 점수가 현재 최선 이하면 가지째 제외");
        r.Info("8. 시도 횟수 : 상한 없음 → 첫 수 분기마다 " + (perRoot / 10000) + "만 회");
        r.Info("9. 스레드 : 1개 → CPU 코어 수−1개로 분기를 나눠 병렬 처리");
        r.Info("10. 실행 위치 : 메인 스레드(화면 멈춤·응답 없음) → 백그라운드 스레드 + 로딩바·R 취소");
        r.Info("결과 : 최악 약 10<sup>42</sup>초(사실상 무한) → 현재 시드당 약 " + Average(mazeSec, towerSec).ToString("0.0")
               + "초(스레드 " + threads + "개), 코어가 많을수록 짧아짐");
    }

    // 최솟값~최댓값 (같으면 하나), scale로 나눠 표시
    static string Range(List<double> v, double scale, string format)
    {
        double min = double.MaxValue, max = double.MinValue;
        foreach (double x in v) { if (x < min) min = x; if (x > max) max = x; }
        string a = (min / scale).ToString(format), b = (max / scale).ToString(format);
        return a == b ? a : a + "~" + b;
    }

    // 시드당 B + T 평균 시간
    static double Average(List<double> a, List<double> b)
    {
        double sum = 0;
        foreach (double x in a) sum += x;
        foreach (double x in b) sum += x;
        return sum / a.Count;
    }
}
