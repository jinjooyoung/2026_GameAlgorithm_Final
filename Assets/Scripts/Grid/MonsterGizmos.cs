using UnityEngine;

// 몬스터 Scene 뷰 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출.
// 몬스터마다 현재 소속 타일(자홍 사각형) + 현재 위치 → 다음 타일(flow 방향) 중심까지 선.
public static class MonsterGizmos
{
    public static void Draw(MonsterSystem monsters, FlowField field)
    {
        if (monsters == null || field == null) return;
        float h = GridCoord.TopY + 0.08f;
        foreach (MonsterAgent a in monsters.Agents)
        {
            if (!a.active) continue;
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(GridCoord.TileToWorld(a.tile, h), new Vector3(0.9f, 0.02f, 0.9f));
            if (!field.TryNext(a.tile, out Vector2Int next)) continue;
            Vector3 pos = new Vector3(a.pos.x * GridCoord.CellSize, h, a.pos.y * GridCoord.CellSize);
            Gizmos.color = Color.white;
            Gizmos.DrawLine(pos, GridCoord.TileToWorld(next, h));
        }
    }
}
