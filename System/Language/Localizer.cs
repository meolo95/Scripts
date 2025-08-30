using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Localizer : MonoBehaviour
{
    TextMeshProUGUI text;
    public string key;

    private void Awake()
    {
        text = gameObject.GetComponent<TextMeshProUGUI>();
        Localize();
        LocalizationManager.OnLanguageChanged += Localize;
    }

    public void Localize()
    {
        text.text = LocalizationManager.GetLocalizedText(key);
    }

    public void UpdateKey(string input)
    {
        key = input;
    }
}
