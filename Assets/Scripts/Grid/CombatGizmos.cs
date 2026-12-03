using UnityEngine;

// 타워 공격 Scene 뷰 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출.
// 타워마다 마지막으로 선택한 타깃까지 타워 색 선 → 타깃 선택(dist 우선) 규칙을 눈으로 확인.
public static class CombatGizmos
{
    public static void Draw(TowerRegistry towers, TowerAttackSystem attack)
    {
        if (towers == null || attack == null) return;
        foreach (TowerRecord t in towers.All)
        {
            if (!attack.LastTargets.TryGetValue(t.id, out MonsterAgent m) || !m.active) continue;
            Vector3 from = GridCoord.TileToWorld(t.tile, 0.9f);
            Vector3 to = new Vector3(m.pos.x * GridCoord.CellSize, 1.2f, m.pos.y * GridCoord.CellSize);
            Gizmos.color = TowerColors.Of(t.type);
            Gizmos.DrawLine(from, to);
            Gizmos.DrawWireSphere(to, 0.25f);
        }
    }
}
