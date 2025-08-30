using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AlliesBatchUI : MonoBehaviour
{
    public Structure structure;

    //public SpriteRenderer sprite;
    public Image sprite;
    public Slider hpBar;

    public Trs originTrs;

    public Move move;

    private void Awake()
    {
        move = new Move(gameObject.transform);
        originTrs = new Trs(transform.position, transform.localScale, Quaternion.identity);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            move.MoveNow(originTrs);
        }
    }

    public void SetUp(Structure structure)
    {
        this.structure = structure;
        sprite.sprite = structure.portraitMaker.baseCharacter.sprite;
        hpBar.value = (float)structure.Hp / (float)structure.MaxHp;

    }


    public void Used()
    {
        move.MoveNow(originTrs);
        gameObject.SetActive(false);
    }



    void OnMouseOver()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //BatchManager.Instance.BatchMouseOver(this);
        }
    }

    void OnMouseExit()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //BatchManager.Instance.BatchMouseExit(this);
        }
    }
    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //BatchManager.Instance.BatchMouseDown(this);
        }
    }
    private void OnMouseUp()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //BatchManager.Instance.BatchMouseUp(this);
        }
    }
}
