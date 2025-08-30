using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;


public class LoadingScene : MonoBehaviour
{
    static string nextScene;
    [SerializeField] private List<string> preloadGroups = new(); // 미리 로드할 그룹들

    public static void LoadScene(string sceneName)
    {
        nextScene = sceneName;
        SceneManager.LoadScene("LoadingScene");
    }

    private async void Start()
    {

        // Addressables 먼저 로드
        Debug.Log("[로딩씬] Addressables 프리로드 시작");
        foreach (string group in preloadGroups)
        {
            await AddressableManager.Instance.PreloadGroupAsync(group);
        }
        Debug.Log("[로딩씬] Addressables 프리로드 완료");

        // 다음 씬 비동기 로딩 (하지만 아직 활성화 안함)
        Debug.Log("[로딩씬] 다음 씬 로딩 시작");
        var handle = SceneManager.LoadSceneAsync(nextScene);
        handle.allowSceneActivation = false;

        while (handle.progress < 0.9f)
            await Task.Yield(); // 0.9까지 도달할 때까지 대기

        Debug.Log("[로딩씬] 씬 활성화 준비 완료");
        await Task.Delay(500); // 연출용 대기 (선택)
        handle.allowSceneActivation = true;
    }
}