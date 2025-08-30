using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemInfo : MonoBehaviour
{
    public BasicItem item;
    public Image image;
    [SerializeField] TextMeshProUGUI volume;


    public virtual void SetUp(BasicItem item)
    {
        this.item = item;
        image.sprite = item.sprite;
        volume.text = item.volume.ToString();
        gameObject.SetActive(true);
    }

}
