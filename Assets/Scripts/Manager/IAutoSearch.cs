// B키·T키 자동 배치 탐색의 공통 진행도 (순수 C# 인터페이스). 로딩 UI(AutoMazeLoadingView)와 GameManager가 읽는다.
public interface IAutoSearch
{
    bool Running { get; }
    float Progress { get; }        // 0~1 = 끝난 첫 수 분기 / 전체 분기
    int RootsDone { get; }
    int RootsTotal { get; }
    double ElapsedSeconds { get; }
    string Title { get; }          // "미로 백트래킹 탐색 중…" 등
    string BestLabel { get; }      // "현재 최선 128칸" 등
    void Cancel();
}
