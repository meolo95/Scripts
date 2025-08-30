using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class CardCount : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI number;
    private void Update()
    {
        number.text = CardManager.Instance.Deck.Count.ToString();
    }
}
