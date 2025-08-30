using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//[System.Serializable]
public class ButtonOnClick : MonoBehaviour
{
    public Button button;
    private bool isChoose = false;

    public void ColorChange(bool isChoose)
    {
        ColorBlock colorBlock = button.colors;


        // 선택 여부에 따라 색상 설정
        colorBlock.normalColor = isChoose ? new Color(0, 0f, 0, 1f) : Color.white;
        colorBlock.selectedColor = isChoose ? new Color(0, 0f, 0, 0.5f) : Color.white;

        button.colors = colorBlock;
    }

    public Image spriteRenderer;
    public Sprite falseSprite;
    public Sprite trueSprite;
    public void SpriteChange()
    {
        if (isChoose)
        {
            spriteRenderer.sprite = trueSprite;
            isChoose = false;
        }
        else
        {
            spriteRenderer.sprite = falseSprite;
            isChoose = true;
        }
    }

}
