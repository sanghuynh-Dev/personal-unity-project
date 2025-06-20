using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScaleButton : MonoBehaviourCtrl , IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float fadeDuration = 0.2f;
    [SerializeField] private Vector3 hoverScale = new Vector3(1.2f, 1.2f, 1f);
    [SerializeField] private Vector3 clickScale = new Vector3(0.9f, 0.9f, 1f); // do nothing
    private Coroutine fadeCoroutine;
    private Vector3 originalScale;
    protected override void Start()
    {
        originalScale = transform.localScale;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        StartFade(this.hoverScale); // Scale out
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartFade(originalScale);
    }

    private void StartFade(Vector3 targetScale)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(ScaleCoroutine(targetScale));
    }


    private IEnumerator ScaleCoroutine(Vector3 targetScale)
    {
        Vector3 startScale = transform.localScale;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            transform.localScale = Vector3.Lerp(startScale, targetScale, timer / fadeDuration);
            yield return null;
        }

        transform.localScale = targetScale;
    }
}
