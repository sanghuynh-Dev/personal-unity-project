using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingImpact : MonoBehaviourCtrl
{
    [SerializeField] protected BulletPiercingCtrl bulletPiercingCtrl;
    public BulletPiercingCtrl BulletPiercingCtrl => bulletPiercingCtrl;
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
    [SerializeField] protected Rigidbody rb;
    public Rigidbody Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSphereCollider();
        this.LoadRigidbody();
        this.LoadBulletPiercingCtrl();
    }
    protected virtual void LoadBulletPiercingCtrl()
    {
        if (this.bulletPiercingCtrl != null) return;
        this.bulletPiercingCtrl = transform.parent.GetComponent<BulletPiercingCtrl>();
        Debug.Log(transform.name + ": LoadBulletPiercingCtrl", gameObject);
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.sphereCollider != null) return;
        this.sphereCollider = transform.GetComponent<SphereCollider>();
        this.sphereCollider.isTrigger = true;
        Debug.Log(transform.name + ": LoadSphereCollider", gameObject);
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
        this.bulletPiercingCtrl.DamageSender.Send(other.transform.parent);
    }
}
