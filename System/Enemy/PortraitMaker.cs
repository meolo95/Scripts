using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Portrait
{
    public Sprite baseCharacter;
    public Sprite background;
    public Sprite frontground;

    public Sprite front;
    public Sprite back;


    public Sprite parts;
    
}


public class PortraitMaker : MonoBehaviour
{

    public SpriteRenderer baseCharacter;
    public SpriteRenderer background;
    public SpriteRenderer frontground;

    public SpriteRenderer front;
    public SpriteRenderer back;

    public SpriteRenderer parts;

    public SpriteMask frontMask;
    public SpriteMask hideMask;

    public Portrait portrait;

    public void SetHide(bool check)
    {
        frontMask.gameObject.SetActive(!check);
        hideMask.gameObject.SetActive(check);
    }


    public void SetUp(Portrait portrait, bool IsFlip)
    {
        this.portrait = portrait;

        baseCharacter.sprite = portrait.baseCharacter;
        background.sprite = portrait.background;
        frontground.sprite = portrait.frontground;
        front.sprite = portrait.front;
        back.sprite = portrait.back;
        parts.sprite = portrait.parts;

        Flip(baseCharacter, IsFlip);
        Flip(background, IsFlip);
        Flip(frontground, IsFlip);
        Flip(front, IsFlip);
        Flip(back, IsFlip);
        Flip(parts, IsFlip);
    }

    public void Flip(SpriteRenderer render, bool IsFilp)
    {
        Vector3 current = render.gameObject.transform.localScale;

        if (!IsFilp)
        {
            
            current.x = Mathf.Abs(current.x) * -1;

            render.gameObject.transform.localScale = current;
            
        }
        else
        {
            current.x = Mathf.Abs(current.x) * 1;

            render.gameObject.transform.localScale = current;
            //Debug.Log("Fliped");
        }
    }

}
