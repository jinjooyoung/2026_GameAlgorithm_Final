using UnityEngine;
using UnityEngine.Rendering;

// 타워 호버 프리뷰 (순수 C#): 반투명 고스트 실린더(초록/빨강) + 사거리 원(LineRenderer).
// 사거리 원은 벽이 아닌 칸 위에서도 항상 표시한다 (기획서 6.3).
public class TowerPreviewView
{
    const int Segments = 64;
    const float CircleY = 0.55f;
    static readonly Color OkColor = new Color(0f, 1f, 0f, 0.5f);
    static readonly Color BadColor = new Color(1f, 0f, 0f, 0.5f);

    readonly MaterialLibrary materials;
    readonly Renderer ghost;
    readonly LineRenderer circle;

    public TowerPreviewView(Transform parent, MaterialLibrary materials)
    {
        this.materials = materials;
        Transform root = new GameObject("TowerPreview").transform;
        root.SetParent(parent, false);

        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = "TowerGhost";
        Object.Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(root, false);
        g.transform.localScale = new Vector3(1f, 0.2f, 1f);
        ghost = g.GetComponent<Renderer>();
        ghost.shadowCastingMode = ShadowCastingMode.Off;

        GameObject c = new GameObject("RangeCircle");
        c.transform.SetParent(root, false);
        circle = c.AddComponent<LineRenderer>();
        circle.sharedMaterial = materials.Transparent(new Color(1f, 1f, 1f, 0.6f));
        circle.widthMultiplier = 0.05f;
        circle.useWorldSpace = true;
        circle.loop = true;
        circle.positionCount = Segments;
        circle.shadowCastingMode = ShadowCastingMode.Off;
        circle.receiveShadows = false;
        Hide();
    }

    // tile 중심에 반지름 range(타일)의 원 + 고스트 (ok = 설치 가능)
    public void Show(Vector2Int tile, float range, bool ok)
    {
        ghost.gameObject.SetActive(true);
        ghost.transform.position = GridCoord.TileToWorld(tile, 0.7f);
        ghost.sharedMaterial = materials.Transparent(ok ? OkColor : BadColor);

        Vector3 center = GridCoord.TileToWorld(tile, CircleY);
        float r = range * GridCoord.CellSize;
        for (int i = 0; i < Segments; i++)
        {
            float a = i * Mathf.PI * 2f / Segments;
            circle.SetPosition(i, center + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r));
        }
        circle.enabled = true;
    }

    public void Hide()
    {
        ghost.gameObject.SetActive(false);
        circle.enabled = false;
    }
}
