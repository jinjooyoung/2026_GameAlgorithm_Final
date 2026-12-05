using System.Collections.Generic;

// [11단계] T키 무작위 기준선 (순수 C#, static). 기획서 13.2를 T키에도 적용.
// 같은 노출 모델·골드에서, 살 수 있고 빈 칸인 후보 중 무작위로 하나씩 설치 → 더 살 수 없을 때까지. 점수는 같은 평가 함수.
// 회차 r의 시드 = baseSeed + r (재현 가능).
public static class TowerRandomBaseline
{
    public static void Run(ExposureModel model, int gold, int baseSeed, int runs, out float average, out float best)
    {
        TowerPlanState s = new TowerPlanState();
        List<int> pool = new List<int>(model.CandidateIds.Count);
        double total = 0;
        best = 0f;
        for (int r = 0; r < runs; r++)
        {
            System.Random rng = new System.Random(baseSeed + r);
            s.Begin(model, gold);
            while (true)
            {
                pool.Clear();
                foreach (int id in model.CandidateIds)
                    if (s.Free[model.CellOf(id)] && model.CostOf(id) <= s.Gold) pool.Add(id);
                if (pool.Count == 0) break;
                int pick = pool[rng.Next(pool.Count)];
                s.Place(pick, s.Marginal(pick));
            }
            total += s.Score;
            if (s.Score > best) best = s.Score;
        }
        average = runs > 0 ? (float)(total / runs) : 0f;
    }
}
