using UnityEngine;

// 몬스터 1마리의 데이터 (순수 C#). 풀에서 재사용되며 GameObject와 분리되어 있다.
// pos는 타일 좌표 공간(1 = 한 칸)의 위치이고, 월드 변환은 뷰가 담당한다.
public class MonsterAgent
{
    public int id;           // 풀 슬롯 번호 (뷰 인덱스와 동일)
    public int spawnOrder;   // 스폰 순번 (타깃 동점 시 우선순위, 8단계)
    public MonsterType type;
    public int hp;
    public int maxHp;
    public Vector2Int tile;  // 현재 소속 타일: 다음 타일 중심에 도착하기 전까지 바뀌지 않음 (기획서 7.4)
    public Vector2 pos;      // 현재 위치 (타일 좌표 공간)
    public bool active;

    public void Init(int order, MonsterType t, Vector2Int spawn)
    {
        spawnOrder = order;
        type = t;
        maxHp = MonsterData.Get(t).hp;
        hp = maxHp;
        tile = spawn;
        pos = spawn;
        active = true;
    }
}
