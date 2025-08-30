using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public enum NodeType { Enemy, Elite, Boss, Random, Stair, Heal, Save, Bank, Empty, Start, Reinforcement, Stash, Engraving, GateWay}

public class Node : MonoBehaviour
{
    public List<Node> nodes = new List<Node>();
    public Vector2 pos;

    public RectTransform rect;
    public RectTransform imageRect;
    public RectTransform outLineRect;

    public Material material;

    float x;
    float y;
    public int number = 0;

    public int distanceFromStart;

    public bool isAceptable;

    public int EnemyTime = 0;

    public NodeType Ntype = NodeType.Empty;

    //[SerializeField] Color[] colors;
    [SerializeField] Image sprite;

    [SerializeField] NodeSymbol symbol;

    public TextMeshProUGUI enemyCount;

    public GameObject PlayerPos;

    public GameObject[] Players;

    public void SetUp(float x, float y, int num, bool isCleared = true)
    {

        this.x = x;
        this.y = y;

        pos = new Vector2(x, y);
        number = num;

        if (number == 0)
        {
            //Debug.Log("Isd : " + x + "," + y);
        }


        EnemyTime = 0;
        //Material material = new Material(material);
        //sprite.material = Instantiate(material);
        //sprite.color = colors[EnemyTime];

        enemyCount.text = "";
        isAceptable = false;
        PlayerIn(false);
        if (isCleared)
        {
            nodes.Clear();
        }

        foreach (var port in Players)
        {
            port.gameObject.SetActive(false);
        }
        Players[StageManager.Instance.playerIndex].gameObject.SetActive(true);
    }

    public Vector2 InverseCorrection()
    {
        Vector2 temp = new Vector2();

        //temp.x = CameraOrt.Instance.InverseResolution(x);
        //temp.y = CameraOrt.Instance.InverseResolution(y);


        temp.x = x;
        temp.y = y;

        return temp;
    }

    public void SetEmpty()
    {
        Ntype = NodeType.Empty;
    }

    public void EventSetUp(NodeType type)
    {
        Ntype = type;
        enemyCount.text = "";

        switch (Ntype)
        {
            case NodeType.Stair:
                this.sprite.sprite = symbol.sprites[0];
                outLineImage.sprite = symbol.spriteOutlines[0];

                imageRect.sizeDelta = new Vector2(50f, 40f);
                outLineRect.sizeDelta = new Vector2(50f, 40f);


                break;
            case NodeType.Enemy:
                this.sprite.sprite = symbol.sprites[1];
                outLineImage.sprite = symbol.spriteOutlines[1];

                imageRect.sizeDelta = new Vector2(35f, 35f);
                outLineRect.sizeDelta = new Vector2(35f, 35f);

                break;
            case NodeType.Elite:
                this.sprite.sprite = symbol.sprites[7];
                outLineImage.sprite = symbol.spriteOutlines[7];

                imageRect.sizeDelta = new Vector2(65f, 65f);
                outLineRect.sizeDelta = new Vector2(65f, 65f);

                break;
            case NodeType.Random:
                this.sprite.sprite = symbol.sprites[6];
                outLineImage.sprite = symbol.spriteOutlines[6];

                imageRect.sizeDelta = new Vector2(40f, 40f);
                outLineRect.sizeDelta = new Vector2(40f, 40f);

                break;
            case NodeType.Boss:
                this.sprite.sprite = symbol.sprites[9];
                outLineImage.sprite = symbol.spriteOutlines[9];

                imageRect.sizeDelta = new Vector2(70f, 70f);
                outLineRect.sizeDelta = new Vector2(70f, 70f);

                break;
            case NodeType.Heal:
                this.sprite.sprite = symbol.sprites[2];
                outLineImage.sprite = symbol.spriteOutlines[2];

                imageRect.sizeDelta = new Vector2(45f, 40f);
                outLineRect.sizeDelta = new Vector2(45f, 40f);

                break;
            case NodeType.Save:
                this.sprite.sprite = symbol.sprites[5];
                outLineImage.sprite = symbol.spriteOutlines[5];

                imageRect.sizeDelta = new Vector2(40f, 50f);
                outLineRect.sizeDelta = new Vector2(40f, 50f);

                break;
            case NodeType.Bank:
                this.sprite.sprite = symbol.sprites[3];
                outLineImage.sprite = symbol.spriteOutlines[3];

                imageRect.sizeDelta = new Vector2(45f, 45f);
                outLineRect.sizeDelta = new Vector2(45f, 45f);

                break;
            case NodeType.Empty:
                this.sprite.sprite = symbol.sprites[4];
                outLineImage.sprite = symbol.spriteOutlines[4];

                imageRect.sizeDelta = new Vector2(30f, 30f);
                outLineRect.sizeDelta = new Vector2(30f, 30f);

                break;
            case NodeType.Start:
                this.sprite.sprite = symbol.sprites[4];
                outLineImage.sprite = symbol.spriteOutlines[4];

                imageRect.sizeDelta = new Vector2(30f, 30f);
                outLineRect.sizeDelta = new Vector2(30f, 30f);

                break;

            case NodeType.Reinforcement:
                this.sprite.sprite = symbol.sprites[8];
                outLineImage.sprite = symbol.spriteOutlines[8];

                imageRect.sizeDelta = new Vector2(45f, 35f);
                outLineRect.sizeDelta = new Vector2(45f, 35f);

                break;

            case NodeType.Stash:
                this.sprite.sprite = symbol.sprites[10];
                outLineImage.sprite = symbol.spriteOutlines[10];

                imageRect.sizeDelta = new Vector2(55f, 45f);
                outLineRect.sizeDelta = new Vector2(55f, 45f);

                break;

            case NodeType.Engraving:
                this.sprite.sprite = symbol.sprites[11];
                outLineImage.sprite = symbol.spriteOutlines[11];

                imageRect.sizeDelta = new Vector2(50f, 45f);
                outLineRect.sizeDelta = new Vector2(50f, 45f);

                break;

        }

    }

    public void SetNode(Node node)
    {
        nodes.Add(node);
    }

    public void PlayerIn(bool check)
    {
        if (check)
        {
            StageManager.Instance.NodeSet(this);

            
        }
        PlayerPos.SetActive(check);
    }

    public void Activate()
    {
        if (EnemyTime == 0)
        {
            //sprite.color = colors[5];
            enemyCount.text = "";
        }
        isAceptable = true;
        Highlight();
        //sprite.material.SetFloat("_SineScaleFrequency", 4);

    }

    public void Clear()
    {
        if (EnemyTime == 0)
        {
            EnemyTime = 4;
            enemyCount.text =EnemyTime.ToString();
        }
        //sprite.color = colors[0];
    }

    public GameObject Outline;
    public Image outLineImage;

    public void OutlineActive(bool check)
    {
        Outline.SetActive(check);
    }


    public bool EnemySpawn()
    {
        EnemyTime -= 1;
        //sprite.color = colors[EnemyTime];
        enemyCount.text = EnemyTime.ToString();
        if (EnemyTime == 0)
        {
            return false;
        }
        else
        {
            return true;
        }

    }


    public void MouseClick()
    {
        //Debug.Log("Zero");
        if (!StageManager.Instance.isNodeClickable)
        {
            return;
        }

        


        if (isAceptable)
        {
            MouseExit();
            isAceptable = false;
            //sprite.material.SetFloat("_SineScaleFrequency", 0);
            //Debug.Log("First");

            StageManager.Instance.NodeSet();
            SetPlayer();
            StageManager.Instance.NodeClick(this);
            //Debug.Log("Last");


        }
        else
        {
            if (PlayerPrefs.GetInt("NodeSkipping", 0) == 0)
            {
                return;
            }

            Node temp = StageManager.Instance.Maker.GetNextNode(this);
            if (temp != null)
            {
                MouseExit();
                temp.NodeSkip(this);

                if (StageManager.Instance.isNodeClickable)
                {
                    MouseEnter();
                }
            }
        }
    }

    public void NodeSkip(Node targetNode)
    {
        isAceptable = false;
        StageManager.Instance.NodeSet();
        SetPlayer();
        StageManager.Instance.NodeClick(this);
    }

    public void SetPlayer()
    {
        PlayerIn(true);
        foreach (var node in nodes)
        {
            StageManager.Instance.Beforenodes.Add(node);
            node.PlayerIn(false);
            node.Activate();
        }
    }

    public void GetIn()
    {
        foreach (var node in nodes)
        {
            node.Activate();
        }
    }

    Sequence sequence;
    public void Highlight()
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        sequence = DOTween.Sequence();
        sequence.Append(rect.DOScale(new Vector2(1.5f, 1.5f), 0.6f));

        sequence.SetLoops(-1, LoopType.Yoyo);
    }
    public void HighlightOff()
    {
        if (sequence != null)
        {
            if (sequence.IsPlaying())
            {
                sequence.Kill();
            }
        }
        rect.DOScale(new Vector2(1f, 1f), 0.1f);
    }


    public void MouseEnter()
    {
        StageManager.Instance.Maker.HighlightNode(this);
    }

    public void MouseExit()
    {
        StageManager.Instance.Maker.HighlightNodeOff(this);
    }

}
