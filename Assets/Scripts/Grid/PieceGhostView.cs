using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 테트로미노 고스트(미리보기) 뷰 (순수 C#). 반투명 큐브 4개를 초록/빨강으로 표시.
public class PieceGhostView
{
    static readonly Color OkColor = new Color(0f, 1f, 0f, 0.5f);
    static readonly Color BadColor = new Color(1f, 0f, 0f, 0.5f);
    const float GhostY = 0.5f; // 바닥 위로 반쯤 솟아 보이게 (바닥 큐브와 z-fighting 방지)

    readonly MaterialLibrary materials;
    readonly Renderer[] cubes = new Renderer[4];

    public PieceGhostView(Transform parent, MaterialLibrary materials)
    {
        this.materials = materials;
        Transform root = new GameObject("PieceGhost").transform;
        root.SetParent(parent, false);
        for (int i = 0; i < cubes.Length; i++)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Ghost_{i}";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(root, false);
            go.transform.localScale = Vector3.one * 0.96f;
            cubes[i] = go.GetComponent<Renderer>();
            cubes[i].shadowCastingMode = ShadowCastingMode.Off;
        }
        Hide();
    }

    // cells: 고스트가 놓일 그리드 좌표 4개, ok: 배치 가능 여부
    public void Show(List<Vector2Int> cells, bool ok)
    {
        Material m = materials.Transparent(ok ? OkColor : BadColor);
        for (int i = 0; i < cubes.Length; i++)
        {
            cubes[i].gameObject.SetActive(true);
            cubes[i].transform.position = GridCoord.TileToWorld(cells[i], GhostY);
            cubes[i].sharedMaterial = m;
        }
    }

    public void Hide()
    {
        foreach (Renderer r in cubes) r.gameObject.SetActive(false);
    }
}
