using UnityEngine;

// 테트로미노 종류별 색 (순수 C#, static). 기획서 9.5 원색.
// 2단계: HUD 손패 표시 색 / 3단계: 배치된 블록 색.
public static class PieceColors
{
    static readonly Color[] Colors =
    {
        new Color32(0x00, 0xF0, 0xF0, 0xFF), // I 하늘
        new Color32(0xF0, 0xF0, 0x00, 0xFF), // O 노랑
        new Color32(0xA0, 0x00, 0xF0, 0xFF), // T 보라
        new Color32(0x00, 0xF0, 0x00, 0xFF), // S 초록
        new Color32(0xF0, 0x00, 0x00, 0xFF), // Z 빨강
        new Color32(0x00, 0x00, 0xF0, 0xFF), // J 파랑
        new Color32(0xF0, 0xA0, 0x00, 0xFF), // L 주황
    };

    public static Color Of(PieceType t) { return Colors[(int)t]; }

    // TowerBuild 이후 저채도 색 (기획서 9.5: HSV S×0.2, V×0.85) — 타워/몬스터가 블록 색에 묻히지 않게
    public static Color Muted(PieceType t)
    {
        Color.RGBToHSV(Colors[(int)t], out float h, out float s, out float v);
        return Color.HSVToRGB(h, s * 0.2f, v * 0.85f);
    }

    // 리치 텍스트용 "#RRGGBB"
    public static string Hex(PieceType t) { return "#" + ColorUtility.ToHtmlStringRGB(Colors[(int)t]); }
}
