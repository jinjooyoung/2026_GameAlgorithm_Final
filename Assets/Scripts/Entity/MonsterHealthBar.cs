using UnityEngine;
using UnityEngine.Rendering;

// 몬스터 머리 위 체력바 (순수 C#). 기본 도형(납작한 Cube 2개: 배경 + 채움)으로 구성.
// 매 프레임 카메라 회전과 같게 맞춰 항상 정면으로 보이고(billboard), 채움 너비 = hp / maxHp (왼쪽 기준).
public class MonsterHealthBar
{
    const float Width = 1f;
    const float Height = 0.12f;
    static readonly Color BackColor = new Color(0.15f, 0.15f, 0.15f);
    static readonly Color FillColor = new Color(0.2f, 0.9f, 0.2f);

    readonly Transform root;
    readonly Transform fill;

    public MonsterHealthBar(Transform parent, MaterialLibrary materials)
    {
        root = new GameObject("HealthBar").transform;
        root.SetParent(parent, false);
        Create("Back", root, new Vector3(Width, Height, 0.01f), Vector3.zero, materials.Opaque(BackColor));
        fill = Create("Fill", root, new Vector3(Width, Height, 0.01f), new Vector3(0f, 0f, -0.01f), materials.Opaque(FillColor));
    }

    // y: 몬스터 루트(바닥) 기준 높이, ratio: 0~1
    public void Set(float y, float ratio, Quaternion cameraRotation)
    {
        ratio = Mathf.Clamp01(ratio);
        root.localPosition = new Vector3(0f, y, 0f);
        root.rotation = cameraRotation;
        fill.localScale = new Vector3(Width * ratio, Height, 0.01f);
        fill.localPosition = new Vector3(-(1f - ratio) * Width * 0.5f, 0f, -0.01f); // 왼쪽 끝 고정
    }

    static Transform Create(string name, Transform parent, Vector3 scale, Vector3 pos, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localScale = scale;
        go.transform.localPosition = pos;
        Renderer r = go.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        return go.transform;
    }
}
