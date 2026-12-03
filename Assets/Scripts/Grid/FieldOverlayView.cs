using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

// G키 게임 화면 오버레이 (순수 C#): 칸마다 BFS dist 숫자 + flow 방향 막대.
// 막대는 칸 중심에서 flow 방향 이웃 쪽으로 뻗는 얇은 Cube (화살표 문자 대신 기본 도형 사용).
// 오브젝트는 처음에 한 번만 만들고, 필드가 바뀔 때만 숫자/방향을 갱신한다. 기본은 숨김.
public class FieldOverlayView
{
    const float LabelY = 0.53f;
    const float NeedleY = 0.52f;

    readonly Transform root;
    readonly TextMeshPro[,] labels;
    readonly Transform[,] needles;

    public bool Visible { get; private set; }

    public FieldOverlayView(Transform parent, MaterialLibrary materials, int width, int height)
    {
        root = new GameObject("FieldOverlay").transform;
        root.SetParent(parent, false);
        labels = new TextMeshPro[width, height];
        needles = new Transform[width, height];
        Material needleMat = materials.Opaque(new Color(0.1f, 0.35f, 1f));
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                labels[x, y] = CreateLabel(new Vector2Int(x, y));
                needles[x, y] = CreateNeedle(new Vector2Int(x, y), needleMat);
            }
        SetVisible(false);
    }

    public void SetVisible(bool visible)
    {
        Visible = visible;
        root.gameObject.SetActive(visible);
    }

    // 도달 불가(dist -1) 칸은 숫자 숨김, flow 없는 칸(Heart 포함)은 막대 숨김
    public void Refresh(FlowField f)
    {
        for (int x = 0; x < f.Width; x++)
            for (int y = 0; y < f.Height; y++)
            {
                int d = f.dist[x, y];
                labels[x, y].gameObject.SetActive(d >= 0);
                if (d >= 0) labels[x, y].text = d.ToString();

                int dir = f.flow[x, y];
                needles[x, y].gameObject.SetActive(dir >= 0);
                if (dir < 0) continue;
                Vector3 v = new Vector3(FlowField.Dirs[dir].x, 0f, FlowField.Dirs[dir].y);
                needles[x, y].position = GridCoord.TileToWorld(new Vector2Int(x, y), NeedleY) + v * 0.3f;
                needles[x, y].rotation = Quaternion.LookRotation(v);
            }
    }

    // 바닥에 눕힌 월드 공간 TMP (위에서 읽히도록 X축 90° 회전)
    TextMeshPro CreateLabel(Vector2Int p)
    {
        GameObject go = new GameObject($"Dist_{p.x}_{p.y}");
        TextMeshPro t = go.AddComponent<TextMeshPro>(); // RectTransform으로 바뀌므로 위치는 그 뒤에 지정
        t.rectTransform.SetParent(root, false);
        t.rectTransform.position = GridCoord.TileToWorld(p, LabelY);
        t.rectTransform.rotation = Quaternion.Euler(90f, 0f, 0f);
        t.rectTransform.sizeDelta = new Vector2(1f, 1f);
        t.fontSize = 3f;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        return t;
    }

    Transform CreateNeedle(Vector2Int p, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = $"Flow_{p.x}_{p.y}";
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(root, false);
        go.transform.localScale = new Vector3(0.06f, 0.02f, 0.35f);
        Renderer r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        return go.transform;
    }
}
