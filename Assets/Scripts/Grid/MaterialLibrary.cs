using System.Collections.Generic;
using UnityEngine;

// 색별 공유 머티리얼 캐시 (순수 C#). 기준 머티리얼(URP Lit)을 복제해 색만 바꾼다.
// 같은 색은 같은 머티리얼을 공유하므로 SRP Batcher로 묶인다.
// [Update - 빌드 마젠타 수정] 기준 머티리얼을 Resources 폴더의 에셋에서 불러온다.
//  기존: GameObject.CreatePrimitive의 기본 머티리얼을 복제 → 에디터는 URP Lit이지만 빌드에서는 내장 파이프라인용
//        Default-Material(Standard)이 붙어 URP에서 전부 마젠타로 그려졌다 (에러 로그도 없음).
//  변경: Assets/Resources/BaseLit.mat(불투명) / BaseLitTransparent.mat(반투명) — Resources 에셋은 셰이더 변형까지 빌드에 포함된다.
public class MaterialLibrary
{
    const string OpaquePath = "BaseLit";
    const string TransparentPath = "BaseLitTransparent";

    readonly Material opaqueBase;
    readonly Material transparentBase;
    readonly Dictionary<Color, Material> opaque = new Dictionary<Color, Material>();
    readonly Dictionary<Color, Material> transparent = new Dictionary<Color, Material>();

    public MaterialLibrary()
    {
        opaqueBase = Load(OpaquePath);
        transparentBase = Load(TransparentPath);
    }

    public Material Opaque(Color c) { return Get(opaque, opaqueBase, c); }

    // 반투명(고스트·프리뷰용): 투명 설정은 BaseLitTransparent 에셋에 저장된 값을 그대로 사용
    public Material Transparent(Color c) { return Get(transparent, transparentBase, c); }

    static Material Get(Dictionary<Color, Material> cache, Material source, Color c)
    {
        if (!cache.TryGetValue(c, out Material m))
        {
            m = new Material(source);
            m.SetColor("_BaseColor", c);
            cache[c] = m;
        }
        return m;
    }

    // 에셋이 없으면 원인을 로그로 남기고 URP Lit 셰이더로 대신 만든다 (반투명은 이 경우 불투명으로 보임)
    static Material Load(string path)
    {
        Material m = Resources.Load<Material>(path);
        if (m != null) return m;
        Debug.LogError("[MaterialLibrary] Resources/" + path + " 머티리얼이 없습니다. Assets/Resources에 URP Lit 머티리얼을 만들어 주세요.");
        return new Material(Shader.Find("Universal Render Pipeline/Lit"));
    }
}
