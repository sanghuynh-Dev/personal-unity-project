using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SortingLayer : MonoBehaviourCtrl
{
    public SpriteRenderer spriteRenderer;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void LateUpdate()
    {
        spriteRenderer.sortingOrder = Mathf.RoundToInt(-(transform.parent.position.y - 0.59f) * 100);
    }
}
