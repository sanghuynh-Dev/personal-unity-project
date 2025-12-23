using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharFlip : MonoBehaviourCtrl
{
    [SerializeField] protected SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpriteRenderer();
    }
    protected virtual void LoadSpriteRenderer()
    {
        if (this.spriteRenderer != null) return;
        this.spriteRenderer = transform.GetComponent<SpriteRenderer>();
        Debug.Log(transform.name + ": LoadSpriteRenderer", gameObject);
    }

    protected virtual void FixedUpdate()
    {
        this.Flip();
    }
    protected virtual void Flip()
    {
        Vector3 vector = InputManager.Instance.Vector;
        if(vector.x == -1) this.spriteRenderer.flipX = true;
        if(vector.x == 1) this.spriteRenderer.flipX = false;

    }
}
