using System.Collections.Generic;
using UnityEngine;

// 10단계 T키 자동 타워 배치의 데이터 타입 모음 (순수 C#).

// 타워 1개 설치 = 종류 + 칸
public struct TowerPick
{
    public TowerType type;
    public Vector2Int tile;

    public TowerPick(TowerType type, Vector2Int tile)
    {
        this.type = type;
        this.tile = tile;
    }
}

// 평가를 통과한 후보 (후보 번호 = 칸 번호 × 3 + 종류, 현재 상태에서의 한계 점수와 한계 점수/가격)
public struct TowerCandidate
{
    public int id;
    public int cost;
    public float marginal;
    public float ratio;
}

// 탐색 설정 (B키와 같은 방식: 시간 상한 없음, 첫 수 분기당 시도 상한)
public class TowerPlanLimits
{
    public int PerRootEvaluations = 20000;                                             // 첫 수 분기 1개당 시도(한계 점수 계산) 상한
    public int ThreadCount = System.Math.Max(1, System.Environment.ProcessorCount - 1); // 워커 스레드 수
}

// 탐색 결과와 통계 (HUD·Gizmo가 읽음). 워커마다 쌓은 뒤 Add로 합산한다.
public class TowerPlanResult
{
    public readonly List<TowerPick> Picks = new List<TowerPick>(32); // 최종 채택 조합 (설치 순서)
    public bool HasRun, Cancelled;
    public string Error;
    public int GoldStart, GoldLeft;
    public float BestScore;                                   // 백트래킹 최선 점수 (새로 설치할 타워의 노출 점수 합)
    public float GreedyScore;                                 // 탐욕해 점수 (= 정렬 1순위만 따라간 첫 딥다이브)
    public int GreedyCount, GreedyGoldLeft;
    public float FinalPassGain;                               // 마무리 재탐색으로 늘어난 점수
    public float SpeedAvg, HpAvg;                             // 웨이브 마릿수 가중 평균
    public float[] EffectiveDps = new float[TowerData.TypeCount];
    public int PathTiles, Candidates;                         // 점수에 쓰인 경로 칸 수 / 후보 (칸, 종류) 수
    public int Evaluations, Nodes, PrunedBound, PrunedGold, PrunedDuplicate;
    public int RootsTotal, RootsDone, RootsHitLimit, Threads;
    public double Milliseconds;

    public int PrunedTotal => PrunedBound + PrunedDuplicate; // 골드 부족은 B키의 '배치 불가 제외'처럼 따로 표시

    public void Add(TowerPlanResult o)
    {
        Evaluations += o.Evaluations;
        Nodes += o.Nodes;
        PrunedBound += o.PrunedBound;
        PrunedGold += o.PrunedGold;
        PrunedDuplicate += o.PrunedDuplicate;
        RootsHitLimit += o.RootsHitLimit;
    }

    public void ResetStats()
    {
        Evaluations = Nodes = PrunedBound = PrunedGold = PrunedDuplicate = RootsHitLimit = 0;
    }
}
