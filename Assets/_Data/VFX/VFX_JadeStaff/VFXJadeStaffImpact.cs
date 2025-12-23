using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXJadeStaffImpact : MonoBehaviourCtrl
{
    [SerializeField] protected VFXJadeStaffCtrl _VFXJadeStaffCtrl;
    public VFXJadeStaffCtrl VFXJadeStaffCtrl => _VFXJadeStaffCtrl;
    [SerializeField] protected CapsuleCollider capsuleCollider;
    public CapsuleCollider CapsuleCollider => capsuleCollider;
    [SerializeField] protected Rigidbody rb;
    public Rigidbody Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCapsuleCollider();
        this.LoadRigidbody();
        this.LoadVFXJadeStaffCtrl();
    }
    protected virtual void LoadVFXJadeStaffCtrl()
    {
        if (this._VFXJadeStaffCtrl != null) return;
        this._VFXJadeStaffCtrl = transform.parent.GetComponent<VFXJadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadVFXJadeStaffCtrl", gameObject);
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
        //this._VFXJadeStaffCtrl.JadeSatffDamageSender.Send(other.transform.parent);
    }
  
}
