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

    // 동종 블록 순서 중복 배제용 정렬 키 (고유 회전형이므로 키가 같으면 같은 4칸)
    public int Key => rotation * 1000000 + (anchor.y + 8) * 1000 + (anchor.x + 8);
}

// 평가를 통과한 후보 (배치 후 두 스폰 경로 합 / 짧은 쪽 경로)
public struct Candidate
{
    public Placement placement;
    public int sum;
    public int min;
}

// 탐색 상한 (프레임 멈춤 방지)
public class SolverLimits
{
    public int MaxEvaluations = 20000; // 배치 후 BFS(= 시도) 최대 횟수
}

// 탐색 결과와 통계 (HUD·Gizmo가 읽음)
public class SolveResult
{
    public readonly List<Placement> Placements = new List<Placement>(16); // 최적 배치 (배치 순서)
    public bool HasRun;
    public int PiecesAvailable;  // 실행 시점 남은 보유량 합
    public int StartSum;         // 실행 전 두 경로 합
    public int BestSum;          // 최적 해 두 경로 합
    public int BestMin;          // 최적 해의 짧은 쪽 경로
    public int Evaluations;      // 시도: 가상 배치 후 BFS 실행 횟수
    public int Nodes;            // 재귀 호출(탐색 노드) 수
    public int PrunedNoGain;     // 가지치기: 경로 합이 늘지 않음
    public int PrunedBlocked;    // 가지치기: 스폰 중 하나라도 길막
    public int PrunedDuplicate;  // 가지치기: 동종 블록 순서만 다른 중복
    public int SkippedFit;       // BFS 전 제외: 범위 밖·겹침·입구 앞 칸
    public bool HitLimit;        // 시도 상한 도달로 조기 종료했는가
    public double Milliseconds;

    public int PrunedTotal => PrunedNoGain + PrunedBlocked + PrunedDuplicate;

    public void Reset()
    {
        Placements.Clear();
        HasRun = false;
        PiecesAvailable = StartSum = BestSum = BestMin = 0;
        Evaluations = Nodes = PrunedNoGain = PrunedBlocked = PrunedDuplicate = SkippedFit = 0;
        HitLimit = false;
        Milliseconds = 0;
    }
}
