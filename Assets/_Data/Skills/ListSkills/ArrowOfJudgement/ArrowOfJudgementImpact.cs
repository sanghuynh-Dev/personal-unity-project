using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(CapsuleCollider2D))]

public class ArrowOfJudgementImpact : MonoBehaviourCtrl
{
    [SerializeField] protected ArrowOfJudgementCtrl arrowOfJudgementCtrl;
    public ArrowOfJudgementCtrl ArrowOfJudgementCtrl => arrowOfJudgementCtrl;
    [SerializeField] protected CapsuleCollider2D capsuleCollider2D;
    public CapsuleCollider2D CapsuleCollider2D => capsuleCollider2D;
    [SerializeField] protected Rigidbody2D rb;
    public Rigidbody2D Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCapsuleCollider();
        this.LoadRigidbody2D();
        this.LoadArrowOfJudgementCtrl();
    }
    protected virtual void LoadArrowOfJudgementCtrl()
    {
        if (this.arrowOfJudgementCtrl != null) return;
        this.arrowOfJudgementCtrl = transform.parent.GetComponent<ArrowOfJudgementCtrl>();
        Debug.Log(transform.name + ": LoadTestCtrl", gameObject);
    }
    protected virtual void LoadCapsuleCollider()
    {
        if (this.capsuleCollider2D != null) return;
        this.capsuleCollider2D = transform.GetComponent<CapsuleCollider2D>();
        this.capsuleCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadCapsuleCollider", gameObject);
    }
    protected virtual void LoadRigidbody2D()
    {
        if (this.rb != null) return;
        this.rb = transform.parent.GetComponent<Rigidbody2D>();
        this.rb.isKinematic = true;
        Debug.Log(transform.name + ": LoadRigidbody2D", gameObject);
    }


    protected void OnTriggerEnter2D(Collider2D collision)
    {
        this.ArrowOfJudgementCtrl.ArrowOfJudgementDamageSender.Send(collision.transform.parent);
    }
}
