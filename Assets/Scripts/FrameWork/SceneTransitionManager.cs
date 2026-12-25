using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransitionManager : SingletonMono<SceneTransitionManager>
{
    string currentSceneName;
    string nextSceneName;
    public void TransitionToScene(string sceneName)
    {
        currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        nextSceneName = sceneName;
        // UIManager.Instance.Show("TransitionWindow");
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(nextSceneName);
        UIManager.Instance.CloseAll();
    }
}
