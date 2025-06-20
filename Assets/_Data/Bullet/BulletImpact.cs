using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class BulletImpact : BulletAbstractCtrl
{
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
    [SerializeField] protected Rigidbody rb;
    public Rigidbody Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSphereCollider();
        this.LoadRigidbody();
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.sphereCollider != null) return;
        this.sphereCollider = transform.GetComponent<SphereCollider>();
        this.sphereCollider.radius = 0.17f;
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
        this.bulletCtrl.DamageSender.Send(other.transform.parent);
    }
}
