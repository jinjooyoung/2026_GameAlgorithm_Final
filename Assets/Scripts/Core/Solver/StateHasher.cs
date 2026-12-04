using System.Collections.Generic;

// 중복 상태 가지치기용 맵 상태 해시 (순수 C#, Zobrist 해싱). 9단계 가지치기 ⑤(일반화).
// 배치 하나마다 고정 난수 키를 주고, 맵 상태 키 = 놓인 배치 키들의 XOR.
//  → 같은 배치 집합을 다른 순서로 놓아도 같은 키 → 이미 본 상태면 다시 탐색하지 않는다.
// 난수 시드 고정이라 어느 스레드에서 만들어도 같은 키가 나온다. 스레드마다 하나씩 소유(공유 없음).
public class StateHasher
{
    const int Pad = 4;   // 앵커가 음수일 수 있으므로 여유
    const int Span = 48; // 좌표 한 축 최대 범위 (그리드 + 여유)
    readonly ulong[] keys = new ulong[TetrominoData.TypeCount * 4 * Span * Span];
    readonly HashSet<ulong> seen = new HashSet<ulong>();

    public StateHasher()
    {
        System.Random rng = new System.Random(20261204);
        byte[] buf = new byte[8];
        for (int i = 0; i < keys.Length; i++)
        {
            rng.NextBytes(buf);
            keys[i] = System.BitConverter.ToUInt64(buf, 0);
        }
    }

    public ulong KeyOf(Placement p)
    {
        return keys[(((int)p.type * 4 + p.rotation) * Span + p.anchor.x + Pad) * Span + p.anchor.y + Pad];
    }

    // 10단계 T키: 숫자 번호(후보 번호 = 칸 × 3 + 종류)로 키 꺼내기 — 같은 난수표 재사용
    public ulong KeyOf(int id) { return keys[id % keys.Length]; }

    // 처음 보는 상태면 기록하고 true, 이미 본 상태면 false
    public bool Add(ulong stateKey) { return seen.Add(stateKey); }

    public void Clear() { seen.Clear(); }
}
