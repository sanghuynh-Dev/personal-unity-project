using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FlipObj : MonoBehaviourCtrl
{
    [SerializeField] protected SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;
    
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadSpriteRenderer();
    }
    protected virtual void FixedUpdate()
    {
        this.Flip();
    }
    protected virtual void LoadSpriteRenderer()
    {
        if (this.spriteRenderer != null) return;
        this.spriteRenderer = transform.GetComponent<SpriteRenderer>();
        Debug.Log(transform.name + ": LoadSpriteRenderer", gameObject);
    }

    protected abstract void Flip();
}
