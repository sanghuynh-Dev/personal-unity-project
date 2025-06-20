using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]

public class ArrowOfJudgementImpact : MonoBehaviourCtrl
{
    [SerializeField] protected ArrowOfJudgementCtrl arrowOfJudgementCtrl;
    public ArrowOfJudgementCtrl ArrowOfJudgementCtrl => arrowOfJudgementCtrl;
    [SerializeField] protected CapsuleCollider capsuleCollider;
    public CapsuleCollider CapsuleCollider => capsuleCollider;
    [SerializeField] protected Rigidbody rb;
    public Rigidbody Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCapsuleCollider();
        this.LoadRigidbody();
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
        if (this.capsuleCollider != null) return;
        this.capsuleCollider = transform.GetComponent<CapsuleCollider>();
        this.capsuleCollider.isTrigger = true;
        Debug.Log(transform.name + ": LoadCapsuleCollider", gameObject);
    }
    protected virtual void LoadRigidbody()
    {
        if (this.rb != null) return;
        this.rb = transform.GetComponent<Rigidbody>();
        this.rb.isKinematic = true;
        Debug.Log(transform.name + ": LoadRigidbody", gameObject);
    }


    private void OnTriggerEnter(Collider other)
    {
        this.ArrowOfJudgementCtrl.ArrowOfJudgementDamageSender.Send(other.transform.parent);
    }
}
