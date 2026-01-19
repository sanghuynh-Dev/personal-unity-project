using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeWhenBehind : MonoBehaviourCtrl
{
    public float fadeAlpha = 0.4f;
    public float fadeSpeed = 5f;

    public SpriteRenderer sr;
    public float originalAlpha;

    protected Coroutine anim;
    protected override void Start()
    {
        if (this.sr == null) return;
        originalAlpha = sr.color.a;
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSprite();
    }
    protected virtual void LoadSprite()
    {
        if (this.sr != null) return;
        this.sr = transform.parent.GetComponent<SpriteRenderer>();
    }
    protected void OnTriggerEnter2D(Collider2D collision)
    {
        CharFadeSersor charFadeSersor = collision.transform.parent.GetComponentInChildren<CharFadeSersor>();
        if (charFadeSersor == null) return;

        if (this.anim != null) StopCoroutine(this.FadeToAlpha(fadeAlpha));

        this.anim = StartCoroutine(this.FadeToAlpha(fadeAlpha));
    }

    protected void OnTriggerExit2D(Collider2D collision)
    {
        CharFadeSersor charFadeSersor = collision.transform.parent.GetComponentInChildren<CharFadeSersor>();
        if (charFadeSersor == null) return;
        Debug.LogWarning("Not fade");
        if (this.anim != null) StopCoroutine(this.FadeToAlpha(originalAlpha));
        this.anim = StartCoroutine(this.FadeToAlpha(originalAlpha));
    }

    protected virtual IEnumerator FadeToAlpha(float targetAlpha)
    {
        Color startColor = sr.color;
        Color endColor = new Color(sr.color.r, sr.color.g, sr.color.b, targetAlpha);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            sr.color = Color.Lerp(startColor, endColor, t);
            yield return null; 
        }
    }
}
