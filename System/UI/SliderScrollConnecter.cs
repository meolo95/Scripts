using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SliderScrollConnector : MonoBehaviour
{
    public ScrollRect scrollRect;
    public Slider slider;
    public bool vertical = true; //  추가: true = 위아래, false = 좌우

    private bool syncingFromSlider = false;
    private bool syncingFromScrollRect = false;

    bool isSetup;

    void Start()
    {
        Setup();
    }

    public void Setup()
    {
        slider.onValueChanged.AddListener(OnSliderChanged);
        scrollRect.onValueChanged.AddListener(OnScrollRectChanged);
        StartCoroutine(InitScrollPosition());
    }

    public void Turn(bool check)
    {
        gameObject.SetActive(check);
    }

    IEnumerator InitScrollPosition()
    {
        yield return null; // 1 frame 대기 → ContentSizeFitter 적용 완료 후 실행
        if (vertical)
        {
            scrollRect.verticalNormalizedPosition = 1f;
            slider.value = 0f;
        }
        else
        {
            scrollRect.horizontalNormalizedPosition = 0f;
            slider.value = 0f;
        }
    }

    void OnSliderChanged(float value)
    {

        if (syncingFromScrollRect)
        {
            return;
        }

        syncingFromSlider = true;
        if (vertical)
        {
            scrollRect.verticalNormalizedPosition = 1f - value;
        }
        else
        {
            scrollRect.horizontalNormalizedPosition = value;
        }
        syncingFromSlider = false;
    }

    void OnScrollRectChanged(Vector2 _)
    {
        if (syncingFromSlider)
        {
            return;
        }
        syncingFromScrollRect = true;
        if (vertical)
            slider.value = 1f - scrollRect.verticalNormalizedPosition;
        else
            slider.value = scrollRect.horizontalNormalizedPosition;
        syncingFromScrollRect = false;
    }
}