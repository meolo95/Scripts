using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private string mainSceneName = "MainScene";
    [SerializeField] private SceneLogoMaker logoMaker;

    private async void Start()
    {
        var preloadTask = AddressableManager.Instance.PreloadAll();
        await logoMaker.PlayLogoSequenceAsync(preloadTask); //  ¿©±â¼­ ³Ñ±è

        SceneManager.LoadScene(mainSceneName);
    }

}