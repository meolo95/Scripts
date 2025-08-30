using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnlockPanel : MonoBehaviour
{
    [Header("Unlock 관련")]
    [SerializeField] private TextMeshProUGUI unlockStageText;
    [SerializeField] private Slider progressBar;


    [SerializeField] private LockUI[] lockUIs;

    //[SerializeField] private Animator[] unlockEffects;

    [Header("설정")]
    private int maxStage = 4; // 최대 해금 스테이지 수

    public UIBasic panelUI;
    public UIBasic button;

    public UIBasic cardUI;
    public UIBasic relicUI;
    public UIBasic villageUI;

    [SerializeField] GameObject[] slot;

    [SerializeField] GameObject[] viilageObjects;
    [SerializeField] TextMeshProUGUI villageText;

    private void Awake()
    {
    }

    public void Setup(Progresser progresser)
    {
        int current = progresser.GetUnlockLevel();

        button.Close(0f, 0f, 0f);
        progressBar.value = (float)(progresser.GetUnlockLevel() - 1) / maxStage;
        cardUI.Close(0f);
        relicUI.Close(0f);
        villageUI.Close(0f);
        
        foreach (var cap in slot)
        {
            cap.SetActive(false);
        }
        foreach (var obj in viilageObjects)
        {
            obj.SetActive(false);
        }
        if (current < 4)
        {
            slot[2].SetActive(true);
            viilageObjects[current - 1].SetActive(true);
            villageText.text = LocalizationManager.GetLocalizedText($"VillageText-{progresser.GetUnlockLevel()}");
        }
        if (current != 1)
        {
            slot[0].SetActive(true);
            slot[1].SetActive(true);
        }

        for (int i = 0; i < lockUIs.Length; i++)
        {
            if (i >= current - 1)
            {
                lockUIs[i].SetupInitialState(false);
            }
            else
            {
                lockUIs[i].SetupInitialState(true);
            }
        }
    }

    Sequence openSequcne;
    public void UpdateUnlockUI(Progresser progresser)
    {
        openSequcne = DOTween.Sequence();

        int current = progresser.GetUnlockLevel();
        unlockStageText.text = $"{current} / {maxStage}";

        if (current > 1)
        {
            openSequcne.AppendCallback(() => cardUI.OpenScale(0f, 0f, 1f, 1f, 0.3f));
            openSequcne.AppendInterval(0.5f);
            openSequcne.AppendCallback(() => relicUI.OpenScale(0f, 0f, 1f, 1f, 0.3f));
            openSequcne.AppendInterval(0.5f);
        }

        if (current != 4)
        {
            openSequcne.AppendCallback(() => villageUI.OpenScale(0f, 0f, 1f, 1f, 0.3f));
            openSequcne.AppendInterval(0.5f);
        }



        openSequcne.AppendCallback(() => {
            progressBar.DOValue((float)(current) / maxStage, 0.5f).SetEase(Ease.InQuart);
        });
        openSequcne.AppendCallback(() => AudioManager.Instance.Play("BarUp"));

        openSequcne.AppendInterval(0.5f);


        openSequcne.AppendCallback(() =>
        {
            lockUIs[current - 1].Unlock();
        });


        openSequcne.AppendCallback(() => button.Open(0f, -300f, 0.5f));
    }
}


[System.Serializable]
public class LockUI
{
    [SerializeField] private Image deco;
    [SerializeField] private UIBasic locker;
    [SerializeField] private GameObject effect;

    private float fillDuration = 0.3f;
    //[SerializeField] private float fadeDuration = 0.3f;

    public void Unlock()
    {
        deco.fillAmount = 0f;
        deco.gameObject.SetActive(true);

        Sequence sequence = DOTween.Sequence();

        // Deco 채우기
        sequence.AppendCallback(() => effect.SetActive(true));
        sequence.Append(deco.DOFillAmount(1f, fillDuration).SetEase(Ease.OutQuart));

        // 자물쇠 끄기
        sequence.AppendCallback(() => locker.Close(0f, -75f, 0.5f));
        sequence.AppendCallback(() => AudioManager.Instance.Play("Unlock"));
    }

    public void SetupInitialState(bool check)
    {
        effect.SetActive(false);
        if (check)
        {
            deco.fillAmount = 1f;
            deco.gameObject.SetActive(true);
            locker.Close(0f, 0f, 0f);
            
        }
        else
        {
            deco.fillAmount = 0f;
            deco.gameObject.SetActive(false);
            locker.Open(0f, 0f, 0f);
        }
    }
}