// 셀 타입과 셀 데이터 (순수 C#). GridData의 Cell[,] 배열 원소.
public enum CellType
{
    Empty,  // 빈 칸: 이동 가능, 타워 불가
    Wall,   // 고정 외벽: 이동 불가, 타워 가능
    Block,  // 테트로미노 블록: 이동 불가, 타워 가능
    Spawn,  // 몬스터 입구: 이동 가능
    Heart   // 심장(목표): 이동 가능(도착점)
}

public struct Cell
{
    public CellType type;
    public int blockId; // 어느 테트로미노에 속하는지 (-1 = 없음), 회수용
    public int towerId; // 설치된 타워 id (-1 = 없음)
    public PieceType piece; // Block일 때 테트로미노 종류 (색칠·회수 시 손패 반환용)

    public static Cell Make(CellType type)
    {
        return new Cell { type = type, blockId = -1, towerId = -1 };
    }
}
