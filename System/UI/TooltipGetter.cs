using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipGetter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //public string description;

    public List<Property> properties;
    public List<Relics> relics;
    public List<EnemyProperty> enemies;
    public List<TooltipContent> addTooltips;

    public RectTransform rect;

    public float x;
    public float y;

    public float pivotX;
    public float pivotY;

    bool IsTooltipOn;

    bool IsUsable;

    public void Setup(List<Property> properties, List<Relics> relics, List<EnemyProperty> enemies, List<TooltipContent> addContent = null)
    {
        this.properties = properties;
        this.relics = relics;
        this.enemies = enemies;
        this.addTooltips = addContent;
        //this.description = description;
    }

    public void Setoff()
    {
        properties = null;
        relics = null;
        enemies = null;
        addTooltips = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTipOn();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTipManager.Instance.HideAllTooltip();
        IsTooltipOn = false;
    }

    public void OnDisable()
    {
        if (IsTooltipOn)
        {
            ToolTipManager.Instance.HideAllTooltip();
            IsTooltipOn = false;
        }
    }




    public void ToolTipOn()
    {
        List<TooltipContent> tooltip = new List<TooltipContent>();
        //List<Property> Properties = new List<Property>();

        //tooltip = ToolTipManager.Instance.UIKeywords.KeywordRelicTooltip(description);
        //Properties = ToolTipManager.Instance.UIKeywords.KeywordCardTooltip(description);

        Vector3 pos = rect.position;
        pos.x += x;
        pos.y += y;

        if (addTooltips == null || addTooltips.Count == 0)
        {
            ToolTipManager.Instance.ShowTooltipRect(tooltip, gameObject.GetComponent<RectTransform>().position, pivotX, pivotY);
        }
        else
        {
            ToolTipManager.Instance.ShowTooltipRect(addTooltips, gameObject.GetComponent<RectTransform>().position, pivotX, pivotY);

        }

        if (relics != null)
        {
            foreach (var relic in relics)
            {
                ToolTipManager.Instance.ShowTooltipRect(relic.tooltip(), gameObject.GetComponent<RectTransform>().position, pivotX, pivotY, false);
                string desc = relic.GetTooltipDescription(); // ¡æ RUDescription.FormatDescription(this) °á°ú
                ToolTipManager.Instance.KeywordsCheckAppend(desc);
            }

        }
        if (properties != null)
        {
            ToolTipManager.Instance.ShowTooltipCard(properties);
        }
        if (enemies != null)
        {
            ToolTipManager.Instance.ShowTooltipEnemy(enemies, gameObject.GetComponent<RectTransform>().position);

        }
        IsTooltipOn = true;
    }
}
