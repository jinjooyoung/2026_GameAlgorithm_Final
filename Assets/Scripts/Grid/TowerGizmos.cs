using UnityEngine;

// 타워 사거리 Scene 뷰 시각화 (순수 C#, static). GameManager.OnDrawGizmos에서 호출. (지침 2-4)
// 설치된 타워마다 종류 색으로 사거리 원 + 칸 표시.
public static class TowerGizmos
{
    const int Segments = 48;

    public static void Draw(TowerRegistry registry)
    {
        if (registry == null) return;
        foreach (TowerRecord t in registry.All)
        {
            Vector3 center = GridCoord.TileToWorld(t.tile, GridCoord.TopY + 0.07f);
            Gizmos.color = TowerColors.Of(t.type);
            Gizmos.DrawWireCube(center, new Vector3(0.8f, 0.01f, 0.8f));
            Circle(center, TowerData.Get(t.type).range * GridCoord.CellSize);
        }
    }

    static void Circle(Vector3 c, float r)
    {
        Vector3 prev = c + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= Segments; i++)
        {
            float a = i * Mathf.PI * 2f / Segments;
            Vector3 next = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}
