using System.Collections.Generic;
using UnityEngine;

// 설치된 타워의 3D 뷰 관리 (순수 C#). 타워 id별 GameObject 생성/파괴.
// 구조: 루트(칸 위치, y=0) └ Tier0 실린더(1, 0.2, 1, 중심 y=0.7, 종류 색).
// 이후 강화가 생기면 루트 아래에 더 작고 낮은 실린더(Tier1, Tier2…)를 위로 쌓아 비주얼만 바꾸는 구조.
public class TowerViewSet
{
    const float BaseY = 0.7f; // 큐브 윗면(0.5) + 실린더 반높이(0.2)

    readonly Transform root;
    readonly MaterialLibrary materials;
    readonly Dictionary<int, GameObject> views = new Dictionary<int, GameObject>();

    public TowerViewSet(Transform parent, MaterialLibrary materials)
    {
        this.materials = materials;
        root = new GameObject("Towers").transform;
        root.SetParent(parent, false);
    }

    public void Create(int id, TowerType type, Vector2Int tile)
    {
        GameObject tower = new GameObject($"Tower_{id}_{type}");
        tower.transform.SetParent(root, false);
        tower.transform.position = GridCoord.TileToWorld(tile, 0f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "Tier0";
        Object.Destroy(body.GetComponent<Collider>());
        body.transform.SetParent(tower.transform, false);
        body.transform.localPosition = new Vector3(0f, BaseY, 0f);
        body.transform.localScale = new Vector3(1f, 0.2f, 1f);
        body.GetComponent<Renderer>().sharedMaterial = materials.Opaque(TowerColors.Of(type));
        views[id] = tower;
    }

    public void Destroy(int id)
    {
        if (!views.TryGetValue(id, out GameObject go)) return;
        Object.Destroy(go);
        views.Remove(id);
    }

    public void Clear()
    {
        foreach (GameObject go in views.Values) Object.Destroy(go);
        views.Clear();
    }
}
