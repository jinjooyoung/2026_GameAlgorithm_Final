using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 최단 경로 선 표시 (순수 C#). 스폰마다 LineRenderer 2개:
//  - 현재 경로(확정된 실제 필드): 흰색 반투명, 항상 표시
//  - 미리보기 경로(배치 후 임시 필드): 노랑, 고스트가 배치 가능일 때만 표시
// 선은 필요한 개수만큼 지연 생성한다 (스폰 수 = 선 수).
public class PathLineView
{
    const float CurrentY = 0.58f;
    const float PreviewY = 0.62f;

    readonly Transform parent;
    readonly Material currentMat;
    readonly Material previewMat;
    readonly List<LineRenderer> current = new List<LineRenderer>();
    readonly List<LineRenderer> preview = new List<LineRenderer>();

    public PathLineView(Transform parent, MaterialLibrary materials)
    {
        this.parent = parent;
        currentMat = materials.Transparent(new Color(1f, 1f, 1f, 0.6f));
        previewMat = materials.Opaque(Color.yellow);
    }

    // 스폰별 현재 경로 전체 갱신 (남는 선은 숨김)
    public void SetCurrent(List<List<Vector2Int>> routes)
    {
        for (int i = 0; i < routes.Count; i++) Apply(Get(current, i, false), routes[i], CurrentY);
        for (int i = routes.Count; i < current.Count; i++) current[i].enabled = false;
    }

    public void SetPreview(int index, List<Vector2Int> path) { Apply(Get(preview, index, true), path, PreviewY); }

    public void HidePreview()
    {
        foreach (LineRenderer lr in preview) lr.enabled = false;
    }

    // 경로 타일 중심을 순서대로 이어서 그림 (2칸 미만이면 숨김)
    static void Apply(LineRenderer lr, List<Vector2Int> path, float y)
    {
        if (path == null || path.Count < 2) { lr.enabled = false; return; }
        lr.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++) lr.SetPosition(i, GridCoord.TileToWorld(path[i], y));
        lr.enabled = true;
    }

    LineRenderer Get(List<LineRenderer> list, int index, bool isPreview)
    {
        while (list.Count <= index)
            list.Add(Create(isPreview ? "PreviewPath_" + list.Count : "CurrentPath_" + list.Count,
                            isPreview ? previewMat : currentMat, isPreview ? 0.15f : 0.1f));
        return list[index];
    }

    LineRenderer Create(string name, Material material, float width)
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
