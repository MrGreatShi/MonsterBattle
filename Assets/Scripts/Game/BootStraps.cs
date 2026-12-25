using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BootStraps : MonoBehaviour
{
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
        LoadSceneCanvas.Instance.UpdateLoadingProgress(progress);
        if(Keyboard.current.anyKey.wasPressedThisFrame)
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
        LoadSceneCanvas.Instance.SetLoadingText("Loading Next Scene...");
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
