using System.Collections.Generic;
using UnityEngine;

// 9단계 B키 백트래킹 솔버의 데이터 타입 모음 (순수 C#).

// 블록 1개 배치 = 종류 + 회전 + 앵커 (PiecePlacement.GetCells로 실제 4칸 계산)
public struct Placement
{
    public PieceType type;
    public int rotation;
    public Vector2Int anchor;

    public Placement(PieceType type, int rotation, Vector2Int anchor)
    {
        this.type = type;
        this.rotation = rotation;
        this.anchor = anchor;
    }
}

// 평가를 통과한 후보 (배치 후 두 스폰 경로 합 / 짧은 쪽 경로)
public struct Candidate
{
    public Placement placement;
    public int sum;
    public int min;
}

// 탐색 설정. 시간 상한 없음(모든 첫 수 분기를 끝까지) — 너무 오래 걸리면 분기당 시도를 줄인다.
public class SolverLimits
{
    public int PerRootEvaluations = 20000;                                         // 첫 수 분기(하위 트리) 1개당 시도 상한
    public int ThreadCount = System.Math.Max(1, System.Environment.ProcessorCount - 1); // 워커 스레드 수
}

// 탐색 결과와 통계 (HUD·Gizmo가 읽음). 워커마다 하나씩 쌓은 뒤 Add로 합산한다.
public class SolveResult
{
    public readonly List<Placement> Placements = new List<Placement>(16); // 최적 배치 (배치 순서)
    public bool HasRun, Cancelled;
    public string Error;
    public int PiecesAvailable;  // 실행 시점 남은 보유량 합
    public int StartSum;         // 실행 전 두 경로 합
    public int BestSum;          // 최적 해 두 경로 합
    public int BestMin;          // 최적 해의 짧은 쪽 경로
    public int Evaluations;      // 시도: 가상 배치 후 BFS 실행 횟수
    public int Nodes;            // 재귀 호출(탐색 노드) 수
    public int PrunedNoGain;     // 가지치기: 경로 합이 늘지 않음
    public int PrunedBlocked;    // 가지치기: 스폰 중 하나라도 길막
    public int PrunedDuplicate;  // 가지치기: 이미 본 맵 상태 (순서만 다른 같은 배치 집합)
    public int SkippedFit;       // BFS 전 제외: 범위 밖·겹침·입구 앞 칸
    public int RootsTotal, RootsDone, RootsHitLimit; // 첫 수 분기 수 / 끝난 수 / 시도 상한에 걸린 수
    public int Threads;
    public int FinalPassGain;    // 마무리 재탐색(남은 블록으로 다시 탐색)으로 늘어난 경로 합
    public int GreedySum, GreedyCount; // [11단계] 초기 탐욕해 경로 합·블록 수 (13.1)
    public double Milliseconds;

    public int PrunedTotal => PrunedNoGain + PrunedBlocked + PrunedDuplicate;

    public void Add(SolveResult o)
    {
        Evaluations += o.Evaluations;
        Nodes += o.Nodes;
        PrunedNoGain += o.PrunedNoGain;
        PrunedBlocked += o.PrunedBlocked;
        PrunedDuplicate += o.PrunedDuplicate;
        SkippedFit += o.SkippedFit;
        RootsHitLimit += o.RootsHitLimit;
    }

    public void Reset()
    {
        Placements.Clear();
        HasRun = Cancelled = false;
        Error = null;
        PiecesAvailable = StartSum = BestSum = BestMin = 0;
        Evaluations = Nodes = PrunedNoGain = PrunedBlocked = PrunedDuplicate = SkippedFit = 0;
        RootsTotal = RootsDone = RootsHitLimit = Threads = FinalPassGain = GreedySum = GreedyCount = 0;
        Milliseconds = 0;
    }
}
