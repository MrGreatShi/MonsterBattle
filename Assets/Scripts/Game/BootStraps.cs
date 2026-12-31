using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootStraps : MonoBehaviour
{
    [SerializeField] private LoadSceneCanvas loadSceneCanvas;

    private async void Start()
    {
        loadSceneCanvas.SetLoadingText("Loading equipment settings...");
        loadSceneCanvas.UpdateLoadingProgress(0f);
        try
        {
            await EquipmentGrowthSettings.LoadAsync();
        }
        catch (System.OperationCanceledException)
        {
            return;
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
            if (this != null)
                loadSceneCanvas.SetLoadingText("Failed to load equipment settings.");
            return;
        }

        // 离开 Addressables 的完成回调后再切换场景。
        await UniTask.NextFrame();
        if (this == null) return;

        loadSceneCanvas.SetLoadingText("Loading Next Scene...");
        var operation = SceneManager.LoadSceneAsync("MainScene");
        while (!operation.isDone && this != null)
        {
            loadSceneCanvas.UpdateLoadingProgress(Mathf.Clamp01(operation.progress / 0.9f));
            await UniTask.NextFrame();
        }
    }
}
