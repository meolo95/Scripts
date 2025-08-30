using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

[ExecuteInEditMode()]
public class ToolTip : MonoBehaviour
{
    [SerializeField] Image frontImage;
    [SerializeField] Image backImage;

    [SerializeField] TextMeshProUGUI frontNumber;
    [SerializeField] TextMeshProUGUI backNumber;

    [SerializeField] TextMeshProUGUI header;
    [SerializeField] TextMeshProUGUI content;

    [SerializeField] Image frame;
    [SerializeField] Image allyBehaviorFrame;
    [SerializeField] Image enemyBehaviorFrame;

    public RectTransform canvasRectTransform;

    public RectTransform trans;

    public LayoutElement layoutElement;

    public VerticalLayoutGroup layoutGroup;

    public int characterLimit;

    public void SetFrame(BehaviorType bType)
    {
        frame.gameObject.SetActive(bType == BehaviorType.None);
        allyBehaviorFrame.gameObject.SetActive(bType == BehaviorType.Ally);
        enemyBehaviorFrame.gameObject.SetActive(bType == BehaviorType.Enemy);

        switch (bType)
        {
            case BehaviorType.Ally:
            case BehaviorType.Enemy:
                layoutGroup.padding.top = 15;
                layoutGroup.padding.bottom = 15;
                layoutGroup.spacing = 15;
                break;

            case BehaviorType.None:
            default:
                layoutGroup.padding.top = 10;
                layoutGroup.padding.bottom = 10;
                layoutGroup.spacing = 5;
                break;
        }
    }

    public void Clear()
    {
        frontImage.sprite = null;
        backImage.sprite = null;
        frontNumber.text = "";
        header.text = "";
        content.text = "";

        gameObject.SetActive(false);
    }

    public void Getter(TooltipContent tooltip, bool isKey = true)
    {
        //SetText(pos, tooltip.content, tooltip.header);

        
        SetFrame(tooltip.bType);

        SetText(tooltip, isKey);

        gameObject.SetActive(true);
    }
    public void SetOff()
    {
        gameObject.SetActive(false);
    }

    public void SetText(TooltipContent tooltip, bool isKey)
    {
        if (string.IsNullOrEmpty(tooltip.header))
        {
            this.header.gameObject.SetActive(false);
        }
        else
        {
            this.header.gameObject.SetActive(true);
        }

        if (string.IsNullOrEmpty(tooltip.frontNumber))
        {
            this.frontNumber.gameObject.SetActive(false);
        }
        else
        {
            this.frontNumber.gameObject.SetActive(true);
        }

        if (string.IsNullOrEmpty(tooltip.backNumber))
        {
            this.backNumber.gameObject.SetActive(false);
        }
        else
        {
            this.backNumber.gameObject.SetActive(true);
        }

        if (tooltip.frontImage == null)
        {
            this.frontImage.gameObject.SetActive(false);
        }
        else
        {
            this.frontImage.gameObject.SetActive(true);
        }

        if (tooltip.backImage == null)
        {
            this.backImage.gameObject.SetActive(false);
        }
        else
        {
            this.backImage.gameObject.SetActive(true);
        }

        if (isKey)
        {
            this.content.text = RemoveBrackets(LocalizationManager.GetLocalizedText(tooltip.content));
            this.header.text = RemoveBrackets(LocalizationManager.GetLocalizedText(tooltip.header));
        }
        else
        {
            this.content.text = RemoveBrackets(tooltip.content);
            this.header.text = RemoveBrackets(tooltip.header);
        }


        this.frontNumber.text = tooltip.frontNumber;
        this.backNumber.text = tooltip.backNumber;

        this.frontImage.sprite = tooltip.frontImage;
        this.backImage.sprite = tooltip.backImage;

    }

    public void SetText(Vector3 pos, string content, string header = "")
    {
        //trans.position = pos;
        
        if (string.IsNullOrEmpty(header))
        {
            this.header.gameObject.SetActive(false);
        }
        else
        {
            this.header.gameObject.SetActive(true);
        }

        if (string.IsNullOrEmpty(content))
        {

        }
        else
        {

        }


        this.content.text = content;
        this.header.text = header;

        //int headerLength = this.header.text.Length;
        //int contentLength = this.content.text.Length;
        //layoutElement.enabled = (headerLength > characterLimit || contentLength > characterLimit ? true : false);
    }

    private void Update()
    {
        //transform.position = Input.mousePosition;
    }


    private string RemoveBrackets(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Replace("[", "").Replace("]", "");
    }

}
