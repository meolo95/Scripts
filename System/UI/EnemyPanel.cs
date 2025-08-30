using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyPanel : MonoBehaviour
{
    public new TextMeshProUGUI name;
    public EnemyProperty enemy;
    public Image Sprite;
    public Image Background;
    public Image Front;
    public Image parts;
    public TextMeshProUGUI volumeText;
    EnemyEscape ui;

    public void SetUp(EnemyProperty enemy, EnemyEscape ui)
    {
        this.enemy = enemy;
        name.text = enemy.Name;

        if (!enemy.isCatchable)
        {
            volumeText.text = "X";
        }
        else
        {
            volumeText.text = enemy.volume.ToString();
        }


        if (enemy.portrait.front != null)
        {
            Front.gameObject.SetActive(true);
            Front.sprite = enemy.portrait.front;
        }
        else
        {
            Front.gameObject.SetActive(false);
        }


        if (enemy.portrait.parts != null)
        {
            parts.gameObject.SetActive(true);
            parts.sprite = enemy.portrait.parts;
        }
        else
        {
            parts.gameObject.SetActive(false);
        }

        if (enemy.portrait.baseCharacter != null)
        {
            Sprite.gameObject.SetActive(true);
            Sprite.sprite = enemy.portrait.baseCharacter;
        }
        else
        {
            Sprite.gameObject.SetActive(false);
        }

        if (enemy.portrait.background != null)
        {
            Background.gameObject.SetActive(true);
            Background.sprite = enemy.portrait.background;
        }
        else
        {
            Background.gameObject.SetActive(false);
        }


        this.ui = ui;
        gameObject.SetActive(true);
    }

    public void SetOff()
    {
        gameObject.SetActive(false);
    }

    public void OnClick()
    {
        ui.Check = false;
        LoadOutManager.Instance.enterM.UnPack(enemy);
    }
}
