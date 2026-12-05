using System.Collections.Generic;

// 되돌리기 기록 종류: 블록(미로 배치 단계) / 타워(타워 배치 단계)
public enum UndoKind { Blocks, Towers }

// 배치 기록 1개. 한 번의 동작으로 생긴 ID 범위 [FromId, ToId) — 수동 배치는 1개, B/T 자동 배치는 결과 전체를 묶음
public struct UndoEntry
{
    public UndoKind Kind;
    public int FromId, ToId;
    public string Tag; // 자동 배치면 "B 자동 배치" / "T 자동 배치", 수동이면 null
}

// [12단계] 되돌리기 기록 (순수 C#). 수업 Lesson1의 Stack(LIFO) 그대로:
// 배치할 때마다 Push → Ctrl+Z(에디터는 Z)마다 가장 마지막 기록부터 Pop.
public class UndoHistory
{
    readonly Stack<UndoEntry> stack = new Stack<UndoEntry>();

    public int Count => stack.Count;

    public void Push(UndoEntry entry) { stack.Push(entry); }

    public bool TryPop(out UndoEntry entry)
    {
        if (stack.Count == 0) { entry = default; return false; }
        entry = stack.Pop();
        return true;
    }

    public void Clear() { stack.Clear(); }
}
