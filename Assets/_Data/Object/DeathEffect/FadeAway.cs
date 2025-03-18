using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeAway : AbstractDeathEffectCtrl
{
    [SerializeField] protected AnimationCurve curve;
    [SerializeField] protected Vector3 moveDirection = Vector3.left;
    [SerializeField] protected float elapsedTime = 0f;
    [SerializeField] protected float duration = 0.6f;
    public float Duration => duration;


    private void Update()
    {
        this.AlphaColor();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        this.SetValue();
    }
    protected virtual void SetValue()
    {
        this.elapsedTime = 0f;
    }
    protected virtual void AlphaColor()
    {
        SpriteRenderer spriteRenderer = this.ObjDeathEffectCtrl.EnemyCtrl.SpriteRenderer;
        this.elapsedTime += Time.deltaTime;
        if (this.elapsedTime > this.duration) return;

        Color color = spriteRenderer.color;
        float currentTime = this.curve.Evaluate(elapsedTime / duration);
        color.a = Mathf.Lerp(1f,0f, currentTime);
        spriteRenderer.color = color;
    }
}
