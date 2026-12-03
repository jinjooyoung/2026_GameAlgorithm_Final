using UnityEngine;

// GridData를 읽어 기본 도형(Cube/Sphere)으로 그리는 뷰 (순수 C#).
// 머티리얼은 MaterialLibrary(색별 공유)에서 받고, 기본 도형의 Collider는 모두 제거한다.
public class GridView
{
    static readonly Color FloorColor = Hex("#808080");
    static readonly Color WallColor = Hex("#111111");
    static readonly Color HeartColor = Hex("#FF8C00");
    static readonly Color HoverColor = Hex("#FFFF00");

    readonly Transform root;
    readonly MaterialLibrary materials;
    GameObject[,] tiles;
    GameObject heart;
    GameObject hover;

    public GridView(Transform parent, MaterialLibrary materials)
    {
        this.materials = materials;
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
        heart.GetComponent<Renderer>().sharedMaterial = materials.Opaque(HeartColor);
        hover = Create(PrimitiveType.Cube, "Hover", Vector3.zero, new Vector3(0.9f, 0.05f, 0.9f));
        hover.GetComponent<Renderer>().sharedMaterial = materials.Opaque(HoverColor);
        hover.SetActive(false);
        Refresh(g);
    }

    // 셀 타입에 맞게 색/심장 위치 갱신. muted = 블록을 저채도 색으로 (TowerBuild 이후)
    public void Refresh(GridData g, bool muted = false)
    {
        for (int x = 0; x < g.Width; x++)
            for (int y = 0; y < g.Height; y++)
            {
                Color c = ColorOf(g.Get(new Vector2Int(x, y)), muted);
                tiles[x, y].GetComponent<Renderer>().sharedMaterial = materials.Opaque(c);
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

    static Color ColorOf(Cell c, bool muted)
    {
        if (c.type == CellType.Wall) return WallColor;
        if (c.type == CellType.Block) return muted ? PieceColors.Muted(c.piece) : PieceColors.Of(c.piece);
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
        return go;
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
