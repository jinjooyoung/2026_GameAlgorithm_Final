using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 몬스터 3D 뷰 풀 (순수 C#). 슬롯 i = MonsterAgent.id 인 Capsule을 재사용한다.
// 구조: 루트(피벗 = 바닥, 타일 윗면 y=0.5) └ Capsule(크기 s, 중심 y = s) → 크기가 달라도 바닥 아래로 꺼지지 않음.
// 종류별 색/크기: 기본 회색 1.0 / 빠른 노랑 0.7 / 탱크 빨강 1.3. 머리 위에 체력바(MonsterHealthBar).
public class MonsterViewPool
{
    static readonly Color[] Colors =
    {
        new Color32(0xD0, 0xD0, 0xD0, 0xFF), // Basic 회색 (바닥 #808080보다 밝게)
        new Color32(0xFF, 0xE0, 0x20, 0xFF), // Fast  노랑
        new Color32(0xE0, 0x20, 0x20, 0xFF), // Tank  빨강
    };
    static readonly float[] Scales = { 1f, 0.7f, 1.3f };

    readonly Transform root;
    readonly MaterialLibrary materials;
    readonly List<Transform> roots = new List<Transform>();
    readonly List<Transform> bodies = new List<Transform>();
    readonly List<MonsterHealthBar> bars = new List<MonsterHealthBar>();

    public MonsterViewPool(Transform parent, MaterialLibrary materials)
    {
        this.materials = materials;
        root = new GameObject("Monsters").transform;
        root.SetParent(parent, false);
    }

    // 활성 몬스터만 표시하고 위치·종류 외형·체력바를 맞춘다 (체력바는 카메라를 향함)
    public void Sync(IReadOnlyList<MonsterAgent> agents, Quaternion cameraRotation)
    {
        for (int i = 0; i < agents.Count; i++)
        {
            MonsterAgent a = agents[i];
            Ensure(i);
            GameObject go = roots[i].gameObject;
            if (go.activeSelf != a.active) go.SetActive(a.active);
            if (!a.active) continue;

            float s = Scales[(int)a.type];
            bodies[i].localScale = Vector3.one * s;
            bodies[i].localPosition = new Vector3(0f, s, 0f); // Capsule 높이 2s → 바닥에 붙음
            bodies[i].GetComponent<Renderer>().sharedMaterial = materials.Opaque(Colors[(int)a.type]);
            roots[i].position = new Vector3(a.pos.x * GridCoord.CellSize, GridCoord.TopY, a.pos.y * GridCoord.CellSize);
            bars[i].Set(2f * s + 0.3f, (float)a.hp / a.maxHp, cameraRotation); // 머리 위 0.3
        }
    }

    public void HideAll()
    {
        foreach (Transform t in roots) t.gameObject.SetActive(false);
    }

    void Ensure(int index)
    {
        while (roots.Count <= index)
        {
            GameObject r = new GameObject($"Monster_{roots.Count}");
            r.transform.SetParent(root, false);
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            Object.Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(r.transform, false);
            body.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On;
            r.SetActive(false);
            roots.Add(r.transform);
            bodies.Add(body.transform);
            bars.Add(new MonsterHealthBar(r.transform, materials));
        }
    }
}
