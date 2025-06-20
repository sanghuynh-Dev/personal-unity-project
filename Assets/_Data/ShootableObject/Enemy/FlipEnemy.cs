using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipEnemy : FlipObj
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    [SerializeField] protected Animator animator;
    public Animator Animator => animator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
        this.LoadAnimator();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        this.animator.speed = 1f;
    }
    protected virtual void LoadAnimator()
    {
        if (this.animator != null) return;
        this.animator = transform.GetComponent<Animator>();
        Debug.Log(transform.name + ": LoadAnimator", gameObject);
    }
    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.GetComponentInParent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }
    public virtual void FreezeAnim()
    {
        this.animator.speed = 0f;
    }
    protected override void Flip()
    {
        float angle = this.enemyCtrl.ObjLookAtPLayer.AngleNumber;
        if (angle < 90 || angle > -90) this.spriteRenderer.flipX = true; 
        if (angle > 90 || angle < -90) this.spriteRenderer.flipX = false; 
    }
}
