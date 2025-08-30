using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetMark : MonoBehaviour
{
    public GameObject targetMark;
    public SpriteRenderer spriteRenderer;
    
    public TargetMark(GameObject targetMark)
    {
        this.targetMark = targetMark;
        spriteRenderer = targetMark.GetComponent<SpriteRenderer>();
    }

    public void SetTarget(Vector3 position)
    {
        targetMark.SetActive(true);
        targetMark.transform.position = position;
    }

    public void OffTarget()
    {
        targetMark.SetActive(false);
    }

    public void SetColor(bool color)
    {
        Color newColor;

        if (color)
        {
            newColor = Color.red;
            newColor.a = 0.5f; // 알파 값을 낮게 설정하여 색깔을 연하게 만듦
        }
        else
        {
            newColor = Color.blue;
            newColor.a = 0.5f; // 알파 값을 낮게 설정하여 색깔을 연하게 만듦
        }

        spriteRenderer.color = newColor;
    }
}
