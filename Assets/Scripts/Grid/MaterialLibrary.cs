using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 색별 공유 머티리얼 캐시 (순수 C#). 기본 Primitive 머티리얼(URP Lit)을 복제해 색만 바꾼다.
// 같은 색은 같은 머티리얼을 공유하므로 SRP Batcher로 묶인다.
public class MaterialLibrary
{
    readonly Material baseMaterial;
    readonly Dictionary<Color, Material> opaque = new Dictionary<Color, Material>();
    readonly Dictionary<Color, Material> transparent = new Dictionary<Color, Material>();

    public MaterialLibrary()
    {
        GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseMaterial = tmp.GetComponent<Renderer>().sharedMaterial;
        Object.DestroyImmediate(tmp);
    }

    public Material Opaque(Color c)
    {
        if (!opaque.TryGetValue(c, out Material m))
        {
            m = new Material(baseMaterial);
            m.SetColor("_BaseColor", c);
            opaque[c] = m;
        }
        return m;
    }

    // 반투명(고스트용): URP Lit의 Surface Type을 Transparent로 설정
    public Material Transparent(Color c)
    {
        if (!transparent.TryGetValue(c, out Material m))
        {
            m = new Material(baseMaterial);
            MakeTransparent(m);
            m.SetColor("_BaseColor", c);
            transparent[c] = m;
        }
        return m;
    }

    static void MakeTransparent(Material m)
    {
        m.SetFloat("_Surface", 1f); // 0 = Opaque, 1 = Transparent
        m.SetFloat("_Blend", 0f);   // Alpha
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetShaderPassEnabled("ShadowCaster", false);
        m.renderQueue = (int)RenderQueue.Transparent;
    }
}
