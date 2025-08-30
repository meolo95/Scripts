using System.Collections;
using UnityEngine;

public class UIOpenCloseSound : MonoBehaviour
{
    public string openSoundName;
    public string closeSoundName;
    public float delay = 0f;

    private UIBasic ui;
    private bool wasOn = false;

    private void Awake()
    {
        ui = GetComponent<UIBasic>();
        if (ui == null)
        {
            Debug.LogWarning("UIOpenCloseSound: UIBasic 컴포넌트를 찾을 수 없습니다.");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        StartCoroutine(TrackState());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator TrackState()
    {
        // 매 프레임마다 상태 변화 감지
        while (true)
        {
            if (ui.IsOn && !wasOn)
            {
                wasOn = true;
                if (!string.IsNullOrEmpty(openSoundName))
                {
                    yield return new WaitForSeconds(delay);
                    AudioManager.Instance.Play(openSoundName);
                }
            }
            else if (!ui.IsOn && wasOn)
            {
                wasOn = false;
                if (!string.IsNullOrEmpty(closeSoundName))
                {
                    yield return new WaitForSeconds(delay);
                    AudioManager.Instance.Play(closeSoundName);
                }
            }

            yield return null;
        }
    }
}