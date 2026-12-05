using System.Collections.Generic;
using UnityEngine;

// 설치된 타워 1개의 데이터
public struct TowerRecord
{
    public int id;
    public TowerType type;
    public Vector2Int tile;
}

// 설치된 타워 목록 (순수 C#). 그리드 칸의 towerId와 짝을 이룬다.
// 8단계 전투(타깃·공격), 10단계 T키 자동 배치가 이 목록을 데이터로 사용한다.
public class TowerRegistry
{
    readonly List<TowerRecord> towers = new List<TowerRecord>();
    int nextId;

    public IReadOnlyList<TowerRecord> All => towers;
    public int Count => towers.Count;
    public int NextId => nextId; // 12단계 되돌리기: 설치 전후 값으로 새 타워 ID 범위를 기록

    public int Add(TowerType type, Vector2Int tile)
    {
        int id = nextId++;
        towers.Add(new TowerRecord { id = id, type = type, tile = tile });
        return id;
    }

    public bool TryGet(int id, out TowerRecord record)
    {
        foreach (TowerRecord t in towers)
            if (t.id == id) { record = t; return true; }
        record = default;
        return false;
    }

    public bool Remove(int id)
    {
        for (int i = 0; i < towers.Count; i++)
            if (towers[i].id == id) { towers.RemoveAt(i); return true; }
        return false;
    }

    public void Clear()
    {
        towers.Clear();
        nextId = 0;
    }
}
