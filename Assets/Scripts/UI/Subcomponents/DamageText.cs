using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    private const float RiseDuration = 0.15f;
    private const float HoldDuration = 1f;
    private const float RiseDistance = 150f;
    private const float InitialScale = 0.1f;

    private TMP_Text textComponent;
    private Vector3 startPosition;
    private float elapsed;
    private bool isPlaying;

    public void Initialize(Vector3 localPosition, int damage, Color textColor, int textSize)
    {
        if (textComponent == null)
        {
            textComponent = GetComponent<TMP_Text>();
        }
        if (textComponent == null)
        {
            Debug.LogError("TMP_Text component not found on DamageText.", this);
            ReturnToPool();
            return;
        }

        textComponent.text = damage.ToString();
        textComponent.color = textColor;
        textComponent.fontSize = textSize;
        startPosition = localPosition;
        transform.localPosition = startPosition;
        transform.localScale = Vector3.one * InitialScale;
        elapsed = 0f;
        isPlaying = true;
    }

    private void Update()
    {
        if (!isPlaying) return;

        if (elapsed < RiseDuration)
        {
            float progress = Mathf.Clamp01((elapsed + Time.deltaTime) / RiseDuration);
            transform.localScale = Vector3.one * Mathf.Lerp(InitialScale, 1f, progress);
            transform.localPosition = startPosition + Vector3.up * (RiseDistance * progress);
        }
        elapsed += Time.deltaTime;
        if (elapsed >= RiseDuration + HoldDuration)
        {
            isPlaying = false;
            ReturnToPool();
        }
    }

    private void OnDisable()
    {
        isPlaying = false;
        if (textComponent != null)
        {
            textComponent.text = string.Empty;
            textComponent.color = Color.white;
        }
    }

    private void ReturnToPool()
    {
        if (TryGetComponent(out PooledObject pooledObject))
        {
            pooledObject.ReturnToPool();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
