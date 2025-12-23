using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationButton : MonoBehaviourCtrl
{
    [SerializeField] protected CanvasGroup canvasGroup;
    public CanvasGroup CanvasGroup => canvasGroup;
    [SerializeField] protected float zoomOutAlpha = 0.2f;
    [SerializeField] protected float duration = 0.5f;
    public AnimationCurve curve;
    protected override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(this.AnimationEnable());
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCanvasGroup();
    }

    protected virtual void LoadCanvasGroup()
    {
        if (this.canvasGroup != null) return;
        this.canvasGroup = transform.GetComponent<CanvasGroup>();
        Debug.Log(transform.name + "LoadCanvasGroup", gameObject);
    }
    protected virtual IEnumerator AnimationEnable()
    {
        float speed = 0f;
        float startAlpha = this.zoomOutAlpha;
        float endAlpha = this.canvasGroup.alpha;
        float currentAlpha = startAlpha;
        this.canvasGroup.alpha = startAlpha;

        while(speed < this.duration)
        {
            speed += Time.unscaledDeltaTime;
            float currentTime = speed / this.duration;
            float curveSpeed = this.curve.Evaluate(currentTime);
            currentAlpha = Mathf.Lerp(startAlpha, endAlpha, curveSpeed);
            this.canvasGroup.alpha = currentAlpha;
            yield return null;
        }
        this.canvasGroup.alpha = endAlpha;
    }
}
