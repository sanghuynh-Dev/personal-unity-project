using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class EnemyImpact : EnemyAbstractCtrl
{
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
    [SerializeField] protected Rigidbody _rigidbody;
    public Rigidbody Rigidbody => _rigidbody;
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadSphereCollider();
        this.LoadRigibody();
    }
    protected virtual void LoadRigibody()
    {
        if (this._rigidbody != null) return;
        this._rigidbody = transform.GetComponent<Rigidbody>();
        this._rigidbody.isKinematic = true;
        this._rigidbody.useGravity = false;
        Debug.Log(transform.name + ": LoadRigibody", gameObject);
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.sphereCollider != null) return;
        this.sphereCollider = transform.GetComponent<SphereCollider>();
        this.sphereCollider.isTrigger = true;
        this.sphereCollider.radius = 0.4303058f;
        Debug.Log(transform.name + ": LoadSphereCollider", gameObject);
    }
    protected void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy")) return;
        if (!this.CheckNameCollider(other.transform)) return;
        this.enemyCtrl.EnemyDamageSender.Send(other.transform.parent);
    }
    protected virtual bool CheckNameCollider(Transform obj)
    {
        if (obj.name != "Pickup" || obj.gameObject.CompareTag("Player")) return true;
        return false;
    }
}
