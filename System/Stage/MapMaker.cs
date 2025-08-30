using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

[System.Serializable]
public class MapMaker : MonoBehaviour
{
    List<Vector2> xy = new List<Vector2>();
    public List<Node> Nodes = new List<Node>();
    List<GameObject> Lines = new List<GameObject>();

    [SerializeField] GameObject mapObj;

    [SerializeField] GameObject Map;
    [SerializeField] GameObject Mask;
    [SerializeField] NodeSymbol symbol;
    [SerializeField] GameObject MapLines;
    [SerializeField] RectTransform canvas;

    [SerializeField] GameObject sidePanel;

    [SerializeField] RectTransform[] deletionZones;

    public MapWarning warning;

    int ssDistance = 80; // 노드 생성 최소 허용 거리
    int sDistance = 110; // 이것 이하만 연결
    int mDistance = 130; // 노드 생성 최대 허용 거리

    public ShortestPathCache pathCache;


    public void WarningStage(int input)
    {
        warning.ApplyDanger(input);
    }

    public GameObject board;
    public BoardLightManager lighter;


    public BoardLightManager BoardSet(bool check)
    {
        board.SetActive(check);
        return lighter;
    }

    [SerializeField]
    List<Node> presetNodes;

    public Material lineMaterial;
    int coun = 0;
    float x = 0f;
    float y = 0;

    Vector2 Offset;

    //BoxCollider2D box;

    public Node CurrentNode;

    [SerializeField] CameraZoomIn cam; 
    
    public void SetUp()
    {
        //box = Map.GetComponent<BoxCollider2D>();
        Offset = new Vector2(0f,0f);
        x = Offset.x;
        y = Offset.y;
    }
    public void SetOnMap(bool check)
    {
        mapObj.SetActive(check);
        sidePanel.SetActive(check);
    }

    public Node GetNodeByID(int id)
    {
        // LINQ를 사용한 한 줄 버전
        return Nodes.FirstOrDefault(n => n.number == id);
    }


    public void LoadMapFromSave(List<NodeSaveData> savedNodes, int playerPos)
    {
        foreach (Node node in presetNodes)
        {
            node.gameObject.SetActive(false);
        }

        SetOnMap(true);
        // 1) MapMaker 초기화
        SetUp();             // Offset, x, y 초기화
        Clear();             // Nodes, Lines, coun, xy 비우기
        LineClear();
        Nodes.Clear();
        xy.Clear();
        coun = 0;

        // 2) number→Node 매핑용 딕셔너리
        var nodeMap = new Dictionary<int, Node>();

        // 3) 노드 생성 및 기본 속성 복원
        foreach (var sd in savedNodes)
        {

            float x = Correction(sd.x);
            float y = Correction(sd.y);


            // 3-1) xy 리스트에도 위치 저장
            xy.Add(new Vector2(x, y));

            // 3-2) ObjectPool에서 노드 풀링
            GameObject go = ObjectPool.Instance.PullUI(
                "Node",
                new Vector2(x, y),
                Quaternion.identity,
                Map.GetComponent<RectTransform>()
            );
            Node node = go.GetComponent<Node>();

            // 3-3) SetUp(x,y,number, isCleared:false)
            node.SetUp(x, y, sd.number);
            node.EventSetUp(sd.nodeType);

            Nodes.Add(node);
            nodeMap[sd.number] = node;
        }

        // 4) 연결 정보 복원
        foreach (var sd in savedNodes)
        {
            var node = nodeMap[sd.number];
            foreach (var targetNum in sd.connectedNodeIds)
            {
                if (nodeMap.TryGetValue(targetNum, out var neighbor))
                {
                    node.SetNode(neighbor);
                }
            }
        }

        // 5) 시각화 및 접근성 검사
        DrawConnectedLines();
        //CheckReachability();
        //WarningStage(0);


        pathCache = new ShortestPathCache(Nodes);


        // 6) 플레이어 복원
        if (Nodes.Count > 0)
        {
            //GetNodeByID(playerPos).PlayerIn(true);
            GetNodeByID(playerPos).SetPlayer();
        }

        IngameUIManager.Instance.isFirstMap = true;
    }



    public void CreatePresetMap()
    {


        SetOnMap(true);
        Clear();
        LineClear();

        coun = 0;

        foreach (Node node in presetNodes)
        {
            node.transform.SetParent(Map.transform);

            // 기본 위치 및 인덱스 설정
            RectTransform rect = node.GetComponent<RectTransform>();
            Vector2 anchored = rect.anchoredPosition;

            node.SetUp(anchored.x, anchored.y, coun++, false);

            // 프리셋에 지정된 NodeType 그대로 기능 활성화

            Nodes.Add(node);

            node.EventSetUp(node.Ntype);
        }

        // 사전에 연결된 nodes 리스트 기반으로 라인만 시각화
        //DrawPresetConnections();
        DrawConnectedLines();
        IngameUIManager.Instance.isFirstMap = true;

        CheckReachability(); // 연결되지 않은 노드 제거
        WarningStage(0);

        pathCache = new ShortestPathCache(Nodes);

        if (Nodes.Count > 0)
        {
            //Nodes[0].PlayerIn(true);
            //Nodes[0].GetIn();
            Nodes[0].SetPlayer();
        }
    }

    public Vector2 MapActive(int stageLevel)
    {
        SetOnMap(true);
        Clear();
        LineClear();
        //Create();
        int nodeNumber = 55;
        int minNodelimit = 50;
        int maxNodeLimit = 999; // 본편 기본 최대 제한

        switch (stageLevel)
        {
            case 1:
                nodeNumber = 55;
                minNodelimit = 30;
                break;
            case 2:
                nodeNumber = 55;
                minNodelimit = 30;
                break;
            case 3:
                nodeNumber = 40;
                minNodelimit = 25;
                break;
        }


        ProgressiveCreate(nodeNumber, maxNodeLimit, minNodelimit);

        Drawing(sDistance);
        //Nodes[0].Activate();

        pathCache = new ShortestPathCache(Nodes);

        //Nodes[0].PlayerIn(true);
        //Nodes[0].GetIn();

        Nodes[0].SetPlayer();

        EventSetup(stageLevel);
        IngameUIManager.Instance.isFirstMap = true;
        //cam.SetLimit(GetMinMaxX(), GetMinMaxY());
        WarningStage(0);

        return Nodes[0].pos;
    }

    public void ProgressiveCreate(int initialTarget = 50, int maxNodesAllowed = 999, int minNodesRequired = 30)
    {
        int maxAttemptsPerTarget = 10;
        int hardCap = 200;
        int totalAttempts = 0;

        for (int target = initialTarget; target >= minNodesRequired; target--)
        {
            int attempts = Mathf.Max(1, maxAttemptsPerTarget - (initialTarget - target));

            for (int i = 0; i < attempts; i++)
            {
                if (++totalAttempts > hardCap)
                {
                    Debug.LogWarning($"[ProgressiveCreate] Reached hard cap ({hardCap}) without success.");
                    return;
                }

                Clear();
                CreateWithPreset(presetNodes);

                int count = Nodes.Count;

                if (count >= target && count <= maxNodesAllowed)
                {
                    Debug.Log($"[ProgressiveCreate] Success: {count} nodes (target: {target}) after {totalAttempts} attempts.");
                    return;
                }
                else
                {
                    Debug.Log($"Attempt {totalAttempts}: Only {count} nodes (target: {target})");
                }
            }
        }

        Debug.LogWarning($"[ProgressiveCreate] No valid node set found after {totalAttempts} attempts.");
    }

    public void CreateWithPreset(List<Node> presetNodes)
    {
        // 프리셋 노드 등록 (기능 없이 위치만 반영)
        foreach (Node node in presetNodes)
        {
            RectTransform rect = node.GetComponent<RectTransform>();
            Vector2 anchored = rect.anchoredPosition;

            xy.Add(anchored);  // UI 기준 좌표 저장
            node.gameObject.SetActive(false);
        }

        for (int i = 0; i < 1; i++)
        {
            Make(x, y, 0, 40);
        }

        int spreadAttempts = 45;
        for (int i = 0; i < spreadAttempts; i++)
        {
            // xy 리스트 중 무작위 시드 선택
            Vector2 seed = xy[Random.Range(0, xy.Count)];

            // Make 호출 → depth는 낮게 제한 (예: 5~10)
            Make(seed.x, seed.y, 0, maxDepth: Random.Range(6, 12)); // maxDepth를 인자로 받도록 Make 오버로드
        }


        // 잔가지 노드만 추가 시각화
        show();  // 이 시점에서 xy에 들어간 프리셋과 Make 결과 전체가 대상
        BoxCheck(630f, 420f);
        RemoveNodesInsideUIRects(deletionZones);
        KeepDrawing();
        CheckReachability(); // 불연결 제거

        // 시작 노드 활성화
        foreach (var node in Nodes)
        {
            node.SetEmpty();
        }
    }


    void Create()
    {
        xy.Add(new Vector2(x, y));
        xy.Add(new Vector2(x + Correction(85), y));
        xy.Add(new Vector2(x - Correction(85), y));
        xy.Add(new Vector2(x, y + Correction(85)));
        xy.Add(new Vector2(x, y - Correction(85)));
        for (int i = 0; i < 10; i++)
        {
            Make(x, y, 0);
        }
        show();
        BoxCheck(630f, 420f);
        RemoveNodesInsideUIRects(deletionZones);
        KeepDrawing();
        CheckReachability();

        foreach (var node in Nodes)
        {
            node.SetEmpty();
        }
    }


    public Node GetRandomNode()
    {
        List<Node> temp = new List<Node>();
        foreach (var node in Nodes)
        {
            if (node.Ntype == NodeType.Stair)
            {
                continue;
            }
            if (node.Ntype == NodeType.Save)
            {
                continue;
            }
            if (node.Ntype == NodeType.Boss)
            {
                continue;
            }
            if (node.Ntype == NodeType.Stash)
            {
                continue;
            }
            if (node.Ntype == NodeType.Engraving)
            {
                continue;
            }

            temp.Add(node);
        }

        Node selectedNode = temp[Utils.GetRandomIndex(0, temp.Count)];
        return selectedNode;
    }

    public Node GateWay()
    {
        return Nodes.FirstOrDefault(node => node != CurrentNode && node.Ntype == NodeType.GateWay);
    }

    public void NodeOff()
    {
        foreach (var node in Nodes)
        {
            node.HighlightOff();
        }
    }

    void EventSetup(int stageLevel)
    {
        NodeMaking(stageLevel);
    }


    int enemy;
    int random;
    int stair;
    int heal;
    int bank;
    int save;
    int elite;
    int reinforce;
    int boss;
    int stash;
    int gateWay;
    int engraving;

    public void NodeMaking(int stageLevel)
    {
        Nodes[0].EventSetUp(NodeType.Start);

#if DEMO_BUILD
        CertainMake(ref boss, 24, NodeType.Boss, 1, 1);
        boss = 0;
#else
        CertainMake(ref boss, 24, NodeType.Boss, 1, 1);
        boss = 0;
#endif



        var stairRule = new Dictionary<NodeType, int>
{
    { NodeType.Boss, 8 },
    { NodeType.Save, 5 }
};

        //CertainMake(ref gateWay, 20, NodeType.GateWay, 2, wayGateRule, 7);


        if (stageLevel != 2)
        {

            

            CertainMake(ref stair, 24, NodeType.Stair, 1, stairRule, 5);
            stair = 0;

        }

        var healRule = new Dictionary<NodeType, int>
            {
                { NodeType.Heal, 8 }
            };

        CertainMake(ref heal, 6, NodeType.Heal, 3, healRule, 4);
        heal = 0;



#if DEMO_BUILD

        CertainMake(ref bank, 3, NodeType.Bank, 2, 6);
        bank = 0;

#else

        CertainMake(ref bank, 3, NodeType.Bank, 4);
        bank = 0;

#endif


        var saveRule = new Dictionary<NodeType, int>
{
    { NodeType.Stair, 4 },
    { NodeType.Save, 8 },
    { NodeType.Boss, 4 }
};

        CertainMake(ref save, 24, NodeType.Save, 1, saveRule, 4);
        save = 0;



        CertainMake(ref elite, 5, NodeType.Elite, 4, 4);
        elite = 0;
        CertainMake(ref reinforce, 3, NodeType.Reinforcement, 2, 2);
        reinforce = 0;

        CertainMake(ref engraving, 4, NodeType.Engraving, 3, 4);
        engraving = 0;

        if (LoadOutManager.Instance.progresser.GetUnlockLevel() > 1)
        {
            //CertainMake(ref stash, 6, NodeType.Stash, 1);

            var stashRule = new Dictionary<NodeType, int>
            {
                { NodeType.Stair, 3 },
                { NodeType.Save, 4 },
                { NodeType.Boss, 4 }
            };

            CertainMake(ref stash, 24, NodeType.Stash, 1, stashRule, 3);
            stash = 0;
        }

        CertainMake(ref random, 2, NodeType.Random, 5, 3);
        random = 0;


        foreach (var node in Nodes)
        {
            if (node.Ntype == NodeType.Empty)
            {
                int input = Utils.GetRandomIndex(0, 100);


                

                if (node.distanceFromStart >= 3)
                {
                    if (input <= 20)
                    {
                        if (NodeAdCheck(node, NodeType.Bank, 4))
                        {
                            node.EventSetUp(NodeType.Bank);
                            continue;
                        }
                    }
                }


                if (node.distanceFromStart >= 3)
                {
                    if (input <= 34)
                    {
                        if (NodeAdCheck(node, NodeType.Reinforcement, 3))
                        {
                            node.EventSetUp(NodeType.Reinforcement);
                            continue;
                        }
                    }
                }

                if (node.distanceFromStart >= 5)
                {
                    if (input <= 40)
                    {
                        if (NodeAdCheck(node, NodeType.Elite, 5))
                        {
                            node.EventSetUp(NodeType.Elite);
                            continue;
                        }
                    }
                }


                if (node.distanceFromStart <= 3 && node.distanceFromStart >=2)
                {
                    if (input <= 80)
                    {
                        if (NodeAdCheck(node, NodeType.Random))
                        {
                            node.EventSetUp(NodeType.Random);
                            continue;
                        }
                    }
                }

                if (node.distanceFromStart >= 4)
                {
                    if (input <= 70)
                    {
                        if (NodeAdCheck(node, NodeType.Random))
                        {
                            node.EventSetUp(NodeType.Random);
                            continue;
                        }
                    }
                }



                if (input <= 100)
                {
                    node.EventSetUp(NodeType.Enemy);
                    continue;
                }

                


            }
        }
    }

    void CertainMake(ref int input, int distance, NodeType nType, int number, int distanceToNType = 1)
    {
        if (distance < 1)
        {
            return;
        }

        List<Node> shuffledNodes = Nodes.OrderBy(_ => UnityEngine.Random.value).ToList();


        foreach (var node in shuffledNodes)
        {
            if (node.Ntype == NodeType.Empty)
            {
                if (node.distanceFromStart >= distance && node.distanceFromStart < distance + 2)
                {
                    if(NodeAdCheck(node, nType, distanceToNType))
                    {
                        node.EventSetUp(nType);
                        input++;
                        if (input >= number)
                        {
                            break;
                        }
                    }
                    
                }
            }
        }
        
        if (input < number)
        {
            CertainMake(ref input, distance - 1, nType, number, distanceToNType);
        }
    }

    void CertainMake(ref int input, int distance, NodeType nType, int number, Dictionary<NodeType, int> distanceRules, int min)
    {
        if (distance < min)
        {
            return;
        }

        List<Node> shuffledNodes = Nodes.OrderBy(_ => UnityEngine.Random.value).ToList();

        foreach (var node in shuffledNodes)
        {
            if (node.Ntype == NodeType.Empty)
            {
                if (node.distanceFromStart >= distance)
                {
                    if (NodeAdCheck(node, distanceRules))
                    {
                        node.EventSetUp(nType);
                        input++;
                        if (input >= number)
                        {
                            break;
                        }
                    }
                }
            }
        }

        if (input < number)
        {
            CertainMake(ref input, distance - 1, nType, number, distanceRules, min);
        }
    }

    bool NodeAdCheck(Node node, NodeType nType)
    {
        foreach (var nod in node.nodes)
        {
            if (nod.Ntype == nType)
            {
                return false;
            }
        }

        return true;
    }

    bool NodeAdCheck(Node startNode, NodeType targetType, int distance)
    {
        HashSet<Node> visitedNodes = new HashSet<Node>();
        Queue<(Node node, int currentDistance)> queue = new Queue<(Node, int)>();

        queue.Enqueue((startNode, 0)); // 출발 노드와 초기 거리 설정
        visitedNodes.Add(startNode);

        while (queue.Count > 0)
        {
            var (currentNode, currentDistance) = queue.Dequeue();

            // 거리 제한을 초과한 경우 중단
            if (currentDistance > distance)
            {
                continue;
            }

            // 현재 노드의 타입이 대상 타입과 일치하면 false 반환
            if (currentNode.Ntype == targetType)
            {
                return false;
            }

            // 인접 노드를 탐색
            foreach (var neighbor in currentNode.nodes)
            {
                if (!visitedNodes.Contains(neighbor))
                {
                    visitedNodes.Add(neighbor);
                    queue.Enqueue((neighbor, currentDistance + 1));
                }
            }
        }

        return true;
    }

    bool NodeAdCheck(Node startNode, Dictionary<NodeType, int> typeDistanceRules)
    {
        foreach (var pair in typeDistanceRules)
        {
            if (!NodeAdCheck(startNode, pair.Key, pair.Value))
            {
                return false;
            }
        }

        return true;
    }


    public void NodeSetUp(Node node, NodeType nType, int input)
    {
        node.EventSetUp(nType);
    }



    public void NodeOutlineActive(int input)
    {
        switch (input)
        {
            case 0:
                NodeOutline(NodeType.Enemy);
                break;
            case 1:
                NodeOutline(NodeType.Random);
                break;
            case 2:
                NodeOutline(NodeType.Elite);
                break;
            case 3:
                NodeOutline(NodeType.Save);
                break;
            case 4:
                NodeOutline(NodeType.Stair);
                break;
            case 5:
                NodeOutline(NodeType.Bank);
                break;
            case 6:
                NodeOutline(NodeType.Heal);
                break;
            case 7:
                NodeOutline(NodeType.Empty);
                break;
            case 8:
                NodeOutline(NodeType.Reinforcement);
                break;
            case 9:
                NodeOutline(NodeType.Boss);
                break;
            case 10:
                NodeOutline(NodeType.Stash);
                break;
            case 11:
                NodeOutline(NodeType.Boss);
                break;
            case 12:
                NodeOutline(NodeType.Engraving);
                break;

        }
    }

    public void NodeHide()
    {
        foreach (var node in Nodes)
        {
            node.OutlineActive(false);
        }
    }

    void NodeOutline(NodeType nType)
    {
        foreach (var node in Nodes)
        {
            if (node.Ntype == nType)
            {
                node.OutlineActive(true);
            }
        }
    }


    void LineClear()
    {
        foreach (var line in Lines)
        {
            ObjectPool.Instance.Push(line.gameObject, "Line");
        }
        Lines.Clear();
    }
    void Clear()
    {
        foreach (var node in Nodes)
        {
            node.SetEmpty();
            ObjectPool.Instance.Push(node.gameObject, "Node");
        }
        Nodes.Clear();
        xy.Clear();
        coun = 0;
        Debug.Log("Destroy");
    }

    int count = 0;

    float Correction(float input)
    {
        float originalReference = 960f; // 기존 튜닝 기준
        float mapWidth = Map.GetComponent<RectTransform>().sizeDelta.x;
        return input;
    }

    




    void Make(float x, float y, int depth)
    {
        float angle = Random.Range(0f, 2f * Mathf.PI);
        float radius = Mathf.Sqrt(Random.Range(
            Correction(ssDistance) * Correction(ssDistance),
            Correction(mDistance) * Correction(mDistance))); // 균일 분포 유지

        float newx = x + radius * Mathf.Cos(angle);
        float newy = y + radius * Mathf.Sin(angle);


        if (Check(new Vector2(newx, newy)))
        {
            xy.Add(new Vector2(newx, newy));
            depth++;
        }
        if (depth < 50)
        {
            Make(newx, newy, depth);
        }
    }

    void Make(float x, float y, int depth, int maxDepth = 50)
    {
        float angle = Random.Range(0f, 2f * Mathf.PI);
        float radius = Mathf.Sqrt(Random.Range(
            Correction(ssDistance) * Correction(ssDistance),
            Correction(mDistance) * Correction(mDistance)));

        float newx = x + radius * Mathf.Cos(angle);
        float newy = y + radius * Mathf.Sin(angle);

        if (Check(new Vector2(newx, newy)))
        {
            xy.Add(new Vector2(newx, newy));
            depth++;
        }

        if (depth < maxDepth)
        {
            Make(newx, newy, depth, maxDepth);
        }
    }


    void show()
    {
        foreach (var node in xy)
        {
            float x = node.x;
            float y = node.y;
            //GameObject Node = ObjectPool.Instance.Pull("Node", new Vector3(x , y, 0f), Quaternion.identity, Map.transform);
            GameObject Node = ObjectPool.Instance.PullUI("Node", new Vector2(x, y), Quaternion.identity, Map.GetComponent<RectTransform>());
            Node nodes = Node.GetComponent<Node>();
            nodes.SetUp(node.x, node.y, coun++);
            Nodes.Add(nodes);
        }
    }

    void BoxCheck(float x, float y)
    {

        // 외부에 있는 노드를 제거합니다.
        for (int i = Nodes.Count - 1; i >= 0; i--)
        {
            // 노드의 위치를 가져옵니다.
            Vector3 nodePosition = Nodes[i].GetComponent<RectTransform>().anchoredPosition;

            // 노드가 boxBounds 내부에 있는지 확인합니다.

            if (nodePosition.x < -x || nodePosition.x > x || nodePosition.y < -y || nodePosition.y > y)
            {
                // 노드가 범위 외부에 있으면 삭제합니다.
                ObjectPool.Instance.Push(Nodes[i].gameObject, "Node"); // Unity에서 게임 오브젝트 삭제
                Nodes.RemoveAt(i); // 리스트에서도 제거
            }
        }
    }

    public void RemoveNodesInsideUIRects(RectTransform[] rects)
    {
        for (int i = Nodes.Count - 1; i >= 0; i--)
        {
            Vector2 nodeAnchoredPos = Nodes[i].GetComponent<RectTransform>().anchoredPosition;

            foreach (var rect in rects)
            {
                // RectTransform.rect는 로컬 기준이므로 anchoredPosition과 비교 가능
                if (RectContainsAnchoredPoint(rect, nodeAnchoredPos))
                {
                    ObjectPool.Instance.Push(Nodes[i].gameObject, "Node");
                    Nodes.RemoveAt(i);
                    break;
                }
            }
        }
    }

    private bool RectContainsAnchoredPoint(RectTransform rect, Vector2 point)
    {
        Rect r = rect.rect;
        Vector2 rectCenter = rect.anchoredPosition;

        float xMin = rectCenter.x + r.xMin;
        float xMax = rectCenter.x + r.xMax;
        float yMin = rectCenter.y + r.yMin;
        float yMax = rectCenter.y + r.yMax;

        return (point.x >= xMin && point.x <= xMax && point.y >= yMin && point.y <= yMax);
    }


    bool Check(Vector2 newxy)
    {
        foreach (var kvp in xy)
        {
            if (!DistanceCheck(kvp, newxy, ssDistance))
            {
                return false;
            }
        }
        return true;
    }



    bool DistanceCheck(Vector2 xy1, Vector2 xy2, float d)
    {
        Vector2 size = canvas.sizeDelta;



        if (Vector2.Distance(xy1, xy2) > Correction(d))
        {
            return true;
        }
        return false;
    }

    void KeepDrawing()
    {
        for (int i = 0; i < Nodes.Count; i++)
        {
            for (int j = 0; j < Nodes.Count; j++)
            {
                if (i != j)
                {
                    if (!DistanceCheck(Nodes[i].pos, Nodes[j].pos, sDistance))
                    {
                        Nodes[i].SetNode(Nodes[j]);
                    }
                }
            }
        }
    }

    void Drawing(float distance)
    {
        HashSet<(int, int)> connectedPairs = new HashSet<(int, int)>();

        for (int i = 0; i < Nodes.Count; i++)
        {
            for (int j = 0; j < Nodes.Count; j++)
            {
                if (i != j)
                {

                    var pair = (Mathf.Min(i, j), Mathf.Max(i, j));

                    if (!connectedPairs.Contains(pair))
                    {
                        // 거리 조건 체크
                        if (!DistanceCheck(Nodes[i].pos, Nodes[j].pos, distance))
                        {
                            // 선 그리기
                            //DrawLine(Nodes[i].GetComponent<RectTransform>(), Nodes[j].GetComponent<RectTransform>());
                            DrawLine(Nodes[i], Nodes[j]);
                            // 해당 쌍을 추가하여 중복 방지
                            connectedPairs.Add(pair);
                        }
                    }

                }
            }
        }
    }

    public void DrawConnectedLines()
    {
        HashSet<(int, int)> drawn = new HashSet<(int, int)>();

        for (int i = 0; i < Nodes.Count; i++)
        {
            Node a = Nodes[i];

            foreach (Node b in a.nodes)
            {
                int j = Nodes.IndexOf(b); // b의 인덱스를 찾음
                if (j == -1) continue;    // 리스트에 없다면 건너뜀

                var key = (Mathf.Min(i, j), Mathf.Max(i, j));
                if (!drawn.Contains(key))
                {
                    //DrawLine(a.GetComponent<RectTransform>(), b.GetComponent<RectTransform>());
                    DrawLine(a, b);
                    drawn.Add(key);
                }
            }
        }
    }


    void DrawLine(RectTransform start, RectTransform end)
    {
        //Vector3 start = new Vector3(star.x, star.y, 0f);
        //Vector3 end = new Vector3(en.x, en.y, 0f);
        //GameObject lineObject = new GameObject("Line");
        GameObject lineObject = ObjectPool.Instance.Pull("Line", MapLines.transform);
        Lines.Add(lineObject);
        UILine line = lineObject.GetComponent<UILine>();

        line.Draw(start.anchoredPosition, end.anchoredPosition, 35f);
    }
    void DrawLine(Node startNode, Node endNode)
    {
        //Vector3 start = new Vector3(star.x, star.y, 0f);
        //Vector3 end = new Vector3(en.x, en.y, 0f);
        //GameObject lineObject = new GameObject("Line");
        RectTransform start = startNode.GetComponent<RectTransform>();
        RectTransform end = endNode.GetComponent<RectTransform>();

        GameObject lineObject = ObjectPool.Instance.Pull("Line", MapLines.transform);
        Lines.Add(lineObject);
        UILine line = lineObject.GetComponent<UILine>();

        line.Draw(start.anchoredPosition, end.anchoredPosition, 35f);

        Edge edge = lineObject.GetComponent<Edge>();
        if (edge == null)
            edge = lineObject.AddComponent<Edge>();

        edge.A = startNode;
        edge.B = endNode;

        // 딕셔너리에 키 등록
        var key = KeyOf(startNode, endNode);
        if (!edgeByPair.ContainsKey(key))
            edgeByPair[key] = edge;
    }

    void CheckReachability()
    {
        // 출발점으로 선택할 노드를 설정 (예: 첫 번째 노드)
        Node startNode = Nodes[0];

        // 도달 가능한 노드들을 저장할 집합
        HashSet<Node> reachableNodes = new HashSet<Node>();

        // BFS를 사용하여 출발점에서 도달 가능한 모든 노드들을 찾음
        Queue<Node> queue = new Queue<Node>();
        queue.Enqueue(startNode);
        reachableNodes.Add(startNode);
        startNode.distanceFromStart = 0;

        while (queue.Count > 0)
        {
            Node currentNode = queue.Dequeue();
            int currentDistance = currentNode.distanceFromStart;

            foreach (Node neighbor in currentNode.nodes)
            {
                if (!reachableNodes.Contains(neighbor))
                {
                    reachableNodes.Add(neighbor);
                    queue.Enqueue(neighbor);

                    neighbor.distanceFromStart = currentDistance + 1;
                }
            }
        }

        // 도달할 수 없는 노드들을 삭제하거나 비활성화 처리
        for (int i = Nodes.Count - 1; i >= 0; i--)
        {
            if (!reachableNodes.Contains(Nodes[i]))
            {
                ObjectPool.Instance.Push(Nodes[i].gameObject, "Node"); // Unity에서 게임 오브젝트 삭제
                Nodes.RemoveAt(i); // 리스트에서도 제거
            }
        }
    }


    public Node GetNextNode(Node targetNode)
    {
        return pathCache.GetNextNode(targetNode);
    }


    public void HighlightNode(Node targetNode)
    {
        List<Node> targetNodes = pathCache.GetPathTo(targetNode);
        HashSet<Edge> targetEdges = EdgesFromPath(targetNodes);

        for (int i = 1; i < targetNodes.Count; i++)
        {
            targetNodes[i].OutlineActive(true);
        }
        foreach (var edge in targetEdges)
        {
            edge.SetHighlight(true);
        }
    }

    public void HighlightNodeOff(Node targetNode)
    {
        List<Node> targetNodes = pathCache.GetPathTo(targetNode);
        HashSet<Edge> targetEdges = EdgesFromPath(targetNodes);

        for (int i = 0; i < targetNodes.Count; i++)
        {
            targetNodes[i].OutlineActive(false);
        }
        foreach (var edge in targetEdges)
        {
            edge.SetHighlight(false);
        }
    }


    private Dictionary<(int a, int b), Edge> edgeByPair = new();

    private (int, int) KeyOf(Node u, Node v)
    {
        int iu = Nodes.IndexOf(u);
        int iv = Nodes.IndexOf(v);
        return (iu < iv) ? (iu, iv) : (iv, iu); // 정규화
    }

    HashSet<Edge> EdgesFromPath(List<Node> path, HashSet<Edge> buffer = null)
    {
        var set = buffer ?? new HashSet<Edge>();
        set.Clear();

        for (int i = 0; i + 1 < path.Count; i++)
        {
            var key = KeyOf(path[i], path[i + 1]);
            if (edgeByPair.TryGetValue(key, out var e))
                set.Add(e);
        }
        return set;
    }
}
