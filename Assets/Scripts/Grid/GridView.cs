using System.Collections.Generic;
using UnityEngine;

// GridData를 읽어 기본 도형(Cube/Sphere)으로 그리는 뷰 (순수 C#).
// 색별 공유 머티리얼을 쓰고, 기본 도형의 Collider는 모두 제거한다.
public class GridView
{
    static readonly Color FloorColor = Hex("#808080");
    static readonly Color WallColor = Hex("#111111");
    static readonly Color BlockColor = Hex("#DDDDDD"); // 임시: 2단계에서 종류별 색으로 교체
    static readonly Color HeartColor = Hex("#FF8C00");
    static readonly Color HoverColor = Hex("#FFFF00");

    readonly Transform root;
    readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
    Material baseMaterial; // 기본 Primitive 머티리얼(URP Lit) — 복제 원본
    GameObject[,] tiles;
    GameObject heart;
    GameObject hover;

    public GridView(Transform parent)
    {
        root = new GameObject("GridView").transform;
        root.SetParent(parent, false);
    }

    // 전체 타일 오브젝트 생성 (스테이지 시작/리셋 시)
    public void Build(GridData g)
    {
        Clear();
        tiles = new GameObject[g.Width, g.Height];
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Vector2Int p = new Vector2Int(x, y);
                tiles[x, y] = Create(PrimitiveType.Cube, $"Tile_{x}_{y}", GridCoord.TileToWorld(p), Vector3.one);
            }
        heart = Create(PrimitiveType.Sphere, "Heart", Vector3.zero, Vector3.one * 0.8f);
        heart.GetComponent<Renderer>().sharedMaterial = Mat(HeartColor);
        hover = Create(PrimitiveType.Cube, "Hover", Vector3.zero, new Vector3(0.9f, 0.05f, 0.9f));
        hover.GetComponent<Renderer>().sharedMaterial = Mat(HoverColor);
        hover.SetActive(false);
        Refresh(g);
    }

    // 셀 타입에 맞게 색/심장 위치 갱신
    public void Refresh(GridData g)
    {
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Color c = ColorOf(g.TypeAt(new Vector2Int(x, y)));
                tiles[x, y].GetComponent<Renderer>().sharedMaterial = Mat(c);
            }
        heart.transform.position = GridCoord.TileToWorld(g.Heart, 0.9f);
    }

    // 마우스가 가리키는 타일 하이라이트
    public void SetHover(bool show, Vector2Int tile)
    {
        if (hover == null) return;
        hover.SetActive(show);
        if (show) hover.transform.position = GridCoord.TileToWorld(tile, GridCoord.TopY + 0.03f);
    }

    public void Clear()
    {
        foreach (Transform child in root) Object.Destroy(child.gameObject);
        tiles = null;
    }

    static Color ColorOf(CellType t)
    {
        if (t == CellType.Wall) return WallColor;
        if (t == CellType.Block) return BlockColor;
        return FloorColor; // Empty, Spawn, Heart 바닥은 회색
    }

    GameObject Create(PrimitiveType type, string name, Vector3 pos, Vector3 scale)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(root, false);
        go.transform.position = pos;
        go.transform.localScale = scale;
        if (baseMaterial == null) baseMaterial = go.GetComponent<Renderer>().sharedMaterial;
        return go;
    }

    Material Mat(Color c)
    {
        if (!materials.TryGetValue(c, out Material m))
        {
            m = new Material(baseMaterial);
            m.SetColor("_BaseColor", c);
            materials[c] = m;
        }
        return m;
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
