using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class ShortestPathCache
{
    private readonly List<Node> nodes;
    private readonly int n;

    private int[] dist;      // 거리
    private int[] parent;    // 부모(단일 경로 복원용)
    private List<int>[] revDag; // v <- u (최단 진행 간선의 역방향)

    private int startIndex = -1;

    // 재사용 버퍼(할당 줄이기)
    private readonly Queue<int> q = new Queue<int>(128);
    private readonly List<Node> pathBuffer = new List<Node>(64);
    private readonly List<int> intPathBuffer = new List<int>(64);
    private int visitStamp = 1;
    private int[] visited; // union 계산용 방문마크
    private Dictionary<Node, int> nodeToIndex;


    public ShortestPathCache(List<Node> nodes)
    {
        this.nodes = nodes;
        this.n = nodes.Count;

        dist = new int[n];
        parent = new int[n];
        visited = new int[n];
        revDag = new List<int>[n];
        for (int i = 0; i < n; i++) revDag[i] = new List<int>(4);

        nodeToIndex = new Dictionary<Node, int>();
        for (int i = 0; i < nodes.Count; i++)
            nodeToIndex[nodes[i]] = i;
    }

    public void Rebuild(Node start)
    {
        if (start == null) { startIndex = -1; return; }
        startIndex = nodes.IndexOf(start);

        // init
        for (int i = 0; i < n; i++)
        {
            dist[i] = int.MaxValue;
            parent[i] = -1;
            revDag[i].Clear();
        }

        q.Clear();
        dist[startIndex] = 0;
        q.Enqueue(startIndex);

        // BFS 본체
        while (q.Count > 0)
        {
            int u = q.Dequeue();
            var uNode = nodes[u];

            foreach (var nb in uNode.nodes)
            {
                if (nb == null) continue;
                if (!nodeToIndex.TryGetValue(nb, out int v))
                {
                    Debug.LogError($"Neighbor {nb.name} not in nodeToIndex!");
                    continue;
                }

                if (dist[v] == int.MaxValue)
                {
                    dist[v] = dist[u] + 1;
                    parent[v] = u;          // 단일 경로 복원용
                    q.Enqueue(v);
                }
            }
        }

        // 최단 진행 간선 DAG 구축(역방향)
        for (int u = 0; u < n; u++)
        {
            if (dist[u] == int.MaxValue) continue; // 미도달
            var uNode = nodes[u];
            foreach (var nb in uNode.nodes)
            {
                if (nb == null) continue;
                if (!nodeToIndex.TryGetValue(nb, out int v))
                {
                    Debug.LogError($"Neighbor {nb.name} not in nodeToIndex!");
                    continue;
                }
                if (dist[v] == dist[u] + 1)
                {
                    // u -> v 가 최단 진행 간선. 역방향으로 저장.
                    revDag[v].Add(u);
                }
            }
        }
    }

    // 단일 최단 경로 복원
    public List<Node> GetPathTo(Node target, List<Node> buffer = null)
    {
        if (startIndex < 0 || target == null) return Empty(buffer);

        if (!nodeToIndex.TryGetValue(target, out int t))
        {
            return Empty(buffer); // target이 캐시에 없는 경우 경로 없음 처리
        }
        if (dist[t] == int.MaxValue) return Empty(buffer); // 경로 없음

        (buffer ??= pathBuffer).Clear();
        intPathBuffer.Clear();

        // target -> start 역추적 후 뒤집기
        for (int cur = t; cur != -1; cur = parent[cur])
            intPathBuffer.Add(cur);

        for (int i = intPathBuffer.Count - 1; i >= 0; --i)
            buffer.Add(nodes[intPathBuffer[i]]);

        return buffer;
    }

    public Node GetNextNode(Node target)
    {
        // 내부 버퍼 재사용 (GetPathTo와 동일한 캐시 활용)
        var path = GetPathTo(target, pathBuffer);

        if (path.Count <= 1)
            return null; // 경로 없음, 혹은 target == start

        return path[1]; // path[0]은 start, path[1]이 첫 이동 노드
    }


    // 모든 최단 경로의 합집합(역방향 DAG 탐색)
    public HashSet<Node> GetUnionTo(Node target, HashSet<Node> setBuffer = null)
    {
        var result = setBuffer ?? new HashSet<Node>();
        result.Clear();

        if (startIndex < 0 || target == null) return result;

        int t = target.number;
        if (dist[t] == int.MaxValue) return result; // 경로 없음

        visitStamp++;
        var stack = new Stack<int>();
        stack.Push(t);
        visited[t] = visitStamp;

        while (stack.Count > 0)
        {
            int v = stack.Pop();
            result.Add(nodes[v]);

            var preds = revDag[v]; // v로 들어오는 최단 간선의 선행 노드들
            for (int i = 0; i < preds.Count; i++)
            {
                int u = preds[i];
                if (visited[u] == visitStamp) continue;
                visited[u] = visitStamp;
                stack.Push(u);
            }
        }
        return result;
    }

    private static List<Node> Empty(List<Node> buffer)
    {
        if (buffer != null) buffer.Clear();
        return buffer ?? new List<Node>(0);
    }
}