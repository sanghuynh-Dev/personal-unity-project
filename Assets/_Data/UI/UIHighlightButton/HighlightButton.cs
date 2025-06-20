using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HighlightButton : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler
{
    //public CanvasGroup highlightCanvasGroup;
    //public float fadeDuration = 0.2f;

    //private Coroutine fadeCoroutine;

    //public void OnPointerEnter(PointerEventData eventData)
    //{
    //    StartFade(1f); // Fade In
    //}

    //public void OnPointerExit(PointerEventData eventData)
    //{
    //    StartFade(0f); // Fade Out
    //}

    //private void StartFade(float targetAlpha)
    //{
    //    if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

    //    fadeCoroutine = StartCoroutine(FadeCoroutine(targetAlpha));
    //}

    //private IEnumerator FadeCoroutine(float targetAlpha)
    //{
    //    float startAlpha = highlightCanvasGroup.alpha;
    //    float timer = 0f;

    //    while (timer < fadeDuration)
    //    {
    //        timer += Time.deltaTime;
    //        highlightCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / fadeDuration);
    //        yield return null;
    //    }

    //    highlightCanvasGroup.alpha = targetAlpha;
    //}
    [SerializeField] private float fadeDuration = 0.2f;
    [SerializeField] private Vector3 hoverScale = new Vector3(1.2f, 1.2f, 1f);
    [SerializeField] private Vector3 clickScale = new Vector3(0.9f, 0.9f, 1f);
    private Coroutine fadeCoroutine;
    private Vector3 originalScale;

    private void Start()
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
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, targetScale, timer / fadeDuration);
            yield return null;
        }

        transform.localScale = targetScale;
    }
}
