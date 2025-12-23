using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBulletImpact : MonoBehaviourCtrl
{
    [SerializeField] protected FireBulletCtrl fireBulletCtrl;
    public FireBulletCtrl FireBulletCtrl => fireBulletCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadFireBulletCtrl();
    }

    protected virtual void LoadFireBulletCtrl()
    {
        if (this.fireBulletCtrl != null) return;
        this.fireBulletCtrl = transform.parent.GetComponent<FireBulletCtrl>();
        Debug.Log(transform.name + ": LoadFireBulletCtrl", gameObject);
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        this.fireBulletCtrl.DamageSender.Send(collision.transform.parent);
        this.fireBulletCtrl.FireBulletDespawn.DespawnObj();

    }
}
