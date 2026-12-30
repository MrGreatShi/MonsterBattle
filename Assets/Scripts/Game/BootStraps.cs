using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BootStraps : MonoBehaviour
{
    [SerializeField] private LoadSceneCanvas loadSceneCanvas;
    private bool isLoading = false;
    private bool isLoaded = false;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("BootStraps Start");
    }
    void Update()
    {
        float progress = Time.time % 1;
        loadSceneCanvas.UpdateLoadingProgress(progress);
        if(progress >= 0.99f && !isLoaded)
        {
            isLoaded = true;
            isLoading = false;
        }
        if(!isLoading && isLoaded)
        {
            TransferToNextScene();
        }
    }

    private void TransferToNextScene(bool toMainScene = true, string sceneName = "")
    {
        loadSceneCanvas.SetLoadingText("Loading Next Scene...");
        if (toMainScene)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }
}
