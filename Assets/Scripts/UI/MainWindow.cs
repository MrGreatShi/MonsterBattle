using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainWindow : WindowBase
{
    public override string windowName => "MainWindow";
    [SerializeField] private Button startButton;
    protected override void OnShow(object args)
    {
        base.OnShow(args);
        startButton.onClick.AddListener(OnStartButtonClicked);
    }
    protected override void OnHide()
    {
        base.OnHide();
        startButton.onClick.RemoveListener(OnStartButtonClicked);
    }
    private void OnStartButtonClicked()
    {
        Debug.Log("Start button clicked!");
        SceneTransitionManager.Instance.TransitionToScene("BattleScene");
    }
}
