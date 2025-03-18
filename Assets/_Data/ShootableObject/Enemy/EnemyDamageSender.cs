using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageSender : DamageSender
{
    //[SerializeField] protected SphereCollider sphereCollider;
    //public SphereCollider SphereCollider => sphereCollider;
    //protected override void LoadComponent()
    //{
    //    base.LoadComponent();
    //    this.LoadSphereCollider();
    //}
    //protected void OnTriggerEnter(Collider other)
    //{
    //    if (!this.CheckNameCollider(other.transform)) return;
    //    this.Send(other.transform.parent);
    //}

    //protected virtual void LoadSphereCollider()
    //{
    //    if (this.sphereCollider != null) return;
    //    this.sphereCollider = transform.GetComponent<SphereCollider>();
    //    Debug.Log(transform.name + ": LoadSphereCollider", gameObject);
    //}
    public override void Send(Transform obj)
    {
        DamageReceiver damageReceiver = obj.GetComponentInChildren<DamageReceiver>();
        if (damageReceiver == null) return;

        AvatarShaking.Instance.TriggerShake();
        this.Send(damageReceiver);

    }
    //protected virtual bool CheckNameCollider(Transform obj)
    //{
    //    if (obj.name != "Pickup" || obj.CompareTag("Player")) return true;
    //    return false;
    //}
}
