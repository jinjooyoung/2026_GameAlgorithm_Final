using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 최단 경로 선 표시 (순수 C#). LineRenderer 2개:
//  - 현재 경로(확정된 실제 필드): 흰색 반투명, 항상 표시
//  - 미리보기 경로(배치 후 임시 필드): 노랑, 고스트가 배치 가능일 때만 표시
public class PathLineView
{
    const float CurrentY = 0.58f;
    const float PreviewY = 0.62f;

    readonly LineRenderer current;
    readonly LineRenderer preview;

    public PathLineView(Transform parent, MaterialLibrary materials)
    {
        current = Create(parent, "CurrentPath", materials.Transparent(new Color(1f, 1f, 1f, 0.6f)), 0.1f);
        preview = Create(parent, "PreviewPath", materials.Opaque(Color.yellow), 0.15f);
    }

    public void SetCurrent(List<Vector2Int> path) { Apply(current, path, CurrentY); }
    public void SetPreview(List<Vector2Int> path) { Apply(preview, path, PreviewY); }
    public void HidePreview() { preview.enabled = false; }

    // 경로 타일 중심을 순서대로 이어서 그림 (2칸 미만이면 숨김)
    static void Apply(LineRenderer lr, List<Vector2Int> path, float y)
    {
        if (path == null || path.Count < 2) { lr.enabled = false; return; }
        lr.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++) lr.SetPosition(i, GridCoord.TileToWorld(path[i], y));
        lr.enabled = true;
    }

    static LineRenderer Create(Transform parent, string name, Material material, float width)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.sharedMaterial = material;
        lr.widthMultiplier = width;
        lr.useWorldSpace = true;
        lr.numCornerVertices = 2;
        lr.shadowCastingMode = ShadowCastingMode.Off;
        lr.receiveShadows = false;
        lr.positionCount = 0;
        lr.enabled = false;
        return lr;
    }
}
