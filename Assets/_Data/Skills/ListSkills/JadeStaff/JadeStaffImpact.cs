using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]

public class JadeStaffImpact : MonoBehaviourCtrl
{
    [SerializeField] protected JadeStaffCtrl jadeStaffCtrl;
    public JadeStaffCtrl JadeStaffCtrl => jadeStaffCtrl;
    [SerializeField] protected CapsuleCollider capsuleCollider;
    public CapsuleCollider CapsuleCollider => capsuleCollider;
    [SerializeField] protected Rigidbody rb;
    public Rigidbody Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCapsuleCollider();
        this.LoadRigidbody();
        this.LoadJadeStaffCtrl();
    }
    protected virtual void LoadJadeStaffCtrl()
    {
        if (this.jadeStaffCtrl != null) return;
        this.jadeStaffCtrl = transform.parent.GetComponent<JadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadJadeStaffCtrl", gameObject);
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
        JadeStaffCtrl jadeStaffCtrl = other.GetComponentInParent<JadeStaffCtrl>();
        if (jadeStaffCtrl != null) return;
        this.jadeStaffCtrl.JadeSatffDamageSender.Send(other.transform.parent);
    }


}
