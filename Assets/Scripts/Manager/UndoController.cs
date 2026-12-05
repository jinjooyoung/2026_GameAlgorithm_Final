using UnityEngine;

// [12단계] 되돌리기 파사드 (순수 C#). GameManager가 생성해 배치 직후 Record, 되돌리기 키에 Undo를 호출한다.
// 기록(UndoHistory = Stack)과 실제 되돌리기(블록 삭제·보유량 반환 / 타워 철거·전액 환불)를 연결한다.
// 단계가 바뀌거나 리셋되면 Clear → 스택에는 항상 '현재 단계에서 한 배치'만 남는다.
public class UndoController
{
    readonly UndoHistory history = new UndoHistory();

    public int Count => history.Count;

    public void Clear() { history.Clear(); }

    // 배치 전후 ID로 기록 (새로 생긴 ID가 없으면 기록 안 함)
    public void Record(UndoKind kind, int fromId, int toId, string tag = null)
    {
        if (toId > fromId) history.Push(new UndoEntry { Kind = kind, FromId = fromId, ToId = toId, Tag = tag });
    }

    // 마지막 기록부터 Pop해 되돌림. 우클릭 회수·철거로 이미 사라진 대상뿐인 기록은 건너뛰고 다음 기록을 꺼낸다.
    // 반환: 토스트 문구 (되돌릴 것이 없으면 null). blocksRemoved: 블록을 지웠는지 (BFS 재계산 필요)
    public string Undo(GridData grid, Hand hand, PlayerState player, TowerBuilder towers, out bool blocksRemoved)
    {
        blocksRemoved = false;
        while (history.TryPop(out UndoEntry e))
        {
            string label = e.Kind == UndoKind.Blocks ? UndoBlocks(e, grid, hand) : UndoTowers(e, grid, player, towers);
            if (label == null) continue; // 이미 없는 대상 → 다음 기록
            blocksRemoved = e.Kind == UndoKind.Blocks;
            return "되돌림 : " + label + " (남은 기록 " + history.Count + "개)";
        }
        return null;
    }

    // 블록 삭제 + 보유량 반환
    static string UndoBlocks(UndoEntry e, GridData grid, Hand hand)
    {
        int count = 0;
        PieceType last = PieceType.I;
        for (int id = e.FromId; id < e.ToId; id++)
        {
            if (!BlockEditor.Remove(grid, id, out PieceType piece)) continue;
            hand.Return(piece);
            last = piece;
            count++;
        }
        if (count == 0) return null;
        if (e.Tag != null) return e.Tag + " (블록 " + count + "개)";
        return count == 1 ? last + "블록" : "블록 " + count + "개";
    }

    // 타워 철거 + 설치 가격 전액 환불
    static string UndoTowers(UndoEntry e, GridData grid, PlayerState player, TowerBuilder towers)
    {
        int count = 0, refund = 0;
        TowerType last = TowerType.Arrow;
        for (int id = e.FromId; id < e.ToId; id++)
        {
            if (!towers.UndoPlace(grid, player, id, out TowerType type)) continue;
            refund += TowerData.Get(type).cost;
            last = type;
            count++;
        }
        if (count == 0) return null;
        string what = e.Tag != null ? e.Tag + " (타워 " + count + "기)" : count == 1 ? TowerData.Get(last).shortName + " 타워" : "타워 " + count + "기";
        return what + ", " + refund + "G 환불";
    }
}
