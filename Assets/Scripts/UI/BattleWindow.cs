using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleWindow : WindowBase
{
    public override string windowName => "BattleWindow";
    [SerializeField] private TextMeshProUGUI roundText;
    [SerializeField] private Transform actionSequenceFrame;
    public void UpdateRoundText(int roundNumber)
    {
        roundText.text = $"Round {roundNumber}";
    }
    public void UpdateActionSequence(List<Monster> monsterSequence)
    {
        int count = monsterSequence.Count;
        for(int i = 0; i < actionSequenceFrame.childCount; i++)
        {
            if(i < count)
            {
                actionSequenceFrame.GetChild(i).gameObject.SetActive(true);
                actionSequenceFrame.GetChild(i).GetComponent<Image>().sprite = monsterSequence[i].Icon;
            }
            else
            {
                actionSequenceFrame.GetChild(i).gameObject.SetActive(false);
            }
        }       
    }
}
