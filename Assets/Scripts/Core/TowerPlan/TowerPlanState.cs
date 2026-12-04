// 10단계 T키 백트래킹 가상 상태 (순수 C#). 실제 타워 GameObject·실제 골드는 건드리지 않는다.
// 남은 골드 + 칸 점유(Free) + 경로 칸별 기여 목록(TileStacks) + 현재 점수. Place/Undo로 선택·복원한다.
// 스레드마다 하나씩 소유(공유 없음). 탐색 중 할당 0.
public class TowerPlanState
{
    public ExposureModel Model { get; private set; }
    public int Gold { get; private set; }
    public float Score { get; private set; }  // 이번 탐색에서 새로 놓은 타워의 점수 합 (기존 타워 제외)
    public bool[] Free;
    TileStacks stacks;

    // 모델 초기 상태 복사 (+ 마무리 재탐색용으로 미리 놓을 타워들: 커버만 반영, 골드·점수는 기준점으로 둠)
    public void Begin(ExposureModel model, int gold, System.Collections.Generic.List<int> preplaced = null)
    {
        Model = model;
        Gold = gold;
        if (Free == null || Free.Length != model.InitialFree.Length) Free = new bool[model.InitialFree.Length];
        if (stacks == null || stacks.Tiles != model.Initial.Tiles) stacks = new TileStacks(model.Initial.Tiles);
        System.Array.Copy(model.InitialFree, Free, Free.Length);
        stacks.CopyFrom(model.Initial);
        if (preplaced != null) foreach (int id in preplaced) Place(id, 0f);
        Gold = gold;   // 미리 놓은 타워 값은 이미 gold에 반영돼 있음
        Score = 0f;
    }

    // 현재 상태에서 후보 id를 놓았을 때 늘어나는 점수 = 덮는 경로 칸마다 칸 점수 증가량의 합
    public float Marginal(int id)
    {
        int start = Model.CovStart(id), len = Model.CovLen(id);
        float gain = 0f;
        for (int i = start; i < start + len; i++) gain += stacks.Gain(Model.Covered(i), Model.ValueAt(id, i));
        return gain;
    }

    public void Place(int id, float gain) { Write(id, +1); Gold -= Model.CostOf(id); Score += gain; }
    public void Undo(int id, float gain) { Write(id, -1); Gold += Model.CostOf(id); Score -= gain; }

    void Write(int id, int delta)
    {
        Free[Model.CellOf(id)] = delta < 0;
        if (delta > 0) Model.Insert(stacks, id);
        else Model.Remove(stacks, id);
    }
}
