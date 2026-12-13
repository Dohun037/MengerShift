using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 시작할 때 미로를 생성한다. 씬에는 방이 없고, 시드가 같으면 같은 맵이 나온다.
// 1. 멩거 스펀지 2단계 격자. 9x9x9 중 400칸만 사용, 칸 하나는 4m.
// 2. 계마다 recursive backtracker로 미로를 만들고, 가끔 벽을 더 뚫어 고리를 만든다.
//    이 알고리즘만 참고함. Jamis Buck "Mazes for Programmers", Wikipedia "Maze generation algorithm".
// 3. 칸마다 Room 프리팹을 놓고, 면마다 벽, 창, 통로 중 하나만 남긴다.
// 4. 열쇠(계마다 1개), 출구, 플레이어 시작 칸은 무작위. 풀 수 있는지는 검사하지 않음.
public class MazeBuilder : MonoBehaviour
{
    public int seed = 6;               // 같은 시드 = 같은 맵
    public float loopChance = 0.1f;    // 막힌 벽을 더 뚫을 확률
    public float windowChance = 0.7f;  // 빈 칸 쪽 벽이 창이 될 확률
    public GameObject roomPrefab;
    public GameObject keyPrefab;
    public GameObject exitPrefab;
    public Transform[] realmRoots;     // 0 명계, 1 현계, 2 천계
    public Material[] realmMaterials;  // 계마다 벽 재질
    public Transform player;
    public RealmSwitcher realms;

    const float Cell = 4f; // 칸 크기
    // 방향 0 +X, 1 -X, 2 +Y, 3 -Y, 4 +Z, 5 -Z. 반대 방향은 d ^ 1.
    static readonly Vector3Int[] Dirs = { Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down, new Vector3Int(0, 0, 1), new Vector3Int(0, 0, -1) };
    static readonly string[] FaceNames = { "+X", "-X", "+Y", "-Y", "+Z", "-Z" }; // Room 프리팹 자식 이름

    System.Random rng;
    List<Vector3Int> used = new List<Vector3Int>(); // 시작, 열쇠, 출구가 겹치지 않게 고른 칸 기록

    // KillZone이 Start에서 시작 위치를 기억하므로 Awake에서 먼저 끝낸다.
    void Awake()
    {
        rng = new System.Random(seed);
        for (int r = 0; r < 3; r++) Build(r, Carve());
        player.position = transform.TransformPoint(Center(RandomCell())); // 시작 칸 가운데에 놓고 떨어뜨려 바닥에 세운다.
        Physics.SyncTransforms();
        for (int r = 0; r < 3; r++) Place(keyPrefab, r, RandomCell());
        Place(exitPrefab, rng.Next(3), RandomCell());
    }

    IEnumerator Start()
    {
        yield return null;         // Destroy한 조각은 프레임이 끝나야 사라지므로 한 프레임 대기.
        realms.CombineRooms();     // 이후 방 메시 합치기.
    }

    // 계 하나의 미로를 판다. open[칸 번호, 방향]이 true면 그 방향이 뚫림.
    bool[,] Carve()
    {
        bool[,] open = new bool[729, 6];
        bool[] visited = new bool[729];
        Stack<Vector3Int> stack = new Stack<Vector3Int>();
        List<int> options = new List<int>();
        visited[0] = true;
        stack.Push(Vector3Int.zero); // 모서리 칸 (0,0,0)은 항상 있으므로 여기서 시작.
        while (stack.Count > 0)
        {
            Vector3Int c = stack.Peek();
            options.Clear();
            for (int d = 0; d < 6; d++)
                if (Exists(c + Dirs[d]) && !visited[Index(c + Dirs[d])]) options.Add(d);
            if (options.Count == 0) { stack.Pop(); continue; } // 막다른 길이면 되돌아감.

            int dir = options[rng.Next(options.Count)]; // 안 가 본 이웃 하나를 골라 벽을 뚫는다.
            Connect(open, c, dir);
            visited[Index(c + Dirs[dir])] = true;
            stack.Push(c + Dirs[dir]);
        }
        // 남은 벽을 loopChance 확률로 더 뚫는다. + 방향만 봐서 같은 벽을 두 번 보지 않음.
        for (int i = 0; i < 729; i++)
            for (int d = 0; d < 6; d += 2)
                if (Exists(Coord(i)) && Exists(Coord(i) + Dirs[d]) && !open[i, d] && rng.NextDouble() < loopChance) Connect(open, Coord(i), d);
        return open;
    }

    // 칸 c와 d 쪽 이웃 사이를 양쪽 모두 뚫는다.
    void Connect(bool[,] open, Vector3Int c, int d) { open[Index(c), d] = true; open[Index(c + Dirs[d]), d ^ 1] = true; }

    // 계 하나에 칸마다 Room을 만들고, 면마다 쓰지 않는 Wall, Window는 지운다.
    void Build(int r, bool[,] open)
    {
        for (int i = 0; i < 729; i++)
        {
            Vector3Int c = Coord(i);
            if (!Exists(c)) continue;
            GameObject room = Instantiate(roomPrefab, realmRoots[r]);
            room.name = "Room " + c;
            room.transform.localPosition = Center(c);
            foreach (Renderer rend in room.GetComponentsInChildren<Renderer>(true)) rend.sharedMaterial = realmMaterials[r];

            for (int d = 0; d < 6; d++)
            {
                GameObject wall = room.transform.Find(FaceNames[d] + " Wall").gameObject;
                GameObject window = room.transform.Find(FaceNames[d] + " Window").gameObject; // 프리팹에서는 꺼져 있음
                Vector3Int n = c + Dirs[d];
                if (open[i, d]) { Destroy(wall); Destroy(window); }                                     // 통로
                else if (InGrid(n) && !Exists(n) && rng.NextDouble() < windowChance) { Destroy(wall); window.SetActive(true); } // 창
                else Destroy(window);                                                                  // 벽. 큐브 바깥 면은 항상 벽.
            }
        }
    }

    void Place(GameObject prefab, int r, Vector3Int c) { Instantiate(prefab, realmRoots[r]).transform.localPosition = Center(c); }

    // 아직 고르지 않은 무작위 칸.
    Vector3Int RandomCell()
    {
        Vector3Int c;
        do c = Coord(rng.Next(729)); while (!Exists(c) || used.Contains(c));
        used.Add(c);
        return c;
    }

    // 멩거 규칙. 좌표를 3진수 두 자리로 보고, 같은 자리에 1이 두 개 이상이면 빈 칸.
    static bool Exists(Vector3Int c)
    {
        if (!InGrid(c)) return false;
        int ones1 = 0, ones2 = 0;
        for (int a = 0; a < 3; a++) { if (c[a] / 3 == 1) ones1++; if (c[a] % 3 == 1) ones2++; }
        return ones1 < 2 && ones2 < 2;
    }

    static bool InGrid(Vector3Int c) { return c.x >= 0 && c.y >= 0 && c.z >= 0 && c.x < 9 && c.y < 9 && c.z < 9; }
    static int Index(Vector3Int c) { return c.x + 9 * (c.y + 9 * c.z); }
    static Vector3Int Coord(int i) { return new Vector3Int(i % 9, i / 9 % 9, i / 81); }

    // CubePivot 기준 칸 중심. 칸 (4,4,4)가 피벗이라 90도 돌려도 격자가 겹친다.
    static Vector3 Center(Vector3Int c) { return new Vector3(c.x - 4, c.y - 4, c.z - 4) * Cell; }
}
