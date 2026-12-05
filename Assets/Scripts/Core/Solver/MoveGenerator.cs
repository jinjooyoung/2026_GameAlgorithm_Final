using System.Collections.Generic;
using UnityEngine;

// 백트래킹 후보 배치 생성 (순수 C#). 9단계 가지치기 ①.
// 블록 4칸 중 하나라도 '현재 최단 경로 칸'을 덮는 배치만 만든다.
//  → 경로를 하나도 덮지 않으면 그 경로가 그대로 남아 거리가 절대 늘지 않으므로(가지치기 ②에서 어차피 탈락) 미리 제외.
// 덮을 경로 칸 r과 블록 셀 c에서 앵커 = r - c 로 역산. 같은 (회전, 앵커)는 도장 배열로 1번만 (HashSet 할당 없음).
public class MoveGenerator
{
    const int Pad = 4; // 앵커가 음수가 될 수 있으므로 도장 배열 여유
    readonly List<int> route = new List<int>(128);
    int[,,] stamp;
    int stampId;

    // 노드마다 1회: 현재 상태(dist)의 두 경로 칸 수집
    // 스폰마다 dist가 1씩 줄어드는 이웃을 우→상→하→좌 순으로 따라감 (= FlowField.ExtractPath와 같은 경로)
    // 스폰·심장 칸은 어차피 배치 불가라 제외
    public void CollectRoutes(SolverState s, int[] dist)
    {
        route.Clear();
        foreach (int spawn in s.Spawns)
        {
            int cur = spawn;
            while (dist[cur] > 0)
            {
                int next = -1;
                for (int d = 0; d < 4 && next < 0; d++)
                {
                    int n = s.Neighbor(cur, d);
                    if (n >= 0 && dist[n] == dist[cur] - 1) next = n;
                }
                cur = next;
                if (cur != s.Heart) route.Add(cur);
            }
        }
    }

    // 종류 하나의 후보를 output 뒤에 추가 (CollectRoutes 이후 호출). 반환 = 배치 불가로 제외한 수
    public int AddCandidates(SolverState s, PieceType type, List<Candidate> output)
    {
        EnsureStamp(s.W, s.H);
        stampId++;
        int skipped = 0;
        int rotations = TetrominoData.RotationCount(type);
        for (int rot = 0; rot < rotations; rot++)
        {
            Vector2Int[] shape = TetrominoData.Cells(type, rot);
            foreach (int r in route)
                foreach (Vector2Int c in shape)
                {
                    Vector2Int a = new Vector2Int(r % s.W - c.x, r / s.W - c.y);
                    if (stamp[rot, a.x + Pad, a.y + Pad] == stampId) continue;
                    stamp[rot, a.x + Pad, a.y + Pad] = stampId;
                    if (!Fits(s, shape, a)) { skipped++; continue; }
                    output.Add(new Candidate { placement = new Placement(type, rot, a) });
                }
        }
        return skipped;
    }

    // [11단계 정확 모드] 경로와 무관하게 놓을 수 있는 모든 (회전, 앵커) — 소형 맵 완전탐색 비교용. 반환 = 제외 수
    public int AddAllCandidates(SolverState s, PieceType type, List<Candidate> output)
    {
        int skipped = 0;
        for (int rot = 0; rot < TetrominoData.RotationCount(type); rot++)
            for (int x = 0; x < s.W; x++)
                for (int y = 0; y < s.H; y++)
                {
                    Vector2Int a = new Vector2Int(x, y);
                    if (Fits(s, TetrominoData.Cells(type, rot), a)) output.Add(new Candidate { placement = new Placement(type, rot, a) });
                    else skipped++;
                }
        return skipped;
    }

    // 범위 안 + 4칸 모두 Free (Empty && 입구 앞 칸 아님) — PiecePlacement.CheckFit과 같은 규칙 (무작위 기준선도 사용)
    public static bool Fits(SolverState s, Vector2Int[] shape, Vector2Int anchor)
    {
        foreach (Vector2Int c in shape)
        {
            Vector2Int p = anchor + c;
            if (!s.InBounds(p) || !s.Free[s.Index(p)]) return false;
        }
        return true;
    }

    void EnsureStamp(int w, int h)
    {
        w += Pad * 2;
        h += Pad * 2;
        if (stamp != null && stamp.GetLength(1) == w && stamp.GetLength(2) == h) return;
        stamp = new int[4, w, h];
        stampId = 0;
    }
}
