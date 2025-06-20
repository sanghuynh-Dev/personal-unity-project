using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyImpact : EnemyAbstractCtrl
{
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        //this.LoadSphereCollider();
    }
   
    //protected virtual void LoadSphereCollider()
    //{
    //    if (this.sphereCollider != null) return;
    //    this.sphereCollider = transform.GetComponent<SphereCollider>();
    //    this.sphereCollider.isTrigger = true;
    //    this.sphereCollider.radius = 0.4303058f;
    //    Debug.Log(transform.name + ": LoadSphereCollider", gameObject);
    //}
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) return;
        if (!this.CheckNameCollider(collision.transform)) return;
        this.enemyCtrl.EnemyDamageSender.Send(collision.transform.parent);
    }
    protected virtual bool CheckNameCollider(Transform obj)
    {
        if (obj.name == "Pickup" ) return true;
        return false;
    }
}
