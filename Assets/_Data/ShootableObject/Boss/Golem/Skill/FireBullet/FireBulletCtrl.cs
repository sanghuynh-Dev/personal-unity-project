using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBulletCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected DamageSender damageSender;
    public DamageSender DamageSender => damageSender;
    [SerializeField] protected FireBulletDespawn fireBulletDespawn;
    public FireBulletDespawn FireBulletDespawn => fireBulletDespawn;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadDamageSender();
        this.LoadFireBulletDespawn();
    }

    protected virtual void LoadDamageSender()
    {
        if (this.damageSender != null) return;
        this.damageSender = transform.GetComponentInChildren<DamageSender>();
        Debug.Log(transform.name + ": LoadDamageSender", gameObject);
    }
    protected virtual void LoadFireBulletDespawn()
    {
        if (this.fireBulletDespawn != null) return;
        this.fireBulletDespawn = transform.GetComponentInChildren<FireBulletDespawn>();
        Debug.Log(transform.name + ": LoadFireBulletDespawn", gameObject);
    }
}
