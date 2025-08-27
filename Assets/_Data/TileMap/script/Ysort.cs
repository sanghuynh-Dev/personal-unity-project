using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ysort : MonoBehaviourCtrl
{
    [SerializeField] protected SpriteRenderer sprite;

    protected override void OnDisable()
    {
        this.ResetSortingOrder();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSprite();
    }
   
    protected virtual void LoadSprite()
    {
        if (this.sprite != null) return;
        this.sprite = transform.GetComponent<SpriteRenderer>();
    }
    public virtual void Sorting(Vector3 pos)
    {
        int baseOrder = Mathf.RoundToInt(-transform.position.y * 100);
        this.sprite.sortingOrder = baseOrder;
        //Debug.LogWarning(transform.parent.parent.name + ": " + $"Sorting Order: {this.sprite.sortingOrder}");
    }
    
    public virtual void ResetSortingOrder()
    {
        this.sprite.sortingOrder = 0;
    }
}
