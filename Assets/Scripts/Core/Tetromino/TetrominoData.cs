using System.Collections.Generic;
using UnityEngine;

public enum PieceType { I, O, T, S, Z, J, L }

// 테트로미노 형태/회전 정의 (순수 C#, static).
// 시작 시 4방향 회전형을 미리 계산하고 중복을 제거한다. 회전 인덱스 +1 = 반시계 90°.
public static class TetrominoData
{
    public const int TypeCount = 7;

    // 기준 셀 좌표 (기획서 4.1)
    static readonly Vector2Int[][] BaseCells =
    {
        new[] { V(0, 0), V(1, 0), V(2, 0), V(3, 0) }, // I
        new[] { V(0, 0), V(1, 0), V(0, 1), V(1, 1) }, // O
        new[] { V(0, 0), V(1, 0), V(2, 0), V(1, 1) }, // T
        new[] { V(1, 0), V(2, 0), V(0, 1), V(1, 1) }, // S
        new[] { V(0, 0), V(1, 0), V(1, 1), V(2, 1) }, // Z
        new[] { V(0, 0), V(0, 1), V(1, 0), V(2, 0) }, // J
        new[] { V(0, 0), V(1, 0), V(2, 0), V(2, 1) }, // L
    };

    // rotations[종류][회전] = 정규화된 셀 4개 (BaseCells 다음에 선언해야 초기화 순서가 맞음)
    static readonly Vector2Int[][][] Rotations = BuildAll();

    public static int RotationCount(PieceType t) { return Rotations[(int)t].Length; }
    public static Vector2Int[] Cells(PieceType t, int rot) { return Rotations[(int)t][rot]; }

    static Vector2Int[][][] BuildAll()
    {
        Vector2Int[][][] all = new Vector2Int[TypeCount][][];
        for (int i = 0; i < TypeCount; i++) all[i] = BuildRotations(BaseCells[i]);
        return all;
    }

    // 반시계 90°씩 4번 돌리며 처음 보는 형태만 추가 (I/S/Z → 2개, O → 1개, T/J/L → 4개)
    static Vector2Int[][] BuildRotations(Vector2Int[] cells)
    {
        List<Vector2Int[]> list = new List<Vector2Int[]>();
        Vector2Int[] cur = Normalize(cells);
        for (int r = 0; r < 4; r++)
        {
            Vector2Int[] shape = cur;
            if (!list.Exists(s => SameShape(s, shape))) list.Add(shape);
            cur = Normalize(RotateCCW(cur));
        }
        return list.ToArray();
    }

    // (x, y) → (-y, x)
    static Vector2Int[] RotateCCW(Vector2Int[] cells)
    {
        Vector2Int[] r = new Vector2Int[cells.Length];
        for (int i = 0; i < cells.Length; i++) r[i] = new Vector2Int(-cells[i].y, cells[i].x);
        return r;
    }

    // 최솟값을 0으로 옮기고 (y, x) 순으로 정렬 → 같은 형태는 같은 배열이 됨
    static Vector2Int[] Normalize(Vector2Int[] cells)
    {
        int minX = int.MaxValue, minY = int.MaxValue;
        foreach (Vector2Int c in cells) { minX = Mathf.Min(minX, c.x); minY = Mathf.Min(minY, c.y); }
        Vector2Int[] n = new Vector2Int[cells.Length];
        for (int i = 0; i < cells.Length; i++) n[i] = new Vector2Int(cells[i].x - minX, cells[i].y - minY);
        System.Array.Sort(n, (a, b) => a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
        return n;
    }

    static bool SameShape(Vector2Int[] a, Vector2Int[] b)
    {
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
        return true;
    }

    static Vector2Int V(int x, int y) { return new Vector2Int(x, y); }
}
