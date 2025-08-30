using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using System.Text;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine.InputSystem;

public class ToolTipManager : MonoBehaviour
{
    public static ToolTipManager Instance;

    public RectTransform CanvasRect;


    public RectTransform TooltipPanelRect;
    public ToolTip[] tooltips;

    private UIToolTipList _uiKeywords;

    public UIToolTipList UIKeywords => _uiKeywords ??= AddressableManager.Instance.GetCached<UIToolTipList>("UIToolTipList");


    //public RectTransform EnlargeTooltipPanelRect;
    //public ToolTip[] Enlargetooltips;

    public SpriteToolTip spriteTooltip;

    public RectTransform CTooltipRect;
    public CardTooltip cardTooltip;


    public RectTransform upTooltipPanelRect;
    public ToolTip[] upTooltips;

    //public KeywordList Keywords;

    public KeywordDictionary Keywords;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            //Keywords = keywordLists[0];
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetLanguage(int index)
    {
        //Keywords = keywordLists[index];
        //InformationCarrier.Instance.keywordList = Keywords;
    }

    public void SetLanguage(KeywordDictionary newDict)
    {
        Keywords = newDict;
        InformationCarrier.Instance.keywordList = newDict;
    }

    private HashSet<string> activeHeaders = new HashSet<string>();

    private void SetTooltipPanel(List<TooltipContent> dataList, bool isKey, bool clearHeaderCache = true, int startIndex = 0)
    {
        if (clearHeaderCache)
        {
            activeHeaders.Clear();
            foreach (var tooltip in tooltips)
                tooltip.SetOff();
        }

        TooltipPanelRect.gameObject.SetActive(true);

        

        int count = 0;
        for (int i = 0; i < dataList.Count && startIndex + count < tooltips.Length; i++)
        {
            string header = dataList[i].header;
            if (string.IsNullOrEmpty(header) || activeHeaders.Contains(header))
                continue;

            tooltips[startIndex + count].Getter(dataList[i], isKey);
            activeHeaders.Add(header);
            count++;
        }
    }

    private void SetUpTooltipPanel(List<TooltipContent> dataList, bool isKey)
    {
        foreach (var tooltip in upTooltips)
            tooltip.SetOff();

        if (dataList.Count > 0)
        {
            upTooltipPanelRect.gameObject.SetActive(true);
        }

        int appliedCount = 0;

        for (int i = 0; i < dataList.Count; i++)
        {
            if (appliedCount >= 6)
                break;

            string header = dataList[i].header;

            if (string.IsNullOrEmpty(header) || activeHeaders.Contains(header))
                continue;

            upTooltips[i].Getter(dataList[i], isKey);

            appliedCount++;
        }
    }


    public void SetUpTooltip(List<string> descriptions)
    {
        List<TooltipContent> tooltips = new List<TooltipContent>();
        HashSet<string> addedHeaders = new HashSet<string>();


        foreach (var word in Keywords.keywords)
        {
            foreach (var desc in descriptions)
            {
                if (desc.Contains(word.header))
                {
                    if (addedHeaders.Contains(word.header))
                        continue;

                    TooltipContent tooltipContent = new TooltipContent();
                    tooltipContent.header = word.header;
                    tooltipContent.content = word.content;
                    tooltipContent.frontImage = word.frontImage;
                    tooltipContent.backImage = word.backImage;
                    tooltipContent.frontNumber = word.frontNumber;
                    tooltipContent.backNumber = word.backNumber;
                    tooltips.Add(tooltipContent);

                    addedHeaders.Add(word.header);
                }
            }
        }

        SetUpTooltipPanel(tooltips, false);
    }


    // 툴팁 텍스트 툴팁 추출
    public void UpTooltipDescriptionCheck(List<TooltipContent> tooltips)
    {
        List<string> descriptions = new List<string>();

        foreach (var tooltip in tooltips)
        {
            MatchCollection matches = Regex.Matches(tooltip.content, @"\[(.*?)\]");

            foreach (Match match in matches)
            {
                string keyword = match.Groups[1].Value;
                descriptions.Add(keyword);
            }
        }

        SetUpTooltip(descriptions);
    }

    //카드 structure 텍스트 툴팁 추출
    public void KeywordsCheck(string description, Vector3 pos)
    {
        List<TooltipContent> tooltips = new List<TooltipContent> ();
        MatchCollection matches = Regex.Matches(description, @"\[(.*?)\]");


        foreach (Match match in matches)
        {
            string keyword = match.Groups[1].Value;

            foreach (var word in Keywords.keywords)
            {
                if (keyword.Contains(word.header))
                {
                    TooltipContent tooltipContent = new TooltipContent();
                    tooltipContent.header = word.header;
                    tooltipContent.content = word.content;
                    tooltipContent.frontImage = word.frontImage;
                    tooltipContent.backImage = word.backImage;
                    tooltipContent.frontNumber = word.frontNumber;
                    tooltipContent.backNumber = word.backNumber;
                    tooltips.Add(tooltipContent);
                }
            }
        }

        

        

        //Vector3 temp = pos + new Vector3(0.85f, 1.95f, 0);
        ShowTooltip(tooltips, pos, false);
    }


    //카드 ui 텍스트 툴팁 추출
    public void KeywordsCheck(string description, RectTransform rect, float pivotX = 0.35f, float pivotY = 0f)
    {
        List<TooltipContent> tooltips = new List<TooltipContent>();
        List<Property> Properties = new List<Property>();
        MatchCollection matches = Regex.Matches(description, @"\[(.*?)\]");

        foreach (Match match in matches)
        {
            string keyword = match.Groups[1].Value;

            foreach (var word in Keywords.keywords)
            {
                if (keyword.Contains(word.header))
                {
                    tooltips.Add(new TooltipContent
                    {
                        header = word.header,
                        content = word.content,
                        frontImage = word.frontImage,
                        backImage = word.backImage,
                        frontNumber = word.frontNumber,
                        backNumber = word.backNumber
                    });
                }
            }


            foreach (var word in Keywords.cards)
            {
                if (keyword.Contains(word.header))
                {
                    Property relatedProperty = word.relatedProperty;
                    if (!Properties.Contains(relatedProperty))
                    {
                        Properties.Add(relatedProperty);
                    }
                }
            }

        }




        Vector3 temp = rect.position;
        Vector3 cardTemp = rect.position;
        ShowTooltipRect(tooltips, temp, pivotX, pivotY, false);
        ShowTooltipCard(Properties);
        //AppendTooltipRect(tooltips, temp, pivotX, pivotY, false);
    }


    // 렐릭, 툴팁카드, 이벤트 텍스트 렐릭 툴팁 추출
    public void KeywordsCheckAppend(string description)
    {
        List<TooltipContent> tooltips = new List<TooltipContent>();
        MatchCollection matches = Regex.Matches(description, @"\[(.*?)\]");


        foreach (Match match in matches)
        {
            string keyword = match.Groups[1].Value;

            foreach (var word in Keywords.keywords)
            {
                if (keyword.Contains(word.header))
                {
                    TooltipContent tooltipContent = new TooltipContent();
                    tooltipContent.header = word.header;
                    tooltipContent.content = word.content;
                    tooltipContent.frontImage = word.frontImage;
                    tooltipContent.backImage = word.backImage;
                    tooltipContent.frontNumber = word.frontNumber;
                    tooltipContent.backNumber = word.backNumber;
                    tooltips.Add(tooltipContent);
                }
            }
        }


        AppendTooltipRect(tooltips, false);
    }

    public void KeywordsCheck(string description)
    {
        List<TooltipContent> tooltips = new List<TooltipContent>();
        foreach (var word in Keywords.keywords)
        {
            if (description.Contains(word.header))
            {
                TooltipContent tooltipContent = new TooltipContent();
                tooltipContent.header = word.header;
                tooltipContent.content = word.content;
                tooltipContent.frontImage = word.frontImage;
                tooltipContent.backImage = word.backImage;
                tooltipContent.frontNumber = word.frontNumber;
                tooltipContent.backNumber = word.backNumber;
                tooltips.Add(tooltipContent);
            }
        }
        //ShowTooltipRect(tooltips, false);
    }


    public void SpriteWordCheck(string description, Pair<int, int>[] xy)
    {
        string area = LocalizationManager.GetLocalizedText("Area-Exception");

        if (description.Contains(area))
        {
            ShowSpriteTooltipRect(xy);
        }

    }

    public void ShowTooltip(List<TooltipContent> tooltips, Transform pos, float xPivot, bool isKey = true)
    {
        SetTooltipPanel(tooltips, isKey);

        LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipPanelRect);
        Canvas.ForceUpdateCanvases();

        TooltipPanelRect = SettedPivot(CoordinateConvert(pos), xPivot);

        TooltipPanelRect.gameObject.SetActive(true);
    }

    public void ShowTooltip(List<TooltipContent> tooltips, Transform pos, bool isKey = true)
    {

        SetTooltipPanel(tooltips, isKey);

        LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipPanelRect);
        Canvas.ForceUpdateCanvases();


        TooltipPanelRect = Pivot(CoordinateConvert(pos), 0.25f);

        TooltipPanelRect.gameObject.SetActive(true);
    }

    public void ShowTooltip(List<TooltipContent> tooltips, Vector3 pos, bool isKey = true)
    {
        SetTooltipPanel(tooltips, isKey);

        LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipPanelRect);
        Canvas.ForceUpdateCanvases();

        TooltipPanelRect = Pivot(CoordinateConvert(pos), 0.45f, -0.35f);

        TooltipPanelRect.gameObject.SetActive(true);
    }

    public void ShowTooltipRect(List<TooltipContent> tooltips, Vector3 pos, float pivotX = 0f, float pivotY = 0f, bool isKey = true)
    {

        SetTooltipPanel(tooltips, isKey);


        LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipPanelRect);
        Canvas.ForceUpdateCanvases();

        TooltipPanelRect = RectPivot(ResolutionConvert(pos), pivotX, pivotY);


        TooltipPanelRect.gameObject.SetActive(true);
    }



    public void AppendTooltipRect(List<TooltipContent> tooltips, bool isKey = true)
    {

        int startIndex = 0;

        // 이미 tooltips[]에 내용이 존재할 경우 그 뒤부터 추가
        for (int i = 0; i < this.tooltips.Length; i++)
        {
            if (!this.tooltips[i].gameObject.activeSelf)
            {
                startIndex = i;
                break;
            }
        }
        SetTooltipPanel(tooltips, isKey, false, startIndex);

        //ForceRepositionTooltip();
    }

    public void ForceRepositionTooltip(float pivotX = 0.35f, float pivotY = 0f)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(TooltipPanelRect);
        Canvas.ForceUpdateCanvases();

        //  현재 위치를 캔버스 기준 화면 좌표로 변환
        Vector3 screenPos = ResolutionConvert(TooltipPanelRect.position);

        //  피벗과 위치 다시 설정
        TooltipPanelRect = RectPivot(screenPos, pivotX, pivotY);

        TooltipPanelRect.gameObject.SetActive(true);
    }

    public void ShowTooltipRect(List<TooltipContent> tooltips, bool isKey = true)
    {
    }

    public void ShowTooltipCard(List<Property> properties)
    {
        if (properties.Count != 0)
        {
            TooltipPanelRect.gameObject.SetActive(true);
            CTooltipRect.gameObject.SetActive(true);
            //CTooltipRect = RectCardPivot(pos);
            cardTooltip.gameObject.SetActive(true);
            cardTooltip.Getter(properties);

            StringBuilder combinedDescription = new StringBuilder();
            for (int i = 0; i < properties.Count; i++)
            {
                combinedDescription.AppendLine(properties[i].GetDescription()); //  추출용 메서드
            }

            //  키워드 추출 및 누적 툴팁 추가
            KeywordsCheckAppend(combinedDescription.ToString());
            
        }
        else
        {
        }

    }

    public void ShowTooltipEnemy(List<EnemyProperty> enemies, Vector3 pos)
    {
        if (enemies.Count != 0)
        {
            List<TooltipContent> tooltips = new List<TooltipContent>();
            foreach (var enemy in enemies)
            {
                TooltipContent tooltipContent = new TooltipContent();
                tooltipContent.header = enemy.Name;
                tooltipContent.content = LocalizationManager.GetLocalizedText(enemy.description);
                tooltips.Add(tooltipContent);
            }

            ShowTooltipRect(tooltips, pos, 0f, 0f, false);

        }
    }

    public void ShowSpriteTooltipRect(Pair<int, int>[] xy)
    {
        spriteTooltip.gameObject.SetActive(true);
        spriteTooltip.Getter(xy);
    }

    public void HideSpriteTooltip()
    {
        spriteTooltip.gameObject.SetActive(false);
        spriteTooltip.SetOff();
    }

    public void HideCardTooltip()
    {
        cardTooltip.gameObject.SetActive(false);
    }

    public void HideEnlargeTooltip()
    {
    }

    public void HideUpTooltips()
    {
        upTooltipPanelRect.gameObject.SetActive(false);
        foreach (var tooltip in upTooltips)
        {
            tooltip.SetOff();
        }
    }

    public void HideAllTooltip()
    {
        HideSpriteTooltip();
        HideCardTooltip();
        HideUpTooltips();
        TooltipPanelRect.gameObject.SetActive(false);
        CTooltipRect.gameObject.SetActive(false);
        foreach (var tooltip in tooltips)
        {
            tooltip.SetOff();
        }
    }

    public Vector3 CoordinateConvert(Transform pos)
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(pos.position);

        // 화면 좌표를 캔버스 크기에 맞게 보정
        float canvasScaleX = CanvasRect.sizeDelta.x / Screen.width;
        float canvasScaleY = CanvasRect.sizeDelta.y / Screen.height;

        // 화면 좌표를 캔버스 좌표로 변환
        screenPos.x *= canvasScaleX;
        screenPos.y *= canvasScaleY;

        return screenPos;
    }
    public Vector3 CoordinateConvert(Vector3 pos)
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(pos);

        return ResolutionConvert(screenPos);
    }
    public Vector3 ResolutionConvert(Vector3 pos)
    {
        Vector3 screenPos = pos;

        float canvasScaleX = CanvasRect.sizeDelta.x / Screen.width;
        float canvasScaleY = CanvasRect.sizeDelta.y / Screen.height;

        // 화면 좌표를 캔버스 좌표로 변환
        screenPos.x *= canvasScaleX;
        screenPos.y *= canvasScaleY;

        return screenPos;
    }

    public Vector3 ResolutionDeConvert(Vector3 pos)
    {
        Vector3 screenPos = pos;
        float canvasScaleX = Screen.width / CanvasRect.sizeDelta.x;
        float canvasScaleY = Screen.height/ CanvasRect.sizeDelta.y;
        screenPos.x *= canvasScaleX;
        screenPos.y *= canvasScaleY;

        return screenPos;
    }


    RectTransform RectPivot(Vector3 pos, float pivotValueX = 0f, float pivotValueY = 0f)
    {
        //Vector2 canvasSize = CanvasRect.sizeDelta;
        Vector2 canvasSize = CanvasRect.sizeDelta;


        // pos 값을 캔버스 크기 기준으로 비율로 변환
        float normalizedX = pos.x / canvasSize.x;
        float normalizedY = pos.y / canvasSize.y;

        // 화면을 넘어설 경우 피벗 값을 0~1 범위를 넘어서 확장
        //float pivotX = normalizedX; // 기본적으로 비율 그대로
        float pivotX = pivotValueX;
        float pivotY = normalizedY;


        float tooltipWidth = TooltipPanelRect.rect.width;
        float widthFactor;
        if (tooltipWidth > 0)
        {
            widthFactor = 300f / tooltipWidth;
        }
        else
        {
            widthFactor = 1f;
        }


        pivotX = pivotX * widthFactor;


        //if (pos.x < 0) pivotX += pos.x / canvasSize.x;      // 왼쪽 바깥으로 넘어감
        //if (pos.x > canvasSize.x) pivotX += (pos.x - canvasSize.x) / canvasSize.x; // 오른쪽 바깥
        if (normalizedX > 0.6f)
        {
            pivotX = 1f + pivotX;
        }
        else
        {
            pivotX = -pivotX;
        }

        if (pos.y < 0) pivotY += pos.y * 2 / canvasSize.y;      // 아래쪽 바깥
        if (pos.y > canvasSize.y) pivotY += (pos.y - canvasSize.y) * 2 / canvasSize.y; // 위쪽 바깥

        pivotY = pivotY + pivotValueY;


        Vector2 pivot = new Vector2(pivotX, pivotY);
        RectTransform temp = TooltipPanelRect;
        temp.position = ResolutionDeConvert(pos);
        temp.pivot = pivot;
        return temp;
    }

    

    RectTransform Pivot(Vector3 pos, float pivotValueX = 0f, float pivotValueY = 0f)
    {
        Vector2 canvasSize = CanvasRect.sizeDelta;


        // pos 값을 캔버스 크기 기준으로 비율로 변환
        float normalizedX = pos.x / canvasSize.x;
        float normalizedY = pos.y / canvasSize.y;

        // 화면을 넘어설 경우 피벗 값을 0~1 범위를 넘어서 확장
        //float pivotX = normalizedX; // 기본적으로 비율 그대로
        float pivotX = -0.1f - pivotValueX;
        float pivotY = normalizedY;

        //if (pos.x < 0) pivotX += pos.x / canvasSize.x;      // 왼쪽 바깥으로 넘어감
        //if (pos.x > canvasSize.x) pivotX += (pos.x - canvasSize.x) / canvasSize.x; // 오른쪽 바깥
        if (normalizedX > 0.6f)
        {
            pivotX = 1.1f + pivotValueX;
        }

        if (pos.y < 0) pivotY += pos.y * 2 / canvasSize.y;      // 아래쪽 바깥
        if (pos.y > canvasSize.y) pivotY += (pos.y - canvasSize.y) * 2 / canvasSize.y; // 위쪽 바깥

        pivotY = pivotY + pivotValueY;

        Vector2 pivot = new Vector2(pivotX, pivotY);
        RectTransform temp = TooltipPanelRect;
        temp.position = temp.position = ResolutionDeConvert(pos);
        temp.pivot = pivot;
        return temp;
    }

    RectTransform SettedPivot(Vector3 pos, float pivotValueX = 0f, float pivotValueY = 0f)
    {
        Vector2 canvasSize = CanvasRect.sizeDelta;


        // pos 값을 캔버스 크기 기준으로 비율로 변환
        float normalizedY = pos.y / canvasSize.y;

        // 화면을 넘어설 경우 피벗 값을 0~1 범위를 넘어서 확장
        //float pivotX = normalizedX; // 기본적으로 비율 그대로
        float pivotX = pivotValueX;
        float pivotY = normalizedY;

        //if (pos.x < 0) pivotX += pos.x / canvasSize.x;      // 왼쪽 바깥으로 넘어감
        //if (pos.x > canvasSize.x) pivotX += (pos.x - canvasSize.x) / canvasSize.x; // 오른쪽 바깥
        if (pos.y < 0) pivotY += pos.y * 2 / canvasSize.y;      // 아래쪽 바깥
        if (pos.y > canvasSize.y) pivotY += (pos.y - canvasSize.y) * 2 / canvasSize.y; // 위쪽 바깥

        pivotY = pivotY + pivotValueY;

        Vector2 pivot = new Vector2(pivotX, pivotY);
        RectTransform temp = TooltipPanelRect;
        temp.position = temp.position = ResolutionDeConvert(pos);
        temp.pivot = pivot;
        return temp;
    }
}

public class UpTooltips
{
    public RectTransform upTooltipPanelRect;
    public ToolTip[] upTooltips;

    public void SetUpTooltips()
    {
        upTooltipPanelRect.gameObject.SetActive(false);
    }
}


public class KeywordDictionary
{
    public TooltipContent[] keywords;

    public KeywordCard[] cards;
}