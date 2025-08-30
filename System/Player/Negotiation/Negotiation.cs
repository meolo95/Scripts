using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.UI.Image;
using UnityEngine.XR;

public class Negotiation : MonoBehaviour
{
    public static Negotiation Instance;
    //Vector3 start = new Vector3(7.65f, 1.65f, 1f);
    [SerializeField] LineRenderer line;
    [SerializeField] LineDraw linedraw;

    [SerializeField] BoxCollider2D zone;

    //[SerializeField] EffectSO MoneyImpact;
    //[SerializeField] EffectSO Suceed;

    public RectTransform pos;

    public GameObject outline;

    bool isOut;
    bool isDrag;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(Instance);
        }
        //linedraw = new LineDraw(line, Vector3.up);
        
    }

    public EnemyStructure target;

    private void Update()
    {
        DetectCardArea();
        if (isDrag)
        {
            Drag();
        }

        SetUse();
    }

    void SetUse()
    {
        if (locker.isLocked)
        {
            outline.SetActive(false);
            return;
        }

        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            outline.SetActive(true);
        }
        else
        {
            outline.SetActive(false);
        }
    }

    EffectSO _gp;
    EffectSO goldProjectile => _gp ??= AddressableManager.Instance.GetCached<EffectSO>("GoldProjectile01");


    bool isNegoFree;

    public void SetNextNegoFree()
    {
        isNegoFree = true;
    }

    void Negotiate()
    {
        if (target != null)
        {
            if (target is EnemyStructure es)
            {
                if (!es.property.isTutorial)
                {
                    if (!es.property.isCatchable)
                    {
                        return;
                    }
                }

            }


            int dealAmount = target.DealAmount;

            if (isNegoFree)
            {
                dealAmount = 0;
                isNegoFree = false;
            }

            if (StageManager.Instance.Moneys.MoneySet(dealAmount))
            {
                if (target is Structure tw)
                {

                    //ActionQueueManager.Instance.EnqueueVoidActionAfter(() => VFXObjectPool.Instance.VFXPull("GoldProjectile01", 1.5f, tw, PlayerManager.Instance.pStructure, );
                    ActionQueueManager.Instance.EnqueueVoidActionAfter(() => goldProjectile.Excute(tw, PlayerManager.Instance.pStructure), goldProjectile.Time);


                    if (target.NegoSuceed())
                    {
                        var copy = target.property.GetEnemy(); // บนป็


                        PlayerManager.Instance.AlliesIn(copy);


                        TutorialManager.Instance.ExecuteFlag("NegoTipOff");
                    }

                    target.CatchPredicUIBack();
                }
                
                
            }
            else
            {
                target.CatchPredicUIBack();
            }
        }
    }

    void Drag()
    {
        Vector3 mousePos = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 1f);
        
        if (isOut)
        {
            linedraw.SetActive(true);
            linedraw.DrawCurve(Utils.RectToWorld(pos), mousePos);
            if (target != null)
            {
                linedraw.SetColor(true);

            }
            else
            {
                linedraw.SetColor(false);
            }
        }
        else
        {
            linedraw.SetActive(false);
        }

    }
    void DetectCardArea()
    {
        if (zone.bounds.Contains(Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            isOut = false;
        }
        else
        {
            isOut = true;
        }
    }

    public Locker locker;
    public UIBasic negoWarning;

    public void OnClickDown()
    {
        if (locker.isLocked)
        {
            return;
        }

        if (TurnManager.Instance.turn == ETurn.Myturn)
        {
            if (PlayerManager.Instance.MerNum < PlayerManager.Instance.MaxMerNum)
            {
                isDrag = true;
                AudioManager.Instance.Play("CardHandle", PlayType.Loop, true);
            }
            else
            {
                negoWarning.OpenThenClose(0f, 0f, 0.5f, 2f);
                AudioManager.Instance.Play("TargetBlock");
            }
        }
    }

    public void OnClickUp()
    {
        if (isDrag)
        {
            isDrag = false;

            linedraw.SetActive(false);

            if (target != null)
            {
                Negotiate();
            }

            target = null;
            AudioManager.Instance.Stop("CardHandle", true);
        }
        
    }

    public void TargetMouseOver(LineCell cell)
    {
        if (isDrag)
        {
            Structure structure = cell.GetStructure();
            if (structure is EnemyStructure enemyStructure)
            {
                if (structure is not FriendlyStructure friendlyStructure)
                {
                    this.target = enemyStructure;
                    if (enemyStructure.property.isCatchable || enemyStructure.property.isTutorial)
                    {
                        enemyStructure.CatchPredicUISetUp(isNegoFree);
                    }
                }
            }
        }
    }
    public void TargetMouseExit(LineCell cell)
    {
        if (isDrag)
        {
            if (cell.GetStructure() is EnemyStructure enemyStructure)
            {
                if (cell.GetStructure() is not FriendlyStructure friendlyStructure)
                {
                    this.target = null;
                    enemyStructure.CatchPredicUIBack();
                }
            }
        }
    }
}
