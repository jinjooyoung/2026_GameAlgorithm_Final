// 전투 중 미로 변경 시 재계산 통계 (순수 C#). 8-1 시연용: 역방향 BFS 플로우 필드 vs 몬스터별 정방향 탐색 비교.
//  플로우 필드: 블록 1회 배치 = BFS 1회(맵 전체), 몬스터 개별 경로 재탐색 0회
//  정방향(몬스터마다 길찾기)이었다면: 그 시점 살아있는 몬스터 수만큼 탐색 필요 → ForwardEquivalent에 누적
public class RecomputeStats
{
    public int Count { get; private set; }             // 전투 중 필드 재계산 횟수
    public int LastVisited { get; private set; }       // 마지막 BFS 방문 칸 수
    public int LastMonsters { get; private set; }      // 마지막 재계산 시점 생존 몬스터 수 (= 경로가 갱신된 몬스터 수)
    public int ForwardEquivalent { get; private set; } // 정방향이었다면 필요했을 누적 경로 탐색 횟수

    public void Record(int visitedCells, int aliveMonsters)
    {
        Count++;
        LastVisited = visitedCells;
        LastMonsters = aliveMonsters;
        ForwardEquivalent += aliveMonsters;
    }

    public void Reset()
    {
        Count = 0;
        LastVisited = 0;
        LastMonsters = 0;
        ForwardEquivalent = 0;
    }
}
