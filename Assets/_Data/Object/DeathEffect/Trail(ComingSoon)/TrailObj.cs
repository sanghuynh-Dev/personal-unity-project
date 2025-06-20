using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailObj : TrailCtrlAbstract
{
    [Header("TrailObj")]
    [SerializeField] protected float moveSpeed = 0.05f;
    [SerializeField] protected float elapsedTime = 0f;
    [SerializeField] protected float duration = 4f;
    [SerializeField] protected bool isEnded = false;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;
    private void Update()
    {
        this.Fade();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        //this.SetAlpha();
        this.elapsedTime = 0f;
        this.isEnded = false;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpriteRenderer();
    }

    //protected virtual void SetAlpha()
    //{
    //    Color colorobj = this.spriteRenderer.color;
    //    colorobj.a = 0.5f;
    //    this.spriteRenderer.color = colorobj;
    //}
    protected virtual void LoadSpriteRenderer()
    {
        if (this.spriteRenderer != null) return;
        this.spriteRenderer = this.trailCtrl.Sprite;
        Color colorobj = this.spriteRenderer.color;
        colorobj.a = 0.1f;
        this.spriteRenderer.color = colorobj;
        Debug.Log(transform.name + ": LoadSpriteRenderer", gameObject);
    }
    protected virtual void Fade()
    {
        if (this.IsFinish()) return; 

        this.elapsedTime += this.moveSpeed;
        if (this.elapsedTime > this.duration) return;
       
        Color color = this.spriteRenderer.color;
        color.a = Mathf.Lerp(1f, 0f, this.elapsedTime / this.duration);
        this.spriteRenderer.color = color;
        
    }
    
    public virtual bool IsFinish()
    {
        if (this.isEnded) this.Despawn();
        return this.isEnded = this.elapsedTime > this.duration;
    }

    protected virtual void Despawn()
    {
        TrailSpawner.Instance.Despawn(transform.parent);
    }
}
