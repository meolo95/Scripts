using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

public class SceneLogoMaker : MonoBehaviour
{
    [SerializeField] private UIBasic logoUI;

    [Header(" 독립 로고 사운드")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip logoClip;

    [Header(" 애니메이션 설정")]
    [SerializeField] private float animTime = 1.2f;
    [SerializeField] private float displayTime = 1.2f;

    /// <summary>
    /// Bootstrap에서 preloadTask와 함께 넘겨서 실행
    /// </summary>
    public async Task PlayLogoSequenceAsync(Task preloadTask)
    {

        // 2. 로고 스케일 인
        logoUI.OpenScale(0.7f, 0.7f, 1f, 1f, animTime, Ease.OutBack, true);

        await Task.Delay(100); // 100ms 정도 (조절 가능)
        if (sfxSource != null && logoClip != null)
            sfxSource.PlayOneShot(logoClip);

        // 3. 프리로드 + 시간 대기
        await Task.WhenAll(preloadTask, Task.Delay((int)(displayTime * 1000)));

        // 4. 로고 스케일 아웃
        //logoUI.CloseScale(0.6f, 0.6f, 0.6f, true);
        //await Task.Delay((int)(animTime * 1000)); // 닫히는 시간까지 대기
    }
}