using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceModel : MonoBehaviourCtrl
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

    public virtual void ChangeModel(Sprite sprite)
    {
        this.spriteRenderer.sprite = sprite;
    }
}
