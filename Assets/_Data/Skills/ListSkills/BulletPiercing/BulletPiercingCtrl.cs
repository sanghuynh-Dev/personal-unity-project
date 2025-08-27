using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingCtrl : SkillCtrlAbstract
{
    [SerializeField] protected DamageSender damageSender;
    public DamageSender DamageSender => damageSender;
    [SerializeField] protected BulletPiercingDespawn bulletPiercingDespawn;
    public BulletPiercingDespawn BulletPiercingDespawn => bulletPiercingDespawn;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadDamageSender();
        this.LoadbulletPiercingDespawn();
    }
    
    protected virtual void LoadbulletPiercingDespawn()
    {
        if (this.bulletPiercingDespawn != null) return;
        this.bulletPiercingDespawn = transform.GetComponentInChildren<BulletPiercingDespawn>();
        Debug.Log(transform.name + ": LoadbulletPiercingDespawn", gameObject);
    }
    protected virtual void LoadDamageSender()
    {
        if (this.damageSender != null) return;
        this.damageSender = transform.GetComponentInChildren<DamageSender>();
        Debug.Log(transform.name + ": LoadDamageSender", gameObject);
    }
}
