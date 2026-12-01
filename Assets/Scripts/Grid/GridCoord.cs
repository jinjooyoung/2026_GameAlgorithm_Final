using UnityEngine;

// 타일 ↔ 월드 좌표 변환과 마우스 → 타일 계산 (순수 C#, static).
// 콜라이더 없이 카메라 레이를 타일 윗면(y=0.5) 평면과 교차시켜 계산한다.
public static class GridCoord
{
    public const float CellSize = 1f;
    public const float TopY = 0.5f; // 큐브(높이 1, 중심 y=0) 윗면

    public static Vector3 TileToWorld(Vector2Int t, float y = 0f)
    {
        return new Vector3(t.x * CellSize, y, t.y * CellSize);
    }

    public static Vector2Int WorldToTile(Vector3 w)
    {
        return new Vector2Int(Mathf.RoundToInt(w.x / CellSize), Mathf.RoundToInt(w.z / CellSize));
    }

    // 화면 좌표 → y=TopY 평면 교점
    public static bool ScreenToPlane(Camera cam, Vector2 screen, out Vector3 hit)
    {
        Ray ray = cam.ScreenPointToRay(screen);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, TopY, 0f));
        if (plane.Raycast(ray, out float d))
        {
            hit = ray.GetPoint(d);
            return true;
        }
        hit = Vector3.zero;
        return false;
    }

    // 화면 좌표 → 그리드 타일 (맵 밖이면 false)
    public static bool ScreenToTile(Camera cam, Vector2 screen, GridData g, out Vector2Int tile)
    {
        tile = Vector2Int.zero;
        if (!ScreenToPlane(cam, screen, out Vector3 hit)) return false;
        tile = WorldToTile(hit);
        return g.InBounds(tile);
    }
}
