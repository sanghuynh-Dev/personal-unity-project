using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRegisterSorting : MonoBehaviourCtrl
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
    protected override void OnEnable()
    {
        base.OnEnable();
        SortingManager.Instance.Register(this.spriteRenderer);
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        SortingManager.Instance.Unregister(this.spriteRenderer);
    }
}
