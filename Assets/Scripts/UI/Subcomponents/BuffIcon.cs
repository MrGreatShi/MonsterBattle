using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffIcon : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image iconImage;
    [SerializeField] private TMPro.TMP_Text layerText;
    [SerializeField] private TMPro.TMP_Text durationText;
    public void SetBuff(BuffBase buff)
    {
        iconImage.sprite = buff.icon;
        layerText.text = buff.Layer.ToString();
        durationText.text = buff.Duration.ToString();
    }
}
