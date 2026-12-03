using UnityEngine;

// 타워 종류별 색 (순수 C#, static): 화살 노랑 / 대포 파랑 / 저격 빨강.
// 강화 단계는 색이 아니라 실린더를 위로 쌓는 방식(케이크형)으로 표현할 예정이라 색은 종류 구분 전용.
public static class TowerColors
{
    static readonly Color[] Colors =
    {
        new Color32(0xF5, 0xD0, 0x00, 0xFF), // Arrow  노랑
        new Color32(0x1E, 0x5B, 0xFF, 0xFF), // Cannon 파랑
        new Color32(0xE0, 0x20, 0x20, 0xFF), // Sniper 빨강
    };

    public static Color Of(TowerType t) { return Colors[(int)t]; }
}
