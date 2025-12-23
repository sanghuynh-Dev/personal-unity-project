using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharImpact : MonoBehaviourCtrl
{
    [SerializeField] protected CapsuleCollider2D capsuleCollider2D;
    public CapsuleCollider2D CapsuleCollider2D => capsuleCollider2D;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCapsuleCollider2D();
    }

    protected virtual void LoadCapsuleCollider2D()
    {
        if (this.capsuleCollider2D != null) return;
        this.capsuleCollider2D = transform.GetComponent<CapsuleCollider2D>();
        this.capsuleCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadCapsuleCollider2D", gameObject);
    }
  
}
