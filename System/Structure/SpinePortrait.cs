using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpineParts
{
    public GameObject baseCharacter;
    public Sprite background;
    //public Animator animator;

}

public class SpinePortrait : MonoBehaviour
{
    public GameObject AnimatedParts;

    public SpriteRenderer background;

    public SpriteMask frontMask;
    public SpriteMask hideMask;

    Animator animator;

    public void SetOff()
    {
        AnimatedParts.SetActive(false);
        for (int i = AnimatedParts.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = AnimatedParts.transform.GetChild(i);
            Destroy(child.gameObject);
        }
        animator = null;
    }

    public void Setup(SpineParts obj)
    {
        SetOff();

        

        AnimatedParts.SetActive(true);
        //AnimatedParts = obj.baseCharacter;

        GameObject part = Instantiate(obj.baseCharacter, AnimatedParts.transform);
        part.transform.localPosition = Vector3.zero;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = Vector3.one;

        animator = part.GetComponent<Animator>();

        background.sprite = obj.background;
    }

    public void SetParameter(bool check, string parameter)
    {
        animator.SetBool(parameter, check);
    }

}
