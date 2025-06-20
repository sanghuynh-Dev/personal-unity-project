using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollAnimation : ScrollAnimCtrl
{
    private Coroutine animCoroutine;
    public AnimationCurve curve;
    public float duration = 1f;
    public float openSpeed;
    public float targetDistance = 600f;
   
    public virtual void CallCoroutine()
    {
        if (this.animCoroutine != null) StopCoroutine(this.animCoroutine);

        this.animCoroutine = StartCoroutine(this.AnimOpenScroll());
    }
    protected virtual IEnumerator AnimOpenScroll()
    {
        this.openSpeed = 0f;
        float roundedDown = Mathf.FloorToInt(targetDistance / 3.4f);

        while(this.openSpeed < this.duration)
        {
            this.openSpeed += Time.unscaledDeltaTime;
            float currentTime = this.openSpeed / this.duration;
            float speed = this.curve.Evaluate(currentTime);

            // Move left and right caps
            leftCap.anchoredPosition = Vector2.Lerp(leftCap.anchoredPosition,new Vector2(-roundedDown, leftCap.anchoredPosition.y), speed);
            rightCap.anchoredPosition = Vector2.Lerp(rightCap.anchoredPosition, new Vector2(roundedDown, rightCap.anchoredPosition.y), speed);


            // Stretch middle
            float currentWidth = middle.sizeDelta.x;
            float targetWidth = targetDistance;
            float newWidth = Mathf.Lerp(currentWidth, targetWidth, speed);

            middle.sizeDelta = new Vector2(newWidth, middle.sizeDelta.y);
            yield return null;
        }

        this.UIScrollMagicCtrl.MagicSkillScrollPanel.OpenAndClosePanel(true);
    }

    public virtual void ResetPosition()
    {
        this.leftCap.anchoredPosition = new Vector2(-22f, leftCap.anchoredPosition.y);
        this.rightCap.anchoredPosition = new Vector2(22f, rightCap.anchoredPosition.y);
        this.middle.sizeDelta = new Vector2(100f, middle.sizeDelta.y);
    }
}
