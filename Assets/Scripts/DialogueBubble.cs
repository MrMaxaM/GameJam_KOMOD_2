using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueBubble : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public CanvasGroup canvasGroup;
    public RectTransform bubbleTransform;
    
    private Coroutine currentRoutine;

    void Start()
    {
        canvasGroup.alpha = 0; // Изначально невидим
        bubbleTransform.localScale = Vector3.zero;
    }

    void LateUpdate()
    {
        // Всегда смотрим на камеру (Billboarding)
        transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                         Camera.main.transform.rotation * Vector3.up);
    }

    public void ShowText(string text, float duration = 3f)
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(DisplayRoutine(text, duration));
    }

    IEnumerator DisplayRoutine(string text, float duration)
    {
        dialogueText.text = text;
        
        // Анимация появления (поворот + масштаб)
        float elapsed = 0;
        float animTime = 0.3f;
        while (elapsed < animTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animTime;
            bubbleTransform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 0.02f, t);
            canvasGroup.alpha = t;
            // Легкое покачивание при появлении
            bubbleTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 10f) * 5f);
            yield return null;
        }

        yield return new WaitForSeconds(duration);

        // Анимация исчезновения
        elapsed = 0;
        while (elapsed < animTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animTime;
            bubbleTransform.localScale = Vector3.Lerp(Vector3.one * 0.02f, Vector3.zero, t);
            canvasGroup.alpha = 1 - t;
            yield return null;
        }
    }
}