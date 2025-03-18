using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveWhenDie : AbstractDeathEffectCtrl
{
    [SerializeField] protected AnimationCurve curve;
    [SerializeField] protected Vector3 moveDirection;
    [SerializeField] protected float moveSpeed = 0f;
    [SerializeField] protected float elapsedTime = 0f;
    [SerializeField] protected float duration = 1f;
    [SerializeField] protected bool isStopFlip = false;

    private void Update()
    {
        this.Move();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.SetValue();
    }
    protected virtual void SetValue()
    {
        this.elapsedTime = 0f;
        this.isStopFlip = true;
    }
    protected virtual void SetRotation()
    {
        if (this.isStopFlip != true) return;
        SpriteRenderer sprite = this.objDeathEffectCtrl.EnemyCtrl.SpriteRenderer;
        if (sprite.flipX == true) this.moveDirection = Vector3.left;
        if (sprite.flipX == false) this.moveDirection = Vector3.right;
        this.isStopFlip = false;
    }
    protected virtual void Move()
    {
        this.SetRotation();
        this.elapsedTime += Time.deltaTime;
        if (this.elapsedTime > this.duration) this.elapsedTime = this.duration;
        this.moveSpeed = this.curve.Evaluate(this.elapsedTime / duration);
        transform.parent.parent.Translate(this.moveDirection * moveSpeed * 10f * Time.deltaTime);
    }
}
