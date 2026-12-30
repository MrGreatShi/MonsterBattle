using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadSceneCanvas : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private Slider loadingSlider;
    public void SetLoadingText(string text)
    {
        loadingText.text = text;
    }
    public void UpdateLoadingProgress(float progress)
    {
        loadingSlider.value = progress;
    }
}
