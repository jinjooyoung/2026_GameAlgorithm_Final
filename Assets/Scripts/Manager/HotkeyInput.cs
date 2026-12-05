using UnityEngine.InputSystem;

// 키보드 단축키 읽기 (순수 C#, static). 입력칸 타이핑 중에는 모두 무시한다.
// Phase별 사용 제한은 5단계에서 GameManager가 판단한다.
public static class HotkeyInput
{
    static readonly Key[] SlotKeys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7
    };

    static Keyboard Kb => UIInputGuard.IsTyping() ? null : Keyboard.current;

    // R (Shift 없이) = 현재 단계만 초기화
    public static bool ResetPressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.rKey.wasPressedThisFrame && !kb.shiftKey.isPressed;
    }

    // Backspace = 이전 단계로 (전투 → 타워 배치 / 타워 배치 → 미로 배치)
    public static bool BackPressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.backspaceKey.wasPressedThisFrame;
    }

    // Shift + R = 전체 초기화 (맵·블록·타워·골드·HP 모두 처음으로)
    public static bool FullResetPressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.rKey.wasPressedThisFrame && kb.shiftKey.isPressed;
    }

    // Space = 다음 Phase (MazeBuild → TowerBuild → Battle)
    public static bool AdvancePressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.spaceKey.wasPressedThisFrame;
    }

    // G = BFS 거리·화살표 오버레이 토글
    // 9단계: B = 백트래킹 최적 미로 자동 배치 (MazeBuild에서만 GameManager가 처리)
    public static bool AutoMazePressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.bKey.wasPressedThisFrame;
    }

    // 10단계: T = 백트래킹 최적 타워 자동 배치 (TowerBuild에서만 GameManager가 처리)
    public static bool AutoTowerPressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.tKey.wasPressedThisFrame;
    }

    // 12단계: 되돌리기 (Stack LIFO). 빌드 = Ctrl+Z / 에디터 = Z 단독 (에디터에서는 Ctrl+Z가 유니티 자체 Undo와 겹치므로)
    public static bool UndoPressed()
    {
        Keyboard kb = Kb;
        if (kb == null || !kb.zKey.wasPressedThisFrame) return false;
#if UNITY_EDITOR
        return !kb.ctrlKey.isPressed;
#else
        return kb.ctrlKey.isPressed;
#endif
    }

#if UNITY_EDITOR
    public const string UndoKeyLabel = "Z";
#else
    public const string UndoKeyLabel = "Ctrl+Z";
#endif

    public static bool OverlayTogglePressed()
    {
        Keyboard kb = Kb;
        return kb != null && kb.gKey.wasPressedThisFrame;
    }

    // Q = +1(반시계), E = -1(시계), 없음 = 0
    public static int RotateDelta()
    {
        Keyboard kb = Kb;
        if (kb == null) return 0;
        if (kb.qKey.wasPressedThisFrame) return 1;
        if (kb.eKey.wasPressedThisFrame) return -1;
        return 0;
    }

    // 숫자키 1~3 → 타워 고정 매핑 1 Arrow / 2 Cannon / 3 Sniper (TowerType enum 순서, TowerBuild 전용)
    public static bool TryGetTowerKey(out TowerType type)
    {
        type = TowerType.Arrow;
        Keyboard kb = Kb;
        if (kb == null) return false;
        for (int i = 0; i < TowerData.TypeCount; i++)
        {
            if (kb[SlotKeys[i]].wasPressedThisFrame)
            {
                type = (TowerType)i;
                return true;
            }
        }
        return false;
    }

    // 숫자키 1~7 → 고정 매핑 1 I / 2 O / 3 T / 4 S / 5 Z / 6 J / 7 L (PieceType enum 순서)
    public static bool TryGetPieceKey(out PieceType type)
    {
        type = PieceType.I;
        Keyboard kb = Kb;
        if (kb == null) return false;
        for (int i = 0; i < SlotKeys.Length; i++)
        {
            if (kb[SlotKeys[i]].wasPressedThisFrame)
            {
                type = (PieceType)i;
                return true;
            }
        }
        return false;
    }
}
