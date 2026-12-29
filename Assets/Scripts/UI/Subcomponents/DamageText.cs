using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class DamageText : MonoBehaviour
{
    void OnEnable()
    {
        DamageAnim().Forget(); // Start the damage animation when the object is enabled
    }
    void OnDisable()
    {
        // Reset the text and color when the object is disabled
        GetComponent<TMPro.TMP_Text>().text = "";
        GetComponent<TMPro.TMP_Text>().color = Color.white;
    }
    private async UniTask DamageAnim()
    {
        for(float t = 0; t < 1f; t += Time.deltaTime)
        {
            transform.localPosition += Vector3.up * Time.deltaTime * 100f;
            await UniTask.Yield();
        }
        var pooledObject = GetComponent<PooledObject>();
        if(pooledObject != null)
        {
            pooledObject.ReturnToPool(); // Return to pool after animation
        }
        else
        {
            Debug.LogWarning("PooledObject component not found on DamageText.");
            Destroy(gameObject); // Fallback: just deactivate if no pool is found
        }
    }
    public void Initialize(Vector3 localPosition, int damage, Color textColor, int textSize)
    {
        transform.localPosition = localPosition;
        var textComponent = GetComponent<TMPro.TMP_Text>();
        if(textComponent != null)
        {
            textComponent.text = damage.ToString();
            textComponent.color = textColor;
            textComponent.fontSize = textSize;
        }
        else
        {
            Debug.LogError("TMP_Text component not found on DamageText.");
        }
    }
}
